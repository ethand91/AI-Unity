using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// A bar stool that players can sit on. Shows "Taken" when occupied.
/// Syncs sit state across all players.
/// </summary>
[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class BarStool : UdonSharpBehaviour
{
    [Header("Stool Setup")]
    [Tooltip("The VRCStation component on this stool.")]
    public VRCStation station;

    [Tooltip("Optional indicator light — red = taken, green = free.")]
    public Renderer indicatorLight;

    public Material freeMaterial;
    public Material takenMaterial;

    // ── Synced state ─────────────────────────────────────────────
    [UdonSynced] private bool _isOccupied = false;
    [UdonSynced] private string _sitterName = "";

    public override void Interact()
    {
        if (_isOccupied)
        {
            // Seat taken — do nothing (could show a UI hint)
            return;
        }

        Networking.SetOwner(Networking.LocalPlayer, gameObject);
        station.UseStation(Networking.LocalPlayer);
    }

    public override void OnStationEntered(VRCPlayerApi player)
    {
        _isOccupied = true;
        _sitterName = player.displayName;
        RequestSerialization();
        RefreshIndicator();
    }

    public override void OnStationExited(VRCPlayerApi player)
    {
        _isOccupied = false;
        _sitterName = "";
        RequestSerialization();
        RefreshIndicator();
    }

    public override void OnDeserialization()
    {
        RefreshIndicator();
    }

    private void RefreshIndicator()
    {
        if (indicatorLight == null) return;
        indicatorLight.material = _isOccupied ? takenMaterial : freeMaterial;
    }

}
