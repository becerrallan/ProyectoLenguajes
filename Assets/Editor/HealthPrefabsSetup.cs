using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
public static class HealthPrefabsSetup
{
    private const string TilemapSpritePath = "Assets/Sprites/TileMap/tilemap_packed.png";
    private const string HongoPrefabPath = "Assets/Prefabs/HongoCurativo.prefab";
    private const string CactusPrefabPath = "Assets/Prefabs/CactusDano.prefab";
    private const string HealSoundPath = "Assets/Audio/heal_mushroom.wav";
    private const string HurtSoundPath = "Assets/Audio/hurt_cactus.wav";

    static HealthPrefabsSetup()
    {
        EditorApplication.delayCall += RunIfNeeded;
    }

    private static void RunIfNeeded()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (File.Exists(HongoPrefabPath) && File.Exists(CactusPrefabPath)) return;

        Execute();
    }

    [MenuItem("Tools/Configurar Prefabs de Vida (Hongo y Cactus)")]
    public static void Execute()
    {
        Dictionary<string, Sprite> sprites = LoadSprites(TilemapSpritePath);
        if (!sprites.TryGetValue("tilemap_packed_128", out Sprite hongoSprite) ||
            !sprites.TryGetValue("tilemap_packed_127", out Sprite cactusSprite) ||
            !sprites.TryGetValue("tilemap_packed_44", out Sprite fullHeartSprite) ||
            !sprites.TryGetValue("tilemap_packed_46", out Sprite emptyHeartSprite))
        {
            Debug.LogError("[HealthPrefabsSetup] No se encontraron los sprites esperados en " + TilemapSpritePath);
            return;
        }

        EnsureFolder("Assets/Prefabs");
        EnsureFolder("Assets/Animation");

        AudioClip healClip = AssetDatabase.LoadAssetAtPath<AudioClip>(HealSoundPath);
        AudioClip hurtClip = AssetDatabase.LoadAssetAtPath<AudioClip>(HurtSoundPath);

        AnimatorController hongoController = CreatePulseController(
            "Assets/Animation/HongoCurativo_Idle.anim",
            "Assets/Animation/HongoCurativo.controller",
            "HongoIdle",
            floatAmplitude: 0.08f,
            scaleMin: 0.94f,
            scaleMax: 1.08f,
            duration: 1.0f
        );

        AnimatorController cactusController = CreatePulseController(
            "Assets/Animation/CactusDano_Idle.anim",
            "Assets/Animation/CactusDano.controller",
            "CactusIdle",
            floatAmplitude: 0.0f,
            scaleMin: 0.97f,
            scaleMax: 1.04f,
            duration: 0.9f
        );

        GameObject hongoPrefab = BuildHealthPrefab(
            HongoPrefabPath,
            "HongoCurativo",
            hongoSprite,
            hongoController,
            heartChange: 1,
            destroyOnTouch: true,
            useCircleCollider: true,
            colliderSize: new Vector2(0.84f, 0.84f),
            sound: healClip
        );

        GameObject cactusPrefab = BuildHealthPrefab(
            CactusPrefabPath,
            "CactusDano",
            cactusSprite,
            cactusController,
            heartChange: -1,
            destroyOnTouch: false,
            useCircleCollider: false,
            colliderSize: new Vector2(0.68f, 0.86f),
            sound: hurtClip
        );

        SetupScene(hongoPrefab, cactusPrefab, fullHeartSprite, emptyHeartSprite);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("<color=green>[HealthPrefabsSetup] Prefabs HongoCurativo y CactusDano + HUD de 4 corazones listos.</color>");
    }

    private static Dictionary<string, Sprite> LoadSprites(string assetPath)
    {
        var map = new Dictionary<string, Sprite>();
        foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(assetPath))
        {
            if (obj is Sprite sprite)
            {
                map[sprite.name] = sprite;
            }
        }
        return map;
    }

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            Directory.CreateDirectory(path);
            AssetDatabase.Refresh();
        }
    }

    private static AnimatorController CreatePulseController(
        string clipPath,
        string controllerPath,
        string stateName,
        float floatAmplitude,
        float scaleMin,
        float scaleMax,
        float duration)
    {
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
        if (clip == null)
        {
            clip = new AnimationClip { name = stateName };
            AssetDatabase.CreateAsset(clip, clipPath);
        }

        clip.ClearCurves();
        float half = duration * 0.5f;

        if (floatAmplitude > 0f)
        {
            AnimationCurve posY = new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(half, floatAmplitude),
                new Keyframe(duration, 0f)
            );
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(string.Empty, typeof(Transform), "m_LocalPosition.y"), posY);
        }

        AnimationCurve scaleX = new AnimationCurve(
            new Keyframe(0f, 1f),
            new Keyframe(half, scaleMax),
            new Keyframe(duration, 1f)
        );
        AnimationCurve scaleY = new AnimationCurve(
            new Keyframe(0f, 1f),
            new Keyframe(half, scaleMin),
            new Keyframe(duration, 1f)
        );

        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(string.Empty, typeof(Transform), "m_LocalScale.x"), scaleX);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(string.Empty, typeof(Transform), "m_LocalScale.y"), scaleY);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        EditorUtility.SetDirty(clip);

        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        }

        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        if (sm.states.Length == 0)
        {
            AnimatorState state = sm.AddState(stateName);
            state.motion = clip;
            sm.defaultState = state;
        }
        else
        {
            sm.states[0].state.motion = clip;
        }
        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static GameObject BuildHealthPrefab(
        string prefabPath,
        string rootName,
        Sprite sprite,
        AnimatorController controller,
        int heartChange,
        bool destroyOnTouch,
        bool useCircleCollider,
        Vector2 colliderSize,
        AudioClip sound)
    {
        GameObject root = new GameObject(rootName);

        if (useCircleCollider)
        {
            CircleCollider2D col = root.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = colliderSize.x * 0.5f;
        }
        else
        {
            BoxCollider2D col = root.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = colliderSize;
        }

        HealthModifier modifier = root.AddComponent<HealthModifier>();
        modifier.heartChange = heartChange;
        modifier.destroyOnTouch = destroyOnTouch;
        modifier.touchSound = sound;
        modifier.soundVolume = 0.85f;

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(root.transform, false);

        SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        Animator animator = visual.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;

        GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        Object.DestroyImmediate(root);
        return savedPrefab;
    }

    private static void SetupScene(
        GameObject hongoPrefab,
        GameObject cactusPrefab,
        Sprite fullHeartSprite,
        Sprite emptyHeartSprite)
    {
        var activeScene = EditorSceneManager.GetActiveScene();
        if (!activeScene.isLoaded || activeScene.name != "SampleScene")
        {
            activeScene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        }

        GameObject playerObj = GameObject.Find("Player");
        PlayerHealth playerHealth = null;
        if (playerObj != null)
        {
            playerObj.tag = "Player";
            playerHealth = playerObj.GetComponent<PlayerHealth>();
            if (playerHealth == null) playerHealth = playerObj.AddComponent<PlayerHealth>();
            playerHealth.maxHearts = 4;
            playerHealth.currentHearts = 4;
            EditorUtility.SetDirty(playerObj);
        }

        SetupHeartsCanvas(playerHealth, fullHeartSprite, emptyHeartSprite);
        EnsureSceneInstance(cactusPrefab, "CactusDano", new Vector3(-8.0f, -0.5f, 0f));
        EnsureSceneInstance(hongoPrefab, "HongoCurativo", new Vector3(-6.5f, -0.5f, 0f));

        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);
    }

    private static void SetupHeartsCanvas(PlayerHealth playerHealth, Sprite fullHeart, Sprite emptyHeart)
    {
        GameObject canvasObj = GameObject.Find("Canvas_Vida");
        if (canvasObj == null)
        {
            canvasObj = new GameObject("Canvas_Vida");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            canvasObj.AddComponent<GraphicRaycaster>();
        }

        Transform panelTrans = canvasObj.transform.Find("Panel_Corazones");
        GameObject panelObj;
        if (panelTrans == null)
        {
            panelObj = new GameObject("Panel_Corazones");
            panelObj.transform.SetParent(canvasObj.transform, false);

            RectTransform rect = panelObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(24f, -24f);
            rect.sizeDelta = new Vector2(240f, 52f);

            HorizontalLayoutGroup layout = panelObj.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10f;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
        }
        else
        {
            panelObj = panelTrans.gameObject;
        }

        Image[] images = new Image[4];
        for (int i = 0; i < 4; i++)
        {
            string heartName = "Corazon_" + (i + 1);
            Transform existing = panelObj.transform.Find(heartName);
            GameObject heartObj = existing != null ? existing.gameObject : new GameObject(heartName);
            if (existing == null)
            {
                heartObj.transform.SetParent(panelObj.transform, false);
                RectTransform r = heartObj.AddComponent<RectTransform>();
                r.sizeDelta = new Vector2(48f, 48f);
            }

            Image img = heartObj.GetComponent<Image>();
            if (img == null) img = heartObj.AddComponent<Image>();
            img.sprite = fullHeart;
            img.preserveAspect = true;
            images[i] = img;
        }

        HeartsHUD hud = canvasObj.GetComponent<HeartsHUD>();
        if (hud == null) hud = canvasObj.AddComponent<HeartsHUD>();
        hud.playerHealth = playerHealth;
        hud.fullHeartSprite = fullHeart;
        hud.emptyHeartSprite = emptyHeart;
        hud.heartImages = images;
        EditorUtility.SetDirty(canvasObj);
    }

    private static void EnsureSceneInstance(GameObject prefab, string instanceName, Vector3 position)
    {
        if (prefab == null || GameObject.Find(instanceName) != null) return;
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.name = instanceName;
        instance.transform.position = position;
    }
}
