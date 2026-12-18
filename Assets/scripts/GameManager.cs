using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public CarMovement car;
    public CrashCounter crashes;
    public ParkingSpot spot;
    public ClassicHud hud;             // the on-screen display (a Canvas in the scene)
    public GameObject winEffect;       // confetti played when you park
    public int maxCrashes = 3;
    public float timeLimit = 60f;      // LevelManager overwrites this for every level

    bool failed, won, started;
    string failReason = "";
    float timeLeft, wonAt;
    bool advancing;

    void Start() { timeLeft = timeLimit; }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) Restart();

        // the clock starts when the player first touches the controls
        if (!started && (Mathf.Abs(Input.GetAxis("Vertical")) > 0.01f || Mathf.Abs(Input.GetAxis("Horizontal")) > 0.01f))
            started = true;

        if (!failed && !spot.parked)
        {
            if (started) timeLeft -= Time.deltaTime;

            if (crashes.hitPedestrian) Fail("YOU HIT A PEDESTRIAN!");
            else if (crashes.crashes >= maxCrashes) Fail("TOO MANY CRASHES!");
            else if (timeLeft <= 0f) { timeLeft = 0f; Fail("TIME'S UP!"); }
        }

        if (!failed && !won && spot.parked)
        {
            won = true;
            wonAt = Time.time;
            if (GameAudio.Instance != null) GameAudio.Instance.PlayWin();
            if (winEffect != null) Instantiate(winEffect, spot.transform.position + Vector3.up * 2f, Quaternion.identity);
        }

        if (failed || spot.parked) { car.canDrive = false; crashes.counting = false; }

        UpdateHud();

        // parked: after a short pause go to the next level
        LevelManager lm = LevelManager.Instance;
        if (won && !advancing && lm != null && !lm.IsLastLevel && Time.time - wonAt >= lm.nextLevelDelay)
        {
            advancing = true;
            lm.NextLevel();
        }
    }

    void Fail(string reason)
    {
        failed = true;
        failReason = reason;
        if (GameAudio.Instance != null) GameAudio.Instance.PlayLose();
    }

    void Restart()
    {
        LevelManager lm = LevelManager.Instance;
        if (lm != null && won && lm.IsLastLevel) lm.RestartGame();          // finished everything: start over
        else SceneManager.LoadScene(SceneManager.GetActiveScene().name);    // otherwise reload this level's scene
    }

    // sends the numbers and messages to the on-screen display (ClassicHud)
    void UpdateHud()
    {
        if (hud == null) return;
        LevelManager lm = LevelManager.Instance;

        string level = lm != null ? "LEVEL " + LevelManager.CurrentLevel + " / " + LevelManager.TotalLevels + "  -  " + lm.levelName.ToUpper() : "";

        SurfaceSensor sensor = car.GetComponent<SurfaceSensor>();
        string surface = sensor != null && sensor.SurfaceName != "" ? sensor.SurfaceName.ToUpper() : "";

        string message = "";
        if (failed) message = failReason + "\nPress R to retry";
        else if (won)
        {
            if (lm == null) message = "PARKED!\nPress R to restart";
            else if (lm.IsLastLevel) message = "YOU WIN!\nAll levels complete. Press R to play again";
            else message = "PARKED!\nNext level...";
        }

        hud.Show(level, Mathf.CeilToInt(timeLeft), timeLeft <= 10f && !won,
                 "CRASHES  " + crashes.crashes + " / " + maxCrashes, surface, message);
    }
}
