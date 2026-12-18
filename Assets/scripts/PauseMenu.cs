using UnityEngine;

// Esc opens and closes the pause menu. While paused the game is frozen (Time.timeScale = 0).
// The panel and its buttons are normal UI objects; the buttons call Resume() here, or SceneLoader methods.
public class PauseMenu : MonoBehaviour
{
    public GameObject panel;
    public KeyCode pauseKey = KeyCode.Escape;

    bool paused;

    void Start() { SetPaused(false); }

    void Update()
    {
        if (Input.GetKeyDown(pauseKey)) SetPaused(!paused);
    }

    public void Resume() { SetPaused(false); }

    void SetPaused(bool value)
    {
        paused = value;
        if (panel != null) panel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}
