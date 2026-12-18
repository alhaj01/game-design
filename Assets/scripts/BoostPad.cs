using UnityEngine;

// A pad on the road: drive over it for a burst of speed. Needs a trigger collider.
public class BoostPad : MonoBehaviour
{
    public float duration = 1.8f;        // seconds of boost
    public float multiplier = 1.45f;     // top speed during the boost
    public float kick = 6f;              // instant extra speed (m/s)
    public AudioClip sound;

    void OnTriggerEnter(Collider other)
    {
        RaceCarController car = other.GetComponentInParent<RaceCarController>();
        if (car == null) return;
        car.Boost(duration, multiplier, kick);
        if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position, 0.8f);
    }
}
