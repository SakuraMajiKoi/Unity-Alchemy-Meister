using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CanonicalSave564Tests
{
    private sealed class Vfs : IReadOnlyVfs
    {
        public VfsEntry ResolveNumeric(int id) => throw new InvalidOperationException("Unexpected save resource resolution");
        public VfsEntry Resolve(string id) => throw new InvalidOperationException("Unexpected save resource resolution");
        public bool TryResolve(string id, out VfsEntry entry) { entry = null!; return false; }
        public byte[] ReadAllBytes(string id) => throw new InvalidOperationException("Unexpected save resource read");
    }

    private sealed class Owner : ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs { get; }
        public Sys4Vm Vm { get; }
        internal Owner(IReadOnlyVfs vfs, Sys4Vm vm) { Vfs = vfs; Vm = vm; }
        public void ApplyInput(Sys4InputSnapshot input) => throw new InvalidOperationException("Save test does not apply input");
        public Sys4VmTrace StepFrame(int budget) => throw new InvalidOperationException("Save test does not step VM");
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame() => throw new InvalidOperationException("Save test does not present a frame");
        public void Dispose() { }
    }

    internal static void Run(string output)
    {
        var originalRoot = TitleAssetResolver.WorkspaceRoot;
        var scratch = Path.Combine(output, "save-sentinels");
        if(Directory.Exists(scratch))throw new InvalidOperationException("Fresh save evidence required.");
        var existingRoot = Path.Combine(scratch, "existing");
        var absentRoot = Path.Combine(scratch, "absent");
        var existingSaveDirectory = Path.Combine(existingRoot, "Ported Game", "Saves");
        var absentSaveDirectory = Path.Combine(absentRoot, "Ported Game", "Saves");
        try
        {
            Directory.CreateDirectory(existingSaveDirectory);
            TitleAssetResolver.WorkspaceRoot = existingRoot;
            var explicitPath = Path.Combine(existingSaveDirectory, "CANONICAL-564.KPS");
            var quickPath = Path.Combine(existingSaveDirectory, WorkspaceSaveService.QuickSaveFileName);
            var sentinels = new Dictionary<string, byte[]>
            {
                [explicitPath] = new byte[] { 0x11, 0x22, 0x33 },
                [explicitPath + ".tmp"] = new byte[] { 0x44, 0x55 },
                [explicitPath + ".bak"] = new byte[] { 0x66, 0x77, 0x88 },
                [quickPath] = new byte[] { 0x91, 0x92 },
                [quickPath + ".tmp"] = new byte[] { 0x93, 0x94 },
                [quickPath + ".bak"] = new byte[] { 0x95, 0x96 }
            };
            foreach (var pair in sentinels)
                File.WriteAllBytes(pair.Key, pair.Value);

            var vfs = new Vfs();
            var session = new GameSession(vfs);
            var vm = new Sys4Vm();
            session.AttachCanonicalOwner(new Owner(vfs, vm));
            if (!session.HasCanonicalSession || session.Prologue != null)
                throw new InvalidOperationException("CanonicalSave564: fixture did not adopt a canonical owner");

            Reject(() => WorkspaceSaveService.Save(session, vfs, explicitPath), "Save rejects canonical owner");
            Reject(() => WorkspaceSaveService.SaveQuick(session, vfs), "SaveQuick rejects canonical owner");
            foreach (var pair in sentinels)
                if (!File.Exists(pair.Key) || !File.ReadAllBytes(pair.Key).SequenceEqual(pair.Value))
                    throw new InvalidOperationException($"CanonicalSave564: sentinel changed: {Path.GetFileName(pair.Key)}");

            TitleAssetResolver.WorkspaceRoot = absentRoot;
            var absentTarget = Path.Combine(absentSaveDirectory, "CANONICAL-564.KPS");
            Reject(() => WorkspaceSaveService.Save(session, vfs, absentTarget), "Save rejects before creating absent save directory");
            Reject(() => WorkspaceSaveService.SaveQuick(session, vfs), "SaveQuick rejects before creating absent save directory");
            if (Directory.Exists(absentSaveDirectory) || Directory.Exists(Path.GetDirectoryName(absentTarget)!))
                throw new InvalidOperationException("CanonicalSave564: rejected save created the absent save directory");
            session.EndCanonicalSession();
            File.WriteAllText(Path.Combine(output,"canonical-save564.json"),System.Text.Json.JsonSerializer.Serialize(new {status="PASS",checks=12,scope="Canonical adoption, four Save/SaveQuick rejections, six unchanged sentinel files and absent directory; fake owner, no checkpoint acceptance."}));
            Console.WriteLine("PASS 12 canonical save rejection checks");
        }
        finally
        {
            TitleAssetResolver.WorkspaceRoot = originalRoot;
        }
    }

    private static void Reject(Action action, string name)
    {
        try { action(); }
        catch (InvalidOperationException) { return; }
        throw new InvalidOperationException("CanonicalSave564: " + name);
    }
}
