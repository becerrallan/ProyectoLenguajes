using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

[InitializeOnLoad]
public static class GoalSetup
{
    private const string MetaPrefabPath = "Assets/Prefabs/Meta.prefab";
    private const string WinSoundPath = "Assets/Audio/win_goal.wav";

    static GoalSetup()
    {
        EditorApplication.delayCall += RunIfNeeded;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode || state == PlayModeStateChange.ExitingEditMode)
        {
            RunIfNeeded();
        }
    }

    private static void RunIfNeeded()
    {
        if (EditorApplication.isPlaying) return;

        var activeScene = EditorSceneManager.GetActiveScene();
        if (!activeScene.isLoaded || activeScene.name != "SampleScene") return;

        GameObject metaObj = GameObject.Find("Meta");
        GameObject gmObj = GameObject.Find("GameManager");
        GameManager gm = gmObj != null ? gmObj.GetComponent<GameManager>() : null;

        if (metaObj != null && gm != null && gm.winPanel != null)
        {
            return;
        }

        Execute();
    }

    [MenuItem("Tools/Configurar Meta y Mensaje de Ganador")]
    public static void Execute()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("[GoalSetup] Sal del modo Play primero para guardar la Meta en la escena.");
            return;
        }

        var activeScene = EditorSceneManager.GetActiveScene();
        if (!activeScene.isLoaded || activeScene.name != "SampleScene")
        {
            activeScene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity", OpenSceneMode.Single);
        }

        AssetDatabase.ImportAsset(WinSoundPath, ImportAssetOptions.ForceUpdate);
        AudioClip winClip = AssetDatabase.LoadAssetAtPath<AudioClip>(WinSoundPath);

        GameObject metaPrefab = BuildMetaPrefab(winClip);
        SetupSceneGoalAndUI(metaPrefab, winClip);

        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);
        AssetDatabase.SaveAssets();

        Debug.Log("<color=green>[GoalSetup] ¡Meta y pantalla de Ganador configuradas y guardadas en SampleScene!</color>");
    }

    public static GameObject BuildMetaPrefab(AudioClip winClip)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        GameObject root = new GameObject("Meta");

        BoxCollider2D col = root.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(0.95f, 2.1f);
        col.offset = Vector2.zero;

        GoalFlag goal = root.AddComponent<GoalFlag>();
        goal.winSound = winClip;
        goal.soundVolume = 0.9f;

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, MetaPrefabPath);
        Object.DestroyImmediate(root);
        return saved;
    }

    public static void SetupSceneGoalAndUI(GameObject metaPrefab, AudioClip winClip)
    {
        // 1. Detectar la posición exacta de la bandera en Decoracion (o usar la posición por defecto)
        Vector3 flagWorldPos = FindFlagPositionInScene();

        GameObject existingMeta = GameObject.Find("Meta");
        if (existingMeta != null)
        {
            Object.DestroyImmediate(existingMeta);
        }

        GameObject metaInstance = metaPrefab != null
            ? (GameObject)PrefabUtility.InstantiatePrefab(metaPrefab)
            : new GameObject("Meta");
        metaInstance.name = "Meta";
        metaInstance.transform.position = flagWorldPos;

        GoalFlag gf = metaInstance.GetComponent<GoalFlag>();
        if (gf == null) gf = metaInstance.AddComponent<GoalFlag>();
        if (winClip != null) gf.winSound = winClip;

        BoxCollider2D box = metaInstance.GetComponent<BoxCollider2D>();
        if (box == null) box = metaInstance.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(0.95f, 2.1f);

        EditorUtility.SetDirty(metaInstance);

        // 2. Crear / actualizar panel Victoria dentro de Canvas_Vida
        GameObject canvasObj = GameObject.Find("Canvas_Vida");
        if (canvasObj == null) return;

        GameObject gmObj = GameObject.Find("GameManager");
        if (gmObj == null) gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.GetComponent<GameManager>();
        if (gm == null) gm = gmObj.AddComponent<GameManager>();

        Transform winTrans = canvasObj.transform.Find("Victoria");
        GameObject winPanel = winTrans != null ? winTrans.gameObject : new GameObject("Victoria");
        if (winTrans == null) winPanel.transform.SetParent(canvasObj.transform, false);
        winPanel.transform.SetAsLastSibling();

        RectTransform winRect = winPanel.GetComponent<RectTransform>();
        if (winRect == null) winRect = winPanel.AddComponent<RectTransform>();
        winRect.anchorMin = Vector2.zero;
        winRect.anchorMax = Vector2.one;
        winRect.anchoredPosition = Vector2.zero;
        winRect.sizeDelta = Vector2.zero;

        Image winBg = winPanel.GetComponent<Image>();
        if (winBg == null) winBg = winPanel.AddComponent<Image>();
        winBg.color = new Color(0.04f, 0.13f, 0.09f, 0.85f);

        // Tarjeta central estilizada
        Transform cardTrans = winPanel.transform.Find("Tarjeta_Victoria");
        GameObject cardObj = cardTrans != null ? cardTrans.gameObject : new GameObject("Tarjeta_Victoria");
        if (cardTrans == null) cardObj.transform.SetParent(winPanel.transform, false);

        RectTransform cardRect = cardObj.GetComponent<RectTransform>();
        if (cardRect == null) cardRect = cardObj.AddComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.anchoredPosition = Vector2.zero;
        cardRect.sizeDelta = new Vector2(650f, 360f);

        Image cardImg = cardObj.GetComponent<Image>();
        if (cardImg == null) cardImg = cardObj.AddComponent<Image>();
        cardImg.color = new Color(0.09f, 0.22f, 0.16f, 0.96f);

        Outline cardOutline = cardObj.GetComponent<Outline>();
        if (cardOutline == null) cardOutline = cardObj.AddComponent<Outline>();
        cardOutline.effectColor = new Color(1f, 0.84f, 0.32f, 0.85f);
        cardOutline.effectDistance = new Vector2(3f, -3f);

        // Título "¡GANASTE!"
        Transform titleTrans = cardObj.transform.Find("Titulo_Victoria");
        GameObject titleObj = titleTrans != null ? titleTrans.gameObject : new GameObject("Titulo_Victoria");
        if (titleTrans == null) titleObj.transform.SetParent(cardObj.transform, false);

        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        if (titleRect == null) titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.5f);
        titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.pivot = new Vector2(0.5f, 0.5f);
        titleRect.anchoredPosition = new Vector2(0f, 88f);
        titleRect.sizeDelta = new Vector2(580f, 96f);

        TextMeshProUGUI titleTmp = titleObj.GetComponent<TextMeshProUGUI>();
        if (titleTmp == null) titleTmp = titleObj.AddComponent<TextMeshProUGUI>();
        titleTmp.text = "¡GANASTE!";
        titleTmp.fontSize = 70f;
        titleTmp.fontStyle = FontStyles.Bold;
        titleTmp.alignment = TextAlignmentOptions.Center;
        titleTmp.color = new Color(1f, 0.86f, 0.30f, 1f);
        titleTmp.outlineWidth = 0.2f;
        titleTmp.outlineColor = new Color32(20, 40, 28, 240);

        // Subtítulo con el puntaje final
        Transform subTrans = cardObj.transform.Find("Subtitulo_Victoria");
        GameObject subObj = subTrans != null ? subTrans.gameObject : new GameObject("Subtitulo_Victoria");
        if (subTrans == null) subObj.transform.SetParent(cardObj.transform, false);

        RectTransform subRect = subObj.GetComponent<RectTransform>();
        if (subRect == null) subRect = subObj.AddComponent<RectTransform>();
        subRect.anchorMin = new Vector2(0.5f, 0.5f);
        subRect.anchorMax = new Vector2(0.5f, 0.5f);
        subRect.pivot = new Vector2(0.5f, 0.5f);
        subRect.anchoredPosition = new Vector2(0f, 8f);
        subRect.sizeDelta = new Vector2(580f, 64f);

        TextMeshProUGUI subTmp = subObj.GetComponent<TextMeshProUGUI>();
        if (subTmp == null) subTmp = subObj.AddComponent<TextMeshProUGUI>();
        subTmp.text = "¡Llegaste a la meta! Puntaje final: 0";
        subTmp.fontSize = 30f;
        subTmp.fontStyle = FontStyles.Bold;
        subTmp.alignment = TextAlignmentOptions.Center;
        subTmp.color = new Color(0.95f, 0.98f, 0.94f, 1f);

        // Botón Jugar de nuevo
        Transform btnTrans = cardObj.transform.Find("Btn_JugarDeNuevo");
        GameObject btnObj = btnTrans != null ? btnTrans.gameObject : new GameObject("Btn_JugarDeNuevo");
        if (btnTrans == null) btnObj.transform.SetParent(cardObj.transform, false);

        RectTransform btnRect = btnObj.GetComponent<RectTransform>();
        if (btnRect == null) btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.pivot = new Vector2(0.5f, 0.5f);
        btnRect.anchoredPosition = new Vector2(0f, -92f);
        btnRect.sizeDelta = new Vector2(280f, 68f);

        Image btnImg = btnObj.GetComponent<Image>();
        if (btnImg == null) btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.18f, 0.70f, 0.38f, 1f);

        Outline btnOutline = btnObj.GetComponent<Outline>();
        if (btnOutline == null) btnOutline = btnObj.AddComponent<Outline>();
        btnOutline.effectColor = new Color(1f, 1f, 1f, 0.45f);
        btnOutline.effectDistance = new Vector2(2f, -2f);

        Button btn = btnObj.GetComponent<Button>();
        if (btn == null) btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImg;

        Transform btTrans = btnObj.transform.Find("Text (TMP)");
        GameObject btObj = btTrans != null ? btTrans.gameObject : new GameObject("Text (TMP)");
        if (btTrans == null) btObj.transform.SetParent(btnObj.transform, false);

        RectTransform btRect = btObj.GetComponent<RectTransform>();
        if (btRect == null) btRect = btObj.AddComponent<RectTransform>();
        btRect.anchorMin = Vector2.zero;
        btRect.anchorMax = Vector2.one;
        btRect.anchoredPosition = Vector2.zero;
        btRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI btTmp = btObj.GetComponent<TextMeshProUGUI>();
        if (btTmp == null) btTmp = btObj.AddComponent<TextMeshProUGUI>();
        btTmp.text = "Jugar de nuevo";
        btTmp.fontSize = 30f;
        btTmp.fontStyle = FontStyles.Bold;
        btTmp.alignment = TextAlignmentOptions.Center;
        btTmp.color = Color.white;

        while (btn.onClick.GetPersistentEventCount() > 0)
        {
            UnityEventTools.RemovePersistentListener(btn.onClick, 0);
        }
        UnityEventTools.AddVoidPersistentListener(btn.onClick, new UnityAction(gm.RestartGame));

        gm.winPanel = winPanel;
        gm.winScoreText = subTmp;
        winPanel.SetActive(false);

        EditorUtility.SetDirty(canvasObj);
        EditorUtility.SetDirty(gmObj);
    }

    private static Vector3 FindFlagPositionInScene()
    {
        GameObject gridObj = GameObject.Find("Grid");
        if (gridObj != null)
        {
            Transform decoTrans = gridObj.transform.Find("Decoracion");
            Tilemap decoTm = decoTrans != null ? decoTrans.GetComponent<Tilemap>() : null;
            if (decoTm != null)
            {
                BoundsInt bounds = decoTm.cellBounds;
                Vector3Int? poleCell = null;
                Vector3Int? topCell = null;

                foreach (Vector3Int pos in bounds.allPositionsWithin)
                {
                    TileBase t = decoTm.GetTile(pos);
                    if (t == null) continue;
                    if (t.name == "tilemap_packed_131") poleCell = pos;
                    else if (t.name == "tilemap_packed_111" || t.name == "tilemap_packed_112") topCell = pos;
                }

                if (poleCell.HasValue && topCell.HasValue)
                {
                    Vector3 p1 = decoTm.GetCellCenterWorld(poleCell.Value);
                    Vector3 p2 = decoTm.GetCellCenterWorld(topCell.Value);
                    return (p1 + p2) * 0.5f;
                }
                if (topCell.HasValue)
                {
                    return decoTm.GetCellCenterWorld(topCell.Value) + new Vector3(0f, -0.5f, 0f);
                }
            }
        }

        // Posición por defecto de la bandera sobre la Isla Derecha Media (celdas (13,-2) y (13,-1))
        return new Vector3(13.5f, -1.0f, 0f);
    }
}
