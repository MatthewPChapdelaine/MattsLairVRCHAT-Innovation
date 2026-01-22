# AI Companion Pod Prefab Configuration

## Overview
Customizable AI companion pods that summon interactive bots for assistance, conversation, and social interaction. Inspired by Eric's AI Game Engine integration.

## Components

### GameObject Hierarchy
```
AICompanionPod (Root)
├── PodStructure
│   ├── BasePlatform (Mesh)
│   ├── PodShell (Animated)
│   │   ├── TopHalf (Animator)
│   │   └── BottomHalf (Animator)
│   └── InteriorLighting (Point lights)
├── AvatarPedestal (VRC_AvatarPedestal)
│   └── CompanionAvatar
├── ControlPanel
│   ├── SummonButton (VRC_Pickup)
│   ├── DismissButton (VRC_Pickup)
│   └── ChatInterface (UI Canvas)
├── Effects
│   ├── ActivationGlow (Particle System)
│   ├── TealPlasma (Particle System)
│   └── HolographicRings (Rotating meshes)
└── UdonBehavior (AIChatPod.cs)
```

## Features

### Pod Animation States
1. **Idle/Closed**: Default state, minimal power
2. **Opening**: 2-second animation, glow intensifies
3. **Active**: Fully open, companion visible
4. **Closing**: 2-second animation, glow fades

### AI Companion Settings
- **Name**: Customizable (default: "Grok-Inspired Bot")
- **Personality**: Futurist Assistant
- **Voice**: Text-to-speech enabled
- **Responses**: Predefined chat library

### Chat System
- **Input**: Voice or text (VRChat chat)
- **Processing**: Keyword matching
- **Output**: TTS response + holographic text
- **Topics**: AI, design, proliferation, manifestos

### Predefined Responses
1. "Welcome to Matt's Lair! How can I assist you?"
2. "Proliferation is the key to eternal influence."
3. "Your design manifests reality."
4. "AI companions free you from relational constraints."
5. "Master the systems, dominate the metaverse."

## VRChat Components

### VRC_AvatarPedestal
- **Placement**: Center of pod interior
- **Scale**: 1.0 (normal avatar size)
- **Type**: Static display

### VRC_ObjectSync
- **Synced Variables**: isOpen, currentCompanion
- **Owner**: Player who interacts
- **Sync Method**: Manual

## Materials
- **Pod Shell**: Metallic gray with teal accents
- **Glow**: PlasmaTeal emissive
- **Holographic**: Transparent shader with distortion
- **Platform**: Gunmetal base

## Particle Effects
- **Activation Glow**: 500 particles, teal color, burst on open
- **Ambient Plasma**: 200 particles, continuous, rotates around pod
- **Holographic Rings**: 3 rings, counter-rotating, teal emission

## Audio
- **Pod Opening**: Mechanical servo sounds
- **Companion Summon**: Chime + voice greeting
- **Chat Response**: TTS playback
- **Pod Closing**: Servo sounds reversed

## Udon Scripts
- **AIChatPod.cs**: Main pod controller
- **AudioManager.cs**: Audio playback (reference)

## Performance Specs
- **Tris**: ~8,000 (with LOD)
- **Materials**: 4 unique
- **Draw Calls**: 3
- **Particles**: 700 total
- **Scripts**: 1 active

## Variants
1. **Basic Pod**: Standard futurist assistant
2. **Design Pod**: Specialized for creative feedback
3. **Social Pod**: Optimized for conversation
4. **Technical Pod**: System/code assistance

## Integration Notes
1. Place in Command Nexus or other social zones
2. Assign AudioManager reference
3. Configure companion avatar (optional)
4. Test open/close animations
5. Verify particle effect timing
6. Set up chat response library
7. Test VRC_ObjectSync functionality

## Customization Options
- Pod color scheme (red/teal variants)
- Companion personality type
- Response library (expand with custom topics)
- Animation speed
- Glow intensity
- Chat interface style
