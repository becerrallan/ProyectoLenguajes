using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class CompleteCourseSetup
{
    private const string TilemapSpritePath = "Assets/Sprites/TileMap/tilemap_packed.png";
    private const string ObstaclePrefabPath = "Assets/Prefabs/Obstaculo.prefab";
    private const string CollectiblePrefabPath = "Assets/Prefabs/Coleccionable.prefab";

    [MenuItem("Tools/Completar Proyecto (Sesiones 3-6)")]
    public static void Execute()
    {
        Debug.Log("<color=cyan>[CompleteCourseSetup] Iniciando configuración completa del proyecto...</color>");

        EnsureTag("Obstacle");

        var activeScene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity", OpenSceneMode.Single);

        AssetDatabase.ImportAsset("Assets/Audio/bgm_pradera.wav", ImportAssetOptions.ForceUpdate);
        AssetDatabase.ImportAsset("Assets/Audio/jump.wav", ImportAssetOptions.ForceUpdate);
        AssetDatabase.ImportAsset("Assets/Audio/collect_coin.wav", ImportAssetOptions.ForceUpdate);
        AssetDatabase.ImportAsset("Assets/Audio/crash_obstacle.wav", ImportAssetOptions.ForceUpdate);

        AudioClip bgmClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/bgm_pradera.wav");
        AudioClip jumpClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/jump.wav");
        AudioClip collectClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/collect_coin.wav");
        AudioClip crashClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/crash_obstacle.wav");

        Dictionary<string, Sprite> sprites = LoadSprites(TilemapSpritePath);
        if (!sprites.TryGetValue("tilemap_packed_68", out Sprite spikeSprite) ||
            !sprites.TryGetValue("tilemap_packed_65", out Sprite turretSprite) ||
            !sprites.TryGetValue("tilemap_packed_151", out Sprite coinSprite) ||
            !sprites.TryGetValue("tilemap_packed_67", out Sprite gemSprite) ||
            !sprites.TryGetValue("tilemap_packed_27", out Sprite keySprite))
        {
            Debug.LogError("[CompleteCourseSetup] No se encontraron los sprites esperados en " + TilemapSpritePath);
            return;
        }

        // Remove unreferenced duplicate prefabs in Assets/Prefacts if present
        if (AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefacts/CactusDano.prefab") != null)
            AssetDatabase.DeleteAsset("Assets/Prefacts/CactusDano.prefab");
        if (AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefacts/HongoCurativo.prefab") != null)
            AssetDatabase.DeleteAsset("Assets/Prefacts/HongoCurativo.prefab");
        if (AssetDatabase.IsValidFolder("Assets/Prefacts") && Directory.GetFiles("Assets/Prefacts").Length == 0)
            AssetDatabase.DeleteAsset("Assets/Prefacts");

        SetupPlayerAnimations();
        SetupPlayer(jumpClip, crashClip);

        GameObject obstaclePrefab = BuildObstaclePrefab(spikeSprite);
        GameObject collectiblePrefab = BuildCollectiblePrefab(coinSprite, collectClip);

        PlaceObstacles(obstaclePrefab, turretSprite);
        PlaceCollectibles(collectiblePrefab, coinSprite, gemSprite, keySprite, collectClip);

        SetupMusicManager(bgmClip);
        SetupUIAndGameManager();

        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("<color=green>[CompleteCourseSetup] ¡Proyecto completado y guardado con éxito!</color>");
    }

    private static void EnsureTag(string tagName)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (assets == null || assets.Length == 0) return;

        SerializedObject tagManager = new SerializedObject(assets[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == tagName)
            {
                return;
            }
        }

        tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
        tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tagName;
        tagManager.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
    }

    private static Dictionary<string, Sprite> LoadSprites(string path)
    {
        var map = new Dictionary<string, Sprite>();
        foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (obj is Sprite sp)
            {
                map[sp.name] = sp;
            }
        }
        return map;
    }

    private static void SetupPlayerAnimations()
    {
        Sprite standSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Poses/player_stand.png");
        Sprite idleSp = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Poses/player_idle.png");
        if (standSp == null) return;

        string idleClipPath = "Assets/Animation/Idle.anim";
        AnimationClip idleClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(idleClipPath);
        if (idleClip == null)
        {
            idleClip = new AnimationClip { name = "Idle" };
            AssetDatabase.CreateAsset(idleClip, idleClipPath);
        }

        EditorCurveBinding spriteBinding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer),
            path = "",
            propertyName = "m_Sprite"
        };

        ObjectReferenceKeyframe[] keyframes = idleSp != null
            ? new[]
            {
                new ObjectReferenceKeyframe { time = 0f, value = standSp },
                new ObjectReferenceKeyframe { time = 0.4f, value = idleSp },
                new ObjectReferenceKeyframe { time = 0.8f, value = standSp }
            }
            : new[]
            {
                new ObjectReferenceKeyframe { time = 0f, value = standSp }
            };

        AnimationUtility.SetObjectReferenceCurve(idleClip, spriteBinding, keyframes);
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(idleClip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(idleClip, settings);
        EditorUtility.SetDirty(idleClip);

        AnimationClip runClip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animation/Run.anim");
        AnimationClip jumpClip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animation/Jump.anim");

        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Animation/PlayerAnimation.controller");
        if (controller == null || runClip == null || jumpClip == null) return;

        controller.parameters = new AnimatorControllerParameter[0];
        controller.AddParameter("isJumping", AnimatorControllerParameterType.Bool);
        controller.AddParameter("isRunning", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        foreach (ChildAnimatorState child in sm.states)
        {
            sm.RemoveState(child.state);
        }

        AnimatorState idleState = sm.AddState("Idle", new Vector3(260, 120, 0));
        idleState.motion = idleClip;
        sm.defaultState = idleState;

        AnimatorState runState = sm.AddState("Run", new Vector3(520, 120, 0));
        runState.motion = runClip;

        AnimatorState jumpState = sm.AddState("Jump", new Vector3(390, 10, 0));
        jumpState.motion = jumpClip;

        AddInstantTransition(idleState, runState, ("isRunning", true), ("isJumping", false));
        AddInstantTransition(runState, idleState, ("isRunning", false), ("isJumping", false));

        AddInstantTransition(idleState, jumpState, ("isJumping", true));
        AddInstantTransition(runState, jumpState, ("isJumping", true));

        AddInstantTransition(jumpState, idleState, ("isJumping", false), ("isRunning", false));
        AddInstantTransition(jumpState, runState, ("isJumping", false), ("isRunning", true));

        EditorUtility.SetDirty(controller);
    }

    private static void AddInstantTransition(AnimatorState from, AnimatorState to, params (string param, bool value)[] conditions)
    {
        AnimatorStateTransition t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration = 0f;
        t.exitTime = 0f;
        foreach (var c in conditions)
        {
            t.AddCondition(c.value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, c.param);
        }
    }

    private static void SetupPlayer(AudioClip jumpClip, AudioClip crashClip)
    {
        GameObject player = GameObject.Find("Player");
        if (player == null) return;

        player.tag = "Player";

        Transform gc = player.transform.Find("GroundCheck");
        if (gc == null)
        {
            GameObject gcObj = new GameObject("GroundCheck");
            gcObj.transform.SetParent(player.transform, false);
            gc = gcObj.transform;
        }
        gc.localPosition = new Vector3(0f, -0.5f, 0f);

        AudioSource audio = player.GetComponent<AudioSource>();
        if (audio == null) audio = player.AddComponent<AudioSource>();
        audio.playOnAwake = false;
        audio.loop = false;

        PlayerMovement pm = player.GetComponent<PlayerMovement>();
        if (pm == null) pm = player.AddComponent<PlayerMovement>();
        pm.groundCheck = gc;
        pm.groundCheckRadius = 0.15f;
        pm.audioSource = audio;
        pm.jumpSound = jumpClip;

        int groundLayerIdx = LayerMask.NameToLayer("Ground");
        if (groundLayerIdx >= 0)
        {
            pm.groundLayer = 1 << groundLayerIdx;
        }

        PlayerCollision pc = player.GetComponent<PlayerCollision>();
        if (pc == null) pc = player.AddComponent<PlayerCollision>();
        pc.crashSound = crashClip;

        EditorUtility.SetDirty(player);
    }

    private static GameObject BuildObstaclePrefab(Sprite spikeSprite)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        GameObject root = new GameObject("Obstaculo");
        root.tag = "Obstacle";

        SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
        sr.sprite = spikeSprite;
        sr.sortingOrder = 4;

        BoxCollider2D col = root.AddComponent<BoxCollider2D>();
        col.isTrigger = false; // Sólido para OnCollisionEnter2D (Sesión 4)
        col.size = new Vector2(0.82f, 0.45f);
        col.offset = new Vector2(0f, -0.25f);

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, ObstaclePrefabPath);
        Object.DestroyImmediate(root);
        return saved;
    }

    private static GameObject BuildCollectiblePrefab(Sprite coinSprite, AudioClip collectClip)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        GameObject root = new GameObject("Coleccionable");

        SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
        sr.sprite = coinSprite;
        sr.sortingOrder = 4;

        CircleCollider2D col = root.AddComponent<CircleCollider2D>();
        col.isTrigger = true; // Trigger para OnTriggerEnter2D (Sesión 5)
        col.radius = 0.35f;

        Collectible collectible = root.AddComponent<Collectible>();
        collectible.points = 10;
        collectible.collectSound = collectClip;
        collectible.soundVolume = 0.85f;

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, CollectiblePrefabPath);
        Object.DestroyImmediate(root);
        return saved;
    }

    private static void PlaceObstacles(GameObject obstaclePrefab, Sprite turretSprite)
    {
        GameObject container = GameObject.Find("Obstaculos");
        if (container != null) Object.DestroyImmediate(container);
        container = new GameObject("Obstaculos");

        // Obstáculo 1: Picos (prefab base)
        GameObject obs1 = (GameObject)PrefabUtility.InstantiatePrefab(obstaclePrefab, container.transform);
        obs1.name = "Obstaculo_Picos";
        obs1.transform.position = new Vector3(7.5f, -1.5f, 0f);

        // Obstáculo 2: Mismo Prefab con sprite distinto (reto de cierre Sesión 4)
        GameObject obs2 = (GameObject)PrefabUtility.InstantiatePrefab(obstaclePrefab, container.transform);
        obs2.name = "Obstaculo_Torre";
        obs2.transform.position = new Vector3(11.5f, -1.5f, 0f);
        SpriteRenderer sr2 = obs2.GetComponent<SpriteRenderer>();
        if (sr2 != null) sr2.sprite = turretSprite;
        BoxCollider2D col2 = obs2.GetComponent<BoxCollider2D>();
        if (col2 != null)
        {
            col2.size = new Vector2(0.84f, 0.84f);
            col2.offset = Vector2.zero;
        }
    }

    private static void PlaceCollectibles(
        GameObject collectiblePrefab,
        Sprite coinSprite,
        Sprite gemSprite,
        Sprite keySprite,
        AudioClip collectClip)
    {
        GameObject container = GameObject.Find("Coleccionables");
        if (container != null) Object.DestroyImmediate(container);
        container = new GameObject("Coleccionables");

        var items = new (string name, Vector3 pos, Sprite sprite, int points)[]
        {
            ("Moneda_1", new Vector3(-12.5f, -0.4f, 0f), coinSprite, 10),
            ("Moneda_2", new Vector3(-3.0f, -2.4f, 0f), coinSprite, 10),
            ("Moneda_3", new Vector3(1.0f, 0.6f, 0f), coinSprite, 10),
            ("Moneda_4", new Vector3(5.5f, -1.4f, 0f), coinSprite, 10),
            ("Diamante_1", new Vector3(7.5f, -0.1f, 0f), gemSprite, 25),
            ("Diamante_2", new Vector3(-6.5f, 3.6f, 0f), gemSprite, 25),
            ("Llave_Bonus", new Vector3(12.8f, -1.4f, 0f), keySprite, 50)
        };

        foreach (var item in items)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(collectiblePrefab, container.transform);
            go.name = item.name;
            go.transform.position = item.pos;

            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sprite = item.sprite;

            Collectible c = go.GetComponent<Collectible>();
            if (c != null)
            {
                c.points = item.points;
                c.collectSound = collectClip;
            }
        }
    }

    private static void SetupMusicManager(AudioClip bgmClip)
    {
        GameObject musicObj = GameObject.Find("MusicManager");
        if (musicObj == null)
        {
            musicObj = new GameObject("MusicManager");
        }

        AudioSource src = musicObj.GetComponent<AudioSource>();
        if (src == null) src = musicObj.AddComponent<AudioSource>();
        src.clip = bgmClip;
        src.loop = true;
        src.playOnAwake = true;
        src.volume = 0.35f;

        EditorUtility.SetDirty(musicObj);
    }

    private static void SetupUIAndGameManager()
    {
        GameObject canvasObj = GameObject.Find("Canvas_Vida");
        if (canvasObj == null) return;

        // 1. ScoreText (TMP)
        Transform scoreTrans = canvasObj.transform.Find("ScoreText");
        GameObject scoreObj;
        if (scoreTrans == null)
        {
            scoreObj = new GameObject("ScoreText");
            scoreObj.transform.SetParent(canvasObj.transform, false);
        }
        else
        {
            scoreObj = scoreTrans.gameObject;
        }

        RectTransform scoreRect = scoreObj.GetComponent<RectTransform>();
        if (scoreRect == null) scoreRect = scoreObj.AddComponent<RectTransform>();
        scoreRect.anchorMin = new Vector2(1f, 1f);
        scoreRect.anchorMax = new Vector2(1f, 1f);
        scoreRect.pivot = new Vector2(1f, 1f);
        scoreRect.anchoredPosition = new Vector2(-28f, -24f);
        scoreRect.sizeDelta = new Vector2(340f, 56f);

        TextMeshProUGUI scoreTmp = scoreObj.GetComponent<TextMeshProUGUI>();
        if (scoreTmp == null) scoreTmp = scoreObj.AddComponent<TextMeshProUGUI>();
        scoreTmp.text = "Puntaje: 0";
        scoreTmp.fontSize = 36f;
        scoreTmp.fontStyle = FontStyles.Bold;
        scoreTmp.alignment = TextAlignmentOptions.Right;
        scoreTmp.color = Color.white;

        // 2. GameManager
        GameObject gmObj = GameObject.Find("GameManager");
        if (gmObj == null)
        {
            gmObj = new GameObject("GameManager");
        }
        GameManager gm = gmObj.GetComponent<GameManager>();
        if (gm == null) gm = gmObj.AddComponent<GameManager>();

        // 3. GameOver Panel + Title + Reiniciar Button
        Transform goTrans = canvasObj.transform.Find("GameOver");
        GameObject goPanel;
        if (goTrans == null)
        {
            goPanel = new GameObject("GameOver");
            goPanel.transform.SetParent(canvasObj.transform, false);
        }
        else
        {
            goPanel = goTrans.gameObject;
        }
        goPanel.transform.SetAsLastSibling();

        RectTransform panelRect = goPanel.GetComponent<RectTransform>();
        if (panelRect == null) panelRect = goPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = Vector2.zero;

        Image panelImg = goPanel.GetComponent<Image>();
        if (panelImg == null) panelImg = goPanel.AddComponent<Image>();
        panelImg.color = new Color(0.05f, 0.07f, 0.12f, 0.82f);

        // Title
        Transform titleTrans = goPanel.transform.Find("Titulo_GameOver");
        GameObject titleObj = titleTrans != null ? titleTrans.gameObject : new GameObject("Titulo_GameOver");
        if (titleTrans == null) titleObj.transform.SetParent(goPanel.transform, false);

        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        if (titleRect == null) titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.5f);
        titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.pivot = new Vector2(0.5f, 0.5f);
        titleRect.anchoredPosition = new Vector2(0f, 65f);
        titleRect.sizeDelta = new Vector2(600f, 100f);

        TextMeshProUGUI titleTmp = titleObj.GetComponent<TextMeshProUGUI>();
        if (titleTmp == null) titleTmp = titleObj.AddComponent<TextMeshProUGUI>();
        titleTmp.text = "GAME OVER";
        titleTmp.fontSize = 72f;
        titleTmp.fontStyle = FontStyles.Bold;
        titleTmp.alignment = TextAlignmentOptions.Center;
        titleTmp.color = new Color(1f, 0.35f, 0.35f, 1f);

        // Restart Button
        Transform btnTrans = goPanel.transform.Find("Btn_Reiniciar");
        GameObject btnObj = btnTrans != null ? btnTrans.gameObject : new GameObject("Btn_Reiniciar");
        if (btnTrans == null) btnObj.transform.SetParent(goPanel.transform, false);

        RectTransform btnRect = btnObj.GetComponent<RectTransform>();
        if (btnRect == null) btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.pivot = new Vector2(0.5f, 0.5f);
        btnRect.anchoredPosition = new Vector2(0f, -45f);
        btnRect.sizeDelta = new Vector2(260f, 68f);

        Image btnImg = btnObj.GetComponent<Image>();
        if (btnImg == null) btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.20f, 0.68f, 0.38f, 1f);

        Button btn = btnObj.GetComponent<Button>();
        if (btn == null) btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImg;

        Transform btnTextTrans = btnObj.transform.Find("Text (TMP)");
        GameObject btnTextObj = btnTextTrans != null ? btnTextTrans.gameObject : new GameObject("Text (TMP)");
        if (btnTextTrans == null) btnTextObj.transform.SetParent(btnObj.transform, false);

        RectTransform btRect = btnTextObj.GetComponent<RectTransform>();
        if (btRect == null) btRect = btnTextObj.AddComponent<RectTransform>();
        btRect.anchorMin = Vector2.zero;
        btRect.anchorMax = Vector2.one;
        btRect.anchoredPosition = Vector2.zero;
        btRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI btTmp = btnTextObj.GetComponent<TextMeshProUGUI>();
        if (btTmp == null) btTmp = btnTextObj.AddComponent<TextMeshProUGUI>();
        btTmp.text = "Reiniciar";
        btTmp.fontSize = 32f;
        btTmp.fontStyle = FontStyles.Bold;
        btTmp.alignment = TextAlignmentOptions.Center;
        btTmp.color = Color.white;

        // Clear and wire persistent OnClick listener -> GameManager.RestartGame()
        while (btn.onClick.GetPersistentEventCount() > 0)
        {
            UnityEventTools.RemovePersistentListener(btn.onClick, 0);
        }
        UnityEventTools.AddVoidPersistentListener(btn.onClick, new UnityAction(gm.RestartGame));

        // Wire GameManager fields and disable GameOver panel by default
        gm.gameOverPanel = goPanel;
        gm.scoreText = scoreTmp;
        goPanel.SetActive(false);

        // Ensure EventSystem exists for UI Button clicks
        if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        EditorUtility.SetDirty(canvasObj);
        EditorUtility.SetDirty(gmObj);
    }
}
