using System.Collections.Generic;

namespace Kamidori.Scripting
{

internal sealed class Sys4NativeSkipClickLatch721 {internal int Value;}

public sealed class Sys4FuriganaRun
{
    public Sys4FuriganaRun(int mode, string baseText, string reading)
    {
        Mode = mode;
        BaseText = baseText;
        Reading = reading;
    }

    public int Mode { get; }
    public string BaseText { get; }
    public string Reading { get; }
}

public sealed class Sys4TextRun
{
    public Sys4TextRun(int mode, string text)
    {
        Mode = mode;
        Text = text;
    }

    public int Mode { get; }
    public string Text { get; }
}

public sealed class Sys4TextDrawCommand
{
    public Sys4TextDrawCommand(int layerId, int x, int y, string text, bool numeric,
        int numericValue, int numericWidth, int numericFlags, int fontSize, string fontFace,
        uint primaryColorBgr, uint secondaryColorBgr, int layoutFirst, int layoutSecond,
        int fontWeight, int nativeField55C)
    {
        LayerId = layerId;
        X = x;
        Y = y;
        Text = text;
        Numeric = numeric;
        NumericValue = numericValue;
        NumericWidth = numericWidth;
        NumericFlags = numericFlags;
        FontSize = fontSize;
        FontFace = fontFace;
        PrimaryColorBgr = primaryColorBgr;
        SecondaryColorBgr = secondaryColorBgr;
        LayoutFirst = layoutFirst;
        LayoutSecond = layoutSecond;
        FontWeight = fontWeight;
        NativeField55C = nativeField55C;
    }

    public int LayerId { get; }
    public int X { get; }
    public int Y { get; }
    public string Text { get; }
    public bool Numeric { get; }
    public int NumericValue { get; }
    public int NumericWidth { get; }
    public int NumericFlags { get; }
    public int FontSize { get; }
    public string FontFace { get; }
    public uint PrimaryColorBgr { get; }
    public uint SecondaryColorBgr { get; }
    public int LayoutFirst { get; }
    public int LayoutSecond { get; }
    public int FontWeight { get; }
    public int NativeField55C { get; }
}

public readonly struct Sys4TimedBranchRecord
{
    public Sys4TimedBranchRecord(int timestamp, int second, int onTimeTarget, int overdueTarget)
    {
        Timestamp = timestamp;
        Second = second;
        OnTimeTarget = onTimeTarget;
        OverdueTarget = overdueTarget;
    }

    public int Timestamp { get; }
    public int Second { get; }
    public int OnTimeTarget { get; }
    public int OverdueTarget { get; }
}

// Proven script-visible subset of opcode 0x71. Native handler also resets private text-engine buffers.
public sealed class Sys4TextState
{
    private readonly List<Sys4FuriganaRun> _furiganaRuns = new();
    private readonly List<Sys4FuriganaRun> _currentBlockFuriganaRuns = new();
    private readonly List<Sys4TextRun> _currentBlockTextRuns = new();
    private readonly List<Sys4TextDrawCommand> _drawCommands = new();
    private readonly List<Sys4TimedBranchRecord> _timedBranches = new();

    public int BeginBlockCount { get; private set; }
    public int CurrentMode { get; private set; }
    public int FontSize { get; private set; }
    public uint PrimaryColorBgr { get; private set; }
    public uint SecondaryColorBgr { get; private set; }
    public int StyleChangeCount { get; private set; }
    public int LayoutFirst { get; private set; }
    public int LayoutSecond { get; private set; }
    public int LayoutSetCount { get; private set; }
    public string FontFace { get; private set; } = "";
    public int FontFaceSetCount { get; private set; }
    public int HalfLengthCount { get; private set; }
    public int CommentCount { get; private set; }
    public int FontWeight { get; private set; }
    public int FontWeightSetCount { get; private set; }
    public int SecondaryFontSize { get; private set; }
    public int SecondaryFontHeight { get; private set; }
    public int SecondaryFontWidth { get; private set; }
    public int SecondaryFontSizeSetCount { get; private set; }
    public int NativeField55C { get; private set; }
    public int NativeField55CSetCount { get; private set; }
    public int NativeField313D0 { get; private set; }
    public int NativeField313D0SetCount { get; private set; }
    public int NativeField564 { get; private set; }
    public int NativeField564SetCount { get; private set; }
    public int MessageSpeed { get; private set; }
    public int MessageSpeedReadCount { get; private set; }
    public int MessageSpeedSetCount { get; private set; }
    public string LastText { get; private set; } = "";
    public int LastTextMode { get; private set; }
    public int TextEmissionCount { get; private set; }
    public int LastLineEndMode { get; private set; }
    public int LineEndCount { get; private set; }
    public IReadOnlyList<Sys4FuriganaRun> FuriganaRuns => _furiganaRuns;
    public IReadOnlyList<Sys4FuriganaRun> CurrentBlockFuriganaRuns => _currentBlockFuriganaRuns;
    public IReadOnlyList<Sys4TextRun> CurrentBlockTextRuns => _currentBlockTextRuns;
    public string CurrentBlockText => string.Concat(_currentBlockTextRuns.ConvertAll(run => run.Text));
    public IReadOnlyList<Sys4TextDrawCommand> DrawCommands => _drawCommands;
    public int DirectDrawCount { get; private set; }
    public int NumericDrawCount { get; private set; }
    public Sys4TextDrawCommand? LastDrawCommand { get; private set; }
    public int FuriganaCount => _furiganaRuns.Count;
    public Sys4FuriganaRun? LastFurigana { get; private set; }
    public int NativeField7207C { get; private set; }
    public int MessageWaitCount { get; private set; }
    public int LastMessageWaitValue { get; private set; }
    public int MessageInputResetCount { get; private set; }
    public int MessageWindowInitializeCount { get; private set; }
    public int TextSkipCompletionCount { get; private set; }
    public int AutoMessageScheduleCount { get; private set; }
    public int AutoMessageDelay { get; private set; } = -1;
    public bool MessageAcknowledgementPending { get; private set; }
    public int MessageAcknowledgementPendingCount { get; private set; }
    public int MessageAcknowledgementCount { get; private set; }
    public int NativeField13DC { get; set; }
    public int NativeField59388 { get; set; }
    public int NativeField5938C { get; set; }
    internal Sys4NativeSkipClickLatch721 NativeSkipClickLatch721 {get;}=new();
    public int NativeField71F28 {get=>NativeSkipClickLatch721.Value;set=>NativeSkipClickLatch721.Value=value;}
    public int NativeField71F20 { get; set; }
    public int NativeField73D14 { get; set; }
    public int NativeField71F2C { get; set; }
    public int NativeField63A00 { get; set; }
    public int NativeField63A08 { get; set; }
    public int NativeField6396C { get; set; }
    public int NativeField63970 { get; set; }
    public int NativeField63974 { get; set; }
    public int NativeField63980 { get; set; }
    public int NativeField63984 { get; set; }
    public IReadOnlyList<Sys4TimedBranchRecord> TimedBranches => _timedBranches;
    internal Sys4NativeConfiguration720 Configuration720 {get;}=new();
    public bool ReadTextSkipEnabled
    {
        get=>Configuration720.ReadTextSkipValue!=0;
        set=>Configuration720.SetReadTextSkip(value?1:0);
    }
    public bool ReadTextSkipMatchesCurrentBlock { get; set; }
    public bool AutoMessageEnabled { get; set; }
    public int AutoMessageTime { get; set; } = 100;
    public int VoicedAutoMessageTime { get; private set; }
    public int UnvoicedAutoMessageTime { get; private set; }
    public int AutoMessageTimeWriteCount { get; private set; }
    internal void InitializeNativeAutoMessageTimes()
    {
        //00471270 constructor; canonical activation precedes authored1B9.
        if(AutoMessageTimeWriteCount!=0)return;
        VoicedAutoMessageTime=500;UnvoicedAutoMessageTime=2000;
    }

    public bool TrySetAutoMessageTime(int selector, int value)
    {
        if (selector == 0)
            VoicedAutoMessageTime = value;
        else if (selector == 1)
            UnvoicedAutoMessageTime = value;
        else
            return false;
        AutoMessageTimeWriteCount++;
        return true;
    }

    public bool TryGetAutoMessageTime(int selector, out int value)
    {
        if (selector == 0)
        {
            value = VoicedAutoMessageTime;
            return true;
        }
        if (selector == 1)
        {
            value = UnvoicedAutoMessageTime;
            return true;
        }
        value = 0;
        return false;
    }

    public void ResetTimedBranches()
    {
        _timedBranches.Clear();
        NativeField63980 = -1;
        NativeField6396C = -1;
        NativeField63984 = 0;
        NativeField63974 = NativeField63970;
    }

    public void AddTimedBranch(int timestamp, int second, int onTimeTarget, int overdueTarget)
    {
        _timedBranches.Add(new Sys4TimedBranchRecord(timestamp, second, onTimeTarget, overdueTarget));
        NativeField63980++;
        NativeField63974 = unchecked(NativeField63974 + 16);
    }

    public void SortTimedBranchesByTimestamp()
    {
        //Retained clock-only compatibility ordering;native two-key/tie rules
        //are selected explicitly by the canonical native-input wait policy.
        _timedBranches.Sort((left, right) => left.Timestamp.CompareTo(right.Timestamp));
    }
    internal void SortNativeTimedBranches746()=>Sys4NativeTimedRowSort746.Sort(_timedBranches);

    public void BeginBlock(int mode)
    {
        CurrentMode = mode;
        _currentBlockTextRuns.Clear();
        _currentBlockFuriganaRuns.Clear();
        BeginBlockCount++;
    }

    public void SetFontSize(int size)
    {
        FontSize = size;
        StyleChangeCount++;
    }

    public void SetColor(bool secondary, int rgb)
    {
        var value = unchecked((uint)rgb);
        var bgr = ((value & 0xff) << 16) | (value & 0xff00) | ((value >> 16) & 0xff);
        if (secondary)
            SecondaryColorBgr = bgr;
        else
            PrimaryColorBgr = bgr;
        StyleChangeCount++;
    }

    public void SetLayoutPair(int first, int second)
    {
        LayoutFirst = first;
        LayoutSecond = second;
        LayoutSetCount++;
    }

    public void SetFontFace(string value)
    {
        FontFace = value;
        FontFaceSetCount++;
    }

    public void RecordHalfLength() => HalfLengthCount++;
    public void RecordComment() => CommentCount++;

    public void SetFontWeightEnabled(int enabled)
    {
        FontWeight = enabled != 0 ? 700 : 0;
        FontWeightSetCount++;
    }

    public void SetSecondaryFontSize(int size)
    {
        SecondaryFontSize = size;
        SecondaryFontHeight = -size;
        SecondaryFontWidth = -(size / 2);
        SecondaryFontSizeSetCount++;
    }

    // Purpose is not yet named; native offsets and exact values stay explicit until renderer use proves semantics.
    public void SetNativeField55C(int value)
    {
        NativeField55C = value;
        NativeField55CSetCount++;
    }

    public void SetNativeField313D0(int value)
    {
        NativeField313D0 = value;
        NativeField313D0SetCount++;
    }

    public void SetNativeField564(int value)
    {
        NativeField564 = value;
        NativeField564SetCount++;
    }

    public int ReadMessageSpeed()
    {
        MessageSpeedReadCount++;
        return MessageSpeed;
    }

    public void SetMessageSpeed(int value)
    {
        MessageSpeed = value;
        MessageSpeedSetCount++;
    }

    public void EmitText(int mode, string value)
    {
        LastTextMode = mode;
        LastText = value;
        _currentBlockTextRuns.Add(new Sys4TextRun(mode, value));
        TextEmissionCount++;
    }

    public Sys4TextDrawCommand DrawText(int layerId, int x, int y, string value)
    {
        var command = CreateDrawCommand(layerId, x, y, value, false, 0, 0, 0);
        _drawCommands.Add(command);
        LastDrawCommand = command;
        DirectDrawCount++;
        return command;
    }

    public Sys4TextDrawCommand DrawNumericText(int layerId, int x, int y, string value, int numericValue,
        int width, int flags)
    {
        var command = CreateDrawCommand(layerId, x, y, value, true, numericValue, width, flags);
        _drawCommands.Add(command);
        LastDrawCommand = command;
        NumericDrawCount++;
        return command;
    }

    private Sys4TextDrawCommand CreateDrawCommand(int layerId, int x, int y, string value,
        bool numeric, int numericValue, int width, int flags) =>
        new(layerId, x, y, value, numeric, numericValue, width, flags, FontSize, FontFace,
            PrimaryColorBgr, SecondaryColorBgr, LayoutFirst, LayoutSecond, FontWeight,
            NativeField55C);

    public void EndLine(int mode)
    {
        LastLineEndMode = mode;
        LineEndCount++;
        // 0x06F is an authored visual line boundary. It can occur between two
        // 0x06E emissions in one acknowledgement block (for example the
        // translated SC0000 "anybody" / "else?" split), so retain it in the
        // presentation stream instead of merely counting it.
        if (_currentBlockTextRuns.Count != 0 &&
            !_currentBlockTextRuns[^1].Text.EndsWith("\n", System.StringComparison.Ordinal))
            _currentBlockTextRuns.Add(new Sys4TextRun(mode, "\n"));
    }

    public void EmitFurigana(int mode, string baseText, string reading)
    {
        var run = new Sys4FuriganaRun(mode, baseText, reading);
        _furiganaRuns.Add(run);
        _currentBlockFuriganaRuns.Add(run);
        LastFurigana = run;
    }

    public void SetNativeField7207C(int value) => NativeField7207C = value;

    public void WaitForMessageInput(int value, uint inputMask, Sys4TransitionState transitionState,
        Sys4VoiceTextPlaybackState playbackState, bool interactive)
    {
        MessageWaitCount++;
        LastMessageWaitValue = value;
        if (NativeField13DC != 0)
            inputMask |= 0x40;

        if (ReadTextSkipEnabled)
        {
            if (ReadTextSkipMatchesCurrentBlock)
            {
                transitionState.SetNativeControlFlag(0x08000000);
                NativeField7207C = 1;
            }
            else if (NativeField59388 == 0)
            {
                NativeField7207C = 0;
            }
        }
        else if (NativeField7207C != 0)
        {
            NativeField7207C = 0;
        }

        if (NativeField7207C == 0 && (inputMask & 0x40) == 0)
        {
            transitionState.ClearNativeControlFlag(0x08000000);
            playbackState.CompletePendingPlayback();
        }

        if ((transitionState.NativeControlFlags & 0x08000000) == 0)
        {
            MessageInputResetCount++;
            MessageWindowInitializeCount++;
            transitionState.SetNativeControlFlag(0x80000000);
            transitionState.SetNativeControlFlag(0x40000000);
        }

        if (AutoMessageEnabled && playbackState.NativeField7208C == 0)
        {
            AutoMessageDelay = AutoMessageTime;
            AutoMessageScheduleCount++;
        }

        if ((transitionState.NativeControlFlags & 0x08000000) != 0)
            TextSkipCompletionCount++;
        else if (interactive && !AutoMessageEnabled)
        {
            MessageAcknowledgementPending = true;
            MessageAcknowledgementPendingCount++;
        }
    }

    public bool TryAcknowledgeMessage(uint triggeredActionMask)
    {
        if (!MessageAcknowledgementPending || (triggeredActionMask & 0x40u) == 0)
            return false;
        MessageAcknowledgementPending = false;
        MessageAcknowledgementCount++;
        return true;
    }
}
}
