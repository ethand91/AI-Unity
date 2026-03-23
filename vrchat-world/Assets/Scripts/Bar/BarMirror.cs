using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// Toggle-able mirror behind the bar. Tap to turn on/off.
/// Synced so everyone sees the same state.
/// </summary>
[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class BarMirror : UdonSharpBehaviour
{
    [Tooltip("The VRC Mirror component GameObject.")]
    public GameObject mirror;

    [UdonSynced] private bool _mirrorOn = true;

    void Start() => RefreshMirror();

    public override void Interact()
    {
        Networking.SetOwner(Networking.LocalPlayer, gameObject);
        _mirrorOn = !_mirrorOn;
        RequestSerialization();
        RefreshMirror();
    }

    public override void OnDeserialization() => RefreshMirror();

    private void RefreshMirror()
    {
        if (mirror != null) mirror.SetActive(_mirrorOn);
    }

}
