using UnityEngine;
using UnityEngine.SceneManagement;

// Every level is its own scene: Level1 ... Level5 (see Assets/Scenes).
// This script sits on the "LevelSystem" object of each scene. It knows which level this scene is,
// applies that level's time limit and crash limit, and loads the next scene when you park.
// The layout (parked cars, barriers, cones, pedestrians, parking spot, player start) is made of normal
// objects in each scene: open a level, move things around in the editor and press Play.
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    public static int CurrentLevel { get; private set; } = 1;
    public const int TotalLevels = 5;
    public const string ScenePrefix = "Level";      // scenes are named Level1 ... Level5

    [Header("This level (edit per scene)")]
    public int levelNumber = 1;
    public string levelName = "Warm-Up";
    public float timeLimit = 60f;
    public int maxCrashes = 3;

    [Header("Flow")]
    [Tooltip("Press 1-4 to jump straight to a level. Handy for testing - untick it for the final game.")]
    public bool allowLevelSkipKeys = true;
    [Tooltip("Seconds to wait after parking before the next level loads.")]
    public float nextLevelDelay = 2.5f;

    public bool IsLastLevel { get { return levelNumber >= TotalLevels; } }

    void Awake()
    {
        Instance = this;
        levelNumber = Mathf.Clamp(levelNumber, 1, TotalLevels);
        CurrentLevel = levelNumber;

        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.maxCrashes = maxCrashes;
            gm.timeLimit = timeLimit;
        }
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    void Update()
    {
        if (!allowLevelSkipKeys) return;
        for (int i = 1; i <= TotalLevels; i++)
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha0 + i))) GoToLevel(i);
    }

    // ------------------------------------------------------------------ level flow
    public static string SceneName(int level) { return ScenePrefix + Mathf.Clamp(level, 1, TotalLevels); }

    public void NextLevel() { GoToLevel(levelNumber + 1); }
    public void RestartGame() { GoToLevel(1); }
    public void GoToLevel(int n) { SceneManager.LoadScene(SceneName(n)); }
}
