#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Unity integration helper: builds a playable Fogbell test scene in one click.
/// Menu: Fogbell > Build Test Scene
///
/// Creates the sea, the player boat (with engine + horn AudioSources),
/// a chain of bell buoys, rocks with 3D wave sources, the game manager and
/// thick fog, then saves it as Assets/Scenes/FogbellTest.unity.
/// Audio clips are left empty: drag the clips from Assets/Audio into the
/// AudioSource / BellBuoy fields once they are recorded.
/// </summary>
public static class FogbellSceneBuilder
{
    const string ScenePath = "Assets/Scenes/FogbellTest.unity";

    static readonly Vector3[] BuoyPositions =
    {
        new Vector3(0, 0, 25), new Vector3(-18, 0, 50), new Vector3(10, 0, 75),
        new Vector3(30, 0, 100), new Vector3(5, 0, 125), new Vector3(-10, 0, 150),
    };

    static readonly Vector3[] RockPositions =
    {
        new Vector3(8, 0, 30), new Vector3(-10, 0, 40), new Vector3(-25, 0, 62),
        new Vector3(0, 0, 62), new Vector3(22, 0, 85), new Vector3(40, 0, 110),
        new Vector3(15, 0, 135), new Vector3(-20, 0, 140),
    };

    [MenuItem("Fogbell/Build Test Scene")]
    public static void BuildTestScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Thick night fog: the player should not be able to see far.
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.06f;
        RenderSettings.fogColor = new Color(0.35f, 0.38f, 0.42f);
        RenderSettings.ambientLight = new Color(0.2f, 0.22f, 0.25f);

        // Sea
        var sea = GameObject.CreatePrimitive(PrimitiveType.Plane);
        sea.name = "Sea";
        sea.transform.position = new Vector3(0, -0.5f, 75);
        sea.transform.localScale = new Vector3(20, 1, 25);

        // Game manager
        var gm = new GameObject("FogbellGame");
        var game = gm.AddComponent<FogbellGame>();
        game.hullHitSource = AddSource(gm, "HullHit", false, false);
        game.winSource = AddSource(gm, "Win", false, false);
        game.loseSource = AddSource(gm, "Lose", false, false);

        // Player boat
        var boat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        boat.name = "PlayerBoat";
        boat.transform.position = Vector3.zero;
        boat.transform.localScale = new Vector3(1.5f, 0.8f, 3f);
        boat.AddComponent<Rigidbody>();
        var controller = boat.AddComponent<BoatController>();
        controller.engineSource = AddSource(boat, "Engine", true, true);
        controller.hornSource = AddSource(boat, "Horn", false, false);

        // Camera + listener ride on the boat
        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.SetParent(boat.transform, false);
            cam.transform.localPosition = new Vector3(0, 2.5f, -3f);
            cam.transform.localRotation = Quaternion.Euler(10, 0, 0);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = RenderSettings.fogColor;
        }

        // Buoys, linked in order. Only the first one starts active.
        BellBuoy previous = null;
        for (int i = 0; i < BuoyPositions.Length; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "BellBuoy_" + (i + 1);
            go.transform.position = BuoyPositions[i];
            go.transform.localScale = new Vector3(0.8f, 1.2f, 0.8f);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            var trigger = go.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 3f;
            go.AddComponent<AudioSource>();
            var buoy = go.AddComponent<BellBuoy>();
            buoy.bellPitch = 0.8f + i * 0.12f; // each buoy has its own pitch
            buoy.isActive = i == 0;
            if (previous != null) previous.nextBuoy = buoy;
            previous = buoy;
        }

        // Rocks with a looping 3D wave sound
        for (int i = 0; i < RockPositions.Length; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Rock_" + (i + 1);
            go.transform.position = RockPositions[i];
            go.transform.localScale = new Vector3(4, 2.5f, 4);
            go.AddComponent<Rock>();
            var waves = go.AddComponent<AudioSource>();
            waves.loop = true;
            waves.playOnAwake = true;
            waves.spatialBlend = 1f;
            waves.minDistance = 2f;
            waves.maxDistance = 30f;
        }

        // Harbour (goal area, foghorn source)
        var harbour = new GameObject("Harbour");
        harbour.transform.position = new Vector3(-10, 0, 165);
        var foghorn = harbour.AddComponent<AudioSource>();
        foghorn.spatialBlend = 1f;
        foghorn.loop = true;
        foghorn.maxDistance = 250f;

        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("Fogbell test scene saved to " + ScenePath);
    }

    static AudioSource AddSource(GameObject owner, string label, bool loop, bool playOnAwake)
    {
        var child = new GameObject(label + "Audio");
        child.transform.SetParent(owner.transform, false);
        var src = child.AddComponent<AudioSource>();
        src.loop = loop;
        src.playOnAwake = playOnAwake;
        return src;
    }
}
#endif
