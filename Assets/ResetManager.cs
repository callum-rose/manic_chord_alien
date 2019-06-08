using UnityEngine.SceneManagement;
using UnityEngine;

public static class ResetManager
{
    private static int m_numUnloadingScenes = 0;

    public static void ResetApp()
    {
        // create dummy scene to allow unloading of all others
        SceneManager.CreateScene("Reset");

        DontDestroyOnLoadManager.DestroyAll();

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene s = SceneManager.GetSceneAt(i);

            if (s.name == "Reset")
                continue;

            AsyncOperation a = SceneManager.UnloadSceneAsync(s);
            a.completed += A_completed;

            m_numUnloadingScenes++;
        }
    }

    private static void A_completed(AsyncOperation obj)
    {
        m_numUnloadingScenes--;

        if (m_numUnloadingScenes != 0)
            return;

        // all scenes unloaded

        // get reset scene ref
        Scene resetScene = SceneManager.GetActiveScene();

        SceneManager.LoadScene("Start");

        SceneManager.UnloadSceneAsync(resetScene);
    }
}
