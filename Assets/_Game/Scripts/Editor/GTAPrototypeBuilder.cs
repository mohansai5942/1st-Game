using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class GTAPrototypeBuilder
{
    const string Root = "Assets/_Game";

    [MenuItem("Mohan Game/Build GTA-Style Prototype")]
    public static void Build()
    {
        // Stable generation makes Git/QA comparisons predictable.
        Random.InitState(20261003);
        EnsureFolders();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateEnvironment();
        GameObject player = CreatePlayer();
        CreateCamera(player.transform);
        CreateCars();
        CreateNPCs();
        CreateLighting();
        CreatePerformanceSystems();

        string scenePath = Root + "/Scenes/GTAPrototype.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeGameObject = player;
        Debug.Log("Mohan GTA-style prototype created: " + scenePath);
        if (!Application.isBatchMode)
        {
            EditorUtility.DisplayDialog("Mohan GTA Prototype",
                "Prototype created. Open GTAPrototype.unity and press Play. Controls: WASD, Shift, Space, Mouse.",
                "OK");
        }
    }

    static void EnsureFolders()
    {
        string[] folders =
        {
            Root, Root + "/Scenes", Root + "/Scripts", Root + "/Scripts/Runtime",
            Root + "/Scripts/Editor", Root + "/Art", Root + "/Prefabs", Root + "/Materials"
        };

        foreach (string f in folders)
        {
            if (!AssetDatabase.IsValidFolder(f))
            {
                string parent = Path.GetDirectoryName(f).Replace("\\", "/");
                string name = Path.GetFileName(f);
                AssetDatabase.CreateFolder(parent, name);
            }
        }
    }

    static GameObject CreatePlayer()
    {
        GameObject root = new GameObject("Player");
        root.transform.position = new Vector3(0f, 1.1f, -8f);

        CharacterController cc = root.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.35f;
        cc.center = new Vector3(0f, 0.9f, 0f);

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        body.transform.SetParent(root.transform);
        body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
        body.transform.localScale = new Vector3(0.65f, 1f, 0.65f);
        Object.DestroyImmediate(body.GetComponent<Collider>());
        body.GetComponent<Renderer>().sharedMaterial = MakeMaterial("PlayerMat", new Color(0.08f, 0.35f, 0.85f));

        root.AddComponent<ThirdPersonController>();
        return root;
    }

    static void CreateCamera(Transform target)
    {
        GameObject cam = new GameObject("Main Camera");
        cam.tag = "MainCamera";
        cam.AddComponent<Camera>().fieldOfView = 62f;
        cam.AddComponent<AudioListener>();
        FollowCamera follow = cam.AddComponent<FollowCamera>();
        follow.target = target;
        cam.transform.position = target.position + follow.offset;
        target.GetComponent<ThirdPersonController>().cameraTransform = cam.transform;
    }

    static void CreateEnvironment()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.position = new Vector3(0f, -0.5f, 0f);
        ground.transform.localScale = new Vector3(120f, 1f, 120f);
        ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial("GroundMat", new Color(0.18f, 0.22f, 0.18f));
        StaticEditorFlags flags = StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic;
        GameObjectUtility.SetStaticEditorFlags(ground, flags);

        for (int i = -4; i <= 4; i++)
        {
            CreateRoad(new Vector3(i * 15f, 0f, 0f), new Vector3(8f, 0.08f, 120f));
            CreateRoad(new Vector3(0f, 0.01f, i * 15f), new Vector3(120f, 0.08f, 8f));
        }

        for (int x = -2; x <= 2; x++)
        {
            for (int z = -2; z <= 2; z++)
            {
                if (x == 0 && z == 0) continue;
                float h = Random.Range(5f, 14f);
                GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
                b.name = "Building";
                b.transform.position = new Vector3(x * 30f + Random.Range(-5f, 5f), h / 2f, z * 30f + Random.Range(-5f, 5f));
                b.transform.localScale = new Vector3(Random.Range(10f, 17f), h, Random.Range(10f, 17f));
                b.GetComponent<Renderer>().sharedMaterial = MakeMaterial("BuildingMat", new Color(Random.Range(.25f,.45f), Random.Range(.25f,.45f), Random.Range(.28f,.5f)));
                GameObjectUtility.SetStaticEditorFlags(b, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
            }
        }

        for (int i = 0; i < 35; i++)
        {
            float x = Random.Range(-52f, 52f);
            float z = Random.Range(-52f, 52f);
            if (Mathf.Abs(x) < 8f || Mathf.Abs(z) < 8f) continue;
            GameObject prop = GameObject.CreatePrimitive(Random.value > .5f ? PrimitiveType.Cylinder : PrimitiveType.Cube);
            prop.name = "StreetProp";
            prop.transform.position = new Vector3(x, Random.Range(.4f, 1.2f), z);
            prop.transform.localScale = new Vector3(Random.Range(.5f, 1.5f), Random.Range(.8f, 2f), Random.Range(.5f, 1.5f));
            prop.GetComponent<Renderer>().sharedMaterial = MakeMaterial("PropMat", new Color(.35f,.3f,.22f));
            GameObjectUtility.SetStaticEditorFlags(prop, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
        }
    }

    static void CreateRoad(Vector3 pos, Vector3 scale)
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "Road";
        road.transform.position = pos;
        road.transform.localScale = scale;
        road.GetComponent<Renderer>().sharedMaterial = MakeMaterial("RoadMat", new Color(.055f,.06f,.065f));
        GameObjectUtility.SetStaticEditorFlags(road, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
    }

    static void CreateCars()
    {
        Vector3[] positions =
        {
            new Vector3(8f, .7f, 8f), new Vector3(-8f, .7f, -22f),
            new Vector3(22f, .7f, -8f), new Vector3(-22f, .7f, 8f)
        };

        foreach (Vector3 pos in positions)
        {
            GameObject car = new GameObject("Car");
            car.transform.position = pos;

            BoxCollider bodyCollider = car.AddComponent<BoxCollider>();
            bodyCollider.center = new Vector3(0f, .45f, 0f);
            bodyCollider.size = new Vector3(1.8f, .9f, 3.8f);

            Rigidbody rb = car.AddComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            car.AddComponent<SimpleCarController>();

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "CarBody";
            body.transform.SetParent(car.transform);
            body.transform.localPosition = new Vector3(0f, .55f, 0f);
            body.transform.localScale = new Vector3(1.8f, .7f, 3.8f);
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.GetComponent<Renderer>().sharedMaterial = MakeMaterial("CarMat", new Color(Random.Range(.1f,.8f), Random.Range(.1f,.8f), Random.Range(.1f,.8f)));

            GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Cabin";
            roof.transform.SetParent(car.transform);
            roof.transform.localPosition = new Vector3(0f, 1f, -.1f);
            roof.transform.localScale = new Vector3(1.45f, .55f, 1.65f);
            Object.DestroyImmediate(roof.GetComponent<Collider>());
            roof.GetComponent<Renderer>().sharedMaterial = MakeMaterial("GlassMat", new Color(.08f,.12f,.16f));
        }
    }

    static void CreateNPCs()
    {
        for (int i = 0; i < 10; i++)
        {
            GameObject npc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            npc.name = "NPC";
            npc.transform.position = new Vector3(Random.Range(-45f,45f), 1f, Random.Range(-45f,45f));
            npc.transform.localScale = new Vector3(.55f, 1f, .55f);
            npc.GetComponent<Renderer>().sharedMaterial = MakeMaterial("NPCMat", new Color(Random.Range(.2f,.8f), Random.Range(.2f,.8f), Random.Range(.2f,.8f)));
            Object.DestroyImmediate(npc.GetComponent<Collider>());
            npc.AddComponent<NPCWanderer>();
        }
    }

    static void CreatePerformanceSystems()
    {
        GameObject systems = new GameObject("GameSystems");
        systems.AddComponent<PerformanceBootstrap>();
        systems.AddComponent<GameBootstrap>();
    }

    static void CreateLighting()
    {
        GameObject lightObject = new GameObject("Sun");
        Light sun = lightObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.0f;
        sun.shadows = LightShadows.Soft;
        sun.shadowCustomResolution = LightShadowResolution.Low;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        RenderSettings.ambientIntensity = .65f;
        RenderSettings.ambientLight = new Color(.45f,.48f,.55f);
    }

    static Material MakeMaterial(string name, Color color)
    {
        string path = Root + "/Materials/" + name + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.name = name;
        mat.color = color;
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }
}
