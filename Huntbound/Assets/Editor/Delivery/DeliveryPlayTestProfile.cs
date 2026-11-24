using System;
using System.IO;
using UnityEditor;
using UnityEngine;

// Editor-only setup for the three grid regressions, never a production profile selector.
public static class DeliveryPlayTestProfile
{
    private const string State = "DeliveryPlayTestProfile.";
    private sealed class BlockedStore : IDeliveryProgressStore
    {
        public string Read() => null;
        public void CompareExchange(string expected, string replacement) => throw new IOException("Test profile setup did not finish.");
    }
    [Serializable] private sealed class Report
    {
        public string owner, profileId, profileFile, fixtureRunId, unityVersion;
        public bool modelMainUnlockFixture = true;
    }
    private static string CheckedEvidence()
    {
        var project = Directory.GetParent(Application.dataPath);
        var task = project?.Parent;
        if (!Application.isEditor || project?.Name != "Huntbound" || task?.Parent?.Name != "evidence" ||
            !Application.dataPath.Replace('\\', '/').Contains("/evidence/"))
            throw new InvalidOperationException("Automatic grid verification requires a separate evidence/<task>/Huntbound Editor project.");
        string requested = Environment.GetEnvironmentVariable("DELIVERY_PLAY_EVIDENCE");
        if (string.IsNullOrWhiteSpace(requested) || !Path.IsPathRooted(requested))
            throw new InvalidOperationException("Set an explicit absolute DELIVERY_PLAY_EVIDENCE under the current evidence task.");
        string output = Path.GetFullPath(requested).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string prefix = Path.GetFullPath(task.FullName).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!(output + Path.DirectorySeparatorChar).StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
            (output + Path.DirectorySeparatorChar).StartsWith(project.FullName + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Test evidence/profiles must stay inside this task and outside its Unity project.");
        return output;
    }
    public static void Prepare(string ownerKey)
    {
        string output = CheckedEvidence(); // Validate before any scene change or entering Play.
        if (string.IsNullOrWhiteSpace(ownerKey)) throw new ArgumentException("Missing test owner.");
        SessionState.SetString(State + "Owner", ownerKey);
        SessionState.SetString(State + "Evidence", output);
        SessionState.SetString(State + "Profile", Guid.NewGuid().ToString("D"));
        SessionState.SetString(State + "Directory", Path.Combine(output, "profiles", Guid.NewGuid().ToString("N")));
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        string owner = SessionState.GetString(State + "Owner", "");
        if (string.IsNullOrEmpty(owner) || !SessionState.GetBool(owner, false)) return;
        try
        {
            // Install a nonpersistent, write-blocked profile first. A later setup exception
            // must never let HuntView.Start fall back to the real default profile.
            DeliveryProgressIntegration.OverrideForTests(new DeliveryProgressIntegration(Guid.NewGuid().ToString("D"), new BlockedStore()));
            string output = CheckedEvidence();
            if (output != SessionState.GetString(State + "Evidence", "")) throw new InvalidOperationException("Evidence changed while entering Play.");
            string directory = Path.GetFullPath(SessionState.GetString(State + "Directory", ""));
            string prefix = Path.Combine(output, "profiles") + Path.DirectorySeparatorChar;
            if (!directory.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Invalid dedicated profile directory.");
            string profile = SessionState.GetString(State + "Profile", "");
            string file = Path.Combine(directory, "progress.json");
            var integration = new DeliveryProgressIntegration(profile, new DeliveryProgressStore(file), _ => 0);
            DeliveryProgressIntegration.OverrideForTests(integration);
            var fixture = integration.Progress.BeginRun(Guid.NewGuid(), integration.Definition.mainActivityId, DeliveryProgressEntryKind.Product);
            integration.Progress.MarkSupervisorDefeated(fixture);
            integration.Progress.ConfirmCompletion(fixture);
            if (!integration.Progress.IsGridUnlocked || integration.Progress.Snapshot.owned.Count != 0)
                throw new InvalidOperationException("Model unlock setup failed or paid an unexpected badge.");
            File.WriteAllText(Path.Combine(directory, "setup.json"), JsonUtility.ToJson(new Report
            { owner = owner, profileId = profile, profileFile = file, fixtureRunId = fixture.RunId, unityVersion = Application.unityVersion }, true));
            Debug.Log("GRID TEST PROFILE READY " + owner + " FILE " + file + " MODEL MAIN UNLOCK FIXTURE; actual main combat is not claimed.");
        }
        catch (Exception error)
        {
            Debug.LogException(error); Release(owner); SessionState.EraseBool(owner); EditorApplication.Exit(1);
        }
    }
    public static void Release(string ownerKey)
    {
        if (SessionState.GetString(State + "Owner", "") != ownerKey) return;
        foreach (string field in new[] { "Owner", "Evidence", "Profile", "Directory" }) SessionState.EraseString(State + field);
        // Keep the installed test instance until this Editor exits; do not restore a real profile.
    }
}
