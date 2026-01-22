
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// Infinite void safety system for Matt's Lair
/// Prevents players from falling forever and teleports them back
/// </summary>
public class InfiniteVoid : UdonSharpBehaviour
{
    [Header("Void Settings")]
    [Tooltip("Y position threshold for void detection")]
    public float voidThreshold = -50f;
    
    [Tooltip("Respawn location")]
    public Transform respawnPoint;
    
    [Tooltip("Check interval in seconds")]
    public float checkInterval = 1f;
    
    [Header("Visual Effects")]
    [Tooltip("Void fog effect")]
    public ParticleSystem voidFog;
    
    [Tooltip("Teleport back effect")]
    public ParticleSystem teleportEffect;
    
    [Tooltip("Enable void visuals")]
    public bool enableVoidVisuals = true;
    
    [Header("References")]
    [Tooltip("Audio manager for sound effects")]
    public AudioManager audioManager;
    
    private VRCPlayerApi localPlayer;
    private float lastCheckTime = 0f;
    
    void Start()
    {
        localPlayer = Networking.LocalPlayer;
        
        // Start void fog effect
        if (enableVoidVisuals && voidFog != null)
        {
            voidFog.Play();
        }
        
        // Ensure respawn point is set
        if (respawnPoint == null)
        {
            Debug.LogWarning("[InfiniteVoid] No respawn point set! Using world origin.");
            respawnPoint = transform;
        }
    }
    
    void Update()
    {
        if (localPlayer == null)
        {
            localPlayer = Networking.LocalPlayer;
            return;
        }
        
        // Check player position periodically
        if (Time.time - lastCheckTime >= checkInterval)
        {
            CheckPlayerPosition();
            lastCheckTime = Time.time;
        }
    }
    
    /// <summary>
    /// Check if player has fallen into the void
    /// </summary>
    private void CheckPlayerPosition()
    {
        if (localPlayer == null) return;
        
        Vector3 playerPosition = localPlayer.GetPosition();
        
        // Check if player is below void threshold
        if (playerPosition.y < voidThreshold)
        {
            RescuePlayer();
        }
    }
    
    /// <summary>
    /// Rescue player from the void
    /// </summary>
    private void RescuePlayer()
    {
        if (localPlayer == null || respawnPoint == null) return;
        
        // Play teleport effect at current location
        if (teleportEffect != null)
        {
            teleportEffect.transform.position = localPlayer.GetPosition();
            teleportEffect.Play();
        }
        
        // Teleport player back to safety
        localPlayer.TeleportTo(
            respawnPoint.position,
            respawnPoint.rotation
        );
        
        // Play sound effect
        if (audioManager != null)
        {
            audioManager.PlaySFX(1); // Void rescue SFX
        }
        
        Debug.Log("[InfiniteVoid] Rescued player from void");
    }
    
    /// <summary>
    /// Trigger-based void detection (alternative method)
    /// </summary>
    public override void OnPlayerTriggerEnter(VRCPlayerApi player)
    {
        if (player.isLocal)
        {
            RescuePlayer();
        }
    }
    
    /// <summary>
    /// Set custom respawn point
    /// </summary>
    public void SetRespawnPoint(Transform newRespawnPoint)
    {
        if (newRespawnPoint != null)
        {
            respawnPoint = newRespawnPoint;
            Debug.Log($"[InfiniteVoid] Respawn point updated to: {respawnPoint.name}");
        }
    }
}
