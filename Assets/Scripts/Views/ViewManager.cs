using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Utils;
using UnityEngine.UI;
using System.Linq;
using System;

public class ViewManager : Singleton<ViewManager>, IInitialisable {

    public View CurrentView => m_viewStack.Peek();

    public bool Initialised { get; set; }

    public delegate void ViewEvent(View view);
    public static ViewEvent OnViewLoaded;
    public static ViewEvent OnViewActivated;

    private Stack<View> m_viewStack;

    private bool m_hasLoadedScene;
    private bool m_hasUnloadedScene;

    private readonly Dictionary<View, string> m_view2SceneNameDict = new Dictionary<View, string>
    {
        { View.NONE, "" },
        { View.START, "Start" },
        { View.GAME, "Game" },
        { View.ALIEN, "Alien" },
        { View.FRIENDS, "Friends" },
        { View.INVENTORY, "Inventory" },
        { View.SCHEDULE, "Schedule" },
        { View.SETTINGS, "Settings" },
    };

    public void Init()
    {
        Utils.LogUtil.Write();

        m_viewStack = new Stack<View>();

        ShowView(View.GAME);
        UnloadView(View.START);

        Initialised = true;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.SetActiveScene(scene);
        m_hasLoadedScene = true;
    }

    void OnSceneUnloaded(Scene scene)
    {
        m_hasUnloadedScene = true;
    }

    void OnActiveSceneChanged(Scene prevScene, Scene nextScene)
    {
        OnViewActivated?.Invoke(CurrentView);
    }

    public void ShowView(View view, ViewPassThroughData data = null)
    {
        if (m_viewStack.Count > 0)
        {
            if (view == m_viewStack.Peek())
                return;

            View currentView = m_viewStack.Peek();
            //if (GetViewOfHigherPriority(view, m_viewStack.Peek()) == )
            HideView(currentView);
        }

        LoadView(view, data);
        m_viewStack.Push(view);
    }

    public void BackView(ViewPassThroughData data = null)
    {
        if (m_viewStack.Count == 0)
            return;

        View currentView = m_viewStack.Pop();
        UnloadView(currentView);

        UnhideView(m_viewStack.Peek());
    }

    private void HideView(View view)
    {
        if (view == View.NONE)
            return;

        int sceneIndex = GetSceneManagerIndexFor(view);
        Scene scene = SceneManager.GetSceneAt(sceneIndex);

        GameObject[] rootObjs = scene.GetRootGameObjects();
        List<GameObject> keptActiveGameObjects = new List<GameObject>();
        foreach (GameObject g in rootObjs)
        {
            if (!g.tag.Equals("KeepActiveOnSceneChange"))
            {
                g.SetActive(false);
            }
            else
            {
                keptActiveGameObjects.Add(g);
            }
        }
        
        foreach (GameObject g in keptActiveGameObjects)
        {
            // turn off all graohics raycasters in this scene to stop click blocking
            GraphicRaycaster gr = g.GetComponent<GraphicRaycaster>();
            if (gr != null)
            {
                gr.enabled = false;
            }
        }
    }

    private void UnhideView(View view)
    {
        if (view == View.NONE)
            return;

        int sceneIndex = GetSceneManagerIndexFor(view);
        Scene scene = SceneManager.GetSceneAt(sceneIndex);

        SceneManager.SetActiveScene(scene);

        GameObject[] rootObjs = scene.GetRootGameObjects();
        List<GameObject> keptActiveGameObjects = new List<GameObject>();
        foreach (GameObject g in rootObjs)
        {
            if (g.tag.Equals("KeepActiveOnSceneChange"))
            {
                keptActiveGameObjects.Add(g);
            }

            g.SetActive(true);
        }

        foreach (GameObject g in keptActiveGameObjects)
        {
            // turn off all graohics raycasters in this scene to stop click blocking
            GraphicRaycaster gr = g.GetComponent<GraphicRaycaster>();
            if (gr != null)
            {
                gr.enabled = true;
            }
        }


        OnViewLoaded?.Invoke(view);
    }

    private void LoadView(View view, ViewPassThroughData data)
    {
        if (view == View.NONE)
            return;

        if (m_viewStack.Count > 0 && view == m_viewStack.Peek())
            return;

        StartCoroutine(LoadViewRoutine(view, data));
    }

    private void UnloadView(View view)
    {
        StartCoroutine(UnloadViewRoutine(view));
    }

    private IEnumerator LoadViewRoutine(View view, ViewPassThroughData data)
    {
        LogUtil.Write("Loading " + view);

        string sceneName = m_view2SceneNameDict[view];

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        op.allowSceneActivation = true;

        while (!op.isDone)
            yield return null;

        while (!m_hasLoadedScene)
            yield return null;

        Scene loadedScene = SceneManager.GetSceneAt(GetSceneManagerIndexFor(view));
        SceneManager.SetActiveScene(loadedScene);

        m_hasLoadedScene = false;

        // view loaded

        LogUtil.Write("Loaded " + view);

        switch (view)
        {
            //case View.GAME:
                //FindObjectOfType<GameSetup>().Init();
                //break;

            case View.ALIEN:
                FindObjectOfType<AlienSceneSetup>().Init(data);
                break;

            case View.FRIENDS:
                FindObjectOfType<FriendsSetup>().Init(data);
                break;

            case View.INVENTORY:
                FindObjectOfType<InventoryViewSetup>().Init(data);
                break;
        }

        OnViewLoaded?.Invoke(view);
    }

    private IEnumerator UnloadViewRoutine(View view)
    {
        LogUtil.Write("Unloading " + view);

        string sceneName = m_view2SceneNameDict[view];

        if (SceneManager.GetActiveScene().name == sceneName)
        {
            LogUtil.Write("Waiting for " + sceneName + " scene to become inactive.");

            while (SceneManager.GetActiveScene().name == sceneName)
                yield return null;
        }

        AsyncOperation op = SceneManager.UnloadSceneAsync(sceneName);
        while (!op.isDone)
            yield return null;

        while (!m_hasUnloadedScene)
            yield return null;

        // view unloaded

        LogUtil.Write("Unloaded " + view);

        switch (view)
        {
            case View.START:
                FindObjectOfType<GameSetup>().Init();
                break;
        }

        // reset this
        m_hasUnloadedScene = false;
    }

    private int GetSceneManagerIndexFor(View view)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene s = SceneManager.GetSceneAt(i);
            if (s.name == m_view2SceneNameDict[view])
                return i;
        }
        return -1;
    }

    private View GetViewOfHigherPriority(View view0, View view1)
    {
        return view0 > view1 ? view0 : view1;
    }
}

/// <summary>
/// Value is their scene number
/// </summary>
public enum View
{
    NONE,
    START,
    GAME, 
    SCHEDULE, 
    //EVENT_INFO = 3,
    FRIENDS,
    ALIEN,
    INVENTORY,
    SETTINGS
}
