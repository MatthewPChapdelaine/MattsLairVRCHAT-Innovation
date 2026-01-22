
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// Zone teleporter for Matt's Lair
/// Handles player teleportation between zones with effects
/// </summary>
public class ZoneTeleporter : UdonSharpBehaviour
{
    [Header("Teleport Settings")]
    [Tooltip("Target teleport destination")]
    public Transform teleportDestination;
    
    [Tooltip("Play sound on teleport")]
    public bool playSoundOnTeleport = true;
    
    [Tooltip("Teleport sound effect index")]
    public int teleportSFXIndex = 0;
    
    [Tooltip("Teleport cooldown time")]
    public float cooldownTime = 0.5f;
    
    [Header("Visual Effects")]
    [Tooltip("Portal visual effect")]
    public ParticleSystem portalEffect;
    
    [Tooltip("Destination arrival effect")]
    public ParticleSystem arrivalEffect;
    
    [Tooltip("Portal color (Red or Teal)")]
    public Color portalColor = new Color(1f, 0.09f, 0.26f); // Fire Chrome Red
    
    [Header("References")]
    [Tooltip("Audio manager reference")]
    public AudioManager audioManager;
    
    private float lastTeleportTime = 0f;
    private bool isOnCooldown = false;
    
    void Start()
    {
        // Initialize portal effect color if present
        if (portalEffect != null)
        {
            var main = portalEffect.main;
            main.startColor = portalColor;
        }
    }
    
    /// <summary>
    /// Interact to teleport
    /// </summary>
    public override void Interact()
    {
        VRCPlayerApi player = Networking.LocalPlayer;
        if (player == null) return;
        
        // Check cooldown
        if (isOnCooldown)
        {
            Debug.Log("[ZoneTeleporter] Teleport on cooldown");
            return;
        }
        
        TeleportPlayer(player);
    }
    
    /// <summary>
    /// Teleport the player to the destination
    /// </summary>
    private void TeleportPlayer(VRCPlayerApi player)
    {
        if (teleportDestination == null)
        {
            Debug.LogError("[ZoneTeleporter] No teleport destination set!");
            return;
        }
        
        // Play departure effect
        if (portalEffect != null && !portalEffect.isPlaying)
        {
            portalEffect.Play();
        }
        
        // Play sound
        if (playSoundOnTeleport && audioManager != null)
        {
            audioManager.PlaySFX(teleportSFXIndex);
        }
        
        // Teleport the player
        player.TeleportTo(
            teleportDestination.position,
            teleportDestination.rotation
        );
        
        // Play arrival effect at destination
        if (arrivalEffect != null)
        {
            arrivalEffect.Play();
        }
        
        // Start cooldown
        StartCooldown();
        
        Debug.Log($"[ZoneTeleporter] Teleported player to {teleportDestination.name}");
    }
    
    /// <summary>
    /// Start the teleport cooldown
    /// </summary>
    private void StartCooldown()
    {
        isOnCooldown = true;
        lastTeleportTime = Time.time;
        SendCustomEventDelayedSeconds(nameof(EndCooldown), cooldownTime);
    }
    
    /// <summary>
    /// End the teleport cooldown
    /// </summary>
    public void EndCooldown()
    {
        isOnCooldown = false;
    }
    
    /// <summary>
    /// Trigger zone teleport (called by trigger collider)
    /// </summary>
    public override void OnPlayerTriggerEnter(VRCPlayerApi player)
    {
        if (player.isLocal && !isOnCooldown)
        {
            TeleportPlayer(player);
        }
    }
}
