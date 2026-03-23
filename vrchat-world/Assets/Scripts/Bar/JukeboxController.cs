using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// A jukebox anyone can interact with to cycle through bar tracks.
/// One player drives sync; all others hear the same song.
/// </summary>
[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class JukeboxController : UdonSharpBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip[] tracks;
    public string[] trackNames;

    [Header("UI (optional)")]
    public TMPro.TextMeshPro nowPlayingText;

    // ── Synced ──────────────────────────────────────────────────────
    [UdonSynced] private int _currentTrack = 0;
    [UdonSynced] private bool _isPlaying = true;

    void Start()
    {
        if (tracks == null || tracks.Length == 0) return;
        PlayTrack(_currentTrack);
    }

    // ── Interact: anyone can skip to next track ──────────────────────
    public override void Interact()
    {
        Networking.SetOwner(Networking.LocalPlayer, gameObject);
        _currentTrack = (_currentTrack + 1) % tracks.Length;
        PlayTrack(_currentTrack);
        RequestSerialization();
    }

    public override void OnDeserialization()
    {
        PlayTrack(_currentTrack);
    }

    private void PlayTrack(int index)
    {
        if (audioSource == null || tracks == null || tracks.Length == 0) return;
        if (index < 0 || index >= tracks.Length) return;

        audioSource.clip = tracks[index];
        if (_isPlaying) audioSource.Play();

        UpdateNowPlaying();
    }

    private void UpdateNowPlaying()
    {
        if (nowPlayingText == null) return;
        string name = (trackNames != null && _currentTrack < trackNames.Length)
            ? trackNames[_currentTrack]
            : $"Track {_currentTrack + 1}";
        nowPlayingText.text = $"♪  {name}";
    }

}
