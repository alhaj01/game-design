using UnityEngine;

public enum SurfaceKind { None, Mud, Sand, Ice }

// A patch of ground that changes how a car drives: ice, mud, sand...
// The prefabs IceZone, MudZone and SandZone already have a trigger collider shaped like the patch.
// All numbers are editable in the Inspector, so a new surface needs no new code.
[RequireComponent(typeof(Collider))]
public class SurfaceZone : MonoBehaviour
{
    public string surfaceName = "Ice";
    [Tooltip("Decides which particles and tire tracks the car makes here (see CarEffects).")]
    public SurfaceKind kind = SurfaceKind.Ice;
    [Tooltip("Colour of the tire tracks left on this surface.")]
    public Color trackColor = new Color(0.85f, 0.95f, 1f, 0.8f);

    [Tooltip("1 = normal top speed. Mud and sand are below 1.")]
    [Range(0.1f, 1.5f)] public float speedMultiplier = 1f;

    [Tooltip("1 = normal grip. Small numbers make the car slide, like on ice.")]
    [Range(0.02f, 1f)] public float traction = 1f;

    [Tooltip("1 = normal steering.")]
    [Range(0.1f, 1.5f)] public float steerMultiplier = 1f;

    void Reset()
    {
        Collider c = GetComponent<Collider>();
        if (c != null) c.isTrigger = true;
    }
}
