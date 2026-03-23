using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// Attach to the drink prefab. Handles holding, sipping, and the
/// tipsy effect that kicks in after enough sips uwu~
/// </summary>
[UdonBehaviourSyncMode(BehaviourSyncMode.Continuous)]
public class DrinkPickup : UdonSharpBehaviour
{
    [Header("Drink Config")]
    public string drinkName = "Bar Special";

    [Tooltip("How many sips until the glass is empty.")]
    public int totalSips = 4;

    [Tooltip("How tipsy each sip makes you (0 = none, 1 = very).")]
    [Range(0f, 1f)]
    public float tipsyStrengthPerSip = 0.15f;

    [Header("References")]
    public MeshRenderer liquidRenderer;   // the liquid mesh inside the glass
    public AudioSource sipSound;
    public AudioSource emptySound;
    public ParticleSystem sipParticles;

    // ── Synced ──────────────────────────────────────────────────────
    [UdonSynced] private int _sipsRemaining;

    // ── Internal ────────────────────────────────────────────────────
    private VRCPlayerApi _holder;
    private bool _isHeld = false;
    private float _tipsyAmount = 0f;
    private Vector3 _drunkOffset = Vector3.zero;

    void Start()
    {
        _sipsRemaining = totalSips;
        RefreshLiquidLevel();
    }

    // ── VRC Pickup events ───────────────────────────────────────────

    public override void OnPickup()
    {
        _isHeld = true;
        _holder = Networking.LocalPlayer;
    }

    public override void OnDrop()
    {
        _isHeld = false;
        _holder = null;
    }

    public override void OnPickupUseDown()
    {
        TakeSip();
    }

    // ── Sip logic ───────────────────────────────────────────────────

    private void TakeSip()
    {
        if (_sipsRemaining <= 0)
        {
            if (emptySound != null) emptySound.Play();
            return;
        }

        _sipsRemaining--;
        _tipsyAmount = Mathf.Clamp01(_tipsyAmount + tipsyStrengthPerSip);

        if (sipSound != null) sipSound.Play();
        if (sipParticles != null) sipParticles.Play();

        RefreshLiquidLevel();
        ApplyTipsyEffect();

        // Sync sips to other players
        RequestSerialization();
    }

    private void RefreshLiquidLevel()
    {
        if (liquidRenderer == null) return;
        float fill = (float)_sipsRemaining / totalSips;
        // Scale the liquid mesh on Y to simulate the liquid dropping
        Transform t = liquidRenderer.transform;
        t.localScale = new Vector3(t.localScale.x, Mathf.Max(0.01f, fill), t.localScale.z);
        // Shift it down so the bottom stays put
        t.localPosition = new Vector3(t.localPosition.x, (fill - 1f) * 0.5f, t.localPosition.z);
    }

    private void ApplyTipsyEffect()
    {
        if (_holder == null || !_holder.isLocal) return;

        // Wobble the camera view a little using head tracking offset
        _drunkOffset = Random.insideUnitSphere * _tipsyAmount * 0.08f;
    }

    void Update()
    {
        if (!_isHeld || _holder == null || !_holder.isLocal) return;

        // Gradually ease off the drunk wobble between sips
        _drunkOffset = Vector3.Lerp(_drunkOffset, Vector3.zero, Time.deltaTime * 0.5f);
    }
}
