using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public static class BuildOption3Bosque
{
    private const string TerrainSpritesPath = "Assets/Sprites/TileMap/tilemap_packed.png";
    private const string CharactersSpritesPath = "Assets/Sprites/TileMap/tilemap-characters_packed.png";
    private const string RuedaPrefabPath = "Assets/Prefabs/RuedaDano.prefab";
    private const string CactusPrefabPath = "Assets/Prefabs/CactusDano.prefab";
    private const string HongoPrefabPath = "Assets/Prefabs/HongoCurativo.prefab";
    private const string ObstaclePrefabPath = "Assets/Prefabs/Obstaculo.prefab";
    private const string CollectiblePrefabPath = "Assets/Prefabs/Coleccionable.prefab";

    [MenuItem("Tools/Aplicar Escenario Opción 3 (Bosque y Hongos)")]
    public static void Execute()
    {
        Debug.Log("<color=cyan>[Opción 3] Construyendo Escenario Bosque y Hongos jugable...</color>");

        var activeScene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity", OpenSceneMode.Single);

        // =====================================================================
        // 1. ASEGURAR GRID Y SUS 4 TILEMAPS (JERARQUÍA ORIGINAL INTACTA)
        // =====================================================================
        GameObject gridObj = GameObject.Find("Grid");
        if (gridObj == null)
        {
            gridObj = new GameObject("Grid");
        }
        gridObj.transform.localPosition = Vector3.zero;
        gridObj.transform.localRotation = Quaternion.identity;
        gridObj.transform.localScale = Vector3.one;

        Grid grid = gridObj.GetComponent<Grid>();
        if (grid == null) grid = gridObj.AddComponent<Grid>();
        grid.cellSize = new Vector3(1f, 1f, 0f);

        Tilemap fondoTilemap = EnsureChildTilemap(gridObj.transform, "Fondo_Tilemap", sortingOrder: -10, withCollider: false);
        Tilemap sueloTilemap = EnsureChildTilemap(gridObj.transform, "Suelo", sortingOrder: 0, withCollider: true);
        Tilemap aguaTilemap  = EnsureChildTilemap(gridObj.transform, "Agua", sortingOrder: 1, withCollider: false);
        Tilemap decoTilemap  = EnsureChildTilemap(gridObj.transform, "Decoracion", sortingOrder: -1, withCollider: false);

        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer >= 0)
        {
            sueloTilemap.gameObject.layer = groundLayer;
        }

        // Mantener orden limpio en el Hierarchy bajo Grid
        fondoTilemap.transform.SetSiblingIndex(0);
        sueloTilemap.transform.SetSiblingIndex(1);
        aguaTilemap.transform.SetSiblingIndex(2);
        decoTilemap.transform.SetSiblingIndex(3);

        // =====================================================================
        // 2. PINTAR FONDO BOSQUE VERDE (Archivos reales de Assets/Tiles/Background)
        // =====================================================================
        fondoTilemap.ClearAllTiles();
        Tile bgSky   = LoadBgTile(12);
        Tile bgHill  = LoadBgTile(13);
        Tile bgTrees = LoadBgTile(15);
        Tile bgBase  = LoadBgTile(22);
        Tile[] horizonPattern = { bgHill, bgTrees, bgHill, bgTrees };

        for (int x = -18; x <= 18; x++)
        {
            // Cielo verde menta despejado arriba (y = 0 a 9)
            for (int y = 0; y <= 9; y++)
            {
                fondoTilemap.SetTile(new Vector3Int(x, y, 0), bgSky);
            }

            // Horizonte de bosque con colinas y árboles (y = -1)
            int hIdx = ((x % 4) + 4) % 4;
            fondoTilemap.SetTile(new Vector3Int(x, -1, 0), horizonPattern[hIdx] != null ? horizonPattern[hIdx] : bgSky);

            // Base verde profunda debajo del horizonte (y = -9 a -2)
            for (int y = -9; y <= -2; y++)
            {
                fondoTilemap.SetTile(new Vector3Int(x, y, 0), bgBase);
            }
        }
        EditorUtility.SetDirty(fondoTilemap.gameObject);

        // =====================================================================
        // 3. PINTAR SUELO BAJO Y PLATAFORMAS JUGABLES (Opción 3)
        // =====================================================================
        sueloTilemap.ClearAllTiles();

        // Pasto continuo sobre tierra (sin líneas negras)
        Tile grassTopL = LoadTerrainTile(21);
        Tile grassTopM = LoadTerrainTile(22);
        Tile grassTopR = LoadTerrainTile(23);
        Tile dirtL     = LoadTerrainTile(121);
        Tile dirtM     = LoadTerrainTile(122);
        Tile dirtR     = LoadTerrainTile(123);

        // Islas flotantes delgadas de pasto
        Tile islandL   = LoadTerrainTile(1);
        Tile islandM   = LoadTerrainTile(2);
        Tile islandR   = LoadTerrainTile(3);

        // Copa de hongos gigantes rojos
        Tile mushCapL    = LoadTerrainTile(12);
        Tile mushCapStem = LoadTerrainTile(13);
        Tile mushCapM    = LoadTerrainTile(14);
        Tile mushCapR    = LoadTerrainTile(15);

        // --- SUELO IZQUIERDO BAJO (x: -15 a -5, superficie en y = -6 -> top = -5.0) ---
        for (int x = -15; x <= -5; x++)
        {
            Tile surf = (x == -5) ? grassTopR : grassTopM;
            sueloTilemap.SetTile(new Vector3Int(x, -6, 0), surf);
            for (int y = -8; y <= -7; y++)
            {
                sueloTilemap.SetTile(new Vector3Int(x, y, 0), (x == -5) ? dirtR : dirtM);
            }
        }

        // --- SUELO DERECHO BAJO (x: 4 a 15, superficie en y = -6 -> top = -5.0) ---
        for (int x = 4; x <= 15; x++)
        {
            Tile surf = (x == 4) ? grassTopL : grassTopM;
            sueloTilemap.SetTile(new Vector3Int(x, -6, 0), surf);
            for (int y = -8; y <= -7; y++)
            {
                sueloTilemap.SetTile(new Vector3Int(x, y, 0), (x == 4) ? dirtL : dirtM);
            }
        }

        // Topes invisibles fuera de cámara (x = -16 y x = 16) para no caer fuera de pantalla
        for (int y = -8; y <= 6; y++)
        {
            sueloTilemap.SetTile(new Vector3Int(-16, y, 0), dirtM);
            sueloTilemap.SetTile(new Vector3Int(16, y, 0), dirtM);
        }

        // --- HONGO GIGANTE 1 SOBRE EL RÍO (x: -3 a -1, y = -4 -> top = -3.0) ---
        sueloTilemap.SetTile(new Vector3Int(-3, -4, 0), mushCapL);
        sueloTilemap.SetTile(new Vector3Int(-2, -4, 0), mushCapStem);
        sueloTilemap.SetTile(new Vector3Int(-1, -4, 0), mushCapR);

        // --- HONGO GIGANTE 2 SOBRE EL RÍO (x: 0 a 3, y = -3 -> top = -2.0) ---
        sueloTilemap.SetTile(new Vector3Int(0, -3, 0), mushCapL);
        sueloTilemap.SetTile(new Vector3Int(1, -3, 0), mushCapStem);
        sueloTilemap.SetTile(new Vector3Int(2, -3, 0), mushCapM);
        sueloTilemap.SetTile(new Vector3Int(3, -3, 0), mushCapR);

        // --- ISLA IZQUIERDA BAJA (x: -10 a -7, y = -3 -> top = -2.0, deja 2 bloques libres abajo) ---
        PlaceIsland(sueloTilemap, -10, -7, -3, islandL, islandM, islandR);

        // --- ISLA IZQUIERDA ALTA (x: -6 a -3, y = 0 -> top = +1.0) ---
        PlaceIsland(sueloTilemap, -6, -3, 0, islandL, islandM, islandR);

        // --- ISLA DERECHA ALTA - LLAVE (x: 5 a 8, y = 0 -> top = +1.0, deja 5 bloques libres sobre picos) ---
        PlaceIsland(sueloTilemap, 5, 8, 0, islandL, islandM, islandR);

        // --- ISLA DERECHA MEDIA - META (x: 10 a 13, y = -3 -> top = -2.0) ---
        PlaceIsland(sueloTilemap, 10, 13, -3, islandL, islandM, islandR);

        EditorUtility.SetDirty(sueloTilemap.gameObject);

        // =====================================================================
        // 4. PINTAR AGUA LIMPIA EN EL RÍO CENTRAL (x: -4 a 3)
        // =====================================================================
        aguaTilemap.ClearAllTiles();
        Tile waterWave = LoadTerrainTile(53);
        Tile waterDeep = LoadTerrainTile(73);

        for (int x = -4; x <= 3; x++)
        {
            aguaTilemap.SetTile(new Vector3Int(x, -7, 0), waterWave);
            aguaTilemap.SetTile(new Vector3Int(x, -8, 0), waterDeep);
        }
        EditorUtility.SetDirty(aguaTilemap.gameObject);

        // =====================================================================
        // 5. PINTAR DECORACIÓN (Tallos de hongos sin colisión, pinos, pasto, bandera)
        // =====================================================================
        decoTilemap.ClearAllTiles();
        Tile mushStem   = LoadTerrainTile(52);
        Tile pineTree   = LoadTerrainTile(126);
        Tile grassSmall = LoadTerrainTile(124);
        Tile grassTall  = LoadTerrainTile(125);
        Tile signRight  = LoadTerrainTile(85);
        Tile flagPole   = LoadTerrainTile(131);
        Tile flagTop    = LoadTerrainTile(111);

        // Tallos de los 2 hongos gigantes (visuales, sin bloquear el paso)
        for (int y = -8; y <= -5; y++)
        {
            decoTilemap.SetTile(new Vector3Int(-2, y, 0), mushStem);
        }
        for (int y = -8; y <= -4; y++)
        {
            decoTilemap.SetTile(new Vector3Int(1, y, 0), mushStem);
        }

        // Props bosque izquierdo y derecho
        decoTilemap.SetTile(new Vector3Int(-13, -5, 0), pineTree);
        decoTilemap.SetTile(new Vector3Int(-11, -5, 0), signRight);
        decoTilemap.SetTile(new Vector3Int(-9, -5, 0), grassTall);
        decoTilemap.SetTile(new Vector3Int(9, -5, 0), pineTree);
        decoTilemap.SetTile(new Vector3Int(10, -5, 0), grassSmall);
        decoTilemap.SetTile(new Vector3Int(13, -5, 0), pineTree);

        // Bandera de meta sobre la Isla Derecha Media (superficie y = -2.0 -> celdas -2 y -1)
        decoTilemap.SetTile(new Vector3Int(13, -2, 0), flagPole);
        decoTilemap.SetTile(new Vector3Int(13, -1, 0), flagTop);

        EditorUtility.SetDirty(decoTilemap.gameObject);

        // =====================================================================
        // 6. CONFIGURAR JUGADOR (Gravedad suave, salto cómodo y posición inicial)
        // =====================================================================
        SetupPlayer();

        // =====================================================================
        // 7. CREAR PREFAB RUEDA ESTÁTICA Y UBICAR OBSTÁCULOS / COLECCIONABLES
        // =====================================================================
        Dictionary<string, Sprite> terrainSprites = LoadSpritesFromSheet(TerrainSpritesPath);
        Dictionary<string, Sprite> charSprites = LoadSpritesFromSheet(CharactersSpritesPath);

        AudioClip hurtClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/hurt_cactus.wav");
        AudioClip collectClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/collect_coin.wav");

        charSprites.TryGetValue("tilemap-characters_packed_10", out Sprite wheelSprite);
        GameObject ruedaPrefab = BuildStaticWheelPrefab(wheelSprite, hurtClip);

        GameObject cactusPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CactusPrefabPath);
        GameObject hongoPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HongoPrefabPath);
        GameObject obstaclePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ObstaclePrefabPath);
        GameObject collectiblePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CollectiblePrefabPath);

        PlaceRootHealthObjects(cactusPrefab, hongoPrefab);
        PlaceObstaclesContainer(obstaclePrefab, ruedaPrefab, cactusPrefab, hongoPrefab, terrainSprites);
        PlaceCollectiblesContainer(collectiblePrefab, terrainSprites, collectClip);

        // =====================================================================
        // 8. MEJORAR ESTILO VISUAL DEL HUD Y CONFIGURAR META DE GANADOR
        // =====================================================================
        StyleExistingHUD();

        AudioClip winClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/win_goal.wav");
        GameObject metaPrefab = GoalSetup.BuildMetaPrefab(winClip);
        GoalSetup.SetupSceneGoalAndUI(metaPrefab, winClip);

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.transform.position = new Vector3(0f, 0f, -10f);
            mainCam.orthographic = true;
            mainCam.orthographicSize = 8f;
            EditorUtility.SetDirty(mainCam.gameObject);
        }

        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("<color=green>[Opción 3] ¡Escenario Bosque y Hongos aplicado y guardado en SampleScene!</color>");
    }

    private static Tilemap EnsureChildTilemap(Transform parent, string name, int sortingOrder, bool withCollider)
    {
        Transform t = parent.Find(name);
        GameObject go;
        if (t == null)
        {
            go = new GameObject(name);
            go.transform.SetParent(parent, false);
        }
        else
        {
            go = t.gameObject;
        }
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;

        Tilemap tm = go.GetComponent<Tilemap>();
        if (tm == null) tm = go.AddComponent<Tilemap>();

        TilemapRenderer tr = go.GetComponent<TilemapRenderer>();
        if (tr == null) tr = go.AddComponent<TilemapRenderer>();
        tr.sortingOrder = sortingOrder;

        TilemapCollider2D col = go.GetComponent<TilemapCollider2D>();
        if (withCollider && col == null)
        {
            go.AddComponent<TilemapCollider2D>();
        }
        else if (!withCollider && col != null)
        {
            Object.DestroyImmediate(col);
        }

        return tm;
    }

    private static Tile LoadBgTile(int index)
    {
        return AssetDatabase.LoadAssetAtPath<Tile>($"Assets/Tiles/Background/tilemap-backgrounds_{index}.asset");
    }

    private static Tile LoadTerrainTile(int index)
    {
        return AssetDatabase.LoadAssetAtPath<Tile>($"Assets/Tiles/Terrain/tilemap_packed_{index}.asset");
    }

    private static void PlaceIsland(Tilemap tm, int minX, int maxX, int y, Tile left, Tile mid, Tile right)
    {
        for (int x = minX; x <= maxX; x++)
        {
            Tile t = (x == minX) ? left : ((x == maxX) ? right : mid);
            tm.SetTile(new Vector3Int(x, y, 0), t);
        }
    }

    private static Dictionary<string, Sprite> LoadSpritesFromSheet(string path)
    {
        var dict = new Dictionary<string, Sprite>();
        foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (obj is Sprite sp)
            {
                dict[sp.name] = sp;
            }
        }
        return dict;
    }

    private static void SetupPlayer()
    {
        GameObject player = GameObject.Find("Player");
        if (player == null) return;

        player.tag = "Player";
        player.transform.position = new Vector3(-12.2f, -4.45f, 0f);
        player.transform.localScale = Vector3.one;

        Transform gc = player.transform.Find("GroundCheck");
        if (gc == null)
        {
            GameObject gcObj = new GameObject("GroundCheck");
            gcObj.transform.SetParent(player.transform, false);
            gc = gcObj.transform;
        }
        gc.localPosition = new Vector3(0f, -0.5f, 0f);

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb == null) rb = player.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0.75f; // Gravedad ligera y cómoda para saltar entre islas y hongos
        rb.linearDamping = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        CapsuleCollider2D col = player.GetComponent<CapsuleCollider2D>();
        if (col == null) col = player.AddComponent<CapsuleCollider2D>();
        col.size = new Vector2(0.65f, 1.0f);
        col.offset = Vector2.zero;
        col.direction = CapsuleDirection2D.Vertical;

        PlayerMovement pm = player.GetComponent<PlayerMovement>();
        if (pm == null) pm = player.AddComponent<PlayerMovement>();
        pm.speed = 5.5f;
        pm.jumpForce = 8.2f;
        pm.groundCheck = gc;
        pm.groundCheckRadius = 0.18f;
        pm.coyoteTime = 0.12f;

        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer >= 0)
        {
            pm.groundLayer = 1 << groundLayer;
        }

        PlayerHealth ph = player.GetComponent<PlayerHealth>();
        if (ph == null) ph = player.AddComponent<PlayerHealth>();
        ph.maxHearts = 4;
        ph.currentHearts = 4;
        ph.fallYThreshold = -8.2f; // Si cae al río pierde 1 corazón y reaparece

        EditorUtility.SetDirty(player);
    }

    private static GameObject BuildStaticWheelPrefab(Sprite wheelSprite, AudioClip hurtSound)
    {
        if (wheelSprite == null) return null;

        GameObject root = new GameObject("RuedaDano");

        CircleCollider2D col = root.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.50f;

        // Usa exactamente el mismo componente HealthModifier que CactusDano (-1 corazón, estática)
        HealthModifier mod = root.AddComponent<HealthModifier>();
        mod.heartChange = -1;
        mod.destroyOnTouch = false;
        mod.touchSound = hurtSound;
        mod.soundVolume = 0.85f;

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(root.transform, false);
        SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = wheelSprite;
        sr.sortingOrder = 4;

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, RuedaPrefabPath);
        Object.DestroyImmediate(root);
        return saved;
    }

    private static void PlaceRootHealthObjects(GameObject cactusPrefab, GameObject hongoPrefab)
    {
        // Respetar los objetos CactusDano y HongoCurativo creados en clase en la raíz del Hierarchy
        GameObject cactus = GameObject.Find("CactusDano");
        if (cactus == null && cactusPrefab != null)
        {
            cactus = (GameObject)PrefabUtility.InstantiatePrefab(cactusPrefab);
            cactus.name = "CactusDano";
        }
        if (cactus != null)
        {
            cactus.transform.position = new Vector3(-6.5f, -4.5f, 0f);
            EditorUtility.SetDirty(cactus);
        }

        GameObject hongo = GameObject.Find("HongoCurativo");
        if (hongo == null && hongoPrefab != null)
        {
            hongo = (GameObject)PrefabUtility.InstantiatePrefab(hongoPrefab);
            hongo.name = "HongoCurativo";
        }
        if (hongo != null)
        {
            hongo.transform.position = new Vector3(-3.8f, 1.5f, 0f);
            EditorUtility.SetDirty(hongo);
        }
    }

    private static void PlaceObstaclesContainer(
        GameObject obstaclePrefab,
        GameObject ruedaPrefab,
        GameObject cactusPrefab,
        GameObject hongoPrefab,
        Dictionary<string, Sprite> terrainSprites)
    {
        GameObject container = GameObject.Find("Obstaculos");
        if (container != null)
        {
            while (container.transform.childCount > 0)
            {
                Object.DestroyImmediate(container.transform.GetChild(0).gameObject);
            }
        }
        else
        {
            container = new GameObject("Obstaculos");
        }
        container.transform.position = Vector3.zero;

        // 1. Picos en el suelo derecho (mantiene Obstaculo_Picos y Obstaculo_Torre de clase)
        if (obstaclePrefab != null)
        {
            GameObject obs1 = (GameObject)PrefabUtility.InstantiatePrefab(obstaclePrefab, container.transform);
            obs1.name = "Obstaculo_Picos";
            obs1.transform.position = new Vector3(7.0f, -4.5f, 0f);

            GameObject obs2 = (GameObject)PrefabUtility.InstantiatePrefab(obstaclePrefab, container.transform);
            obs2.name = "Obstaculo_Torre";
            obs2.transform.position = new Vector3(8.0f, -4.5f, 0f);
            if (terrainSprites.TryGetValue("tilemap_packed_68", out Sprite spikeSp))
            {
                SpriteRenderer sr2 = obs2.GetComponent<SpriteRenderer>();
                if (sr2 != null) sr2.sprite = spikeSp;
            }
        }

        // 2. Ruedas con púas ESTÁTICAS (quitan 1 corazón igual al cactus)
        if (ruedaPrefab != null)
        {
            GameObject r1 = (GameObject)PrefabUtility.InstantiatePrefab(ruedaPrefab, container.transform);
            r1.name = "RuedaDano_1";
            r1.transform.position = new Vector3(-7.8f, -1.35f, 0f);

            GameObject r2 = (GameObject)PrefabUtility.InstantiatePrefab(ruedaPrefab, container.transform);
            r2.name = "RuedaDano_2";
            r2.transform.position = new Vector3(2.1f, -1.35f, 0f);
        }

        // 3. Cactus extra en la plataforma de la bandera y Hongo curativo extra tras cruzar el río
        if (cactusPrefab != null)
        {
            GameObject c2 = (GameObject)PrefabUtility.InstantiatePrefab(cactusPrefab, container.transform);
            c2.name = "CactusDano_2";
            c2.transform.position = new Vector3(11.0f, -1.5f, 0f);
        }

        if (hongoPrefab != null)
        {
            GameObject h2 = (GameObject)PrefabUtility.InstantiatePrefab(hongoPrefab, container.transform);
            h2.name = "HongoCurativo_2";
            h2.transform.position = new Vector3(5.0f, -4.5f, 0f);
        }

        EditorUtility.SetDirty(container);
    }

    private static void PlaceCollectiblesContainer(
        GameObject collectiblePrefab,
        Dictionary<string, Sprite> terrainSprites,
        AudioClip collectClip)
    {
        if (collectiblePrefab == null) return;

        terrainSprites.TryGetValue("tilemap_packed_151", out Sprite coinSp);
        terrainSprites.TryGetValue("tilemap_packed_67", out Sprite gemSp);
        terrainSprites.TryGetValue("tilemap_packed_27", out Sprite keySp);

        GameObject container = GameObject.Find("Coleccionables");
        if (container != null)
        {
            while (container.transform.childCount > 0)
            {
                Object.DestroyImmediate(container.transform.GetChild(0).gameObject);
            }
        }
        else
        {
            container = new GameObject("Coleccionables");
        }
        container.transform.position = Vector3.zero;

        var items = new (string name, Vector3 pos, Sprite sprite, int points)[]
        {
            ("Moneda_1",    new Vector3(-9.5f, -1.4f, 0f), coinSp, 10),
            ("Moneda_2",    new Vector3(-2.0f, -2.4f, 0f), coinSp, 10),
            ("Moneda_3",    new Vector3(0.6f,  -1.4f, 0f), coinSp, 10),
            ("Moneda_4",    new Vector3(5.7f,   1.6f, 0f), coinSp, 10),
            ("Moneda_5",    new Vector3(8.1f,   1.6f, 0f), coinSp, 10),
            ("Moneda_6",    new Vector3(11.5f, -4.4f, 0f), coinSp, 10),
            ("Diamante_1",  new Vector3(-5.3f,  1.6f, 0f), gemSp,  25),
            ("Diamante_2",  new Vector3(3.3f,  -1.4f, 0f), gemSp,  25),
            ("Diamante_3",  new Vector3(12.2f, -1.4f, 0f), gemSp,  25),
            ("Llave_Bonus", new Vector3(6.9f,   1.7f, 0f), keySp,  50)
        };

        foreach (var item in items)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(collectiblePrefab, container.transform);
            go.name = item.name;
            go.transform.position = item.pos;

            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr != null && item.sprite != null) sr.sprite = item.sprite;

            Collectible c = go.GetComponent<Collectible>();
            if (c != null)
            {
                c.points = item.points;
                if (collectClip != null) c.collectSound = collectClip;
            }
        }

        EditorUtility.SetDirty(container);
    }

    private static void StyleExistingHUD()
    {
        GameObject canvasObj = GameObject.Find("Canvas_Vida");
        if (canvasObj == null) return;

        // 1. Estilizar Panel_Corazones sin cambiar su jerarquía ni sus 4 hijos Corazon_1..4
        Transform panelTrans = canvasObj.transform.Find("Panel_Corazones");
        if (panelTrans != null)
        {
            RectTransform rect = panelTrans.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = new Vector2(0f, 1f);
                rect.anchorMax = new Vector2(0f, 1f);
                rect.pivot = new Vector2(0f, 1f);
                rect.anchoredPosition = new Vector2(22f, -20f);
                rect.sizeDelta = new Vector2(262f, 68f);
            }

            Image bg = panelTrans.GetComponent<Image>();
            if (bg == null) bg = panelTrans.gameObject.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.16f, 0.13f, 0.72f);

            Outline outline = panelTrans.GetComponent<Outline>();
            if (outline == null) outline = panelTrans.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 1f, 1f, 0.35f);
            outline.effectDistance = new Vector2(2f, -2f);

            HorizontalLayoutGroup layout = panelTrans.GetComponent<HorizontalLayoutGroup>();
            if (layout != null)
            {
                layout.padding = new RectOffset(16, 16, 10, 10);
                layout.spacing = 12f;
                layout.childAlignment = TextAnchor.MiddleCenter;
            }
        }

        // 2. Mejorar legibilidad y contraste de ScoreText sobre el cielo verde claro
        Transform scoreTrans = canvasObj.transform.Find("ScoreText");
        if (scoreTrans != null)
        {
            RectTransform sRect = scoreTrans.GetComponent<RectTransform>();
            if (sRect != null)
            {
                sRect.anchoredPosition = new Vector2(-26f, -22f);
                sRect.sizeDelta = new Vector2(360f, 64f);
            }

            TextMeshProUGUI tmp = scoreTrans.GetComponent<TextMeshProUGUI>();
            if (tmp != null)
            {
                tmp.fontSize = 38f;
                tmp.fontStyle = FontStyles.Bold;
                tmp.color = new Color(1f, 0.96f, 0.72f, 1f);
                tmp.outlineWidth = 0.24f;
                tmp.outlineColor = new Color32(16, 36, 28, 235);
            }
        }

        // 3. Pulir colores del panel GameOver existente manteniendo sus hijos y botón
        Transform goTrans = canvasObj.transform.Find("GameOver");
        if (goTrans != null)
        {
            Image pImg = goTrans.GetComponent<Image>();
            if (pImg != null)
            {
                pImg.color = new Color(0.05f, 0.11f, 0.09f, 0.86f);
            }
            goTrans.gameObject.SetActive(false);
        }

        EditorUtility.SetDirty(canvasObj);
    }
}
