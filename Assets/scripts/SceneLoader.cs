using UnityEngine;
using UnityEngine.SceneManagement;

// Small helper for buttons: pick one of these methods in the Button's OnClick list.
//   Load("Level1")   - open a scene by name (the name is typed into the OnClick slot)
//   ReloadCurrent()  - restart the scene you are in
//   Quit()           - close the game (does nothing inside the editor)
public class SceneLoader : MonoBehaviour
{
    public void Load(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void ReloadCurrent()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
