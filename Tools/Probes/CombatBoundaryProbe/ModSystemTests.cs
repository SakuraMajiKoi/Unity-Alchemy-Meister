using System.Buffers.Binary;
using System.Text;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Layer configuration (Append -> Patch -> Mods) and VFS layering checks on synthetic temp trees, the blur-fallback bound
// classifier, and real-data checks: with no config.ini the configured VFS resolves every logical name exactly as the
// historical flat-root VFS, except the append-archive names, which only the configured VFS mounts. Never writes into
// Ported Game; only the output directory is written.
internal static class ModSystemTests
{
    internal static void Run(string root, string output)
    {
        var checks = 0; void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException("Mod system: " + why); }
        bool Throws<T>(Action a) where T : Exception { try { a(); return false; } catch (T) { return true; } }
        string Message(Action a) { try { a(); return ""; } catch (Exception ex) { return ex.Message; } }
        PortLayerConfiguration P(params string[] lines) => PortLayerConfiguration.Parse(lines, "fixture.ini");

        // Configuration parsing.
        var d = PortLayerConfiguration.Default; Check(d.Enabled && d.IsDefault && d.Entries.Values.All(e => e.Count == 0), "defaults: enabled, built-ins implied, no external layer");
        var c = P("; c", "[General]", "Enabled = off ; trailing", "", "[Append]", "Original:APPEND01 = true", "[Patch]", "Original:Patch=0", "P1 = yes", "[Mods]", "B = true", "A = no");
        Check(!c.Enabled && !c.IsDefault && string.Join(",", c.Entries[VfsLayerKind.Patch].Select(f => f.Name + ":" + f.Enabled)) == "Original:Patch:False,P1:True" &&
              string.Join(",", c.Entries[VfsLayerKind.Mod].Select(f => f.Name + ":" + f.Enabled)) == "B:True,A:False" && c.Entries[VfsLayerKind.Append].Count == 1, "values, comments, sections and order");
        foreach (var bad in new[] { new[] { "[Mods]", "A = maybe" }, new[] { "Enabled = true" }, new[] { "[Other]" }, new[] { "[General]", "Unknown = true" },
                     new[] { "[Mods]", "A = true", "a = false" }, new[] { "[Mods]", "../x = true" }, new[] { "[Patch]", "a/b = true" }, new[] { "[Mods", "x=1" },
                     new[] { "[Mods]", "noequals" }, new[] { "[Mods]", "Original:Patch = true" }, new[] { "[Patch]", "Original:Other = true" }, new[] { "[ModFolders]" } })
            Check(Throws<InvalidDataException>(() => P(bad)), "rejects " + string.Join("|", bad));
        Check(P("[Patch]", "X = true", "[Mods]", "X = true").Entries.Values.Sum(e => e.Count) == 2, "the same name may appear in different sections");

        // Layering on a synthetic content root: Original Game/Kamidori + Append/Patch/Mods/Remaster.
        var t = Path.Combine(output, "tree"); if (Directory.Exists(t)) Directory.Delete(t, true);
        var data = PortLayerConfiguration.GameDataDirectory(t); var remaster = Path.Combine(t, "Remaster");
        void W(string path, string text) { Directory.CreateDirectory(Path.GetDirectoryName(path)!); File.WriteAllText(path, text); }
        void Info(string dir, string games) => W(Path.Combine(dir, "info.ini"), $"[Info]\nName = fixture\nGames = {games}\n");
        WriteIndex(Path.Combine(data, "SYS4INI.BIN"), "S4IC", 0, "DATA1.ALF", ("BASE.BIN", "base-archive"), ("PATCHED.BIN", "patched-archive"));
        WriteIndex(Path.Combine(data, "APPEND01.AAI"), "S4AC", 1, "APPEND01.ALF", ("$1$AUTORUN.BIN", "append1-autorun"), ("$1$A.BIN", "append1-a"), ("$1$B.BIN", "append1-b"));
        W(Path.Combine(data, "patch", "PATCHED.BIN"), "patch"); W(Path.Combine(data, "BASE.BIN"), "patch-root"); W(Path.Combine(data, "$1$A.BIN"), "patch-append1-a");
        W(Path.Combine(data, "SYS4RK.BIN"), "base-loose"); W(Path.Combine(data, "ARO.BIN.aroduc"), "aroduc");
        string Ext(string kind, string name) => Path.Combine(t, kind, name);
        W(Path.Combine(Ext("Mods", "M"), "PATCHED.BIN"), "mod"); Info(Ext("Mods", "M"), "Kamidori");
        W(Path.Combine(Ext("Mods", "Unlisted"), "SYS4RK.BIN"), "unlisted"); Info(Ext("Mods", "Unlisted"), "Kamidori");
        W(Path.Combine(Ext("Patch", "P"), "BASE.BIN"), "ext-patch"); W(Path.Combine(Ext("Patch", "P"), "patch", "$1$B.BIN"), "ext-patch-append1-b"); Info(Ext("Patch", "P"), "OtherGame, kamidori");
        WriteIndex(Path.Combine(Ext("Append", "E"), "EXTRA.AAI"), "S4AC", 2, "EXTRA.ALF", ("$2$AUTORUN.BIN", "append2-autorun"), ("$2$X.BIN", "append2-x"));
        W(Path.Combine(Ext("Append", "E"), "$2$LOOSE.BIN"), "append2-loose"); Info(Ext("Append", "E"), "Kamidori");
        W(Path.Combine(Ext("Mods", "NoInfo"), "BASE.BIN"), "x"); W(Path.Combine(Ext("Mods", "Foreign"), "BASE.BIN"), "x"); Info(Ext("Mods", "Foreign"), "OtherGame");
        string Read(LegacyGameVfs v, string id) => v.TryResolve(id, out var e) ? Encoding.ASCII.GetString(e.ReadAllBytes()) : "<missing>";
        LegacyGameVfs Vfs(PortLayerConfiguration cfg) => new(data, cfg.ActiveLayers(t, data), remaster);

        var def = Vfs(PortLayerConfiguration.Default);
        Check(def.LayerSummary == "append=[Original:APPEND01] patch=[Original:Patch] mods=[]", "defaults mount every built-in append and the built-in patch: " + def.LayerSummary);
        Check(Read(def, "$1$A.BIN") == "patch-append1-a" && Read(def, "$1$B.BIN") == "append1-b" && Read(def, "BASE.BIN") == "patch-root" && Read(def, "PATCHED.BIN") == "patch" &&
              Read(def, "SYS4RK.BIN") == "base-loose" && Read(def, "ARO.BIN") == "<missing>", "patch over append over base; *.aroduc is never resolved (native age.exe has no aroduc tier)");
        Check(def.Resolve("$1$B.BIN").SourceKind == VfsSourceKind.AppendArchive && def.Resolve("BASE.BIN").SourceKind == VfsSourceKind.OriginalLoose, "source kinds");
        Check(Encoding.ASCII.GetString(def.ResolveNamespaced(0x01000002).ReadAllBytes()) == "append1-b" && Encoding.ASCII.GetString(def.ResolveNamespaced(0x01000001).ReadAllBytes()) == "patch-append1-a" &&
              Throws<FileNotFoundException>(() => def.ResolveNamespaced(0x02000000)) && Throws<FileNotFoundException>(() => def.ResolveNamespaced(0x01000003)), "namespaced IDs: exact local entry, name overrides, unmounted namespace");
        var patchOff = Vfs(P("[Append]", "Original:APPEND01 = true", "[Patch]", "Original:Patch = false"));
        Check(Read(patchOff, "$1$A.BIN") == "append1-a" && Read(patchOff, "BASE.BIN") == "base-archive" && Read(patchOff, "PATCHED.BIN") == "patched-archive" &&
              Read(patchOff, "ARO.BIN") == "<missing>" && Read(patchOff, "SYS4RK.BIN") == "base-loose", "patch off: append and base content, base-install loose files remain");
        var appendOff = Vfs(P("[Patch]", "Original:Patch = true"));
        Check(Read(appendOff, "$1$A.BIN") == "<missing>" && Read(appendOff, "$1$B.BIN") == "<missing>" && Read(appendOff, "BASE.BIN") == "patch-root", "append off hides the append and the patch's files for it");
        var master = Vfs(P("[General]", "Enabled = false", "[Append]", "Original:APPEND01 = true", "[Patch]", "Original:Patch = true", "[Mods]", "M = true"));
        Check(master.Layers.Count == 0 && Read(master, "BASE.BIN") == "base-archive" && Read(master, "$1$B.BIN") == "<missing>" && Read(master, "SYS4RK.BIN") == "base-loose", "master switch off: base game only");
        var full = Vfs(P("[Append]", "E = true", "Original:APPEND01 = true", "[Patch]", "P = true", "Original:Patch = true", "[Mods]", "M = true", "Unlisted = false"));
        Check(Read(full, "PATCHED.BIN") == "mod" && Read(full, "BASE.BIN") == "ext-patch" && Read(full, "$1$B.BIN") == "ext-patch-append1-b" && Read(full, "$1$A.BIN") == "patch-append1-a" &&
              Read(full, "$2$X.BIN") == "append2-x" && Read(full, "$2$LOOSE.BIN") == "append2-loose" && Read(full, "SYS4RK.BIN") == "base-loose", "external layers: mods over patches over appends, list order inside a kind");
        Check(full.Resolve("BASE.BIN").SourceKind == VfsSourceKind.Patch && full.Resolve("$2$LOOSE.BIN").SourceKind == VfsSourceKind.AppendLoose, "external source kinds");
        var swapped = Vfs(P("[Patch]", "Original:Patch = true", "P = true"));
        Check(Read(swapped, "BASE.BIN") == "patch-root" && Read(swapped, "$1$B.BIN") == "<missing>", "patch priority follows list order; external patch for a disabled append stays hidden");

        // Layer errors: missing folders, info files, foreign layers, double loading.
        Check(Throws<DirectoryNotFoundException>(() => P("[Mods]", "Gone = true").ActiveLayers(t, data)) && P("[Mods]", "Gone = false").ActiveLayers(t, data).Count == 0, "an enabled missing folder is an error; a disabled one is ignored");
        Check(Throws<FileNotFoundException>(() => P("[Mods]", "NoInfo = true").ActiveLayers(t, data)), "an external layer without info.ini is rejected");
        Check(Message(() => P("[Mods]", "Foreign = true").ActiveLayers(t, data)).Contains("does not list game 'Kamidori'"), "a layer for another game is rejected");
        Check(Throws<FileNotFoundException>(() => P("[Append]", "Original:APPEND09 = true").ActiveLayers(t, data)), "an enabled missing built-in append is an error");
        WriteIndex(Path.Combine(Ext("Append", "Dup"), "COPY.AAI"), "S4AC", 1, "COPY.ALF", ("$1$OTHER.BIN", "other")); Info(Ext("Append", "Dup"), "Kamidori");
        Check(Message(() => P("[Append]", "Original:APPEND01 = true", "Dup = true").ActiveLayers(t, data)).Contains("namespace 1 is mounted twice"), "one append namespace mounts once");
        foreach (var file in PortLayerConfiguration.BuiltInPatchFiles(data))
        {
            var target = Path.Combine(Ext("Patch", "Copy"), Path.GetRelativePath(data, file)); Directory.CreateDirectory(Path.GetDirectoryName(target)!); File.Copy(file, target);
        }
        Info(Ext("Patch", "Copy"), "Kamidori");
        Check(PortLayerConfiguration.BuiltInPatchFiles(data).Count == 4, "built-in patch files: patch/, *.aroduc, $n$ and archive-replacing root files (not SYS4RK/indexes)");
        Check(Message(() => P("[Patch]", "Original:Patch = true", "Copy = true").ActiveLayers(t, data)).Contains("'Copy' is a copy of 'Original:Patch'"), "a copy of the built-in patch is double loading");
        Check(P("[Patch]", "Original:Patch = false", "Copy = true").ActiveLayers(t, data).Count == 1, "the copy alone loads");
        W(Path.Combine(Ext("Mods", "M2"), "PATCHED.BIN"), "mod"); Info(Ext("Mods", "M2"), "Kamidori");
        Check(Message(() => P("[Mods]", "M = true", "M2 = true").ActiveLayers(t, data)).Contains("'M2' is a copy of 'M'"), "two identical mod folders are double loading");
        W(Path.Combine(Ext("Mods", "M2"), "PATCHED.BIN"), "mod2");
        Check(P("[Mods]", "M = true", "M2 = true").ActiveLayers(t, data).Count == 2, "same paths, different bytes is not a copy");

        // Real data. Until the installation moves into Original Game/Kamidori the flat folder is used (reported in the output).
        var portedGame = Path.Combine(root, "Ported Game");
        var game = Directory.Exists(PortLayerConfiguration.GameDataDirectory(portedGame)) ? PortLayerConfiguration.GameDataDirectory(portedGame) : Path.Combine(portedGame, "Original Game");
        var none = Path.Combine(output, "empty");
        var legacy = new LegacyGameVfs(game, Path.Combine(none, "Mods"), Path.Combine(none, "Remaster"));
        var configured = new LegacyGameVfs(game, PortLayerConfiguration.Default.ActiveLayers(none, game), Path.Combine(none, "Remaster"));
        var mounts = configured.Layers.SelectMany(l => l.Mounts).ToArray();
        Check(string.Join(",", mounts.Select(m => m.Namespace)) == "1,2,3", "real data mounts APPEND01-03 as namespaces 1,2,3");
        var appendNames = new HashSet<string>(mounts.SelectMany(m => m.EntryNames), StringComparer.OrdinalIgnoreCase);
        var index = Sys4IndexReader.Read(File.ReadAllBytes(Path.Combine(game, "SYS4INI.BIN")));
        var names = index.Entries.Select(e => e.Name).Concat(appendNames).Concat(Directory.EnumerateFiles(game, "*", SearchOption.AllDirectories).Select(p => Path.GetRelativePath(game, p).Replace('\\', '/')))
            .Select(n => n.StartsWith("patch/", StringComparison.OrdinalIgnoreCase) ? n.Substring(6) : n).Select(n => n.EndsWith(".aroduc", StringComparison.OrdinalIgnoreCase) ? n[..^7] : n).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        static string Outcome(LegacyGameVfs v, string n) { try { return v.TryResolve(n, out var e) ? $"{e.SourceKind}|{e.SourcePath}|{e.Offset}|{e.Length}" : "missing"; } catch (Exception ex) { return "throws " + ex.GetType().Name + ": " + ex.Message; } }
        var differences = names.Where(n => Outcome(legacy, n) != Outcome(configured, n)).ToArray();
        var newlyMounted = differences.Count(n => appendNames.Contains(n) && Outcome(legacy, n) == "missing" && Outcome(configured, n).StartsWith("AppendArchive|", StringComparison.Ordinal));
        Check(newlyMounted == differences.Length, $"default configuration equals the historical VFS except newly mounted append entries ({differences.Length - newlyMounted} other differences)");
        var throwing = names.Count(n => Outcome(legacy, n).StartsWith("throws", StringComparison.Ordinal));
        var unreadable = appendNames.Count(n => Outcome(configured, n).StartsWith("throws", StringComparison.Ordinal));
        Check(unreadable == 0, $"every append entry range lies inside its archive ({unreadable} do not)");
        foreach (var autorun in new[] { "$1$AUTORUN.BIN", "$2$AUTORUN.BIN", "$3$AUTORUN.BIN" })
            Check(Sys4Header.Parse(configured.ReadAllBytes(autorun)) != null, autorun + " parses as a SYS4 script");
        var builtInPatch = PortLayerConfiguration.BuiltInPatchFiles(game);
        var offPatch = new LegacyGameVfs(game, P("[Append]", "Original:APPEND01 = true", "Original:APPEND02 = true", "Original:APPEND03 = true").ActiveLayers(none, game), Path.Combine(none, "Remaster"));
        var looseUnderOff = names.Where(n => Outcome(offPatch, n).StartsWith("OriginalLoose", StringComparison.Ordinal)).OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToArray();
        var missingUnderOff = names.Count(n => Outcome(offPatch, n) == "missing");
        Check(offPatch.Resolve("SYSTEM4.BIN").SourceKind == VfsSourceKind.OriginalArchive && offPatch.Resolve("$1$AUTORUN.BIN").SourceKind == VfsSourceKind.AppendArchive, "patch off: base and append archives");

        // Blur fallback bounds (native arithmetic from the defensive investigation).
        Check(Sys4NativeBlurKernelBounds.NativeDimension(int.MaxValue) == -1 && Sys4NativeBlurKernelBounds.NativeDimension(100) == 201, "native wrapped dimension");
        Check(Sys4NativeBlurKernelBounds.CheckLength(0) == Sys4BlurKernelVerdict.Copy && Sys4NativeBlurKernelBounds.CheckLength(-1) == Sys4BlurKernelVerdict.NegativeLength, "zero copies, negative is the native error");
        Check(Sys4NativeBlurKernelBounds.CheckLength(int.MaxValue) == Sys4BlurKernelVerdict.DimensionOverflow && Sys4NativeBlurKernelBounds.CheckLength(1073741823) == Sys4BlurKernelVerdict.SquareOverflow, "INT_MAX wraps; 2^30-1 overflows the square");
        Check(Sys4NativeBlurKernelBounds.CheckLength(16383) == Sys4BlurKernelVerdict.Valid && Sys4NativeBlurKernelBounds.CheckLength(16384) == Sys4BlurKernelVerdict.AllocationOverflow && Sys4NativeBlurKernelBounds.CheckLength(23169) == Sys4BlurKernelVerdict.AllocationOverflow && Sys4NativeBlurKernelBounds.CheckLength(23170) == Sys4BlurKernelVerdict.SquareOverflow, "allocation and square boundaries");
        Check(Sys4NativeBlurKernelBounds.CheckLength(100) == Sys4BlurKernelVerdict.Valid && Sys4NativeBlurKernelBounds.KernelBytes(100) == 16L * 201 * 201, "AIM's authored Length 100 is valid; byte budget");
        Check(Sys4NativeBlurKernelBounds.CheckKernel(0, 0) == Sys4BlurKernelVerdict.EmptyKernel && Sys4NativeBlurKernelBounds.CheckKernel(3, 0) == Sys4BlurKernelVerdict.EmptyKernel && Sys4NativeBlurKernelBounds.CheckKernel(1, 255) == Sys4BlurKernelVerdict.Valid, "empty kernels are rejected before averaging");
        Directory.Delete(t, true);
        File.WriteAllText(Path.Combine(output, "mod-system-tests.json"), JsonSerializer.Serialize(new
        {
            status = "PASS", checks, gameData = game, names = names.Length, appendEntries = appendNames.Count, newlyMountedAppendEntries = newlyMounted, throwingInBoth = throwing,
            builtInPatchFiles = builtInPatch.Count, patchOff = new { originalLoose = looseUnderOff, missing = missingUnderOff },
            scope = "Config parsing, synthetic layering (Append/Patch/Mods, info.ini, double loading), real-data default comparison with the historical VFS, append mounts, blur fallback bounds; no Unity/player run"
        }, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"PASS mod system checks={checks} names={names.Length} newlyMountedAppend={newlyMounted} builtInPatchFiles={builtInPatch.Count} patchOff loose={looseUnderOff.Length} missing={missingUnderOff}");
    }

    // Synthetic SYS4 index (S4IC base or S4AC append) whose single archive holds the given files back to back. LZSS stream of
    // literals only; the compression triple sits at 0x10C, after the namespace word at 0x108.
    private static void WriteIndex(string path, string magic, int ns, string archive, params (string Name, string Text)[] files)
    {
        var blob = new List<byte>(); void U32(uint v) { var b = new byte[4]; BinaryPrimitives.WriteUInt32LittleEndian(b, v); blob.AddRange(b); }
        void Name(string s, int size) { var b = new byte[size]; Encoding.ASCII.GetBytes(s).CopyTo(b, 0); blob.AddRange(b); }
        U32(1); Name(archive, 0x100); U32((uint)files.Length);
        var offset = 0u; var content = new List<byte>();
        foreach (var (name, text) in files)
        {
            var bytes = Encoding.ASCII.GetBytes(text);
            Name(name, 0x40); U32(0); U32(0); U32(offset); U32((uint)bytes.Length); offset += (uint)bytes.Length; content.AddRange(bytes);
        }
        var compressed = new List<byte>();
        for (var i = 0; i < blob.Count; i += 8) { compressed.Add(0xFF); compressed.AddRange(blob.Skip(i).Take(8)); }
        var header = new byte[0x118];
        Encoding.ASCII.GetBytes(magic).CopyTo(header, 0);
        BinaryPrimitives.WriteInt32LittleEndian(header.AsSpan(0x108), ns);
        BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(0x10C), (uint)blob.Count);
        BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(0x110), (uint)blob.Count);
        BinaryPrimitives.WriteUInt32LittleEndian(header.AsSpan(0x114), (uint)compressed.Count);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, header.Concat(compressed).ToArray());
        File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(path)!, archive), content.ToArray());
    }
}
