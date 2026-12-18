using UnityEngine;
using UnityEngine.UI;

// Shows the player's saved coins in a Text, for example "COINS  120".
[RequireComponent(typeof(Text))]
public class CoinDisplay : MonoBehaviour
{
    public string prefix = "COINS  ";
    Text label;

    void Awake() { label = GetComponent<Text>(); }
    void Update() { label.text = prefix + PlayerData.Coins; }
}
