using UnityEngine;


public class CarMovement : MonoBehaviour
{
    public float speed = 6, turn = 90;
    public bool canDrive = true;
    Rigidbody rb;
    SurfaceSensor surface;      // optional: tells us if we are on ice, mud or sand

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        surface = GetComponent<SurfaceSensor>();
    }

    void FixedUpdate()
    {
        // only our steering may turn the car: cancel any spin a crash gives the physics body
        rb.angularVelocity = Vector3.zero;

        if (!canDrive) { rb.linearVelocity = Vector3.zero; return; }
        float v = Input.GetAxis("Vertical"), h = Input.GetAxis("Horizontal");

        float speedMul = surface != null ? surface.SpeedMultiplier : 1f;
        float traction = surface != null ? surface.Traction : 1f;
        float steerMul = surface != null ? surface.SteerMultiplier : 1f;

        Vector3 fwd = transform.forward;
        Vector3 now = rb.linearVelocity;
        Vector3 flat = new Vector3(now.x, 0f, now.z);
        float wantedSpeed = v * speed * speedMul;

        Vector3 vel;
        if (traction >= 0.999f)
        {
            // full grip: the car goes exactly where it points
            vel = fwd * wantedSpeed;
        }
        else
        {
            // low grip: speed along the nose changes slowly (ice keeps you going, mud holds you back)
            float forwardSpeed = Vector3.Dot(flat, fwd);
            Vector3 sideways = flat - fwd * forwardSpeed;
            forwardSpeed = Mathf.Lerp(forwardSpeed, wantedSpeed, 1f - Mathf.Exp(-traction * 10f * Time.fixedDeltaTime));
            // only really slippery ground (ice) lets the car slide sideways; mud and sand grip sideways
            float sideGrip = traction < 0.3f ? traction * 10f : 40f;
            sideways = Vector3.Lerp(sideways, Vector3.zero, 1f - Mathf.Exp(-sideGrip * Time.fixedDeltaTime));
            vel = fwd * forwardSpeed + sideways;
        }
        rb.linearVelocity = vel + Vector3.up * now.y;

        rb.MoveRotation(rb.rotation * Quaternion.Euler(0, h * turn * steerMul * v * Time.fixedDeltaTime, 0));
    }
}
