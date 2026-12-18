using UnityEngine;

// Put this on a car. When the scene starts it swaps the car's body for the car the player picked in the Garage,
// and applies that car's stats (speed, acceleration, turning, grip) to the driving script.
public class CarSkin : MonoBehaviour
{
    [Tooltip("1 = player 1's car, 2 = player 2's car.")]
    public int player = 1;
    [Tooltip("The default body that gets hidden.")]
    public Transform defaultModel;

    void Awake()
    {
        CarCatalog catalog = CarCatalog.Load();
        if (catalog == null) return;
        CarData data = catalog.Get(PlayerData.SelectedCar(player));
        if (data == null) return;

        GameObject prefab = (player == 2 && data.player2Variant != null) ? data.player2Variant : data.modelPrefab;
        if (prefab != null)
        {
            if (defaultModel != null) { defaultModel.name = "Model_Default"; defaultModel.gameObject.SetActive(false); }
            GameObject m = Instantiate(prefab, transform);
            m.name = "Model";
            // keep the body's real size even if this object is stretched (the classic car is)
            Vector3 want = prefab.transform.localScale, p = transform.lossyScale;
            m.transform.localScale = new Vector3(want.x / p.x, want.y / p.y, want.z / p.z);
            m.transform.localPosition = Vector3.zero;
            m.transform.localRotation = Quaternion.identity;
        }

        RaceCarController race = GetComponent<RaceCarController>();
        if (race != null)
        {
            race.maxSpeed *= data.topSpeed;
            race.acceleration *= data.acceleration;
            race.turnSpeed *= data.handling;
            race.grip *= data.grip;
        }
        CarMovement classic = GetComponent<CarMovement>();
        if (classic != null)
        {
            classic.speed *= 1f + (data.topSpeed - 1f) * 0.5f;     // parking cars are only a little faster
            classic.turn *= data.handling;
        }
    }
}
