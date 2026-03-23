using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// Attach to a tap / bottle object on the bar counter.
/// When a player interacts with it, a drink pickup spawns in their hand.
/// </summary>
[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class DrinkDispenser : UdonSharpBehaviour
{
    [Header("Drink Settings")]
    [Tooltip("The prefab to spawn when a player orders a drink.")]
    public GameObject drinkPrefab;

    [Tooltip("Where the drink appears (e.g. top of the tap).")]
    public Transform spawnPoint;

    [Tooltip("Name shown in the interaction prompt.")]
    public string drinkName = "Mystery Drink";

    [Header("Cooldown")]
    [Tooltip("Seconds before the same player can grab another drink.")]
    public float cooldownSeconds = 5f;

    [Header("Effects")]
    public AudioSource pourSound;
    public ParticleSystem pourParticles;

    // ── Internal ────────────────────────────────────────────────────
    private float _lastUsedTime = -999f;
    private GameObject _activeDrink;

    public override void Interact()
    {
        if (Time.time - _lastUsedTime < cooldownSeconds)
        {
            // Still on cooldown — give subtle feedback
            if (pourSound != null) pourSound.pitch = 0.6f;
            return;
        }

        SpawnDrink();
    }

    private void SpawnDrink()
    {
        if (drinkPrefab == null || spawnPoint == null) return;

        // Destroy previous unclaimed drink so the bar stays tidy
        if (_activeDrink != null)
            Destroy(_activeDrink);

        _activeDrink = Instantiate(drinkPrefab, spawnPoint.position, spawnPoint.rotation);
        _lastUsedTime = Time.time;

        if (pourSound != null)
        {
            pourSound.pitch = 1f;
            pourSound.Play();
        }

        if (pourParticles != null)
            pourParticles.Play();
    }

}
