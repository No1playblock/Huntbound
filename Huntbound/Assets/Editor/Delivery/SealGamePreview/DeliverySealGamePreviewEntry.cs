using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Delivery.SealGamePreview
{
    [Serializable] public sealed class Catalog
    {
        public string id;
        public double preparationSeconds;
        public int health1, health2, guard1, guard2;
        public float restSeconds;
        public Vector2 playerSpawn, enemySpawn, facing;
        public DeliverySealViewSettings view;
    }
    [InitializeOnLoad] public static class DeliverySealGamePreviewEntry
    {
        private const string OpenKey = "CODE093.Interactive";
        public const string AssetRoot = "Assets/Editor/Delivery/SealGamePreview/";
        static DeliverySealGamePreviewEntry() { if (SessionState.GetBool(OpenKey, false)) EditorApplication.update += StartView; }
        public static void Guard()
        {
            if (!Application.dataPath.Replace('\\', '/').EndsWith("/evidence/CODE-093/Huntbound/Assets", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Use only CODE-093's isolated product clone.");
        }
        public static Catalog LoadCatalog() => JsonUtility.FromJson<Catalog>(File.ReadAllText(Path.Combine(Application.dataPath, "Editor/Delivery/SealGamePreview/Catalog.json")));
        public static DeliverySealChallengeDefinition LoadDefinition()
        {
            var data = LoadCatalog();
            if (data == null || data.id != "TEST-CODE093-C-GAMEVIEW" || data.restSeconds <= 0 || data.health1 <= 0 || data.health2 <= 0 || data.guard1 < 0 || data.guard2 < 0)
                throw new ArgumentException("Invalid C game-view TEST catalog.");
            // Read current art/attack/range/camera configuration; never edit FirstRoom or LemMotion.
            var first = DeliveryConfig.Load();
            var boss = DeliverySupervisorConfig.Load().ApplyTo(first);
            foreach (var config in new[] { first, boss })
            {
                config.enemyRest = data.restSeconds; config.playerSpawn = data.playerSpawn; config.enemySpawn = data.enemySpawn;
                config.initialForward = data.facing; config.resendHpBonus = 0;
            }
            first.enemyHealth = data.health1; first.enemyGuard = data.guard1;
            boss.enemyHealth = data.health2; boss.enemyGuard = data.guard2;
            return new DeliverySealChallengeDefinition { id = data.id, testOnly = true, preparationSeconds = data.preparationSeconds,
                rewardContract = "TEST-NO-PRODUCT-REWARD", rewardQuantity = 0,
                rounds = new[] { new DeliverySealChallengeRound { id = "TEST-ELITE", combat = first }, new DeliverySealChallengeRound { id = "TEST-SUPERVISOR", combat = boss } } }.Snapshot();
        }
        public static UIDocument CreateOwner()
        {
            var template = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/Scenes/HuntPanel.asset");
            if (template == null) throw new ArgumentException("Missing product PanelSettings template.");
            var panel = UnityEngine.Object.Instantiate(template);
            var owner = new GameObject("CODE093 verification UI owner").AddComponent<UIDocument>();
            owner.panelSettings = panel; return owner;
        }
        [MenuItem("Tools/Delivery/C game-view isolated verification")]
        public static void Open()
        {
            Guard(); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SessionState.SetBool(OpenKey, true); EditorApplication.update -= StartView; EditorApplication.update += StartView;
            EditorApplication.EnterPlaymode();
        }
        private static void StartView()
        {
            if (!EditorApplication.isPlaying) return;
            Guard(); Application.runInBackground = true;
            SessionState.SetBool(OpenKey, false); EditorApplication.update -= StartView;
            var owner = CreateOwner(); DeliveryView.OpenSealChallengeVerification(owner, LoadDefinition(), LoadCatalog().view);
        }
    }
}
