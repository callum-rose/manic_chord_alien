using System.Net;
using System.IO;
using Newtonsoft.Json;
using System;
using Utils;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

/// <summary>
/// Non-generic CDSRequest class exists to easily access methods and properties that are not dependent on generality 
/// e.g. CDSRequest.GetActiveRequestsWithTagCount(...), instead of CDSRequest<object>.GetActiveRequestsWithTagCount(...)
/// </summary>
public class CDSRequest
{
    public int Priority { get; private set; }

    public bool isComplete { get; protected set; } = false;

    protected bool IsFired { get; private set; }

    protected string Tag { get; private set; } = "";

    protected const string p_contentType = "application/json; charset=utf-8";

    protected string p_url;

    protected bool p_isInQueue;

    protected static bool p_isQueueInError;

    protected static Queue<CDSAction> p_requestQueue;
    protected static Queue<CDSAction> RequestQueue
    {
        get
        {
            if (p_requestQueue == null)
                p_requestQueue = new Queue<CDSAction>();
            return p_requestQueue;
        }

        set
        {
            p_requestQueue = value;
        }
    }

    // *******************************************
    // Setup
    // *******************************************

    public bool SetTag(string tag)
    {
        if (IsFired)
            return false;

        Tag = tag;

        return true;
    }

    public bool SetPriority(int priority)
    {
        if (IsFired)
            return false;

        Priority = priority;

        return true;
    }       

    // *******************************************
    // Static Queueing
    // *******************************************

    public static int GetActiveRequestsWithTagCount(string tag)
    {
        return RequestQueue.Count(c => c.Request.Tag.Equals(tag));
    }

    protected static void DequeueFirst()
    {
        if (p_isQueueInError)
        {
            LogUtil.Write("Regained connection to CDS.");
            NotificationCanvas.Instance.AddInfo("Regained connection to CDS.");
            p_isQueueInError = false;
        }

        if (RequestQueue.Count > 0)
            // remove last i.e. this request from queue
            RequestQueue.Dequeue();
    }

    protected static void FireNextRequestInQueue()
    {
        if (RequestQueue.Count > 0)
        {
            // fire next request in queue
            CDSAction action = RequestQueue.Peek();
            action.Action();
            action.Request.IsFired = true;
        }
    }

    protected bool QueueUpRequest(Action action)
    {
        if (!p_isInQueue)
        {
            CDSAction cdsAction = new CDSAction(action, this);
            RequestQueue.Enqueue(cdsAction);

            // sort queue by priority
            RequestQueue.Where(c => !c.Request.IsFired);

            RequestQueue = OrderQueue(RequestQueue);
                
            p_isInQueue = true;

            if (RequestQueue.Count > 1)
                // wait in queue 
                return true;
        }
        return false;
    }

    private Queue<CDSAction> OrderQueue(Queue<CDSAction> input)
    {
        Queue<CDSAction> output = new Queue<CDSAction>();

        // TODO should be in order but may need some extra checks
        CDSAction firstInQueue = input.Peek();
        if (firstInQueue.Request.IsFired)
            // has been fired so exclude from sort
            output.Enqueue(input.Dequeue());

        var orderedQueue = input.OrderBy(c => c.Request.Priority);
        foreach (CDSAction c in orderedQueue)
            output.Enqueue(c);

        return output;
    }

    // *******************************************
    // Request Error
    // *******************************************

    protected async void OnRequestError(Exception e)
    {
        NotificationCanvas.Instance.AddError("CDS request failed, trying again - " + e.Message);
        LogUtil.WriteException(e);

        p_isQueueInError = true;

        // wait 2 seconds
        await Task.Delay(2000);

        // try again
        FireNextRequestInQueue();
    }
}

public class CDSRequest<T> : CDSRequest
{
    public CDSResponseData<T> ResponseData { get; protected set; }

    public delegate void ResponseEvent(CDSResponseData<T> responseData);
    public event ResponseEvent OnComplete;

    public delegate void ErrorEvent(Exception e);
    public event ErrorEvent OnError;

    // *******************************************
    // Constructor
    // *******************************************

    public CDSRequest(string url)
    {
        p_url = url;

        OnError += OnRequestError;
    }

    // *******************************************
    // Request Methods
    // *******************************************

    public async void Get(params object[] passThroughData)
    {
        if (QueueUpRequest(() => Get(passThroughData)))
            // request will be queued
            return;

        // create request
        HttpWebRequest request = GetWebRequest();
        request.Method = "GET";

        WebResponse response;
        try
        {
            // asynchronously get response
            response = await request.GetResponseAsync();
        }
        catch (WebException e)
        {
            OnError?.Invoke(e);
            return;
        }

        StreamReader reader;
        string dataString;
        try
        {
            // read response
            reader = new StreamReader(response.GetResponseStream());
            dataString = reader.ReadToEnd();
            reader.Close();
        }
        catch (IOException e)
        {
            OnError?.Invoke(e);
            return;
        }

        response.Close();

        // format all booleans to ints for consistency
        dataString = dataString.Replace("true", "1").Replace("false", "0");

        JsonSerializerSettings jsonSettings = new JsonSerializerSettings();
        jsonSettings.NullValueHandling = NullValueHandling.Ignore;

        T[] outputData;
        try
        {
            // deserialize into database resource object
            outputData = JsonConvert.DeserializeObject<DatabaseResource<T>>(dataString, jsonSettings).resource;
        }
        catch (JsonException e)
        {
            OnError?.Invoke(e);
            return;
        }

        DequeueFirst();
        FireNextRequestInQueue();

        ResponseData = new CDSResponseData<T>(outputData, passThroughData);

        OnComplete?.Invoke(ResponseData);

        isComplete = true;
    }

    public async void Put(T data, params object[] passThroughData)
    {
        if (QueueUpRequest(() => Put(data, passThroughData)))
            // request will be queued
            return;

        if (data == null)
        {
            OnError?.Invoke(new NullReferenceException("No data supplied to 'PUT' to database"));
            return;
        }

        var dO = new DatabaseResource<T>();
        dO.resource = new T[] { (T)data };

        HttpWebRequest request = GetWebRequest();
        request.Method = "PUT";

        // ignore null values in serialisation
        JsonSerializerSettings jsonSettings = new JsonSerializerSettings();
        if (typeof(T) != typeof(Leaderboard))
            jsonSettings.NullValueHandling = NullValueHandling.Ignore;

        string dataString;
        try
        {
            // serialize to string
            dataString = JsonConvert.SerializeObject(dO, jsonSettings);
        }
        catch (JsonException e)
        {
            OnError?.Invoke(e);
            return;
        }

        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(dataString);

        try
        {
            // aysnc get stream
            Stream stream = await request.GetRequestStreamAsync();
            // write to request
            stream.Write(bytes, 0, bytes.Length);
            stream.Close();
        }
        catch (IOException e)
        {
            OnError?.Invoke(e);
            return;
        }

        WebResponse response;
        try
        {
            response = await request.GetResponseAsync();
        }
        catch (WebException e)
        {
            OnError?.Invoke(e);
            return;
        }

        StreamReader reader;
        string responseString;
        try
        {
            // read response
            reader = new StreamReader(response.GetResponseStream());
            responseString = reader.ReadToEnd();
            reader.Close();
        }
        catch (IOException e)
        {
            OnError?.Invoke(e);
            return;
        }

        response.Close();

        // format all booleans to ints
        responseString = dataString.Replace("true", "1").Replace("false", "0");

        T[] outputData;
        try
        {
            // deserialize into database resource object
            outputData = JsonConvert.DeserializeObject<DatabaseResource<T>>(dataString).resource;
        }
        catch (JsonException e)
        {
            OnError?.Invoke(e);
            return;
        }

        DequeueFirst();
        FireNextRequestInQueue();

        ResponseData = new CDSResponseData<T>(outputData, passThroughData);

        OnComplete?.Invoke(ResponseData);

        isComplete = true;
    }

    public void Post(T data, params object[] passThroughData)
    {
        Post(new T[] { data }, passThroughData);
    }

    public async void Post(T[] data, params object[] passThroughData)
    { 
        if (QueueUpRequest(() => Post(data, passThroughData)))
            // request will be queued
            return;

        if (data == null)
        {
            OnError?.Invoke(new NullReferenceException("No data supplied to 'POST' to database"));
            return;
        }

        List<T> dataList = new List<T>();
        dataList.AddRange(data);

        var dO = new DatabaseResource<T>();
        dO.resource = dataList.ToArray();

        HttpWebRequest request = GetWebRequest();
        request.Method = "POST";

        // ignore null values in serialisation
        JsonSerializerSettings jsonSettings = new JsonSerializerSettings();
        jsonSettings.NullValueHandling = NullValueHandling.Ignore;

        string dataString;
        try
        {
            // serialize to string
            dataString = JsonConvert.SerializeObject(dO, jsonSettings);
        }
        catch (JsonException e)
        {
            OnError?.Invoke(e);
            return;
        }

        while (dataString.IndexOf('\\') > -1)
        {
            int index = dataString.IndexOf('\\');
            dataString.Remove(index, 1);
        }

        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(dataString);

        try
        {
            // aysnc get stream
            Stream stream = await request.GetRequestStreamAsync();
            // write to request
            stream.Write(bytes, 0, bytes.Length);
            stream.Close();
        }
        catch (IOException e)
        {
            OnError?.Invoke(e);
            return;
        }

        WebResponse response;
        try
        {
            response = await request.GetResponseAsync();
        }
        catch (WebException e)
        {
            OnError?.Invoke(e);
            return;
        }

        StreamReader reader;
        string responseString;
        try
        {
            // read response
            reader = new StreamReader(response.GetResponseStream());
            responseString = reader.ReadToEnd();
            reader.Close();
        }
        catch (IOException e)
        {
            OnError?.Invoke(e);
            return;
        }

        response.Close();

        // format all booleans to ints
        responseString = responseString.Replace("true", "1").Replace("false", "0");

        T[] outputData;
        try
        {
            // deserialize into database resource object
            outputData = JsonConvert.DeserializeObject<DatabaseResource<T>>(responseString).resource;
        }
        catch (JsonException e)
        {
            OnError?.Invoke(e);
            return;
        }

        DequeueFirst();
        FireNextRequestInQueue();

        ResponseData = new CDSResponseData<T>(outputData, passThroughData);

        OnComplete?.Invoke(ResponseData);

        isComplete = true;
    }

    public async void Delete(params object[] passThroughData)
    {
        if (QueueUpRequest(() => Delete(passThroughData)))
            // request will be queued
            return;

        HttpWebRequest request = GetWebRequest();
        request.ContentType = null;
        request.Method = "DELETE";

        WebResponse response;
        try
        {
            response = await request.GetResponseAsync();
        }
        catch (WebException e)
        {
            OnError?.Invoke(e);
            return;
        }

        StreamReader reader;
        string responseString;
        try
        {
            // read response
            reader = new StreamReader(response.GetResponseStream());
            responseString = reader.ReadToEnd();
            reader.Close();
        }
        catch (IOException e)
        {
            OnError?.Invoke(e);
            return;
        }

        response.Close();

        // format all booleans to ints
        responseString = responseString.Replace("true", "1").Replace("false", "0");

        T[] outputData;
        try
        {
            // deserialize into database resource object
            outputData = JsonConvert.DeserializeObject<DatabaseResource<T>>(responseString).resource;
        }
        catch (JsonException e)
        {
            OnError?.Invoke(e);
            return;
        }

        DequeueFirst();
        FireNextRequestInQueue();

        ResponseData = new CDSResponseData<T>(outputData, passThroughData);

        OnComplete?.Invoke(ResponseData);

        isComplete = true;
    }

    //public async void Replace(T data, params object[] passThroughData)
    //{
    //    await Delete(passThroughData);

    //    await Put(data, passThroughData);
    //}

    private HttpWebRequest GetWebRequest()
    {
        HttpWebRequest request = WebRequest.Create(Model.CDSPath + "/" + p_url) as HttpWebRequest;
        request.ContentType = p_contentType;
        request.Headers.Add("X-DreamFactory-API-Key", "ac800180114edf0ce1a548a8ce4cb4191ab36365cd382cb1f1c40b9b35e34192");
        request.Timeout = 1000;

        return request;
    }
}

public class CDSAction
{
    public CDSRequest Request { get; private set; }
    public Action Action { get; private set; }

    public CDSAction (Action action, CDSRequest request)
    {
        Action = action;
        Request = request;
    }
}

public class CDSResponseData<T>
{
    public T[] Output { get; private set; }
    public object[] Passthrough { get; private set; }

    public CDSResponseData(T[] outputData)
    {
        Output = outputData;
        Passthrough = null;
    }

    public CDSResponseData(T[] outputData, object[] passThroughData)
    {
        Output = outputData;
        Passthrough = passThroughData;
    }
}