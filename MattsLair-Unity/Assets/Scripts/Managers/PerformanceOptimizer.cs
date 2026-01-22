
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// Optimizes performance based on player count and platform
/// Manages LODs, occlusion culling, and dynamic quality adjustments
/// </summary>
public class PerformanceOptimizer : UdonSharpBehaviour
{
    [Header("Performance Targets")]
    [Tooltip("Target frame rate for Quest")]
    public int questTargetFPS = 72;
    
    [Tooltip("Target frame rate for PC")]
    public int pcTargetFPS = 90;
    
    [Tooltip("Maximum active particle systems")]
    public int maxActiveParticles = 10000;
    
    [Tooltip("Maximum draw calls (PC)")]
    public int maxDrawCallsPC = 500;
    
    [Tooltip("Maximum draw calls (Quest)")]
    public int maxDrawCallsQuest = 200;
    
    [Header("LOD Settings")]
    [Tooltip("LOD bias adjustment")]
    [Range(0.5f, 2f)]
    public float lodBias = 1.0f;
    
    [Tooltip("Maximum LOD level")]
    [Range(0, 3)]
    public int maxLODLevel = 3;
    
    [Header("Dynamic Optimization")]
    [Tooltip("Enable dynamic quality adjustment")]
    public bool enableDynamicQuality = true;
    
    [Tooltip("Enable occlusion culling")]
    public bool enableOcclusionCulling = true;
    
    [Tooltip("Player count threshold for aggressive optimization")]
    public int aggressiveOptimizationThreshold = 20;
    
    [Header("Zone Optimization")]
    [Tooltip("Zones to optimize based on player location")]
    public GameObject[] optimizableZones;
    
    [Tooltip("Distance-based culling radius")]
    public float cullingRadius = 100f;
    
    private bool isQuest = false;
    private int currentPlayerCount = 0;
    private float lastOptimizationTime = 0f;
    private const float OPTIMIZATION_INTERVAL = 2f; // Optimize every 2 seconds
    
    void Start()
    {
        DetectPlatform();
        Initialize();
    }
    
    void Update()
    {
        if (enableDynamicQuality && Time.time - lastOptimizationTime > OPTIMIZATION_INTERVAL)
        {
            PerformPeriodicOptimization();
            lastOptimizationTime = Time.time;
        }
    }
    
    /// <summary>
    /// Detect if running on Quest or PC
    /// </summary>
    private void DetectPlatform()
    {
        #if UNITY_ANDROID
            isQuest = true;
        #else
            isQuest = false;
        #endif
        
        Debug.Log($"[PerformanceOptimizer] Platform detected: {(isQuest ? "Quest" : "PC")}");
    }
    
    /// <summary>
    /// Initialize performance settings
    /// </summary>
    public void Initialize()
    {
        // Set quality based on platform
        if (isQuest)
        {
            ApplyQuestOptimizations();
        }
        else
        {
            ApplyPCOptimizations();
        }
        
        // Configure LOD settings
        QualitySettings.lodBias = lodBias;
        QualitySettings.maximumLODLevel = maxLODLevel;
        
        // Enable occlusion culling if requested
        if (enableOcclusionCulling)
        {
            // Occlusion culling is baked, just ensure it's enabled
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                mainCamera.useOcclusionCulling = true;
            }
        }
        
        Debug.Log("[PerformanceOptimizer] Performance optimization initialized");
    }
    
    /// <summary>
    /// Apply Quest-specific optimizations
    /// </summary>
    private void ApplyQuestOptimizations()
    {
        QualitySettings.pixelLightCount = 1;
        QualitySettings.shadows = ShadowQuality.Disable;
        QualitySettings.antiAliasing = 0;
        QualitySettings.realtimeReflectionProbes = false;
        
        Debug.Log("[PerformanceOptimizer] Quest optimizations applied");
    }
    
    /// <summary>
    /// Apply PC-specific optimizations
    /// </summary>
    private void ApplyPCOptimizations()
    {
        QualitySettings.pixelLightCount = 4;
        QualitySettings.shadows = ShadowQuality.All;
        QualitySettings.antiAliasing = 8;
        QualitySettings.realtimeReflectionProbes = true;
        
        Debug.Log("[PerformanceOptimizer] PC optimizations applied");
    }
    
    /// <summary>
    /// Optimize performance based on current player count
    /// </summary>
    public void OptimizeForPlayerCount(int playerCount)
    {
        currentPlayerCount = playerCount;
        
        // Aggressive optimization when many players are present
        if (playerCount >= aggressiveOptimizationThreshold)
        {
            ApplyAggressiveOptimizations();
        }
        else
        {
            RestoreNormalOptimizations();
        }
        
        Debug.Log($"[PerformanceOptimizer] Optimized for {playerCount} players");
    }
    
    /// <summary>
    /// Apply aggressive optimizations for high player counts
    /// </summary>
    private void ApplyAggressiveOptimizations()
    {
        // Reduce LOD bias for more aggressive culling
        QualitySettings.lodBias = lodBias * 0.7f;
        
        // Reduce max LOD level
        QualitySettings.maximumLODLevel = Mathf.Max(1, maxLODLevel - 1);
        
        // Reduce particle limits
        // (In real implementation, would adjust particle system settings)
        
        Debug.Log("[PerformanceOptimizer] Aggressive optimizations applied");
    }
    
    /// <summary>
    /// Restore normal optimization settings
    /// </summary>
    private void RestoreNormalOptimizations()
    {
        QualitySettings.lodBias = lodBias;
        QualitySettings.maximumLODLevel = maxLODLevel;
        
        Debug.Log("[PerformanceOptimizer] Normal optimizations restored");
    }
    
    /// <summary>
    /// Perform periodic optimization checks
    /// </summary>
    private void PerformPeriodicOptimization()
    {
        // Check frame rate and adjust quality if needed
        float currentFPS = 1f / Time.deltaTime;
        float targetFPS = isQuest ? questTargetFPS : pcTargetFPS;
        
        if (currentFPS < targetFPS * 0.9f) // Below 90% of target
        {
            // Performance is struggling, reduce quality
            ReduceQuality();
        }
        else if (currentFPS > targetFPS * 1.1f) // Above 110% of target
        {
            // Performance is good, can increase quality
            IncreaseQuality();
        }
    }
    
    /// <summary>
    /// Reduce quality settings to improve performance
    /// </summary>
    private void ReduceQuality()
    {
        // Gradually reduce LOD bias
        if (QualitySettings.lodBias > 0.5f)
        {
            QualitySettings.lodBias -= 0.1f;
            Debug.Log($"[PerformanceOptimizer] Reduced LOD bias to {QualitySettings.lodBias}");
        }
    }
    
    /// <summary>
    /// Increase quality settings when performance allows
    /// </summary>
    private void IncreaseQuality()
    {
        // Gradually increase LOD bias (but not beyond original setting)
        if (QualitySettings.lodBias < lodBias)
        {
            QualitySettings.lodBias += 0.05f;
            Debug.Log($"[PerformanceOptimizer] Increased LOD bias to {QualitySettings.lodBias}");
        }
    }
    
    /// <summary>
    /// Optimize zones based on player position
    /// </summary>
    public void OptimizeZonesForPlayer(Vector3 playerPosition)
    {
        if (optimizableZones == null) return;
        
        foreach (GameObject zone in optimizableZones)
        {
            if (zone == null) continue;
            
            float distance = Vector3.Distance(playerPosition, zone.transform.position);
            
            // Enable/disable zones based on distance
            bool shouldBeActive = distance <= cullingRadius;
            
            if (zone.activeSelf != shouldBeActive)
            {
                zone.SetActive(shouldBeActive);
            }
        }
    }
    
    /// <summary>
    /// Get current performance stats
    /// </summary>
    public string GetPerformanceStats()
    {
        float currentFPS = 1f / Time.deltaTime;
        return $"FPS: {currentFPS:F1} | LOD Bias: {QualitySettings.lodBias:F2} | Players: {currentPlayerCount}";
    }
}
