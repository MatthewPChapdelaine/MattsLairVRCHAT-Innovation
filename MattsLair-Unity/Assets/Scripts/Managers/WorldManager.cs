
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// Core manager for Matt's Lair world
/// Handles private/public mode switching, player scanning, and global world state
/// </summary>
public class WorldManager : UdonSharpBehaviour
{
    [Header("World Configuration")]
    [Tooltip("Maximum player capacity")]
    public int maxPlayerCapacity = 40;
    
    [Tooltip("Is this world in private mode?")]
    [UdonSynced] public bool isPrivateMode = true;
    
    [Header("GitHub Integration")]
    [Tooltip("Owner's GitHub username")]
    public string githubUsername = "MatthewPChapdelaine";
    
    [Tooltip("Current follower count")]
    [UdonSynced] public int followerCount = 6;
    
    [Tooltip("Current repository star count")]
    [UdonSynced] public int starCount = 0;
    
    [Header("References")]
    [Tooltip("Reference to audio manager")]
    public AudioManager audioManager;
    
    [Tooltip("Reference to performance optimizer")]
    public PerformanceOptimizer performanceOptimizer;
    
    [Tooltip("Zones to enable in public mode")]
    public GameObject[] publicZones;
    
    [Tooltip("Zones to enable in private mode only")]
    public GameObject[] privateZones;
    
    private VRCPlayerApi localPlayer;
    private bool isOwner = false;
    
    void Start()
    {
        localPlayer = Networking.LocalPlayer;
        if (localPlayer != null)
        {
            isOwner = localPlayer.isInstanceOwner || localPlayer.isMaster;
        }
        
        InitializeWorld();
    }
    
    public override void OnPlayerJoined(VRCPlayerApi player)
    {
        if (player.isLocal)
        {
            localPlayer = player;
            isOwner = player.isInstanceOwner || player.isMaster;
        }
        
        // Update world state for new player
        UpdateWorldMode();
        
        // Play welcome audio
        if (audioManager != null)
        {
            audioManager.PlayWelcomeAudio();
        }
        
        Debug.Log($"[WorldManager] Player {player.displayName} joined. Total players: {VRCPlayerApi.GetPlayerCount()}");
    }
    
    public override void OnPlayerLeft(VRCPlayerApi player)
    {
        Debug.Log($"[WorldManager] Player {player.displayName} left. Total players: {VRCPlayerApi.GetPlayerCount()}");
        
        // Optimize performance when players leave
        if (performanceOptimizer != null)
        {
            performanceOptimizer.OptimizeForPlayerCount(VRCPlayerApi.GetPlayerCount());
        }
    }
    
    /// <summary>
    /// Initialize world settings on start
    /// </summary>
    private void InitializeWorld()
    {
        UpdateWorldMode();
        
        if (performanceOptimizer != null)
        {
            performanceOptimizer.Initialize();
        }
        
        Debug.Log("[WorldManager] Matt's Lair initialized successfully");
    }
    
    /// <summary>
    /// Toggle between private and public modes
    /// Only callable by world owner
    /// </summary>
    public void TogglePrivateMode()
    {
        if (!isOwner)
        {
            Debug.Log("[WorldManager] Only the owner can toggle private mode");
            return;
        }
        
        Networking.SetOwner(localPlayer, gameObject);
        isPrivateMode = !isPrivateMode;
        RequestSerialization();
        
        UpdateWorldMode();
        
        Debug.Log($"[WorldManager] Private mode set to: {isPrivateMode}");
    }
    
    /// <summary>
    /// Update zones based on current world mode
    /// </summary>
    private void UpdateWorldMode()
    {
        // Enable/disable zones based on mode
        if (publicZones != null)
        {
            foreach (GameObject zone in publicZones)
            {
                if (zone != null)
                {
                    zone.SetActive(!isPrivateMode);
                }
            }
        }
        
        if (privateZones != null)
        {
            foreach (GameObject zone in privateZones)
            {
                if (zone != null)
                {
                    zone.SetActive(isPrivateMode || isOwner);
                }
            }
        }
        
        // Update audio based on mode
        if (audioManager != null)
        {
            if (isPrivateMode)
            {
                audioManager.SetSnapshotPrivate();
            }
            else
            {
                audioManager.SetSnapshotPublic();
            }
        }
    }
    
    /// <summary>
    /// Scan and display player bio information
    /// Simulates GitHub API integration
    /// </summary>
    public void ScanPlayerBio(VRCPlayerApi player)
    {
        if (player == null) return;
        
        Debug.Log($"[WorldManager] Scanning bio for: {player.displayName}");
        
        // In production, this would call GitHub API
        // For now, display mock data for owner
        if (player.isLocal && isOwner)
        {
            Debug.Log($"[WorldManager] GitHub: {githubUsername} | Followers: {followerCount} | Stars: {starCount}");
        }
    }
    
    /// <summary>
    /// Update GitHub stats (called by external integration)
    /// </summary>
    public void UpdateGitHubStats(int newFollowers, int newStars)
    {
        if (!isOwner) return;
        
        Networking.SetOwner(localPlayer, gameObject);
        followerCount = newFollowers;
        starCount = newStars;
        RequestSerialization();
        
        Debug.Log($"[WorldManager] GitHub stats updated: Followers={followerCount}, Stars={starCount}");
    }
    
    /// <summary>
    /// Get current player count
    /// </summary>
    public int GetPlayerCount()
    {
        return VRCPlayerApi.GetPlayerCount();
    }
    
    /// <summary>
    /// Check if local player is the owner
    /// </summary>
    public bool IsOwner()
    {
        return isOwner;
    }
}
