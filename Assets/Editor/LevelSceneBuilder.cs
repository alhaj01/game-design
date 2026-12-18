using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Tools > Build Level Scenes
// Takes Assets/Scenes/midterm.unity (the original lot) as the template and saves four scenes:
//   Level1 .. Level4  in Assets/Scenes.
// Level 1 is the lot as it is. Levels 2-4 get their parked cars, barriers, cones, pedestrians,
// parking spot and player start placed as REAL objects (numbers come from LevelData.cs).
// It also puts the four scenes in File > Build Profiles (Scene List) in the right order.
// You only need to run it once, or again if you change LevelData.cs. Running it again overwrites Level1-4.
public static class LevelSceneBuilder
{
    const string TemplateScene = "Assets/Scenes/midterm.unity";
    const string MaterialFolder = "Assets/Materials/Generated";

    static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
    static Transform levelRoot;

    [MenuItem("Tools/Build Level Scenes")]
    public static void BuildAll()
    {
        if (!File.Exists(TemplateScene))
        {
            EditorUtility.DisplayDialog("Build Level Scenes", "Could not find " + TemplateScene, "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var buildScenes = new List<EditorBuildSettingsScene>();
        for (int level = 1; level <= LevelManager.TotalLevels; level++)
        {
            string path = "Assets/Scenes/" + LevelManager.SceneName(level) + ".unity";
            BuildOne(level, path);
            buildScenes.Add(new EditorBuildSettingsScene(path, true));
        }
        EditorBuildSettings.scenes = buildScenes.ToArray();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene("Assets/Scenes/" + LevelManager.SceneName(1) + ".unity", OpenSceneMode.Single);
        Debug.Log("Built Level1-Level4 in Assets/Scenes and set them in the Build Profiles scene list.");
    }

    static void BuildOne(int level, string savePath)
    {
        Scene scene = EditorSceneManager.OpenScene(TemplateScene, OpenSceneMode.Single);
        mats.Clear();

        LevelDef d = LevelData.Get(level);

        LevelManager lm = Object.FindFirstObjectByType<LevelManager>();
        if (lm == null)
        {
            Debug.LogError("No LevelManager found in " + TemplateScene);
            return;
        }
        lm.levelNumber = level;
        lm.levelName = d.name;
        lm.timeLimit = d.timeLimit;
        lm.maxCrashes = d.maxCrashes;
        EditorUtility.SetDirty(lm);

        if (d.customLayout) BuildLayout(d);

        Physics.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, savePath, true);   // true = save a copy, the template stays untouched
    }

    // ------------------------------------------------------------------ building a level
    static void BuildLayout(LevelDef d)
    {
        CacheMaterials();
        levelRoot = new GameObject("Level_Objects").transform;

        // keep the old parked cars as templates (different colours), then hide the old lot
        List<GameObject> templates = new List<GameObject>();
        GameObject parked = GameObject.Find("Parked_Cars");
        if (parked != null)
            foreach (Transform t in parked.transform) templates.Add(t.gameObject);

        Hide("Parked_Cars");
        Hide("Lot_Structure");
        GameObject marks = GameObject.Find("Road_Markings");
        if (marks != null)
            foreach (Transform t in marks.transform)
                if (!t.name.StartsWith("Space_Line")) t.gameObject.SetActive(false);

        PlaceSpot(d);
        PlacePlayer(d);

        for (int i = 0; i < d.cars.Length; i++) SpawnParkedCar(d.cars[i], i, templates);
        for (int i = 0; i < d.walls.Length; i++) SpawnBarrier(d.walls[i]);
        for (int i = 0; i < d.cones.Length; i++) SpawnCone(d.cones[i], i);
        for (int i = 0; i < d.peds.Length; i++) SpawnPedestrian(d.peds[i], i);
    }

    static void Hide(string objectName)
    {
        GameObject go = GameObject.Find(objectName);
        if (go != null) go.SetActive(false);
    }

    static void PlaceSpot(LevelDef d)
    {
        GameObject spot = GameObject.Find("ParkingSpot");
        if (spot == null) return;

        Vector3 s = spot.transform.localScale;
        float shortSide = Mathf.Min(s.x, s.z), longSide = Mathf.Max(s.x, s.z);   // 2.6 x 5

        spot.transform.position = new Vector3(d.spotX, 0.02f, d.spotZ);
        spot.transform.localScale = d.spotAlongX ? new Vector3(longSide, s.y, shortSide) : new Vector3(shortSide, s.y, longSide);

        Vector3 back = d.spotAlongX ? new Vector3(d.backSign, 0f, 0f) : new Vector3(0f, 0f, d.backSign);
        Vector3 centre = new Vector3(d.spotX, 0f, d.spotZ);

        // hazard curb behind the spot
        GameObject curb = GameObject.Find("BackCurb");
        if (curb != null)
        {
            Vector3 p = centre + back * (longSide * 0.5f + 0.5f); p.y = 0.5f;
            curb.transform.position = p;
            curb.transform.localScale = d.spotAlongX ? new Vector3(1f, 1f, 4f) : new Vector3(4f, 1f, 1f);
        }

        // painted lines around the spot
        float side = shortSide * 0.5f + 0.075f, end = longSide * 0.5f + 0.075f;
        if (d.spotAlongX)
        {
            Line("Space_Line_Left",  d.spotX, d.spotZ - side, longSide + 0.15f, 0.15f);
            Line("Space_Line_Right", d.spotX, d.spotZ + side, longSide + 0.15f, 0.15f);
            Line("Space_Line_Front", d.spotX - d.backSign * end, d.spotZ, 0.15f, shortSide + 0.3f);
        }
        else
        {
            Line("Space_Line_Left",  d.spotX - side, d.spotZ, 0.15f, longSide + 0.15f);
            Line("Space_Line_Right", d.spotX + side, d.spotZ, 0.15f, longSide + 0.15f);
            Line("Space_Line_Front", d.spotX, d.spotZ - d.backSign * end, shortSide + 0.3f, 0.15f);
        }
    }

    static void Line(string objectName, float x, float z, float sizeX, float sizeZ)
    {
        GameObject go = GameObject.Find(objectName);
        if (go == null) return;
        go.transform.position = new Vector3(x, 0.012f, z);
        go.transform.rotation = Quaternion.identity;
        go.transform.localScale = new Vector3(sizeX, 0.01f, sizeZ);
    }

    static void PlacePlayer(LevelDef d)
    {
        GameObject car = GameObject.Find("Car");
        if (car == null) return;
        car.transform.SetPositionAndRotation(new Vector3(d.carX, 0.5f, d.carZ), Quaternion.Euler(0f, d.carYaw, 0f));
    }

    static void SpawnParkedCar(CarSpawn c, int index, List<GameObject> templates)
    {
        Vector3 pos = new Vector3(c.x, 0f, c.z);
        Quaternion rot = Quaternion.Euler(0f, c.yaw, 0f);
        GameObject car;

        if (templates.Count > 0)
        {
            car = Object.Instantiate(templates[index % templates.Count], pos, rot, levelRoot);
        }
        else
        {
            // fallback if the original parked cars were deleted: a plain box with the same collider size
            car = GameObject.CreatePrimitive(PrimitiveType.Cube);
            car.transform.SetParent(levelRoot, false);
            car.transform.SetPositionAndRotation(pos + Vector3.up * 0.5f, rot);
            car.transform.localScale = new Vector3(1.78f, 1f, 3.96f);
            car.GetComponent<Renderer>().sharedMaterial = GetMat("CarSilver", Color.gray);
        }
        car.name = "ParkedCar_" + index;
    }

    static void SpawnBarrier(WallBox w)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = "Barrier";
        g.transform.SetParent(levelRoot, false);
        g.transform.SetPositionAndRotation(new Vector3(w.x, 0.6f, w.z), Quaternion.Euler(0f, w.yaw, 0f));
        g.transform.localScale = new Vector3(w.sizeX, 1.2f, w.sizeZ);
        g.GetComponent<Renderer>().sharedMaterial = GetMat("LotWall", new Color(0.7f, 0.7f, 0.7f));
    }

    static void SpawnCone(Vector2 p, int index)
    {
        GameObject root = new GameObject("Cone_" + index);
        root.transform.SetParent(levelRoot, false);
        root.transform.position = new Vector3(p.x, 0f, p.y);

        BoxCollider col = root.AddComponent<BoxCollider>();
        col.size = new Vector3(0.6f, 0.8f, 0.6f);
        col.center = new Vector3(0f, 0.4f, 0f);

        Material orange = GetMat("CarOrange", new Color(1f, 0.45f, 0.05f));
        Material white = GetMat("PaintWhite", Color.white);
        Part(root.transform, PrimitiveType.Cube, new Vector3(0f, 0.03f, 0f), new Vector3(0.6f, 0.06f, 0.6f), orange);
        Part(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.2f, 0f), new Vector3(0.46f, 0.14f, 0.46f), orange);
        Part(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.43f, 0f), new Vector3(0.32f, 0.12f, 0.32f), white);
        Part(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.65f, 0f), new Vector3(0.18f, 0.12f, 0.18f), orange);
    }

    static void SpawnPedestrian(PedSpawn p, int index)
    {
        GameObject root = new GameObject("Pedestrian_" + index);
        root.transform.SetParent(levelRoot, false);
        root.transform.position = new Vector3(p.ax, 0f, p.az);

        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        CapsuleCollider col = root.AddComponent<CapsuleCollider>();
        col.radius = 0.35f; col.height = 1.8f; col.center = new Vector3(0f, 0.9f, 0f);

        Transform visual = new GameObject("Visual").transform;
        visual.SetParent(root.transform, false);

        Color[] shirts = { new Color(0.85f, 0.15f, 0.15f), new Color(0.15f, 0.4f, 0.85f), new Color(0.95f, 0.8f, 0.1f), new Color(0.2f, 0.7f, 0.35f) };
        Material shirt = Tinted("Ped_Shirt_" + (index % shirts.Length), shirts[index % shirts.Length]);
        Material pants = Tinted("Ped_Pants", new Color(0.15f, 0.17f, 0.25f));
        Material skin = Tinted("Ped_Skin", new Color(0.93f, 0.74f, 0.58f));

        Part(visual, PrimitiveType.Capsule, new Vector3(0f, 0.3f, 0f), new Vector3(0.45f, 0.3f, 0.35f), pants);
        Part(visual, PrimitiveType.Capsule, new Vector3(0f, 0.85f, 0f), new Vector3(0.6f, 0.4f, 0.4f), shirt);
        Part(visual, PrimitiveType.Sphere, new Vector3(0f, 1.5f, 0f), new Vector3(0.32f, 0.32f, 0.32f), skin);

        Pedestrian ped = root.AddComponent<Pedestrian>();
        ped.Setup(new Vector3(p.ax, 0f, p.az), new Vector3(p.bx, 0f, p.bz), p.speed, p.startDelay, visual);
        EditorUtility.SetDirty(ped);
    }

    // ------------------------------------------------------------------ helpers
    static void Part(Transform parent, PrimitiveType type, Vector3 localPos, Vector3 scale, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        Object.DestroyImmediate(g.GetComponent<Collider>());       // the parent owns the collider
        g.transform.SetParent(parent, false);
        g.transform.localPosition = localPos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = mat;
    }

    static void CacheMaterials()
    {
        foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            foreach (Material m in r.sharedMaterials)
                if (m != null && !mats.ContainsKey(m.name)) mats[m.name] = m;
    }

    // re-use one of the project's own materials, or make a plain one if it can't be found
    static Material GetMat(string materialName, Color fallbackColor)
    {
        Material m;
        if (mats.TryGetValue(materialName, out m) && m != null) return m;
        m = MakeMaterialAsset(materialName, null, fallbackColor);
        mats[materialName] = m;
        return m;
    }

    // a tinted copy of CarWhite, saved as a material asset so the scene file can keep it
    static Material Tinted(string materialName, Color c)
    {
        string key = "Generated/" + materialName;
        Material m;
        if (mats.TryGetValue(key, out m) && m != null) return m;
        m = MakeMaterialAsset(materialName, GetMat("CarWhite", Color.white), c);
        mats[key] = m;
        return m;
    }

    static Material MakeMaterialAsset(string materialName, Material basedOn, Color c)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(MaterialFolder)) AssetDatabase.CreateFolder("Assets/Materials", "Generated");
        string path = MaterialFolder + "/" + materialName + ".mat";

        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) { existing.color = c; return existing; }

        Material m;
        if (basedOn != null) m = new Material(basedOn);
        else
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
        }
        m.color = c;
        AssetDatabase.CreateAsset(m, path);
        return m;
    }
}
