using UnityEngine;

// The list of all cars in the game. One asset: Assets/Resources/CarCatalog
[CreateAssetMenu(menuName = "Parking Rush/Car Catalog", fileName = "CarCatalog")]
public class CarCatalog : ScriptableObject
{
    public CarData[] cars;

    public static CarCatalog Load() { return Resources.Load<CarCatalog>("CarCatalog"); }

    public CarData Get(int id)
    {
        if (cars == null || cars.Length == 0) return null;
        return cars[Mathf.Clamp(id, 0, cars.Length - 1)];
    }
}
