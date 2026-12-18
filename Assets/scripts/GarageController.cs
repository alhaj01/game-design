using UnityEngine;
using UnityEngine.UI;

// The Garage screen: look at the cars, buy them with coins, and pick the car for each player.
// All the texts, bars and buttons are normal UI objects; the Buttons call the public methods below.
public class GarageController : MonoBehaviour
{
    public Transform showroom;                 // the car is shown here (it has a Turntable)
    public Text nameText, descriptionText, messageText;
    public Image speedFill, accelerationFill, handlingFill, gripFill;
    public Button buyButton, player1Button, player2Button;
    public Text buyLabel, player1Label, player2Label;

    CarCatalog catalog;
    int index;
    GameObject shown;

    void Start()
    {
        catalog = CarCatalog.Load();
        index = PlayerData.SelectedCar(1);
        ShowCar();
    }

    public void Next() { Move(1); }
    public void Previous() { Move(-1); }

    void Move(int step)
    {
        index = (index + step + catalog.cars.Length) % catalog.cars.Length;
        messageText.text = "";
        ShowCar();
    }

    public void Buy()
    {
        CarData car = catalog.cars[index];
        if (PlayerData.Owns(index)) return;
        if (PlayerData.SpendCoins(car.price))
        {
            PlayerData.Unlock(index);
            messageText.text = car.displayName.ToUpper() + " IS YOURS!";
        }
        else messageText.text = "NOT ENOUGH COINS";
        ShowCar();
    }

    public void UseForPlayer1() { Use(1); }
    public void UseForPlayer2() { Use(2); }

    void Use(int player)
    {
        if (!PlayerData.Owns(index)) return;
        PlayerData.SelectCar(player, index);
        ShowCar();
    }

    void ShowCar()
    {
        CarData car = catalog.cars[index];
        if (shown != null) Destroy(shown);
        if (car.modelPrefab != null)
        {
            shown = Instantiate(car.modelPrefab, showroom);
            shown.transform.localPosition = Vector3.zero;
            shown.transform.localRotation = Quaternion.identity;
        }

        nameText.text = car.displayName.ToUpper();
        descriptionText.text = car.description;
        speedFill.fillAmount = car.topSpeed / 1.6f;
        accelerationFill.fillAmount = car.acceleration / 1.6f;
        handlingFill.fillAmount = car.handling / 1.6f;
        gripFill.fillAmount = car.grip / 1.6f;

        bool owned = PlayerData.Owns(index);
        buyButton.gameObject.SetActive(!owned);
        player1Button.gameObject.SetActive(owned);
        player2Button.gameObject.SetActive(owned);

        buyLabel.text = "BUY   " + car.price;
        buyButton.interactable = PlayerData.Coins >= car.price;
        player1Label.text = PlayerData.SelectedCar(1) == index ? "PLAYER 1  -  SELECTED" : "USE FOR PLAYER 1";
        player2Label.text = PlayerData.SelectedCar(2) == index ? "PLAYER 2  -  SELECTED" : "USE FOR PLAYER 2";
    }

    void Update()
    {
        // the Buy button greys out when you cannot afford it, and updates after picking up coins
        if (catalog != null && !PlayerData.Owns(index)) buyButton.interactable = PlayerData.Coins >= catalog.cars[index].price;
    }
}
