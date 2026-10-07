#nullable enable
using System;
using System.Text;

namespace Kamidori.Scripting
{

public readonly struct Sys4MessagePresentationModel
{
    public bool Visible { get; }
    public string Text { get; }
    public string SpeakerName { get; }
    public int X { get; }
    public int Y { get; }
    public int Width { get; }
    public int Height { get; }
    public int PaddingX { get; }
    public int PaddingY { get; }
    public int FontSize { get; }
    public byte TextRed { get; }
    public byte TextGreen { get; }
    public byte TextBlue { get; }
    public byte WindowAlpha { get; }
    public bool ShowAcknowledgement { get; }
    public int NameX { get; }
    public int NameY { get; }
    public int NameWidth { get; }
    public int NameHeight { get; }
    public int ControlsX { get; }
    public int ControlsY { get; }
    public int ControlWidth { get; }
    public int ControlHeight { get; }

    private Sys4MessagePresentationModel(bool visible, string text, int fontSize,
        byte textRed, byte textGreen, byte textBlue, byte windowAlpha, bool showAcknowledgement,
        string speakerName)
    {
        Visible = visible;
        Text = text;
        SpeakerName = speakerName;
        // Measured from the authentic 1024x576 frame. Unity scales these
        // coordinates to its 1280x720 reference stage.
        X = 93;
        Y = 434;
        Width = 838;
        Height = 112;
        PaddingX = 46;
        PaddingY = 21;
        FontSize = fontSize;
        TextRed = textRed;
        TextGreen = textGreen;
        TextBlue = textBlue;
        WindowAlpha = windowAlpha;
        ShowAcknowledgement = showAcknowledgement;
        NameX = 93;
        NameY = 385;
        NameWidth = 108;
        NameHeight = 43;
        ControlsX = 769;
        ControlsY = 405;
        ControlWidth = 29;
        ControlHeight = 25;
    }

    public static Sys4MessagePresentationModel From(Sys4TextState state, int messageWindowAlpha,
        string? speakerName = null, bool forceVisible = false,
        RegisteredSceneSafetyPolicy? safetyPolicy = null, int sceneId = 0)
    {
        string text;
        bool visible;
        if (safetyPolicy?.Protects(sceneId) == true)
        {
            // Protected presentation must not enumerate source runs or resolve names. Script-owned
            // counters prove a message exists and supply its opaque replacement identity.
            visible = (state.MessageAcknowledgementPending || forceVisible) && state.TextEmissionCount > 0;
            text = visible
                ? safetyPolicy.FilterMessage(sceneId, state.BeginBlockCount, state.TextEmissionCount, "")
                : "";
            speakerName = "";
        }
        else
        {
            var visibleText = new StringBuilder();
            foreach (var run in state.CurrentBlockTextRuns)
            {
                // Mode 9 is the native speaker/name token. It belongs in the separate nameplate,
                // not at the beginning of the dialogue body.
                if (run.Mode != 9)
                    visibleText.Append(run.Text);
            }
            text = visibleText.Length == 0 ? state.LastText : visibleText.ToString();
            visible = (state.MessageAcknowledgementPending || forceVisible) &&
                      !string.IsNullOrWhiteSpace(text);
        }
        var fontSize = state.FontSize == 0 ? 25 : Math.Clamp(Math.Abs(state.FontSize), 25, 40);
        var bgr = state.PrimaryColorBgr;
        var red = (byte)(bgr & 0xFF);
        var green = (byte)((bgr >> 8) & 0xFF);
        var blue = (byte)((bgr >> 16) & 0xFF);
        if (red == 0 && green == 0 && blue == 0)
            red = green = blue = 255;
        var alpha = (byte)(Math.Clamp(messageWindowAlpha, 0, 16) * 15);
        return new Sys4MessagePresentationModel(visible, text, fontSize,
            red, green, blue, alpha, state.MessageAcknowledgementPending, speakerName ?? "");
    }
}
}
