using UnityEngine;

// Slowly spins an object, used for the car in the main menu.
public class Turntable : MonoBehaviour
{
    public float degreesPerSecond = 25f;
    public Vector3 axis = Vector3.up;

    void Update() { transform.Rotate(axis, degreesPerSecond * Time.deltaTime, Space.World); }
}
