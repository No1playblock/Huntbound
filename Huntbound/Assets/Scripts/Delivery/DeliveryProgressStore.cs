using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public interface IDeliveryProgressStore
{
    // Null means genuinely absent, never unreadable/corrupt. Failure must throw.
    string Read();
    // All-or-nothing snapshot replacement. A stale expected payload must throw.
    void CompareExchange(string expected, string replacement);
}

// Standalone file store, deliberately separate from HuntProgress and PlayerPrefs.
// Corrupt/unknown data fails closed; backups and leftover temp files are never silently promoted.
public sealed class DeliveryProgressStore : IDeliveryProgressStore
{
    [Serializable] private sealed class Envelope { public int format = 1; public string payload, sha256; }
    public string FilePath { get; }
    public DeliveryProgressStore(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !Path.IsPathRooted(filePath)) throw new ArgumentException("Use an explicit absolute progress path.");
        FilePath = Path.GetFullPath(filePath);
    }
    public static DeliveryProgressStore ForProfile(string profileId)
    {
        if (!Guid.TryParseExact(profileId, "D", out var id) || id == Guid.Empty) throw new ArgumentException("Profile ID must be a nonempty GUID in D format.");
        return new DeliveryProgressStore(Path.Combine(Application.persistentDataPath, "DeliveryProgress", "v1", profileId + ".json"));
    }
    public string Read()
    {
        try { return Decode(File.ReadAllText(FilePath, Encoding.UTF8)); }
        catch (FileNotFoundException) { return Missing(); }
        catch (DirectoryNotFoundException) { return Missing(); }
    }
    private string Missing()
    {
        // Do not treat an existing directory or a lost primary with a recovery backup as a new profile.
        if (Directory.Exists(FilePath) || File.Exists(FilePath + ".bak")) throw new IOException("Progress primary is missing; explicit recovery required.");
        return null;
    }
    public void CompareExchange(string expected, string replacement)
    {
        if (string.IsNullOrWhiteSpace(replacement)) throw new ArgumentException("Cannot save empty progress.");
        string directory = Path.GetDirectoryName(FilePath); Directory.CreateDirectory(directory);
        // Cooperating processes/writers share this lock; don't delete it while writers may exist.
        using var gate = new FileStream(FilePath + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        if (!string.Equals(Read(), expected, StringComparison.Ordinal)) throw new IOException("Progress changed; reload and retry the same expedition.");
        string temporary = FilePath + ".tmp-" + Guid.NewGuid().ToString("N");
        try
        {
            string envelope = JsonUtility.ToJson(new Envelope { payload = replacement, sha256 = Hash(replacement) });
            byte[] bytes = new UTF8Encoding(false).GetBytes(envelope);
            using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            { output.Write(bytes, 0, bytes.Length); output.Flush(true); }
            if (File.Exists(FilePath)) File.Replace(temporary, FilePath, FilePath + ".bak");
            else File.Move(temporary, FilePath);
            if (Read() != replacement) throw new IOException("Progress replacement readback failed.");
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
    private static string Decode(string json)
    {
        Envelope envelope;
        try { envelope = JsonUtility.FromJson<Envelope>(json); }
        catch (Exception error) { throw new IOException("Unreadable delivery progress envelope.", error); }
        if (envelope == null || envelope.format != 1 || string.IsNullOrWhiteSpace(envelope.payload) || Hash(envelope.payload) != envelope.sha256)
            throw new IOException("Corrupt or unsupported delivery progress envelope; explicit recovery required.");
        return envelope.payload;
    }
    public static string Hash(string value)
    {
        using var hash = SHA256.Create();
        return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(value ?? ""))).Replace("-", "").ToLowerInvariant();
    }
}
