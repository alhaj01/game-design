using UnityEngine;

// Particles and tire tracks for a car. Put it on the car (the object with the Rigidbody) and drag the
// particle systems of the "Effects" child onto the slots. It only switches them on and off:
//   sand -> dust, mud -> splashes + dark tracks, ice -> snow spray + scratches, sliding -> tire smoke,
//   boost -> flames, hitting something -> sparks and smoke, landing a jump -> dust.
public class CarEffects : MonoBehaviour
{
    [Header("Particle systems")]
    public ParticleSystem dust;
    public ParticleSystem mudSplash;
    public ParticleSystem snowSpray;
    public ParticleSystem tireSmoke;
    public ParticleSystem boostFlame;
    public ParticleSystem sparks;
    public ParticleSystem crashSmoke;

    [Header("Tire tracks")]
    public TrailRenderer trailLeft;
    public TrailRenderer trailRight;
    public Color skidColor = new Color(0.08f, 0.08f, 0.08f, 0.55f);

    [Header("Sound")]
    public AudioClip crashSound;          // leave empty if something else already plays it
    public float crashVolume = 0.8f;

    Rigidbody rb;
    SurfaceSensor sensor;
    RaceCarController race;
    float airTime;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        sensor = GetComponent<SurfaceSensor>();
        race = GetComponent<RaceCarController>();
    }

    void Update()
    {
        if (rb == null) return;
        Vector3 v = rb.linearVelocity;
        Vector3 flat = new Vector3(v.x, 0f, v.z);
        float speed = flat.magnitude;
        float slip = Mathf.Abs(Vector3.Dot(flat, transform.right));     // sideways speed
        SurfaceKind kind = sensor != null ? sensor.Kind : SurfaceKind.None;
        bool grounded = race == null || race.IsGrounded;
        bool moving = speed > 1.5f && grounded;

        Rate(dust, kind == SurfaceKind.Sand && moving ? 8f + speed * 5f : 0f);
        Rate(mudSplash, kind == SurfaceKind.Mud && moving ? speed * 7f : 0f);
        Rate(snowSpray, kind == SurfaceKind.Ice && moving ? speed * 6f : 0f);
        Rate(tireSmoke, kind == SurfaceKind.None && slip > 3f && grounded ? 25f + slip * 6f : 0f);
        Rate(boostFlame, race != null && race.IsBoosting ? 90f : 0f);

        bool tracks = moving && (kind != SurfaceKind.None || slip > 3.5f);
        Color c = (kind != SurfaceKind.None && sensor.Current != null) ? sensor.Current.trackColor : skidColor;
        Track(trailLeft, tracks, c);
        Track(trailRight, tracks, c);

        // landing after a jump
        if (race != null)
        {
            if (!grounded) airTime += Time.deltaTime;
            else
            {
                if (airTime > 0.35f && dust != null) dust.Emit(30);
                airTime = 0f;
            }
        }
    }

    static void Rate(ParticleSystem ps, float rate)
    {
        if (ps == null) return;
        ParticleSystem.EmissionModule em = ps.emission;
        em.rateOverTime = rate;
    }

    static void Track(TrailRenderer t, bool on, Color color)
    {
        if (t == null) return;
        t.emitting = on;
        if (!on) return;
        t.startColor = color;
        t.endColor = new Color(color.r, color.g, color.b, 0f);
    }

    void OnCollisionEnter(Collision c)
    {
        float s = c.relativeVelocity.magnitude;
        if (s < 2.5f) return;
        ContactPoint cp = c.GetContact(0);
        if (cp.normal.y > 0.6f) return;                  // that was the ground (landing), not a crash

        if (sparks != null) { sparks.transform.position = cp.point; sparks.Emit((int)Mathf.Clamp(s * 3f, 8f, 40f)); }
        if (crashSmoke != null) { crashSmoke.transform.position = cp.point; crashSmoke.Emit(8); }
        if (crashSound != null) AudioSource.PlayClipAtPoint(crashSound, cp.point, Mathf.Clamp01(s / 12f) * crashVolume);
    }
}
