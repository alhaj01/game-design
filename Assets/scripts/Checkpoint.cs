using UnityEngine;

// An invisible gate across the track. Checkpoint 0 is the start/finish line.
// Cars must pass the checkpoints in order, so nobody can skip a corner.
// Place them in the scene with a trigger BoxCollider; the blue box you see in the Scene view is just a gizmo.
[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    public int index;
    public RaceManager manager;

    void Reset()
    {
        Collider c = GetComponent<Collider>();
        if (c != null) c.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        RaceCarController car = other.GetComponentInParent<RaceCarController>();
        if (car != null && manager != null) manager.CarPassed(car, this);
    }

    void OnDrawGizmos()
    {
        BoxCollider b = GetComponent<BoxCollider>();
        if (b == null) return;
        Gizmos.color = index == 0 ? new Color(1f, 1f, 1f, 0.9f) : new Color(0.2f, 0.6f, 1f, 0.7f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(b.center, b.size);
    }
}
