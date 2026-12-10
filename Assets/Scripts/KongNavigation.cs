using UnityEngine;
using UnityEngine.SceneManagement;

public class KongNavigation : MonoBehaviour
{
    public void OpenGame()
    {
        Time.timeScale = 1f;
        KongSettings.PendingUpload = false;
        SceneManager.LoadScene("Level1");
    }

    public void OpenPreferences()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("preferences");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
        Application.OpenURL("about:blank");
#else
        Application.Quit();
#endif
    }
}