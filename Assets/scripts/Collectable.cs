using UnityEngine;

// A coin or gem. It spins and bobs; when a car touches it, the coins are added to the saved total.
// Needs a trigger collider. "Value" is how many coins it is worth (coin = 1, gem = 5).
public class Collectable : MonoBehaviour
{
    public int value = 1;
    public float spinSpeed = 140f;
    public float bobHeight = 0.2f;
    public float bobSpeed = 2.2f;
    public GameObject pickupEffect;      // particles played on pickup
    public AudioClip pickupSound;

    Vector3 start;
    float phase;

    void Start()
    {
        start = transform.position;
        phase = (start.x * 1.7f + start.z * 0.9f);       // so neighbouring coins do not bob together
    }

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        transform.position = start + Vector3.up * (Mathf.Sin(Time.time * bobSpeed + phase) * bobHeight);
    }

    void OnTriggerEnter(Collider other)
    {
        RaceCarController race = other.GetComponentInParent<RaceCarController>();
        CarMovement classic = other.GetComponentInParent<CarMovement>();
        if (race == null && classic == null) return;

        if (race != null) race.coins += value;
        PlayerData.AddCoins(value);

        if (pickupEffect != null) Instantiate(pickupEffect, transform.position, Quaternion.identity);
        if (pickupSound != null) AudioSource.PlayClipAtPoint(pickupSound, transform.position, 0.9f);
        Destroy(gameObject);
    }
}
