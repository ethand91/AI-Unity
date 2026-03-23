using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// Touch a light switch on the wall to cycle bar ambiance:
/// Full → Dim → Dark → Full
/// </summary>
[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class LightDimmer : UdonSharpBehaviour
{
    [Header("Lights to control")]
    public Light[] barLights;

    [Header("Ambiance presets")]
    public float[] intensityLevels = { 1.2f, 0.4f, 0.05f };
    public Color[] colorTints =
    {
        new Color(1f, 0.85f, 0.6f),   // warm white
        new Color(0.6f, 0.2f, 0.8f),  // purple mood
        new Color(0.1f, 0.05f, 0.2f)  // near-dark
    };

    [UdonSynced] private int _preset = 0;

    void Start() => ApplyPreset();

    public override void Interact()
    {
        Networking.SetOwner(Networking.LocalPlayer, gameObject);
        _preset = (_preset + 1) % intensityLevels.Length;
        RequestSerialization();
        ApplyPreset();
    }

    public override void OnDeserialization() => ApplyPreset();

    private void ApplyPreset()
    {
        if (barLights == null) return;
        float intensity = intensityLevels[_preset];
        Color color     = colorTints[_preset];
        foreach (Light l in barLights)
        {
            if (l == null) continue;
            l.intensity = intensity;
            l.color     = color;
        }
    }

}
