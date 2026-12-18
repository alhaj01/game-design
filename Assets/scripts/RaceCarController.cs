using UnityEngine;

// Drives one race car. Two cars in the same scene use different keys (set in the Inspector):
//   Player 1: W A S D     Player 2: arrow keys
// It is a simple "arcade" car: speed changes smoothly, sideways sliding is reduced by grip,
// and the SurfaceSensor (ice) changes speed, grip and steering. Boost pads give a burst of speed,
// and ramps launch the car because the car keeps its upward speed when it leaves them.
[RequireComponent(typeof(Rigidbody))]
public class RaceCarController : MonoBehaviour
{
    [Header("Keys")]
    public KeyCode forwardKey = KeyCode.W;
    public KeyCode backKey = KeyCode.S;
    public KeyCode leftKey = KeyCode.A;
    public KeyCode rightKey = KeyCode.D;
    public KeyCode respawnKey = KeyCode.LeftShift;

    [Header("Driving")]
    public float maxSpeed = 28f;            // metres per second
    public float reverseSpeed = 9f;
    public float acceleration = 16f;
    public float braking = 30f;
    public float coastDrag = 6f;            // slow-down when no key is pressed
    public float turnSpeed = 110f;          // degrees per second at full speed
    public float grip = 7f;                 // higher = less sliding sideways

    [Header("Boost")]
    public float boostAcceleration = 45f;

    [HideInInspector] public bool canDrive;
    [HideInInspector] public int coins;      // coins picked up in this race

    Rigidbody rb;
    SurfaceSensor surface;
    Transform model;
    float boostTimer, boostMultiplier = 1f, pendingKick;
    float pitch;

    public float SpeedKmh { get { Vector3 v = rb.linearVelocity; v.y = 0f; return v.magnitude * 3.6f; } }
    public string SurfaceName { get { return surface != null ? surface.SurfaceName : ""; } }
    public bool RespawnPressed { get { return Input.GetKeyDown(respawnKey); } }
    public bool IsBoosting { get { return boostTimer > 0f; } }
    public bool IsGrounded { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        surface = GetComponent<SurfaceSensor>();
    }

    // called by a BoostPad
    public void Boost(float seconds, float multiplier, float kick)
    {
        boostTimer = Mathf.Max(boostTimer, seconds);
        boostMultiplier = multiplier;
        pendingKick = kick;
    }

    void FixedUpdate()
    {
        Vector3 vel = rb.linearVelocity;
        Vector3 flat = new Vector3(vel.x, 0f, vel.z);
        IsGrounded = Physics.Raycast(transform.position, Vector3.down, 0.85f, ~0, QueryTriggerInteraction.Ignore);

        // only our steering may turn the car: cancel any spin a crash or a cone gives the physics body
        rb.angularVelocity = Vector3.zero;

        if (!canDrive)
        {
            rb.linearVelocity = Vector3.MoveTowards(flat, Vector3.zero, 40f * Time.fixedDeltaTime) + Vector3.up * vel.y;
            return;
        }

        float throttle = (Input.GetKey(forwardKey) ? 1f : 0f) - (Input.GetKey(backKey) ? 1f : 0f);
        float steer = (Input.GetKey(rightKey) ? 1f : 0f) - (Input.GetKey(leftKey) ? 1f : 0f);

        float speedMul = surface != null ? surface.SpeedMultiplier : 1f;
        float traction = surface != null ? surface.Traction : 1f;
        float steerMul = surface != null ? surface.SteerMultiplier : 1f;

        Vector3 fwd = transform.forward;
        float forwardSpeed = Vector3.Dot(flat, fwd);
        Vector3 sideways = flat - fwd * forwardSpeed;

        bool boosting = boostTimer > 0f;
        if (boosting) boostTimer -= Time.fixedDeltaTime;
        if (pendingKick > 0f) { forwardSpeed += pendingKick; pendingKick = 0f; }

        // speed along the car's nose
        float top = maxSpeed * speedMul * (boosting ? boostMultiplier : 1f);
        float target = throttle > 0f ? top : throttle < 0f ? -reverseSpeed : 0f;
        float rate = boosting ? boostAcceleration
                   : throttle == 0f ? coastDrag
                   : (Mathf.Sign(target) != Mathf.Sign(forwardSpeed) && Mathf.Abs(forwardSpeed) > 1f ? braking : acceleration);
        forwardSpeed = Mathf.MoveTowards(forwardSpeed, target, rate * Time.fixedDeltaTime);

        // grip: sideways speed fades away (slowly on ice, so the car drifts)
        sideways = Vector3.Lerp(sideways, Vector3.zero, 1f - Mathf.Exp(-grip * traction * Time.fixedDeltaTime));

        rb.linearVelocity = fwd * forwardSpeed + sideways + Vector3.up * vel.y;

        // steering only works while moving, and works backwards when reversing
        float turnFactor = Mathf.Clamp(forwardSpeed / 8f, -1f, 1f);
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, steer * turnSpeed * turnFactor * steerMul * Time.fixedDeltaTime, 0f));
    }

    // tilt the body up a ramp and along the jump (only the looks, the physics box stays level)
    void LateUpdate()
    {
        if (model == null) { model = transform.Find("Model"); if (model == null) return; }

        float target;
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 0.85f, ~0, QueryTriggerInteraction.Ignore))
            target = -Mathf.Atan2(-Vector3.Dot(hit.normal, transform.forward), hit.normal.y) * Mathf.Rad2Deg;
        else
        {
            Vector3 v = rb.linearVelocity;
            float horizontal = new Vector3(v.x, 0f, v.z).magnitude;
            target = -Mathf.Atan2(v.y, Mathf.Max(horizontal, 4f)) * Mathf.Rad2Deg;
        }
        pitch = Mathf.Lerp(pitch, Mathf.Clamp(target, -30f, 30f), 1f - Mathf.Exp(-10f * Time.deltaTime));
        model.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    // used by the RaceManager to put the car back on the track
    public void PlaceAt(Vector3 position, Quaternion rotation)
    {
        rb.position = position;
        rb.rotation = rotation;
        transform.SetPositionAndRotation(position, rotation);
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        boostTimer = 0f;
    }
}
