using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{

// Content-neutral policy boundary for collection-registered scenes. Registration
// is always explicit; filenames, text, images, and audio are never classified.
public sealed class RegisteredSceneSafetyPolicy
{
    // Scenario scripts persist their opaque scene ID here. HMODE Replay instead
    // identifies a scene by its authored table-selected external-script call ID.
    public const uint ActiveSceneGlobalIndex = 0xFEC10;

    private readonly HashSet<int> _sceneIds = new();

    public bool Enabled { get; set; }
    public int RegisteredSceneCount => _sceneIds.Count;

    public void ReplaceRegisteredScenes(IEnumerable<int> sceneIds)
    {
        if (sceneIds == null)
            throw new ArgumentNullException(nameof(sceneIds));
        _sceneIds.Clear();
        foreach (var sceneId in sceneIds)
            _sceneIds.Add(sceneId);
    }

    public bool Protects(int sceneId) => Enabled && _sceneIds.Contains(sceneId);
    public bool IsRegisteredScene(int sceneId) => _sceneIds.Contains(sceneId);
    public bool Protects(Sys4Vm vm) => TryResolveSceneId(vm, out var sceneId) && Protects(sceneId);
    public bool ShouldBlackenCg(int sceneId) => Protects(sceneId);
    public bool ShouldBlackenCg(Sys4Vm vm) => Protects(vm);
    public bool ShouldMuteVoice(int sceneId) => Protects(sceneId);
    public bool ShouldMuteVoice(Sys4Vm vm) => Protects(vm);

    public static bool TryGetActiveSceneId(Sys4Vm vm, out int sceneId)
    {
        if (vm == null)
            throw new ArgumentNullException(nameof(vm));
        return vm.TryGetGlobalInteger(ActiveSceneGlobalIndex, out sceneId) && sceneId != 0;
    }

    public bool TryResolveSceneId(Sys4Vm vm, out int sceneId)
    {
        if (vm == null)
            throw new ArgumentNullException(nameof(vm));
        // The active call chain is authoritative at Replay entry and is checked
        // without reading filenames, text, images, or audio.
        if (vm.TryFindActiveScriptId(_sceneIds.Contains, out sceneId))
            return true;
        return TryGetActiveSceneId(vm, out sceneId) && _sceneIds.Contains(sceneId);
    }

    public string FilterMessage(int sceneId, int textId, int lineId, string original)
    {
        if (!Protects(sceneId))
            return original;
        return $"ID {unchecked((uint)sceneId):X8}:{unchecked((uint)textId):X8}:{unchecked((uint)lineId):X8}";
    }
}
}
