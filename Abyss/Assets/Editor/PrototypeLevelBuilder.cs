using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

// 用 ASCII 地圖產生核心雛型場景（灰盒）。改關卡就改 Map，再跑一次選單。
public static class PrototypeLevelBuilder
{
    const string ScenePath = "Assets/Scenes/CorePrototype.unity";
    const string MaterialDir = "Assets/Prototype/Materials";
    const float Cell = 2f, WallHeight = 3f;

    // # 牆  . 地板  P 玩家  D 門  E 電子鎖門  X 出口  L 置物櫃  G 發電機  R 收音機（場景聲源）  K 門禁卡
    // 1-3 宿主 A、5-7 宿主 B 的巡邏點（照數字順序）  t/u/v 通風管兩端（同字母相連，只給宿主走）
    static readonly string[] Map =
    {
        "######################",
        "#Pt.#......#.........#",
        "#...D......D....G....#",
        "#L..#..1...#.......5.#",
        "#####......#.v.......#",
        "#...#......###D#######",
        "#.R.#..2............6#",
        "#...D........7.......#",
        "#u..#......####E######",
        "#####......#.......u.#",
        "#.........L#..K......#",
        "#.....3....#........L#",
        "#X........t#.v.......#",
        "######################",
    };

    static readonly Vector2Int[] Dirs = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };

    [MenuItem("Abyss/建立核心雛型場景")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupRendering();

        var wallMat = Mat("Wall", new Color(0.62f, 0.58f, 0.5f));  // 米色磁磚，避開 Backrooms 的黃壁紙
        var floorMat = Mat("Floor", new Color(0.25f, 0.25f, 0.24f));
        var doorMat = Mat("Door", new Color(0.35f, 0.27f, 0.2f));
        var machineMat = Mat("Machine", new Color(0.4f, 0.12f, 0.1f));
        var propMat = Mat("Prop", new Color(0.45f, 0.45f, 0.42f));
        var keyMat = Mat("Keycard", new Color(0.95f, 0.8f, 0.2f));
        var exitMat = Mat("Exit", new Color(0.2f, 0.4f, 0.25f));
        var hostMat = Mat("Host", new Color(0.08f, 0.07f, 0.07f));
        var ventMat = Mat("Vent", new Color(0.1f, 0.1f, 0.1f));

        var level = new GameObject("Level");
        var surface = level.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.Children;
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;

        int w = Map[0].Length, h = Map.Length;
        var center = new Vector3((w - 1) * Cell / 2f, 0f, -(h - 1) * Cell / 2f);
        Box("Floor", level.transform, center + Vector3.down * 0.1f, new Vector3(w * Cell, 0.2f, h * Cell), floorMat);
        var ceiling = Box("Ceiling", level.transform, center + Vector3.up * (WallHeight + 0.1f), new Vector3(w * Cell, 0.2f, h * Cell), wallMat);
        ceiling.AddComponent<NavMeshModifier>().ignoreFromBuild = true;

        var walls = Group("Walls", level.transform);
        var props = Group("Props", level.transform);
        var lightRoot = Group("EmergencyLights", level.transform);

        var archive = FloodFrom(Find('K'));
        var routeA = new SortedDictionary<char, Vector3>();
        var routeB = new SortedDictionary<char, Vector3>();
        var vents = new Dictionary<char, List<Vector3>>();
        var lights = new List<Light>();
        Generator generator = null;
        var playerPos = Vector3.zero;

        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            char ch = Map[y][x];
            var cell = new Vector2Int(x, y);
            var p = World(cell);
            switch (ch)
            {
                case '#':
                    Box("Wall", walls, p + Vector3.up * WallHeight / 2f, new Vector3(Cell, WallHeight, Cell), wallMat);
                    break;
                case 'D':
                case 'E':
                    MakeDoor(props, cell, ch == 'E', archive, doorMat);
                    break;
                case 'L': MakeLocker(props, cell); break;
                case 'G': generator = MakeGenerator(props, p, machineMat); break;
                case 'R': MakeRadio(props, p, propMat); break;
                case 'K': MakeKeycard(props, p, propMat, keyMat); break;
                case 'X': MakeExit(props, cell, exitMat); break;
                case 'P': playerPos = p; break;
                case 't':
                case 'u':
                case 'v':
                    if (!vents.TryGetValue(ch, out var ends)) vents[ch] = ends = new List<Vector3>();
                    ends.Add(p);
                    break;
                default:
                    if (ch >= '1' && ch <= '3') routeA[ch] = p;
                    else if (ch >= '5' && ch <= '7') routeB[ch] = p;
                    break;
            }
            if (ch != '#' && x % 4 == 2 && y % 4 == 2) lights.Add(MakeLight(lightRoot, p));
        }

        foreach (var ends in vents.Values) MakeVent(props, ends[0], ends[1], ventMat);
        generator.emergencyLights = lights.ToArray();

        MakePlayer(playerPos);
        MakeHost("Host_A", routeA.Values.ToArray(), hostMat);
        MakeHost("Host_B", routeB.Values.ToArray(), hostMat);

        var systems = new GameObject("Systems");
        systems.AddComponent<Tuning>();
        systems.AddComponent<GameFlow>();
        systems.AddComponent<Heartbeat>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddToBuildSettings();
        Debug.Log("核心雛型場景已建立：" + ScenePath);
    }

    static void SetupRendering()
    {
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.035f, 0.035f, 0.04f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = Color.black;
        RenderSettings.fogDensity = 0.06f;
    }

    static void MakeDoor(Transform parent, Vector2Int cell, bool electronic, HashSet<Vector2Int> archive, Material mat)
    {
        bool crossX = IsFloor(cell + Vector2Int.left) && IsFloor(cell + Vector2Int.right);
        var root = new GameObject(electronic ? "ElectronicDoor" : "Door");
        root.transform.SetParent(parent);
        root.transform.SetPositionAndRotation(World(cell), Quaternion.Euler(0f, crossX ? 90f : 0f, 0f));
        // 本地 z = 穿越方向，本地 x = 門板寬度方向（開門時往 +x 滑進牆裡）
        var panel = Box("Panel", root.transform, new Vector3(0f, 1.2f, 0f), new Vector3(Cell, 2.4f, 0.12f), mat);

        var obstacle = root.AddComponent<NavMeshObstacle>();
        obstacle.shape = NavMeshObstacleShape.Box;
        obstacle.center = new Vector3(0f, 1.2f, 0f);
        obstacle.size = new Vector3(Cell, 2.4f, 0.4f);
        obstacle.carving = true;

        var link = root.AddComponent<NavMeshLink>();
        link.startPoint = new Vector3(0f, 0f, -Cell / 2f);
        link.endPoint = new Vector3(0f, 0f, Cell / 2f);
        link.width = 1.6f;
        link.area = Door.NavArea;
        link.bidirectional = true;

        root.AddComponent<NavMeshModifier>().ignoreFromBuild = true;

        var door = root.AddComponent<Door>();
        door.panel = panel.transform;
        door.electronic = electronic;
        if (!electronic) return;
        foreach (var d in Dirs)
            if (archive.Contains(cell + d)) door.insideDirection = (World(cell + d) - World(cell)).normalized;
    }

    static void MakeLocker(Transform parent, Vector2Int cell)
    {
        var wallDir = WallDirection(cell);
        var root = new GameObject("Locker");
        root.transform.SetParent(parent);
        root.transform.SetPositionAndRotation(World(cell) + wallDir * (Cell / 2f - 0.375f - 0.03f), Quaternion.LookRotation(-wallDir));
        // 模型：美術/模型/locker_build.py 產生，正面朝本地 +Z，原點在底面中心
        var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Models/Locker.fbx"), root.transform);
        var col = root.AddComponent<BoxCollider>();  // 互動射線和 NavMesh 都靠這個
        col.center = new Vector3(0f, 1.04f, 0f);
        col.size = new Vector3(0.9f, 2.075f, 0.75f);
        var locker = root.AddComponent<Locker>();
        locker.door = model.transform.Find("Door");
        locker.hidePoint = Child(root.transform, "HidePoint", Vector3.zero);
        locker.exitPoint = Child(root.transform, "ExitPoint", new Vector3(-0.25f, 0f, 1.15f));  // 往門把那側偏，門開時掃不到
    }

    static Generator MakeGenerator(Transform parent, Vector3 p, Material mat)
    {
        var root = new GameObject("Generator");
        root.transform.SetParent(parent);
        root.transform.position = p;
        Box("Body", root.transform, new Vector3(0f, 0.7f, 0f), new Vector3(1.6f, 1.4f, 1f), mat);

        // 燃油面板朝西（玩家從大廳那扇門進來）
        var panelGo = new GameObject("FuelPanel");
        panelGo.transform.SetParent(root.transform, false);
        panelGo.transform.localPosition = new Vector3(-0.82f, 1f, 0f);
        panelGo.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        var text = panelGo.AddComponent<TextMesh>();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.font = font;
        panelGo.GetComponent<MeshRenderer>().sharedMaterial = WorldTextMat(font);
        text.fontSize = 64;
        text.characterSize = 0.03f;
        text.anchor = TextAnchor.MiddleCenter;
        text.color = new Color(1f, 0.6f, 0.2f);
        text.text = "燃油：2";

        var generator = root.AddComponent<Generator>();
        generator.panel = text;
        return generator;
    }

    static void MakeRadio(Transform parent, Vector3 p, Material mat)
    {
        var root = new GameObject("Radio");
        root.transform.SetParent(parent);
        root.transform.position = p;
        Box("Table", root.transform, new Vector3(0f, 0.4f, 0f), new Vector3(0.8f, 0.8f, 0.6f), mat);
        Box("Set", root.transform, new Vector3(0f, 0.93f, 0f), new Vector3(0.4f, 0.25f, 0.25f), mat);
        root.AddComponent<SceneSoundSource>();
    }

    static void MakeKeycard(Transform parent, Vector3 p, Material pedestalMat, Material cardMat)
    {
        var pedestal = Box("Pedestal", parent, p + new Vector3(0f, 0.45f, 0f), new Vector3(0.5f, 0.9f, 0.5f), pedestalMat);
        var card = Box("Keycard", parent, p + new Vector3(0f, 0.91f, 0f), new Vector3(0.25f, 0.02f, 0.16f), cardMat);
        card.AddComponent<Keycard>();
        pedestal.name = "KeycardPedestal";
    }

    static void MakeExit(Transform parent, Vector2Int cell, Material mat)
    {
        var wallDir = WallDirection(cell);
        var root = new GameObject("Exit");
        root.transform.SetParent(parent);
        root.transform.SetPositionAndRotation(World(cell) + wallDir * (Cell / 2f - 0.06f), Quaternion.LookRotation(-wallDir));
        Box("Panel", root.transform, new Vector3(0f, 1.2f, 0f), new Vector3(1.4f, 2.4f, 0.1f), mat);
        root.AddComponent<ExitDoor>();
    }

    static void MakeVent(Transform parent, Vector3 a, Vector3 b, Material mat)
    {
        var root = new GameObject("Vent");
        root.transform.SetParent(parent);
        root.transform.position = a;
        Box("GrateA", root.transform, Vector3.up * 0.01f, new Vector3(1.2f, 0.02f, 1.2f), mat);
        Box("GrateB", root.transform, b - a + Vector3.up * 0.01f, new Vector3(1.2f, 0.02f, 1.2f), mat);
        var link = root.AddComponent<NavMeshLink>();
        link.startPoint = Vector3.zero;
        link.endPoint = b - a;
        link.width = 1f;
        link.area = GameFlow.VentArea;
        link.bidirectional = true;
    }

    static Light MakeLight(Transform parent, Vector3 p)
    {
        var go = new GameObject("RedLight");
        go.transform.SetParent(parent);
        go.transform.position = p + Vector3.up * 2.7f;
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.1f, 0.08f);
        light.range = 8f;
        light.intensity = 2.5f;
        light.shadows = LightShadows.None;
        light.enabled = false;
        return light;
    }

    static void MakePlayer(Vector3 p)
    {
        var player = new GameObject("Player");
        player.transform.SetPositionAndRotation(p + Vector3.up * 0.05f, Quaternion.Euler(0f, 90f, 0f));
        var cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.35f;
        cc.center = new Vector3(0f, 0.9f, 0f);

        var camGo = new GameObject("Camera") { tag = "MainCamera" };
        camGo.transform.SetParent(player.transform, false);
        camGo.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        var cam = camGo.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        camGo.AddComponent<AudioListener>();

        var flashGo = new GameObject("Flashlight");
        flashGo.transform.SetParent(camGo.transform, false);
        flashGo.transform.localPosition = new Vector3(0.15f, -0.15f, 0f);
        var flash = flashGo.AddComponent<Light>();
        flash.type = LightType.Spot;
        flash.spotAngle = 55f;
        flash.innerSpotAngle = 25f;
        flash.range = 18f;
        flash.intensity = 6f;
        flash.color = new Color(1f, 0.93f, 0.8f);
        flash.shadows = LightShadows.Soft;

        var fpc = player.AddComponent<FirstPersonController>();
        fpc.cameraPivot = camGo.transform;
        player.AddComponent<PlayerNoise>();
        var tools = player.AddComponent<PlayerTools>();
        tools.cam = cam;
        tools.flashlight = flash;
    }

    static void MakeHost(string name, Vector3[] route, Material mat)
    {
        var host = new GameObject(name);
        host.transform.position = route[0];
        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        Object.DestroyImmediate(body.GetComponent<CapsuleCollider>());
        body.name = "Body";
        body.transform.SetParent(host.transform, false);
        body.transform.localPosition = Vector3.up;
        body.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
        body.GetComponent<MeshRenderer>().sharedMaterial = mat;

        var agent = host.AddComponent<NavMeshAgent>();
        agent.radius = 0.4f;
        agent.height = 2f;
        agent.angularSpeed = 360f;
        agent.acceleration = 12f;
        agent.stoppingDistance = 0.2f;
        agent.enabled = false;  // HostAI.Start 在 NavMesh 烘好之後才打開
        host.AddComponent<HostAI>().route = route;
    }

    static void AddToBuildSettings()
    {
        var scenes = EditorBuildSettings.scenes.ToList();
        if (scenes.Any(s => s.path == ScenePath)) return;
        scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    // ---- 地圖工具 ----

    static Vector3 World(Vector2Int cell) => new Vector3(cell.x * Cell, 0f, -cell.y * Cell);

    static bool IsFloor(Vector2Int c) =>
        c.y >= 0 && c.y < Map.Length && c.x >= 0 && c.x < Map[c.y].Length && Map[c.y][c.x] != '#';

    static Vector3 WallDirection(Vector2Int cell)
    {
        var d = Dirs.First(dir => !IsFloor(cell + dir));
        return (World(cell + d) - World(cell)).normalized;
    }

    static Vector2Int Find(char ch)
    {
        for (int y = 0; y < Map.Length; y++)
        {
            int x = Map[y].IndexOf(ch);
            if (x >= 0) return new Vector2Int(x, y);
        }
        throw new System.ArgumentException("地圖裡沒有 " + ch);
    }

    // 不穿過門的連通區域（用來判斷電子鎖哪一側是內側）
    static HashSet<Vector2Int> FloodFrom(Vector2Int start)
    {
        var seen = new HashSet<Vector2Int> { start };
        var queue = new Queue<Vector2Int>(seen);
        while (queue.Count > 0)
        {
            var c = queue.Dequeue();
            foreach (var d in Dirs)
            {
                var n = c + d;
                if (!IsFloor(n) || "DE".IndexOf(Map[n.y][n.x]) >= 0 || !seen.Add(n)) continue;
                queue.Enqueue(n);
            }
        }
        return seen;
    }

    // ---- 物件工具 ----

    static GameObject Box(string name, Transform parent, Vector3 localPos, Vector3 size, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = size;
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        return go;
    }

    static Transform Group(string name, Transform parent)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        return t;
    }

    static Transform Child(Transform parent, string name, Vector3 localPos)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.localPosition = localPos;
        return t;
    }

    // 內建字型材質不做深度測試會穿牆，改用 Abyss/WorldText
    static Material WorldTextMat(Font font)
    {
        string path = $"{MaterialDir}/WorldText.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!mat)
        {
            mat = new Material(Shader.Find("Abyss/WorldText"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.mainTexture = font.material.mainTexture;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material Mat(string name, Color color)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prototype")) AssetDatabase.CreateFolder("Assets", "Prototype");
        if (!AssetDatabase.IsValidFolder(MaterialDir)) AssetDatabase.CreateFolder("Assets/Prototype", "Materials");
        string path = $"{MaterialDir}/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!mat)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Smoothness", 0.2f);
        EditorUtility.SetDirty(mat);
        return mat;
    }
}
