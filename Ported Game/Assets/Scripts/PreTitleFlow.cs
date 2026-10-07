#nullable enable
using System;

namespace Kamidori.Title
{

public enum PreTitleStage
{
    Disclaimer,
    DisclaimerFade,
    LogoMovie,
    OpeningMovie,
    Title
}

// Engine-neutral startup state. Timing comes from the pinned translated LOGO.BIN:
// layer animation begins at 0x1194 (4500 ms) and lasts 0x1F4 (500 ms).
public sealed class PreTitleFlow
{
    public const int DisclaimerHoldMilliseconds = 0x1194;
    public const int DisclaimerFadeMilliseconds = 0x1F4;

    private float _elapsedMilliseconds;
    private PreTitleStage _fadeDestination;

    public PreTitleStage Stage { get; private set; } = PreTitleStage.Disclaimer;
    public bool DisclaimerPresented { get; private set; }
    public float DisclaimerFadeProgress => Stage != PreTitleStage.DisclaimerFade
        ? 0f
        : Math.Clamp(_elapsedMilliseconds / DisclaimerFadeMilliseconds, 0f, 1f);

    public void MarkDisclaimerPresented() => DisclaimerPresented = true;

    public void Advance(float deltaSeconds, bool primaryClick, bool movieCompleted, bool movieVisible)
    {
        if (deltaSeconds < 0f)
            throw new ArgumentOutOfRangeException(nameof(deltaSeconds));

        switch (Stage)
        {
            case PreTitleStage.Disclaimer:
                _elapsedMilliseconds += deltaSeconds * 1000f;
                if (primaryClick && DisclaimerPresented)
                    BeginDisclaimerFade(PreTitleStage.OpeningMovie);
                else if (_elapsedMilliseconds >= DisclaimerHoldMilliseconds)
                    BeginDisclaimerFade(PreTitleStage.LogoMovie);
                break;

            case PreTitleStage.DisclaimerFade:
                _elapsedMilliseconds += deltaSeconds * 1000f;
                if (_elapsedMilliseconds >= DisclaimerFadeMilliseconds)
                    Enter(_fadeDestination);
                break;

            case PreTitleStage.LogoMovie:
                if (movieCompleted)
                    Enter(PreTitleStage.OpeningMovie);
                break;

            case PreTitleStage.OpeningMovie:
                if (movieCompleted || (primaryClick && movieVisible))
                    Enter(PreTitleStage.Title);
                break;
        }
    }

    public void SkipForAutomatedRoute() => Enter(PreTitleStage.Title);

    private void BeginDisclaimerFade(PreTitleStage destination)
    {
        _fadeDestination = destination;
        Enter(PreTitleStage.DisclaimerFade);
    }

    private void Enter(PreTitleStage stage)
    {
        Stage = stage;
        _elapsedMilliseconds = 0f;
    }
}
}
