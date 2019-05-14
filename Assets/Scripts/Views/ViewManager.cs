using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Utils;
using System.Linq;

public class ViewManager : Singleton<ViewManager>, IInitialisable {

    public View CurrentView => m_viewStack.Peek();

    private Stack<View> m_viewStack;

    private bool m_hasLoadedScene;
    private bool m_hasUnloadedScene;

    public void Init()
    {
        m_viewStack = new Stack<View>();

        ShowView(View.GAME);
        UnloadView(View.START);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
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

        TransitionManager.Instance.Go();
    }

    public void BackView()
    {
        if (m_viewStack.Count == 0)
            return;

        View currentView = m_viewStack.Pop();
        UnloadView(currentView);

        UnhideView(m_viewStack.Peek());

        TransitionManager.Instance.Go();
    }

    private void HideView(View view)
    {
        if (view == View.NONE)
            return;

        int sceneIndex = GetSceneManagerIndexFor(view);
        Scene scene = SceneManager.GetSceneAt(sceneIndex);
            
        GameObject[] rootObjs = scene.GetRootGameObjects();
        foreach (GameObject g in rootObjs)
            if (!g.tag.Equals("KeepActiveOnSceneChange"))
                g.SetActive(false);
    }

    private void UnhideView(View view)
    {
        if (view == View.NONE)
            return;

        int sceneIndex = GetSceneManagerIndexFor(view);
        Scene scene = SceneManager.GetSceneAt(sceneIndex);

        SceneManager.SetActiveScene(scene);

        GameObject[] rootObjs = scene.GetRootGameObjects();
        foreach (GameObject g in rootObjs)
            g.SetActive(true);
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

        AsyncOperation op = SceneManager.LoadSceneAsync((int)view, LoadSceneMode.Additive);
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
    }

    private IEnumerator UnloadViewRoutine(View view)
    {
        LogUtil.Write("Unloading " + view);

        if (SceneManager.GetActiveScene().buildIndex == (int)view)
        {
            LogUtil.Write("Waiting for " + view + " scene to become inactive.");

            while (SceneManager.GetActiveScene().buildIndex == (int)view)
                yield return null;
        }

        AsyncOperation op = SceneManager.UnloadSceneAsync((int)view);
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
            if (s.buildIndex == (int)view)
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
    NONE = -1,
    START = 0,
    GAME = 1, 
    SCHEDULE = 2, 
    EVENT_INFO = 3,
    FRIENDS = 4,
    ALIEN = 5,
    INVENTORY = 6
}
