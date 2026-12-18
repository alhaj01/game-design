using UnityEngine;

// Engine sound for a race car: the pitch and volume follow the car's speed.
[RequireComponent(typeof(AudioSource))]
public class RaceCarAudio : MonoBehaviour
{
    public float idlePitch = 0.7f;
    public float maxPitch = 1.9f;
    public float volume = 0.5f;

    AudioSource source;
    Rigidbody rb;
    RaceCarController car;

    void Start()
    {
        source = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
        car = GetComponent<RaceCarController>();
        source.loop = true;
        if (source.clip != null) source.Play();
    }

    void Update()
    {
        if (source == null || source.clip == null) return;
        Vector3 v = rb.linearVelocity; v.y = 0f;
        float t = Mathf.Clamp01(v.magnitude / Mathf.Max(1f, car.maxSpeed));
        source.pitch = Mathf.Lerp(idlePitch, maxPitch, t);
        source.volume = car.canDrive ? Mathf.Lerp(volume * 0.4f, volume, t) : 0f;
    }
}
