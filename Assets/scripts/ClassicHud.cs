using UnityEngine;
using UnityEngine.UI;

// The on-screen display of the classic parking levels (level, time, crashes, messages).
// The texts are normal UI objects on a Canvas in the scene; GameManager only tells this script what to show.
public class ClassicHud : MonoBehaviour
{
    public Text levelText;
    public Text timeText;
    public Text crashText;
    public Text surfaceText;
    public Text messageText;
    public GameObject messagePanel;
    public Color normalTimeColor = Color.white;
    public Color warningTimeColor = new Color(1f, 0.3f, 0.25f);

    public void Show(string level, int secondsLeft, bool timeWarning, string crashes, string surface, string message)
    {
        if (levelText != null) levelText.text = level;
        if (timeText != null)
        {
            timeText.text = secondsLeft.ToString();
            timeText.color = timeWarning ? warningTimeColor : normalTimeColor;
        }
        if (crashText != null) crashText.text = crashes;
        if (surfaceText != null) surfaceText.text = surface;

        bool hasMessage = message != "";
        if (messageText != null) messageText.text = message;
        if (messagePanel != null && messagePanel.activeSelf != hasMessage) messagePanel.SetActive(hasMessage);
    }
}
