using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public static class HuntBuild
{
    private const string ScenePath = "Assets/Scenes/Hunt.unity";
    private const string PanelPath = "Assets/Scenes/HuntPanel.asset";
    private const string ConfigPath = "Assets/Data/Hunt.json";

    public static void Android()
    {
        Verify();
        CreateScene();
        EditorUserBuildSettings.buildAppBundle = false;

        string[] arguments = Environment.GetCommandLineArgs();
        int pathIndex = Array.IndexOf(arguments, "-huntApk");
        if (pathIndex < 0 || pathIndex + 1 >= arguments.Length)
            throw new ArgumentException("Supply an APK path via -huntApk.");
        string apk = Path.GetFullPath(arguments[pathIndex + 1]);
        Directory.CreateDirectory(Path.GetDirectoryName(apk));
        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            target = BuildTarget.Android,
            locationPathName = apk
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException($"Android build failed: {report.summary.result}");
        Debug.Log("ANDROID APK PASSED " + apk);
    }

    public static void CreateScene()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
        {
            ValidateScene();
            return;
        }

        Directory.CreateDirectory("Assets/Scenes");
        AssetDatabase.Refresh();
        var panel = ScriptableObject.CreateInstance<PanelSettings>();
        panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>("Assets/UI/HuntTheme.tss");
        panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
        panel.referenceResolution = new Vector2Int(1280, 720);
        panel.screenMatchMode = PanelScreenMatchMode.Shrink;
        AssetDatabase.CreateAsset(panel, PanelPath);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Arena Camera").AddComponent<Camera>();
        camera.transform.position = new Vector3(0, 0, -10);
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color32(14, 22, 34, 255);
        camera.tag = "MainCamera";
        Sprite square = MakeSprite("Square", false);
        Sprite disc = MakeSprite("Disc", true);
        var floor = Shape("Arena", square, new Color32(37, 57, 70, 255), 0);
        var warning = Shape("Warning", disc, new Color32(246, 111, 65, 135), 1);
        var player = Shape("Player", disc, new Color32(101, 227, 226, 255), 3);
        var enemy = Shape("Enemy", square, new Color32(232, 157, 88, 255), 2);
        var root = new GameObject("Hunt");
        var document = new SerializedObject(root.AddComponent<UIDocument>());
        var view = new SerializedObject(root.AddComponent<HuntView>());
        view.FindProperty("configuration").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>(ConfigPath);
        view.FindProperty("styles").objectReferenceValue = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/UI/Hunt.uss");
        view.FindProperty("arenaCamera").objectReferenceValue = camera;
        view.FindProperty("floor").objectReferenceValue = floor;
        view.FindProperty("warning").objectReferenceValue = warning;
        view.FindProperty("player").objectReferenceValue = player;
        view.FindProperty("enemy").objectReferenceValue = enemy;
        view.ApplyModifiedPropertiesWithoutUndo();
        document.Update();
        document.FindProperty("m_PanelSettings").objectReferenceValue = panel;
        document.ApplyModifiedPropertiesWithoutUndo();

        if (!EditorSceneManager.SaveScene(scene, ScenePath))
            throw new InvalidOperationException("Could not save the hunt scene.");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        ValidateScene();
    }

    private static void ValidateScene()
    {
        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (!root.TryGetComponent<UIDocument>(out var document))
                continue;

            var serialized = new SerializedObject(document);
            if (serialized.FindProperty("m_PanelSettings").objectReferenceValue == null)
                throw new InvalidOperationException("The hunt UIDocument must reference its panel settings.");
            Debug.Log("PASS Hunt scene has a serialized touch UI panel.");
            return;
        }
        throw new InvalidOperationException("The hunt scene is missing its UIDocument.");
    }

    private static Sprite MakeSprite(string name, bool circle)
    {
        const int resolution = 64;
        string path = $"Assets/Scenes/{name}.png";
        var texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
        var center = Vector2.one * (resolution - 1) * 0.5f;
        for (int y = 0; y < resolution; y++)
        for (int x = 0; x < resolution; x++)
            texture.SetPixel(x, y, !circle || Vector2.Distance(new Vector2(x, y), center) <= resolution * 0.5f
                ? Color.white : Color.clear);
        texture.Apply();
        File.WriteAllBytes(path, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = resolution;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static SpriteRenderer Shape(string name, Sprite sprite, Color color, int sorting)
    {
        var shape = new GameObject(name).AddComponent<SpriteRenderer>();
        shape.sprite = sprite;
        shape.color = color;
        shape.sortingOrder = sorting;
        return shape;
    }

    public static void Verify()
    {
        HuntConfig config = HuntConfig.Parse(AssetDatabase.LoadAssetAtPath<TextAsset>(ConfigPath));
        VerifyNewRules(config);
        var progress = new HuntProgress();
        var hunt = new HuntRun(config, progress);
        Check(!hunt.Start(true) && hunt.Start(false), "Hard is locked until the first Normal clear.");
        Win(config, hunt);
        Check(progress.material == config.normal.reward && progress.hardUnlocked, "Normal awards material and unlocks Hard.");
        hunt.Attack();
        hunt.Tick(1, Vector2.zero);
        Check(progress.material == config.normal.reward, "A finished battle grants its reward only once.");
        hunt.ReturnToHub();
        Check(hunt.Upgrade(false) && progress.weapon == 1 &&
              progress.material == config.normal.reward - config.upgradeCost, "Weapon upgrade consumes the configured cost.");
        Check(hunt.Start(true), "The upgraded player can enter Hard.");
        Approach(config, hunt, config.attackRange);
        int previous = hunt.EnemyHealth;
        hunt.Attack();
        Check(hunt.EnemyHealth == Mathf.Max(0, previous - config.attackDamage - config.weaponBonus),
            "Weapon upgrade applies to attack damage.");
        Win(config, hunt);
        Check(hunt.Reward == config.hard.reward, "Hard battle awards the configured higher reward.");
        hunt.ReturnToHub();
        Check(hunt.Upgrade(true) && hunt.Start(true), "Companion upgrade can be used on the next hunt.");
        for (int step = 0; !hunt.BossActive && step < 400; step++)
            PlayStep(config, hunt);
        Approach(config, hunt, config.skillRange);
        hunt.Skill();
        Check(hunt.Guard == Mathf.Max(0, config.hard.boss.guard - config.skillBreak - config.companionBonus),
            "Companion upgrade applies to guard damage.");

        var loss = new HuntRun(config, new HuntProgress { material = 1 });
        loss.Start(false);
        Approach(config, loss, config.field.radius);
        for (int step = 0; step < 1200 && loss.State == HuntRun.Screen.Battle; step++)
            loss.Tick(0.05f, Vector2.zero);
        Check(loss.State == HuntRun.Screen.Defeat && loss.Progress.material == 1 && loss.Reward == 0,
            "Defeat does not grant a reward or remove existing material.");
        loss.ReturnToHub();
        Check(loss.Start(false) && loss.PlayerHealth == config.health, "Retry restores battle health.");
        Debug.Log("HUNT LOOP VERIFICATION PASSED");
    }

    // Checkpoints isolate timing boundaries without adding test-only runtime APIs.
    private static void SetRun(HuntRun hunt, string field, object value)
    {
        var member = typeof(HuntRun).GetField(field,
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        if (member == null)
            throw new InvalidOperationException("Missing verification checkpoint: " + field);
        member.SetValue(hunt, value);
    }

    private static HuntRun BossCheckpoint(HuntConfig config, bool unlocked, bool hard = true)
    {
        var run = new HuntRun(config, new HuntProgress { hardUnlocked = unlocked });
        run.Start(hard && unlocked);
        SetRun(run, "<BossActive>k__BackingField", true);
        typeof(HuntRun).GetMethod("Spawn", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic).Invoke(run,
                new object[] { hard && unlocked ? config.hard.boss : config.normal.boss });
        SetRun(run, "<PlayerPosition>k__BackingField", run.EnemyPosition);
        return run;
    }

    private static void OpenGuard(HuntRun run)
    {
        while (run.Guard > 0)
        {
            SetRun(run, "attackDelay", 0f);
            run.Attack();
        }
    }

    private static void VerifyNewRules(HuntConfig config)
    {
        var locked = BossCheckpoint(config, false, false);
        Check(!locked.SlashUnlocked, "New progress has no Downward Slash.");
        int hp = locked.EnemyHealth;
        int hits = 0;
        while (locked.Guard > 0)
        {
            int guard = locked.Guard;
            SetRun(locked, "attackDelay", 0f);
            locked.Attack();
            hits++;
            Check(locked.Guard == Mathf.Max(0, guard - config.attackGuardDamage) && locked.EnemyHealth == hp,
                "Sword hits guard only, including the breaking hit.");
        }
        Check(hits == Mathf.CeilToInt((float)config.normal.boss.guard / config.attackGuardDamage) &&
            locked.Phase == HuntRun.EnemyPhase.Stagger, "Sword alone opens the shared stagger.");
        SetRun(locked, "<EnemyHealth>k__BackingField", 1);
        SetRun(locked, "attackDelay", 0f);
        locked.Attack();
        Check(locked.FirstClear && locked.SlashUnlocked && locked.Progress.material == config.normal.reward,
            "First Day kill unlocks Night and Slash with one reward.");
        locked.DownwardSlash();
        locked.Attack();
        locked.Tick(1, Vector2.zero);
        Check(locked.Progress.material == config.normal.reward, "Finished Day cannot pay again.");

        foreach (bool useTalisman in new[] { false, true })
        {
            var combo = BossCheckpoint(config, true);
            combo.Tick(0.01f, Vector2.zero);
            Check(combo.StrikeIndex == 1, "Night starts with warning 1/2.");
            combo.Tick(config.hard.boss.windup, Vector2.zero);
            Check(combo.StrikeIndex == 2 && combo.Phase == HuntRun.EnemyPhase.Warning,
                "First strike is followed by warning 2/2.");
            int health = combo.PlayerHealth;
            SetRun(combo, "<Guard>k__BackingField", useTalisman ? combo.BreakDamage : config.attackGuardDamage);
            if (useTalisman) combo.Skill(); else combo.Attack();
            Check(combo.Phase == HuntRun.EnemyPhase.Stagger && combo.StrikeIndex == 0,
                "Either guard break clears the pending second strike.");
            combo.Tick(config.hard.boss.windup, Vector2.zero);
            Check(combo.PlayerHealth == health, "Cancelled second strike deals no damage.");
            combo.Tick(config.staggerTime, Vector2.zero);
            combo.Tick(0.01f, Vector2.zero);
            Check(combo.Guard == config.hard.boss.guard && combo.StrikeIndex == 1,
                "After stagger, full guard and warning 1/2 return.");
        }

        var slash = BossCheckpoint(config, true);
        OpenGuard(slash);
        hp = slash.EnemyHealth;
        slash.DownwardSlash();
        slash.Attack();
        slash.DownwardSlash();
        Check(slash.EnemyHealth == hp && slash.SlashPreparing, "Slash windup blocks duplicate attacks.");
        slash.Tick(config.downwardSlashWindup, Vector2.zero);
        Check(slash.EnemyHealth == hp - slash.AttackDamage - config.downwardSlashBonus,
            "Slash resolves configured HP damage after windup.");
        slash.DownwardSlash();
        Check(!slash.SlashPreparing, "Only one Slash is accepted per stagger.");

        foreach (bool dodge in new[] { false, true })
        {
            var cancel = BossCheckpoint(config, true);
            OpenGuard(cancel);
            hp = cancel.EnemyHealth;
            cancel.DownwardSlash();
            if (dodge) cancel.Dodge(Vector2.left);
            else SetRun(cancel, "<PlayerPosition>k__BackingField", config.spawn);
            cancel.Tick(config.downwardSlashWindup, Vector2.zero);
            Check(cancel.EnemyHealth == hp && !cancel.CanSlash, "Dodge or leaving range consumes Slash without damage.");
        }
        var timing = BossCheckpoint(config, true);
        OpenGuard(timing);
        SetRun(timing, "phaseTime", config.downwardSlashWindup);
        timing.DownwardSlash();
        Check(!timing.SlashPreparing, "Insufficient stagger time rejects Slash without starting windup.");
        SetRun(timing, "phaseTime", config.staggerTime);
        timing.DownwardSlash();
        Check(timing.SlashPreparing, "Rejected input preserves the stagger use.");
        timing.Tick(config.downwardSlashWindup, Vector2.zero);
        timing.Tick(config.staggerTime, Vector2.zero);
        OpenGuard(timing);
        Check(timing.CanSlash, "A new stagger restores one Slash use.");

        var finish = BossCheckpoint(config, true);
        OpenGuard(finish);
        SetRun(finish, "<EnemyHealth>k__BackingField", 1);
        finish.DownwardSlash();
        finish.Tick(config.downwardSlashWindup, Vector2.zero);
        finish.DownwardSlash();
        finish.Attack();
        finish.Tick(1, Vector2.zero);
        Check(finish.State == HuntRun.Screen.Victory && finish.Progress.material == config.hard.reward,
            "Slash finisher shares the victory path and pays exactly once.");
        var legacy = new HuntRun(config, new HuntProgress { hardUnlocked = true, material = 7, weapon = 2 });
        Check(legacy.SlashUnlocked && legacy.Progress.material == 7 && legacy.Progress.weapon == 2,
            "Legacy unlock derives Slash without changing materials or upgrades.");
    }

    private static void Win(HuntConfig config, HuntRun hunt)
    {
        for (int step = 0; step < 1800 && hunt.State == HuntRun.Screen.Battle; step++)
            PlayStep(config, hunt);
        Check(hunt.State == HuntRun.Screen.Victory, "Hunt can be completed from its starting state.");
    }

    private static void PlayStep(HuntConfig config, HuntRun hunt)
    {
        Vector2 toEnemy = hunt.EnemyPosition - hunt.PlayerPosition;
        if (hunt.Guard > 0)
            hunt.Skill();
        else if (toEnemy.magnitude <= config.attackRange)
            hunt.Attack();
        Vector2 direction = toEnemy.normalized;
        if (hunt.Phase == HuntRun.EnemyPhase.Warning && hunt.Guard > 0)
            direction = -direction;
        else if (toEnemy.magnitude <= config.attackRange * 0.6f)
            direction = Vector2.zero;
        hunt.Tick(0.05f, direction);
    }

    private static void Approach(HuntConfig config, HuntRun hunt, float range)
    {
        for (int step = 0; step < 100 && Vector2.Distance(hunt.EnemyPosition, hunt.PlayerPosition) > range; step++)
            hunt.Tick(0.05f, (hunt.EnemyPosition - hunt.PlayerPosition).normalized);
    }

    private static void Check(bool condition, string text)
    {
        if (!condition)
            throw new InvalidOperationException(text);
        Debug.Log("PASS " + text);
    }
}
