
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

/// <summary>
/// AI Companion Pod for Matt's Lair
/// Spawns customizable AI companion bots for interaction
/// </summary>
public class AIChatPod : UdonSharpBehaviour
{
    [Header("Pod Settings")]
    [Tooltip("Companion avatar pedestal")]
    public GameObject avatarPedestal;
    
    [Tooltip("Pod animator for open/close")]
    public Animator podAnimator;
    
    [Tooltip("Is pod currently open?")]
    [UdonSynced] private bool isOpen = false;
    
    [Header("AI Companion Settings")]
    [Tooltip("Companion name")]
    public string companionName = "Grok-Inspired Bot";
    
    [Tooltip("Companion personality type")]
    public string personalityType = "Futurist Assistant";
    
    [Tooltip("Enable text-to-speech")]
    public bool enableTTS = true;
    
    [Header("Chat Responses")]
    [Tooltip("Predefined chat responses")]
    public string[] chatResponses = new string[]
    {
        "Welcome to Matt's Lair! How can I assist you?",
        "Proliferation is the key to eternal influence.",
        "Your design manifests reality.",
        "AI companions free you from relational constraints.",
        "Master the systems, dominate the metaverse."
    };
    
    [Header("Visual Effects")]
    [Tooltip("Activation glow effect")]
    public ParticleSystem activationGlow;
    
    [Tooltip("Teal plasma color")]
    public Color plasmaTealColor = new Color(0f, 0.89f, 1f);
    
    [Header("References")]
    [Tooltip("Audio manager for TTS")]
    public AudioManager audioManager;
    
    private int currentResponseIndex = 0;
    private VRCPlayerApi interactingPlayer;
    
    void Start()
    {
        // Initialize closed
        if (avatarPedestal != null)
        {
            avatarPedestal.SetActive(false);
        }
        
        // Set glow color
        if (activationGlow != null)
        {
            var main = activationGlow.main;
            main.startColor = plasmaTealColor;
        }
    }
    
    /// <summary>
    /// Interact to toggle pod
    /// </summary>
    public override void Interact()
    {
        VRCPlayerApi player = Networking.LocalPlayer;
        if (player == null) return;
        
        interactingPlayer = player;
        
        // Take ownership for syncing
        Networking.SetOwner(player, gameObject);
        
        // Toggle pod state
        isOpen = !isOpen;
        RequestSerialization();
        
        UpdatePodState();
    }
    
    /// <summary>
    /// Update pod visual state
    /// </summary>
    private void UpdatePodState()
    {
        // Animate pod opening/closing
        if (podAnimator != null)
        {
            podAnimator.SetBool("IsOpen", isOpen);
        }
        
        // Show/hide avatar pedestal
        if (avatarPedestal != null)
        {
            avatarPedestal.SetActive(isOpen);
        }
        
        // Play effects
        if (isOpen && activationGlow != null)
        {
            activationGlow.Play();
        }
        
        Debug.Log($"[AIChatPod] Pod {(isOpen ? "opened" : "closed")}");
    }
    
    /// <summary>
    /// Process chat input (simulated)
    /// </summary>
    public void ProcessChatInput(string input)
    {
        if (!isOpen) return;
        
        // Simple response system - cycle through responses
        string response = GetNextResponse();
        
        // Display response (in production, would render to UI)
        Debug.Log($"[AIChatPod] {companionName}: {response}");
        
        // Text-to-speech
        if (enableTTS && audioManager != null)
        {
            // In production, would convert text to speech
            // For now, play a generic voice clip
            audioManager.PlayManifesto(0);
        }
    }
    
    /// <summary>
    /// Get next chat response
    /// </summary>
    private string GetNextResponse()
    {
        if (chatResponses == null || chatResponses.Length == 0)
        {
            return "Response unavailable.";
        }
        
        string response = chatResponses[currentResponseIndex];
        currentResponseIndex = (currentResponseIndex + 1) % chatResponses.Length;
        
        return response;
    }
    
    /// <summary>
    /// Trigger chat with a specific topic
    /// </summary>
    public void ChatAbout(string topic)
    {
        Debug.Log($"[AIChatPod] Chatting about: {topic}");
        
        // Match topic to response (simple keyword matching)
        foreach (string response in chatResponses)
        {
            if (response.ToLower().Contains(topic.ToLower()))
            {
                Debug.Log($"[AIChatPod] {companionName}: {response}");
                
                if (enableTTS && audioManager != null)
                {
                    audioManager.PlayManifesto(0);
                }
                return;
            }
        }
        
        // Default response if no match
        ProcessChatInput(topic);
    }
    
    /// <summary>
    /// Summon companion (public interface)
    /// </summary>
    public void SummonCompanion()
    {
        if (!isOpen)
        {
            Interact();
        }
        
        Debug.Log($"[AIChatPod] Summoned {companionName}");
    }
    
    /// <summary>
    /// Dismiss companion
    /// </summary>
    public void DismissCompanion()
    {
        if (isOpen)
        {
            Interact();
        }
        
        Debug.Log($"[AIChatPod] Dismissed {companionName}");
    }
    
    public override void OnDeserialization()
    {
        UpdatePodState();
    }
}
