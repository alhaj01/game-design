using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Runs one race: 3-2-1 countdown, counts laps with the checkpoints, works out who is in front,
// shows the result, and lets a player respawn at the last checkpoint.
// Everything it needs (cars, cameras, HUDs, checkpoints, texts) is assigned in the Inspector.
public class RaceManager : MonoBehaviour
{
    [System.Serializable]
    public class Racer
    {
        public string playerName = "Player 1";
        public RaceCarController car;
        public FollowCamera cam;
        public RaceHud hud;

        [HideInInspector] public int lapsDone;
        [HideInInspector] public int nextIndex = 1;      // the checkpoint this player must pass next
        [HideInInspector] public float lapStart;
        [HideInInspector] public float bestLap = float.MaxValue;
        [HideInInspector] public float finishTime;
        [HideInInspector] public bool finished;
        [HideInInspector] public Checkpoint lastCheckpoint;
    }

    public Racer[] racers;
    [Tooltip("In driving order. Checkpoint 0 is the start / finish line.")]
    public Checkpoint[] checkpoints;
    public int totalLaps = 3;
    public int countdownSeconds = 3;

    [Header("Screen texts")]
    public Text countdownText;
    public GameObject resultPanel;
    public Text resultText;

    [Header("Effects and sounds (optional)")]
    public GameObject winEffect;          // confetti played on the winner
    public AudioClip finishSound;

    bool running;
    float raceStart;
    Racer winner;

    void Awake()
    {
        for (int i = 0; i < checkpoints.Length; i++)
        {
            checkpoints[i].index = i;
            checkpoints[i].manager = this;
        }
        if (resultPanel != null) resultPanel.SetActive(false);
        if (countdownText != null) countdownText.text = "";
    }

    void Start()
    {
        foreach (Racer r in racers)
        {
            r.car.canDrive = false;
            if (r.cam != null) r.cam.Snap();
        }
        StartCoroutine(Countdown());
    }

    IEnumerator Countdown()
    {
        for (int n = countdownSeconds; n >= 1; n--)
        {
            if (countdownText != null) countdownText.text = n.ToString();
            yield return new WaitForSeconds(1f);
        }
        if (countdownText != null) countdownText.text = "GO!";

        raceStart = Time.time;
        foreach (Racer r in racers) { r.car.canDrive = true; r.lapStart = Time.time; }
        running = true;

        yield return new WaitForSeconds(0.9f);
        if (countdownText != null) countdownText.text = "";
    }

    void Update()
    {
        for (int i = 0; i < racers.Length; i++)
        {
            Racer r = racers[i];
            if (running && !r.finished && r.car.RespawnPressed) Respawn(r, i);
            UpdateHud(r);
        }
    }

    // ------------------------------------------------------------------ laps
    public void CarPassed(RaceCarController car, Checkpoint cp)
    {
        if (!running) return;
        Racer r = Find(car);
        if (r == null || r.finished || cp.index != r.nextIndex) return;    // wrong gate or wrong order: ignore

        r.lastCheckpoint = cp;

        if (cp.index == 0)
        {
            // crossed the finish line after passing every other checkpoint: one lap done
            float lapTime = Time.time - r.lapStart;
            r.lapStart = Time.time;
            r.bestLap = Mathf.Min(r.bestLap, lapTime);
            r.lapsDone++;
            r.nextIndex = 1;

            if (r.lapsDone >= totalLaps) Finish(r);
        }
        else
        {
            r.nextIndex = (cp.index + 1) % checkpoints.Length;
        }
    }

    void Finish(Racer r)
    {
        r.finished = true;
        r.finishTime = Time.time - raceStart;
        winner = r;
        running = false;
        foreach (Racer other in racers) other.car.canDrive = false;

        if (resultText != null)
        {
            string text = r.playerName.ToUpper() + " WINS!\n\n";
            foreach (Racer x in racers)
            {
                text += x.playerName + ":  ";
                text += x.finished ? "total " + FormatTime(x.finishTime) : "lap " + (x.lapsDone + 1) + " / " + totalLaps;
                if (x.bestLap < float.MaxValue) text += "   best lap " + FormatTime(x.bestLap);
                text += "\n";
            }
            resultText.text = text;
        }
        if (resultPanel != null) resultPanel.SetActive(true);
        if (winEffect != null) Instantiate(winEffect, r.car.transform.position + Vector3.up * 3f, Quaternion.identity);
        if (finishSound != null) AudioSource.PlayClipAtPoint(finishSound, r.car.transform.position, 1f);
    }

    // ------------------------------------------------------------------ respawn
    void Respawn(Racer r, int index)
    {
        Checkpoint cp = r.lastCheckpoint != null ? r.lastCheckpoint : checkpoints[0];
        Vector3 side = cp.transform.right * (index % 2 == 0 ? 2.5f : -2.5f);
        r.car.PlaceAt(cp.transform.position + side + Vector3.up * 0.6f, Quaternion.Euler(0f, cp.transform.eulerAngles.y, 0f));
        if (r.cam != null) r.cam.Snap();
    }

    // ------------------------------------------------------------------ HUD
    void UpdateHud(Racer r)
    {
        if (r.hud == null) return;

        int lapShown = Mathf.Min(r.lapsDone + 1, totalLaps);
        float t = (running && !r.finished) ? Time.time - r.lapStart : 0f;
        string surface = r.car.SurfaceName;

        r.hud.Show("LAP " + lapShown + " / " + totalLaps,
                   Ordinal(Rank(r)),
                   Mathf.RoundToInt(r.car.SpeedKmh) + " km/h",
                   FormatTime(t),
                   surface == "" ? "" : surface.ToUpper(),
                   "COINS  " + r.car.coins);
    }

    float Progress(Racer r)
    {
        int passed = r.nextIndex == 0 ? checkpoints.Length : r.nextIndex;
        return r.lapsDone * checkpoints.Length + passed;
    }

    int Rank(Racer r)
    {
        int rank = 1;
        foreach (Racer o in racers)
        {
            if (o == r) continue;
            if (Progress(o) > Progress(r)) rank++;
            else if (Progress(o) == Progress(r) && DistanceToNext(o) < DistanceToNext(r)) rank++;
        }
        return rank;
    }

    float DistanceToNext(Racer r)
    {
        return Vector3.Distance(r.car.transform.position, checkpoints[r.nextIndex % checkpoints.Length].transform.position);
    }

    Racer Find(RaceCarController car)
    {
        foreach (Racer r in racers) if (r.car == car) return r;
        return null;
    }

    static string Ordinal(int n) { return n == 1 ? "1st" : n == 2 ? "2nd" : n == 3 ? "3rd" : n + "th"; }

    static string FormatTime(float seconds)
    {
        int minutes = (int)(seconds / 60f);
        return minutes + ":" + (seconds - minutes * 60f).ToString("00.00");
    }
}
