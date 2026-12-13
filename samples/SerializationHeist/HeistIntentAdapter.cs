using TheSingularityWorkshop.FSM_UserIO;

/// <summary>
/// Browser/desktop surface adapter for the heist sample. It translates source-specific
/// observations into application-owned semantic intent names; it does not authorize or
/// execute those intents.
/// </summary>
internal static class HeistIntentAdapter
{
    public static SemanticIntent TranslateKeyObservation(string keyCode, string? target = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(keyCode);

        return keyCode switch
        {
            "KeyW" => new SemanticIntent("heist.move.forward"),
            "KeyA" => new SemanticIntent("heist.move.left"),
            "KeyS" => new SemanticIntent("heist.move.backward"),
            "KeyD" => new SemanticIntent("heist.move.right"),
            "ArrowLeft" => new SemanticIntent("heist.look.left"),
            "ArrowRight" => new SemanticIntent("heist.look.right"),
            "KeyE" => TranslateInteractionTarget(target),
            _ => throw new ArgumentOutOfRangeException(nameof(keyCode), keyCode, "No heist intent is mapped for this observation.")
        };
    }

    private static SemanticIntent TranslateInteractionTarget(string? target) =>
        target switch
        {
            "crew" => new SemanticIntent("heist.crew.briefing"),
            "security" => new SemanticIntent("heist.security.disable-loop"),
            "vault" => new SemanticIntent("heist.vault.recover-ledger"),
            _ => throw new ArgumentException("An E-key interaction requires a known target.", nameof(target))
        };
}
