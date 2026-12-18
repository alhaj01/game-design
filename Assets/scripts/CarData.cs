using UnityEngine;

// One car you can buy in the Garage. Create more with  Assets > Create > Parking Rush > Car,
// then add it to the CarCatalog asset (Assets/Resources/CarCatalog).
[CreateAssetMenu(menuName = "Parking Rush/Car", fileName = "NewCar")]
public class CarData : ScriptableObject
{
    public string displayName = "Car";
    [TextArea] public string description = "";
    public int price = 0;
    [Tooltip("How the car looks (a prefab from Assets/Prefabs/Cars).")]
    public GameObject modelPrefab;
    [Tooltip("Optional: a different colour used for player 2 so the two cars look different in a race.")]
    public GameObject player2Variant;

    [Header("Stats (1 = the starter car)")]
    public float topSpeed = 1f;
    public float acceleration = 1f;
    public float handling = 1f;      // how fast it turns
    public float grip = 1f;          // how little it slides
}
