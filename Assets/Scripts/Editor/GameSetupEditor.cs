using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEditor.SceneManagement;
using System.IO;

namespace SurvivorGame.Editor
{
    public static class GameSetupEditor
    {
        // 缓存生成的精灵，避免重复创建
        private static Sprite _whiteSquareSprite;

        [MenuItem("Tools/Survivor Game/Setup Entire Scene")]
        public static void SetupEntireScene()
        {
            // 0. 先注册 Tag（必须在设置之前）
            RegisterTags();

            // 1. 设置摄像机
            SetupCamera();

            // 2. 创建 GameManager
            CreateGameManager();

            // 3. 创建 Player
            GameObject player = CreatePlayer();

            // 4. 创建 EnemySpawner
            GameObject enemySpawner = CreateEnemySpawner();

            // 5. 创建三个预制体
            GameObject enemyPrefab = CreateEnemyPrefab();
            GameObject bulletPrefab = CreateBulletPrefab();
            GameObject gemPrefab = CreateExperienceGemPrefab();

            // 6. 关联引用
            LinkReferences(player, enemySpawner, enemyPrefab, bulletPrefab);

            // 7. 创建 UI Canvas
            CreateUICanvas();

            // 8. 保存场景
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

            EditorUtility.DisplayDialog("完成", "场景设置已完成！\n\n1. 点击运行按钮开始游戏\n2. WASD/方向键移动\n3. 自动攻击敌人\n4. 收集绿色宝石升级\n5. 活下去！", "好");
            Debug.Log("<color=green>[SurvivorGame] 场景一键设置完成</color>");
        }

        // ============================================================
        // 注册 Tag（解决 "Tag is not defined" 错误）
        // ============================================================
        private static void RegisterTags()
        {
            // 确保 "Enemy" Tag 存在
            if (!IsTagDefined("Enemy"))
            {
                AddTag("Enemy");
            }
            // 确保 "Bullet" Tag 存在
            if (!IsTagDefined("Bullet"))
            {
                AddTag("Bullet");
            }
        }

        private static bool IsTagDefined(string tagName)
        {
            // 尝试获取已有 Tag
            SerializedObject tagManager = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tags = tagManager.FindProperty("tags");

            for (int i = 0; i < tags.arraySize; i++)
            {
                if (tags.GetArrayElementAtIndex(i).stringValue == tagName)
                    return true;
            }
            return false;
        }

        private static void AddTag(string tagName)
        {
            SerializedObject tagManager = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tags = tagManager.FindProperty("tags");

            // 找到空槽位
            int insertIndex = -1;
            for (int i = 0; i < tags.arraySize; i++)
            {
                if (string.IsNullOrEmpty(tags.GetArrayElementAtIndex(i).stringValue))
                {
                    insertIndex = i;
                    break;
                }
            }

            if (insertIndex < 0)
            {
                tags.arraySize++;
                insertIndex = tags.arraySize - 1;
            }

            tags.GetArrayElementAtIndex(insertIndex).stringValue = tagName;
            tagManager.ApplyModifiedProperties();
        }

        // ============================================================
        // 生成 2D 精灵（解决 Square.png 找不到的问题）
        // ============================================================
        private static Sprite GetOrCreateSquareSprite()
        {
            if (_whiteSquareSprite != null) return _whiteSquareSprite;

            // 创建一个 32x32 的白色纹理
            Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color[] colors = new Color[32 * 32];
            for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
            tex.SetPixels(colors);
            tex.Apply();

            // 导入设置
            string path = "Assets/Sprites/_GeneratedSquare.png";
            EnsureDir("Assets/Sprites");
            byte[] bytes = tex.EncodeToPNG();
            File.WriteAllBytes(path, bytes);
            AssetDatabase.Refresh();

            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 16;
                importer.filterMode = FilterMode.Point;
                importer.maxTextureSize = 32;
                AssetDatabase.WriteImportSettingsIfDirty(path);
                AssetDatabase.Refresh();
            }

            _whiteSquareSprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (_whiteSquareSprite == null)
            {
                // 备用方案：用 Sprite.Create 从内存纹理创建
                _whiteSquareSprite = Sprite.Create(
                    tex,
                    new Rect(0, 0, 32, 32),
                    new Vector2(0.5f, 0.5f),
                    16f);
            }

            return _whiteSquareSprite;
        }

        // ============================================================
        // 摄像机
        // ============================================================
        private static void SetupCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camGO = new GameObject("Main Camera");
                cam = camGO.AddComponent<Camera>();
                camGO.tag = "MainCamera";
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;
            cam.orthographicSize = 10f;
            cam.transform.position = new Vector3(0, 0, -10);
        }

        // ============================================================
        // GameManager
        // ============================================================
        private static GameObject CreateGameManager()
        {
            GameObject gm = GameObject.Find("GameManager");
            if (gm == null) gm = new GameObject("GameManager");

            if (gm.GetComponent<SurvivorGame.Managers.GameManager>() == null)
                gm.AddComponent<SurvivorGame.Managers.GameManager>();

            return gm;
        }

        // ============================================================
        // Player
        // ============================================================
        private static GameObject CreatePlayer()
        {
            GameObject player = GameObject.Find("Player");
            if (player == null) player = new GameObject("Player");

            player.tag = "Player"; // 使用内置 Player tag

            // Sprite Renderer
            SpriteRenderer sr = player.GetComponent<SpriteRenderer>();
            if (sr == null) sr = player.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrCreateSquareSprite();
            sr.color = new Color(0.3f, 0.6f, 1.0f); // 蓝色

            // Rigidbody2D
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb == null) rb = player.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            // Circle Collider
            CircleCollider2D col = player.GetComponent<CircleCollider2D>();
            if (col == null) col = player.AddComponent<CircleCollider2D>();
            col.isTrigger = false;
            col.radius = 0.4f;

            // 脚本
            if (player.GetComponent<SurvivorGame.Player.PlayerController>() == null)
                player.AddComponent<SurvivorGame.Player.PlayerController>();
            if (player.GetComponent<SurvivorGame.Weapon.Weapon>() == null)
                player.AddComponent<SurvivorGame.Weapon.Weapon>();
            if (player.GetComponent<SurvivorGame.Experience.ExperienceSystem>() == null)
                player.AddComponent<SurvivorGame.Experience.ExperienceSystem>();

            player.transform.position = Vector3.zero;
            return player;
        }

        // ============================================================
        // EnemySpawner
        // ============================================================
        private static GameObject CreateEnemySpawner()
        {
            GameObject spawner = GameObject.Find("EnemySpawner");
            if (spawner == null) spawner = new GameObject("EnemySpawner");

            if (spawner.GetComponent<SurvivorGame.Enemy.EnemySpawner>() == null)
                spawner.AddComponent<SurvivorGame.Enemy.EnemySpawner>();

            return spawner;
        }

        // ============================================================
        // Enemy 预制体
        // ============================================================
        private static GameObject CreateEnemyPrefab()
        {
            string path = "Assets/Prefabs/Enemy.prefab";
            EnsureDir("Assets/Prefabs");

            GameObject enemy = new GameObject("Enemy");
            enemy.tag = "Enemy";

            SpriteRenderer sr = enemy.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrCreateSquareSprite();
            sr.color = new Color(1.0f, 0.3f, 0.3f); // 红色

            Rigidbody2D rb = enemy.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            CircleCollider2D col = enemy.AddComponent<CircleCollider2D>();
            col.isTrigger = false;
            col.radius = 0.4f;

            enemy.AddComponent<SurvivorGame.Enemy.Enemy>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(enemy, path);
            Object.DestroyImmediate(enemy);

            return prefab;
        }

        // ============================================================
        // Bullet 预制体
        // ============================================================
        private static GameObject CreateBulletPrefab()
        {
            string path = "Assets/Prefabs/Bullet.prefab";

            GameObject bullet = new GameObject("Bullet");
            bullet.tag = "Bullet";

            SpriteRenderer sr = bullet.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrCreateSquareSprite();
            sr.color = new Color(1.0f, 0.9f, 0.2f); // 黄色

            Rigidbody2D rb = bullet.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            CircleCollider2D col = bullet.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.2f;

            bullet.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            bullet.AddComponent<SurvivorGame.Weapon.Bullet>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(bullet, path);
            Object.DestroyImmediate(bullet);

            return prefab;
        }

        // ============================================================
        // ExperienceGem 预制体
        // ============================================================
        private static GameObject CreateExperienceGemPrefab()
        {
            string path = "Assets/Prefabs/ExperienceGem.prefab";

            GameObject gem = new GameObject("ExperienceGem");

            SpriteRenderer sr = gem.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrCreateSquareSprite();
            sr.color = new Color(0.3f, 0.9f, 0.5f); // 绿色

            Rigidbody2D rb = gem.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            CircleCollider2D col = gem.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.3f;

            gem.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
            gem.AddComponent<SurvivorGame.Experience.ExperienceGem>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(gem, path);
            Object.DestroyImmediate(gem);

            return prefab;
        }

        // ============================================================
        // 关联引用
        // ============================================================
        private static void LinkReferences(GameObject player, GameObject spawner,
            GameObject enemyPrefab, GameObject bulletPrefab)
        {
            // Player 的 Weapon 组件绑定 Bullet 预制体
            SurvivorGame.Weapon.Weapon weapon = player.GetComponent<SurvivorGame.Weapon.Weapon>();
            if (weapon != null)
            {
                SerializedObject so = new SerializedObject(weapon);
                SerializedProperty sp = so.FindProperty("bulletPrefab");
                sp.objectReferenceValue = bulletPrefab;
                so.ApplyModifiedProperties();
            }

            // EnemySpawner 绑定 Enemy 预制体
            SurvivorGame.Enemy.EnemySpawner es = spawner.GetComponent<SurvivorGame.Enemy.EnemySpawner>();
            if (es != null)
            {
                SerializedObject so = new SerializedObject(es);
                SerializedProperty sp = so.FindProperty("enemyPrefab");
                sp.objectReferenceValue = enemyPrefab;
                so.ApplyModifiedProperties();
            }
        }

        // ============================================================
        // UI Canvas
        // ============================================================
        private static void CreateUICanvas()
        {
            GameObject canvasGO = GameObject.Find("Canvas");
            if (canvasGO == null)
            {
                canvasGO = new GameObject("Canvas");
                Canvas canvas = canvasGO.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasGO.AddComponent<CanvasScaler>();
                canvasGO.AddComponent<GraphicRaycaster>();
            }

            // 事件系统
            if (GameObject.Find("EventSystem") == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            Transform canvasT = canvasGO.transform;

            // ---- HealthBar ----
            Slider healthBar = CreateSlider(canvasT, "HealthBar",
                new Vector2(20, -20), new Vector2(250, 25),
                new Color(1.0f, 0.3f, 0.3f));
            Text healthText = CreateText(canvasT, "HealthText", "100 / 100",
                new Vector2(280, -20), new Vector2(120, 25));
            healthText.alignment = TextAnchor.MiddleLeft;

            // ---- ExperienceBar ----
            Slider expBar = CreateSlider(canvasT, "ExperienceBar",
                new Vector2(20, -55), new Vector2(250, 15),
                new Color(0.3f, 0.9f, 0.5f));
            Text levelText = CreateText(canvasT, "LevelText", "Lv.1",
                new Vector2(280, -55), new Vector2(80, 15));
            levelText.alignment = TextAnchor.MiddleLeft;
            levelText.fontSize = 14;

            // ---- TimerText ----
            Text timerText = CreateText(canvasT, "TimerText", "00:00",
                new Vector2(-100, -20), new Vector2(100, 25));
            timerText.alignment = TextAnchor.MiddleRight;

            // ---- KillCountText ----
            Text killText = CreateText(canvasT, "KillCountText", "击杀: 0",
                new Vector2(-100, -55), new Vector2(100, 25));
            killText.alignment = TextAnchor.MiddleRight;

            // ---- HUD 脚本 ----
            SurvivorGame.UI.HUD hud = canvasGO.GetComponent<SurvivorGame.UI.HUD>();
            if (hud == null) hud = canvasGO.AddComponent<SurvivorGame.UI.HUD>();
            SerializedObject hudSO = new SerializedObject(hud);
            hudSO.FindProperty("healthBar").objectReferenceValue = healthBar;
            hudSO.FindProperty("healthText").objectReferenceValue = healthText;
            hudSO.FindProperty("experienceBar").objectReferenceValue = expBar;
            hudSO.FindProperty("levelText").objectReferenceValue = levelText;
            hudSO.FindProperty("timerText").objectReferenceValue = timerText;
            hudSO.FindProperty("killCountText").objectReferenceValue = killText;
            hudSO.ApplyModifiedProperties();

            // ---- LevelUpPanel ----
            GameObject levelPanel = CreatePanel(canvasT, "LevelUpPanel",
                new Vector2(0, 0), new Vector2(400, 300),
                new Color(0, 0, 0, 0.85f));

            Text levelTitle = CreateText(levelPanel.transform, "TitleText",
                "升级！选择一个强化",
                new Vector2(0, 100), new Vector2(300, 40));
            levelTitle.fontSize = 20;
            levelTitle.alignment = TextAnchor.MiddleCenter;

            Button[] upgradeButtons = new Button[3];
            Text[] upgradeTexts = new Text[3];
            string[] upgradeLabels = { "攻击力 +5", "移动速度 +0.5", "恢复 30% 生命" };
            for (int i = 0; i < 3; i++)
            {
                GameObject btnGO = CreateButton(levelPanel.transform, "UpgradeBtn" + i,
                    new Vector2(0, 20 - i * 70), new Vector2(280, 50),
                    upgradeLabels[i], new Color(0.2f, 0.5f, 1.0f, 0.9f));
                upgradeButtons[i] = btnGO.GetComponent<Button>();
                upgradeTexts[i] = btnGO.GetComponentInChildren<Text>();
            }

            SurvivorGame.UI.LevelUpPanel lup = levelPanel.GetComponent<SurvivorGame.UI.LevelUpPanel>();
            if (lup == null) lup = levelPanel.AddComponent<SurvivorGame.UI.LevelUpPanel>();
            SerializedObject lupSO = new SerializedObject(lup);
            lupSO.FindProperty("panel").objectReferenceValue = levelPanel;
            lupSO.FindProperty("upgradeButtons").arraySize = 3;
            for (int i = 0; i < 3; i++)
                lupSO.FindProperty("upgradeButtons").GetArrayElementAtIndex(i).objectReferenceValue = upgradeButtons[i];
            lupSO.FindProperty("upgradeTexts").arraySize = 3;
            for (int i = 0; i < 3; i++)
                lupSO.FindProperty("upgradeTexts").GetArrayElementAtIndex(i).objectReferenceValue = upgradeTexts[i];
            lupSO.ApplyModifiedProperties();
            levelPanel.SetActive(false);

            // ---- GameOverPanel ----
            GameObject gameOverPanel = CreatePanel(canvasT, "GameOverPanel",
                new Vector2(0, 0), new Vector2(400, 250),
                new Color(0, 0, 0, 0.85f));

            Text goTitle = CreateText(gameOverPanel.transform, "TitleText",
                "游戏结束",
                new Vector2(0, 80), new Vector2(300, 40));
            goTitle.fontSize = 24;
            goTitle.alignment = TextAnchor.MiddleCenter;

            Text survivalText = CreateText(gameOverPanel.transform, "SurvivalTimeText",
                "存活时间: 00:00",
                new Vector2(0, 20), new Vector2(250, 30));
            survivalText.alignment = TextAnchor.MiddleCenter;

            Text killCountText = CreateText(gameOverPanel.transform, "KillCountTextGO",
                "击杀数: 0",
                new Vector2(0, -20), new Vector2(250, 30));
            killCountText.alignment = TextAnchor.MiddleCenter;

            GameObject restartBtn = CreateButton(gameOverPanel.transform, "RestartButton",
                new Vector2(0, -80), new Vector2(180, 45),
                "重新开始", new Color(0.2f, 0.8f, 0.4f, 1.0f));

            SurvivorGame.UI.GameOverPanel gop = gameOverPanel.GetComponent<SurvivorGame.UI.GameOverPanel>();
            if (gop == null) gop = gameOverPanel.AddComponent<SurvivorGame.UI.GameOverPanel>();
            SerializedObject gopSO = new SerializedObject(gop);
            gopSO.FindProperty("panel").objectReferenceValue = gameOverPanel;
            gopSO.FindProperty("survivalTimeText").objectReferenceValue = survivalText;
            gopSO.FindProperty("killCountText").objectReferenceValue = killCountText;
            gopSO.FindProperty("restartButton").objectReferenceValue = restartBtn.GetComponent<Button>();
            gopSO.ApplyModifiedProperties();
            gameOverPanel.SetActive(false);
        }

        // ============================================================
        // UI 辅助函数
        // ============================================================
        private static Slider CreateSlider(Transform parent, string name,
            Vector2 anchoredPos, Vector2 size, Color fillColor)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Slider slider = go.AddComponent<Slider>();

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            // Background
            GameObject bg = new GameObject("Background", typeof(RectTransform));
            bg.transform.SetParent(go.transform, false);
            Image bgImg = bg.AddComponent<Image>();
            bgImg.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
            RectTransform bgRT = bg.GetComponent<RectTransform>();
            bgRT.anchorMin = Vector2.zero;
            bgRT.anchorMax = Vector2.one;
            bgRT.offsetMin = Vector2.zero;
            bgRT.offsetMax = Vector2.zero;

            // Fill Area
            GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            RectTransform faRT = fillArea.GetComponent<RectTransform>();
            faRT.anchorMin = Vector2.zero;
            faRT.anchorMax = Vector2.one;
            faRT.offsetMin = new Vector2(2, 2);
            faRT.offsetMax = new Vector2(-2, -2);

            GameObject fill = new GameObject("Fill", typeof(RectTransform));
            fill.transform.SetParent(fillArea.transform, false);
            Image fillImg = fill.AddComponent<Image>();
            fillImg.color = fillColor;
            RectTransform fillRT = fill.GetComponent<RectTransform>();
            fillRT.anchorMin = new Vector2(0, 0);
            fillRT.anchorMax = new Vector2(1, 1);
            fillRT.offsetMin = Vector2.zero;
            fillRT.offsetMax = Vector2.zero;

            slider.fillRect = fillRT;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0;
            slider.maxValue = 100;
            slider.value = 100;

            return slider;
        }

        private static Text CreateText(Transform parent, string name, string content,
            Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Text text = go.AddComponent<Text>();
            text.text = content;
            text.color = Color.white;
            text.fontSize = 16;
            text.font = GetDefaultFont();

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            return text;
        }

        private static Font GetDefaultFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }

        private static GameObject CreatePanel(Transform parent, string name,
            Vector2 anchoredPos, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = color;

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            return go;
        }

        private static GameObject CreateButton(Transform parent, string name,
            Vector2 anchoredPos, Vector2 size, string label, Color bgColor)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = bgColor;
            Button btn = go.AddComponent<Button>();

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            GameObject labelGO = new GameObject("Text", typeof(RectTransform));
            labelGO.transform.SetParent(go.transform, false);
            Text txt = labelGO.AddComponent<Text>();
            txt.text = label;
            txt.color = Color.white;
            txt.fontSize = 16;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.font = GetDefaultFont();

            RectTransform labelRT = labelGO.GetComponent<RectTransform>();
            labelRT.anchorMin = Vector2.zero;
            labelRT.anchorMax = Vector2.one;
            labelRT.offsetMin = Vector2.zero;
            labelRT.offsetMax = Vector2.zero;

            return go;
        }

        private static void EnsureDir(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                AssetDatabase.Refresh();
            }
        }
    }
}
