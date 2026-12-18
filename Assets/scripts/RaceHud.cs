using UnityEngine;
using UnityEngine.UI;

// The on-screen numbers for ONE player in the race (lap, position, speed...).
// The texts are normal UI objects in the scene; this script only fills them in.
public class RaceHud : MonoBehaviour
{
    public Text lapText;
    public Text positionText;
    public Text speedText;
    public Text timeText;
    public Text surfaceText;
    public Text coinText;

    public void Show(string lap, string position, string speed, string time, string surface, string coins)
    {
        if (lapText != null) lapText.text = lap;
        if (positionText != null) positionText.text = position;
        if (speedText != null) speedText.text = speed;
        if (timeText != null) timeText.text = time;
        if (surfaceText != null) surfaceText.text = surface;
        if (coinText != null) coinText.text = coins;
    }
}
