using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// Root world manager — handles player join/leave events
/// and keeps the bar's global state tidy.
/// </summary>
[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class WorldSetup : UdonSharpBehaviour
{
    [Header("World References")]
    public JukeboxController jukebox;
    public LightDimmer lightDimmer;
    public DrinkDispenser[] dispensers;

    [Header("Welcome Settings")]
    [Tooltip("Message shown to players when they join.")]
    [TextArea(2, 4)]
    public string welcomeMessage = "Welcome to The Virtual Bar!\nGrab a drink, find a stool, enjoy the vibe~";

    public override void OnPlayerJoined(VRCPlayerApi player)
    {
        if (!player.isLocal) return;

        // Show welcome hint (requires a UI canvas with a TextMeshPro label in your scene)
        Debug.Log($"[VirtualBar] {player.displayName} joined the bar.");
    }

    public override void OnPlayerLeft(VRCPlayerApi player)
    {
        Debug.Log($"[VirtualBar] {player.displayName} left the bar.");
    }
}
