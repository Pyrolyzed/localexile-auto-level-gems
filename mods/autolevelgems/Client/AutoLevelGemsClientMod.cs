using AutoLevelGemsShared;
using LocalExile.Client.Sdk;
using LocalExile.Client.Sdk.Engine;

namespace AutoLevelGems.Client;

/// <summary>
/// The client half of Auto-Level Gems. The gem level-up click (C→S 0x31) carries no modifier keys, so on every
/// Shift+left-click this tells the server that Shift was held. The message is queued before the game handles the click,
/// so the server reads it before the 0x31 the click may send. The click itself still reaches the game unchanged.
/// </summary>
public sealed class AutoLevelGemsClientMod : IClientMod
{
    public void Load(IClientContext context)
    {
        try
        {
            context.TrackDisposable(context.Game.Input.OnMouse(args =>
            {
                if (args.Kind != InputEventKind.Down || args.Button != MouseButton.Left) return;
                if ((args.Modifiers & KeyModifiers.Shift) == 0 || args.IsTextInputFocused) return;
                try { context.Net.SendRaw(AutoLevelGemsWire.RulesetActionOpcode, AutoLevelGemsWire.ShiftClickPayload()); }
                catch (Exception ex) { context.Logger.Warn($"Auto-Level Gems: could not send the Shift+click: {ex.Message}"); }
            }));
            context.Logger.Info("Auto-Level Gems: client half loaded.");
        }
        catch (Exception ex)
        {
            context.Logger.Error("Auto-Level Gems: the client half failed; the game is unchanged.", ex);
        }
    }

    public void Unload() { }
}
