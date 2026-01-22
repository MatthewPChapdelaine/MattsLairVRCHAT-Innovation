# Material Configuration: Plasma Teal

## Overview
The secondary accent material for Matt's Lair - a glowing cyan/teal color with plasma-like effects. Used for accents, particles, holograms, and AI companion effects.

## Material Properties

### Base Settings
- **Shader**: Shader Graph (Custom) or Unlit
- **Rendering Mode**: Transparent (Alpha Blend)
- **Color Space**: Linear

### Albedo/Base Color
- **Color**: #00E5FF (0, 229, 255)
- **RGB**: (0.0, 0.89, 1.0)
- **Alpha**: Variable (0.5-1.0 for transparency)
- **Texture**: Optional noise texture for plasma distortion

### Emission
- **Enabled**: Yes
- **Color**: #00E5FF (same as base)
- **Intensity**: 1.5 (HDR)
- **HDR Color**: (0.0, 1.34, 1.5, 1.0)
- **Pulsing**: Via shader animation

### Transparency
- **Blend Mode**: Alpha Blend
- **ZWrite**: Off
- **Render Queue**: Transparent (3000)

### Fresnel Effect
- **Enabled**: Yes
- **Power**: 3.0
- **Intensity**: 1.5
- **Color**: Plasma Teal

## Shader Graph Configuration

### Nodes
1. **Color Node**: Base Teal color
2. **Fresnel Effect**: Edge glow
3. **Time Node**: For animation
4. **Noise Texture**: Plasma distortion
5. **Multiply**: Combine effects
6. **Emission Output**: Final glow

### Animation
- **Pulse Speed**: 1.0 (cycles per second)
- **Distortion Speed**: 0.5
- **Noise Scale**: 2.0

## Advanced Settings

### Rendering
- **Enable GPU Instancing**: Yes
- **Double Sided**: Yes (for holograms)
- **Cull Mode**: Off
- **Priority**: 0

### Quality Settings
- **PC**: Full shader graph effects
- **Quest**: Simplified unlit with alpha

## Usage Examples
- AI companion pod glow
- Holographic displays
- Portal energy fields
- Particle system materials
- Accent lighting strips
- Neon sigil effects
- Interactive UI elements

## Performance Impact
- **Shader Complexity**: Medium (Shader Graph)
- **Texture Memory**: 512 KB (noise texture)
- **Draw Calls**: Batched where possible
- **Overdraw**: Minimal (careful placement)

## Variants

### Plasma Teal - Subtle
- Emission Intensity: 0.8
- Alpha: 0.3
- Use Case: Background ambience

### Plasma Teal - Bright
- Emission Intensity: 2.5
- Alpha: 1.0
- Use Case: Key interactive elements

### Plasma Teal - Hologram
- Scanline effect added
- Flicker animation
- Use Case: Data displays

## Shader Graph Setup (Detailed)

```
// Node Graph Structure
ColorNode (Teal) → Fresnel
                 ↓
TimeNode → Sine → Multiply → Noise Texture
                           ↓
                      Multiply → Emission Output
                           ↓
                      Alpha Output
```

### Key Parameters
- **Base Color**: (0, 0.89, 1, 0.7)
- **Fresnel Power**: 3.0
- **Fresnel Scale**: 1.5
- **Noise Scale**: 2.0
- **Noise Speed**: 0.5
- **Pulse Frequency**: 1.0 Hz

## Particle System Configuration
When used with particles:
- **Render Mode**: Billboard
- **Material**: PlasmaTeal
- **Start Color**: White (tinted by material)
- **Start Size**: 0.2-0.5
- **Start Lifetime**: 2-5 seconds
- **Emission Rate**: 50-200 particles/second
- **Max Particles**: 1000

## Integration
1. Create Shader Graph in Assets/Materials/Shaders/
2. Name: "PlasmaTeal.shadergraph"
3. Create material from shader
4. Import noise texture
5. Assign to holographic meshes
6. Configure particle systems
7. Test transparency sorting
8. Optimize for Quest

## Noise Texture Settings
- **Resolution**: 512x512
- **Format**: RGB 24-bit
- **Wrap Mode**: Repeat
- **Filter Mode**: Bilinear
- **Type**: Perlin or Voronoi noise
