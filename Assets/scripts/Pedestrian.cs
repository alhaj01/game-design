using UnityEngine;

// A person who walks back and forth: from where you place it, to that spot plus the walk offset. Hitting one ends the level (see CrashCounter / GameManager).
[RequireComponent(typeof(Rigidbody))]
public class Pedestrian : MonoBehaviour
{
    public float pauseAtEnds = 0.8f;

    [Header("Walk (set per pedestrian in the Inspector)")]
    [Tooltip("The pedestrian starts where you place it and walks this far (world units) and back. Select it to see the path in the Scene view.")]
    [SerializeField] Vector3 walkOffset = new Vector3(0f, 0f, 6f);
    [SerializeField] float speed = 1.6f;
    [Tooltip("Seconds to stand still when the level starts.")]
    [SerializeField] float startDelay;
    [Tooltip("The part that turns to face the walking direction (the 'Visual' child).")]
    [SerializeField] Transform visual;

    Rigidbody rb;
    Vector3 a, b, faceDir = Vector3.forward;
    float waitTimer, walkClock;
    bool towardB = true, moving;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        a = transform.position;
        b = a + walkOffset;
        Vector3 d = walkOffset; d.y = 0f;
        if (d.sqrMagnitude > 0.001f) faceDir = d.normalized;
    }

    void OnDrawGizmosSelected()
    {
        Vector3 start = Application.isPlaying ? a : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(start, start + walkOffset);
        Gizmos.DrawWireSphere(start + walkOffset, 0.3f);
    }

    void FixedUpdate()
    {
        moving = false;
        if (startDelay > 0f) { startDelay -= Time.fixedDeltaTime; return; }
        if (waitTimer > 0f) { waitTimer -= Time.fixedDeltaTime; return; }

        Vector3 target = towardB ? b : a;
        Vector3 to = target - rb.position; to.y = 0f;
        float step = speed * Time.fixedDeltaTime;

        if (to.magnitude <= step)
        {
            rb.MovePosition(new Vector3(target.x, rb.position.y, target.z));
            towardB = !towardB;
            waitTimer = pauseAtEnds;
        }
        else
        {
            faceDir = to.normalized;
            rb.MovePosition(rb.position + faceDir * step);
            moving = true;
        }
    }

    void Update()
    {
        if (visual == null) return;
        if (faceDir.sqrMagnitude > 0.001f)
            visual.rotation = Quaternion.Slerp(visual.rotation, Quaternion.LookRotation(faceDir), 10f * Time.deltaTime);
        if (moving) walkClock += Time.deltaTime * speed * 3f;
        float bob = moving ? Mathf.Abs(Mathf.Sin(walkClock)) * 0.06f : 0f;
        visual.localPosition = new Vector3(0f, bob, 0f);
    }
}
