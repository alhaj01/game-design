using UnityEngine;

// Put this on a car. Every physics step it asks "which SurfaceZone is under the middle of the car right now?".
// Because it checks fresh every step (instead of remembering enter/exit events), the effect of a patch
// always stops the moment the car leaves it. CarMovement and RaceCarController read the result.
public class SurfaceSensor : MonoBehaviour
{
    static readonly Collider[] hits = new Collider[16];

    public SurfaceZone Current { get; private set; }

    public float SpeedMultiplier { get { return Current != null ? Current.speedMultiplier : 1f; } }
    public float Traction { get { return Current != null ? Current.traction : 1f; } }
    public float SteerMultiplier { get { return Current != null ? Current.steerMultiplier : 1f; } }
    public string SurfaceName { get { return Current != null ? Current.surfaceName : ""; } }
    public SurfaceKind Kind { get { return Current != null ? Current.kind : SurfaceKind.None; } }

    void FixedUpdate() { Current = FindZone(); }

    SurfaceZone FindZone()
    {
        Vector3 p = transform.position;
        int n = Physics.OverlapSphereNonAlloc(p, 0.3f, hits, ~0, QueryTriggerInteraction.Collide);
        SurfaceZone found = null;
        for (int i = 0; i < n; i++)
        {
            SurfaceZone z = hits[i].GetComponent<SurfaceZone>();
            if (z == null) continue;
            // only count it when the middle of the car is really inside the patch
            if ((hits[i].ClosestPoint(p) - p).sqrMagnitude < 0.0025f) found = z;
        }
        return found;
    }

    void OnDisable() { Current = null; }
}
