namespace Kamidori.Scripting
{
// ROOM.BIN loads source 0x4294 into texture 0x3F and draws its full background on
// layer 0x3E8. HOSOKU/BUNKI content remains unclassified, so Appendix presents
// only this known ROOM source while its authored VM and input continue to run.
public static class AppendixPresentationPolicy
{
    public const int ScriptId = 0x4537;
    public const int RoomBackgroundSourceId = 0x4294;
    public const int RoomBackgroundTextureId = 0x3F;
    public const int RoomBackgroundLayerId = 0x3E8;

    public static bool IsActive(Sys4Vm vm) =>
        vm.TryFindActiveScriptId(id => id == ScriptId, out _);

    public static bool TryCreateRoomBackground(Sys4RenderState roomState,
        out Sys4RenderState background)
    {
        background = new Sys4RenderState();
        if (!roomState.TryGetLayer(RoomBackgroundLayerId, out var layer) ||
            layer.TextureId != RoomBackgroundTextureId ||
            !roomState.TryGetTexture(RoomBackgroundTextureId, out var texture) ||
            texture.SourceId != RoomBackgroundSourceId ||
            layer.Width <= 0 || layer.Height <= 0)
            return false;

        background.LoadTexture(RoomBackgroundSourceId, RoomBackgroundTextureId,
            texture.ColorKey, texture.Width, texture.Height);
        background.Draw(RoomBackgroundLayerId, RoomBackgroundTextureId,
            layer.X, layer.Y, layer.Width, layer.Height, layer.OffsetX, layer.OffsetY);
        return true;
    }
}
}
