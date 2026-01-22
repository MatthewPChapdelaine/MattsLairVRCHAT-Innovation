
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// Manages audio systems for Matt's Lair
/// Handles ambient music, voice overs, and dynamic audio based on world state
/// </summary>
public class AudioManager : UdonSharpBehaviour
{
    [Header("Audio Sources")]
    [Tooltip("Ambient synthwave audio source")]
    public AudioSource ambientSource;
    
    [Tooltip("Voice over audio source for manifestos")]
    public AudioSource voiceOverSource;
    
    [Tooltip("SFX audio source for interactions")]
    public AudioSource sfxSource;
    
    [Header("Audio Clips")]
    [Tooltip("Welcome audio clip")]
    public AudioClip welcomeClip;
    
    [Tooltip("Private mode ambient clip")]
    public AudioClip privateAmbientClip;
    
    [Tooltip("Public mode ambient clip")]
    public AudioClip publicAmbientClip;
    
    [Tooltip("Manifesto voice over clips")]
    public AudioClip[] manifestoClips;
    
    [Tooltip("Interaction SFX clips")]
    public AudioClip[] sfxClips;
    
    [Header("Settings")]
    [Range(0f, 1f)]
    [Tooltip("Master volume")]
    public float masterVolume = 0.7f;
    
    [Range(0f, 1f)]
    [Tooltip("Ambient volume")]
    public float ambientVolume = 0.5f;
    
    [Range(0f, 1f)]
    [Tooltip("Voice over volume")]
    public float voiceOverVolume = 0.8f;
    
    [Range(0f, 1f)]
    [Tooltip("SFX volume")]
    public float sfxVolume = 0.6f;
    
    [Tooltip("Enable spatial audio for voice")]
    public bool spatialVoice = true;
    
    [Tooltip("Voice modulation depth (for authority effect)")]
    [Range(0f, 1f)]
    public float voiceModulation = 0.3f;
    
    private bool isInitialized = false;
    
    void Start()
    {
        InitializeAudio();
    }
    
    /// <summary>
    /// Initialize all audio systems
    /// </summary>
    private void InitializeAudio()
    {
        if (isInitialized) return;
        
        // Setup ambient audio source
        if (ambientSource != null)
        {
            ambientSource.loop = true;
            ambientSource.volume = ambientVolume * masterVolume;
            ambientSource.spatialBlend = 0f; // 2D audio for ambient
            
            if (privateAmbientClip != null)
            {
                ambientSource.clip = privateAmbientClip;
                ambientSource.Play();
            }
        }
        
        // Setup voice over source
        if (voiceOverSource != null)
        {
            voiceOverSource.loop = false;
            voiceOverSource.volume = voiceOverVolume * masterVolume;
            voiceOverSource.spatialBlend = spatialVoice ? 1f : 0f;
            
            // Apply voice modulation for authority effect
            if (voiceModulation > 0f)
            {
                voiceOverSource.pitch = 1f - (voiceModulation * 0.2f); // Deeper voice
            }
        }
        
        // Setup SFX source
        if (sfxSource != null)
        {
            sfxSource.loop = false;
            sfxSource.volume = sfxVolume * masterVolume;
            sfxSource.spatialBlend = 0.5f; // Partially spatial
        }
        
        isInitialized = true;
        Debug.Log("[AudioManager] Audio systems initialized");
    }
    
    /// <summary>
    /// Play welcome audio when player joins
    /// </summary>
    public void PlayWelcomeAudio()
    {
        if (voiceOverSource != null && welcomeClip != null)
        {
            voiceOverSource.PlayOneShot(welcomeClip);
            Debug.Log("[AudioManager] Playing welcome audio");
        }
    }
    
    /// <summary>
    /// Play manifesto voice over
    /// </summary>
    public void PlayManifesto(int manifestoIndex)
    {
        if (voiceOverSource == null || manifestoClips == null || manifestoClips.Length == 0)
        {
            Debug.LogWarning("[AudioManager] Cannot play manifesto - missing configuration");
            return;
        }
        
        if (manifestoIndex >= 0 && manifestoIndex < manifestoClips.Length)
        {
            AudioClip clip = manifestoClips[manifestoIndex];
            if (clip != null)
            {
                voiceOverSource.clip = clip;
                voiceOverSource.Play();
                Debug.Log($"[AudioManager] Playing manifesto {manifestoIndex}");
            }
        }
    }
    
    /// <summary>
    /// Play interaction sound effect
    /// </summary>
    public void PlaySFX(int sfxIndex)
    {
        if (sfxSource == null || sfxClips == null || sfxClips.Length == 0)
        {
            return;
        }
        
        if (sfxIndex >= 0 && sfxIndex < sfxClips.Length)
        {
            AudioClip clip = sfxClips[sfxIndex];
            if (clip != null)
            {
                sfxSource.PlayOneShot(clip);
            }
        }
    }
    
    /// <summary>
    /// Set audio snapshot for private mode
    /// </summary>
    public void SetSnapshotPrivate()
    {
        if (ambientSource != null && privateAmbientClip != null)
        {
            ambientSource.clip = privateAmbientClip;
            if (!ambientSource.isPlaying)
            {
                ambientSource.Play();
            }
            Debug.Log("[AudioManager] Switched to private mode audio");
        }
    }
    
    /// <summary>
    /// Set audio snapshot for public mode
    /// </summary>
    public void SetSnapshotPublic()
    {
        if (ambientSource != null && publicAmbientClip != null)
        {
            ambientSource.clip = publicAmbientClip;
            if (!ambientSource.isPlaying)
            {
                ambientSource.Play();
            }
            Debug.Log("[AudioManager] Switched to public mode audio");
        }
    }
    
    /// <summary>
    /// Adjust BPM based on player count (dynamic intensity)
    /// </summary>
    public void AdjustBPMForPlayers(int playerCount)
    {
        if (ambientSource == null) return;
        
        // Scale pitch slightly based on player count for dynamic feel
        // More players = slightly faster/more intense
        float pitchScale = 1f + (playerCount / 100f) * 0.2f; // Max 20% faster at 100 players
        ambientSource.pitch = Mathf.Clamp(pitchScale, 0.9f, 1.3f);
        
        Debug.Log($"[AudioManager] Adjusted BPM for {playerCount} players (pitch: {ambientSource.pitch})");
    }
    
    /// <summary>
    /// Stop all audio
    /// </summary>
    public void StopAllAudio()
    {
        if (ambientSource != null) ambientSource.Stop();
        if (voiceOverSource != null) voiceOverSource.Stop();
        if (sfxSource != null) sfxSource.Stop();
    }
    
    /// <summary>
    /// Set master volume
    /// </summary>
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        
        if (ambientSource != null)
            ambientSource.volume = ambientVolume * masterVolume;
        if (voiceOverSource != null)
            voiceOverSource.volume = voiceOverVolume * masterVolume;
        if (sfxSource != null)
            sfxSource.volume = sfxVolume * masterVolume;
    }
}
