# Material Configuration: Gunmetal Gray

## Overview
The base structural material for floors, platforms, and foundational elements in Matt's Lair. Industrial, non-reflective metallic gray with subtle roughness.

## Material Properties

### Base Settings
- **Shader**: Standard (Built-in) or Lit (HDRP/URP)
- **Rendering Mode**: Opaque
- **Color Space**: Linear

### Albedo/Base Color
- **Color**: #263238 (38, 50, 56)
- **RGB**: (0.15, 0.19, 0.22)
- **Texture**: Optional metal plate texture

### Metallic/Smoothness
- **Metallic**: 0.5 (semi-metallic)
- **Smoothness**: 0.2 (rough surface)
- **Metallic Map**: Optional for variation

### Normal Map
- **Texture**: Metal_Normal.png (512x512)
- **Strength**: 0.5
- **Type**: Tangent space normal

### Occlusion
- **Map**: Optional AO map
- **Strength**: 0.8
- **Indirect Lighting**: Yes

## Advanced Settings

### Rendering
- **Enable GPU Instancing**: Yes
- **Double Sided**: No
- **Priority**: 0

### Texture Settings
- **Tiling**: 2x2 (for ground planes)
- **Offset**: (0, 0)

### Quality Settings
- **PC**: Full PBR with normal maps
- **Quest**: Simplified, no normal maps

## Usage Examples
- Floor platforms
- Structural bases
- Wall panels
- Stairways
- Industrial machinery
- Support columns

## Texture Requirements

### Albedo Map (Optional)
- **Resolution**: 1024x1024
- **Format**: RGB 24-bit
- **Content**: Scratched metal plate
- **Compression**: BC1/DXT1

### Normal Map (Optional)
- **Resolution**: 512x512
- **Format**: RGB 24-bit
- **Type**: Tangent space
- **Compression**: BC5/ATI2N

### Metallic/Smoothness Map (Optional)
- **Resolution**: 512x512
- **Format**: RGBA 32-bit
- **R**: Metallic (50% gray)
- **A**: Smoothness (20% gray)
- **Compression**: BC7/BPTC

## Performance Impact
- **Shader Complexity**: Low (Standard PBR)
- **Texture Memory**: 1.5 MB (with all maps)
- **Draw Calls**: Instanced (efficient)
- **Batching**: Static batching enabled

## Variants

### Gunmetal Gray - Clean
- Smoothness: 0.4
- Use Case: New construction areas

### Gunmetal Gray - Worn
- More normal detail
- Scratches and dents
- Use Case: Industrial zones

### Gunmetal Gray - Dark
- Albedo: #1A2024
- Use Case: Shadow areas

## Material Creation Steps

1. **Base Setup**
```csharp
// Material properties in inspector
Material gunmetal = new Material(Shader.Find("Standard"));
gunmetal.color = new Color(0.15f, 0.19f, 0.22f);
gunmetal.SetFloat("_Metallic", 0.5f);
gunmetal.SetFloat("_Glossiness", 0.2f);
```

2. **Add Textures** (if using)
```csharp
gunmetal.SetTexture("_MainTex", albedoTex);
gunmetal.SetTexture("_BumpMap", normalTex);
gunmetal.SetTexture("_MetallicGlossMap", metallicTex);
```

3. **Configure Tiling**
```csharp
gunmetal.mainTextureScale = new Vector2(2, 2);
```

## Lighting Interaction
- **Direct Light Response**: Moderate reflection
- **Indirect Light**: Subtle bounce
- **Shadows**: Receives all shadow types
- **Ambient Occlusion**: Enhanced in crevices

## Tiling Patterns
For large floor areas:
- **Floor**: 4x4 tiling
- **Walls**: 2x2 tiling  
- **Details**: 1x1 (no tiling)

## Color Variations for Detail
While maintaining gunmetal theme:
- **Light Gunmetal**: #303C42
- **Standard**: #263238
- **Dark Gunmetal**: #1A2024
- **Accent Lines**: Teal (#00E5FF) inlays

## Integration with Grid System
- Add subtle teal gridlines (separate material)
- Grid spacing: 5m for large areas, 1m for detail
- Emission on grid: 0.1 intensity
- Creates TARDIS/technical aesthetic

## Quest Optimization
```csharp
#if UNITY_ANDROID
    // Simplified for Quest
    gunmetal.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
    gunmetal.EnableKeyword("_GLOSSYREFLECTIONS_OFF");
    gunmetal.SetTexture("_BumpMap", null); // Remove normal map
#endif
```

## Integration
1. Create material in Assets/Materials/Palette/
2. Name: "Gunmetal.mat"
3. Import optional textures
4. Apply to floor/wall meshes
5. Set appropriate tiling
6. Enable static batching
7. Test on both PC and Quest
8. Bake lightmaps for static objects

## Maintenance Notes
- Works well with baked lighting
- Efficient for large surfaces
- Can be atlased with other similar materials
- Good batching candidate
