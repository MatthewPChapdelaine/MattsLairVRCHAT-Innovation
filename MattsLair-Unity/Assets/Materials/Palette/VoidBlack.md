# Material Configuration: Void Black

## Overview
The background material for Matt's Lair's infinite void spaces. Completely black, non-reflective, creates the illusion of infinite depth.

## Material Properties

### Base Settings
- **Shader**: Unlit or Skybox
- **Rendering Mode**: Opaque
- **Color Space**: Linear

### Color
- **Albedo**: #000000 (0, 0, 0)
- **RGB**: (0.0, 0.0, 0.0)
- **Emission**: None
- **Texture**: None

### Special Properties
- **Lighting**: Completely unlit
- **Shadows**: None (receive or cast)
- **Reflections**: None
- **Ambient Occlusion**: Disabled

## Advanced Settings

### Rendering
- **Enable GPU Instancing**: Yes
- **Double Sided**: Yes
- **Cull Mode**: Off (for skybox)
- **ZWrite**: On
- **ZTest**: LEqual

### Fog
- **Affected by Fog**: No
- **Custom Fog**: Optional teal gradient at edges

## Usage Examples
- Void floor planes
- Background walls
- Skybox material
- Abyss boundaries
- Drop-off edges

## Performance Impact
- **Shader Complexity**: Minimal (Unlit)
- **Texture Memory**: 0 KB
- **Draw Calls**: 1 per mesh (instanced)
- **Overdraw**: None

## Variants

### Void Black - Pure
- Absolute black #000000
- Use Case: Deep space backgrounds

### Void Black - Subtle
- Near black #050505
- Very slight visibility
- Use Case: Floor planes (safety)

### Void Black - Gradient
- Gradient from #000000 to #001414 (subtle teal)
- Use Case: Horizon/depth cues

## Skybox Configuration
For use as custom skybox:

```csharp
// Skybox Shader Properties
Shader "MattsLair/VoidBlackSkybox"
{
    Properties
    {
        _Tint ("Tint Color", Color) = (0, 0, 0, 1)
        _Exposure ("Exposure", Range(0, 8)) = 0.0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #include "UnityCG.cginc"
            
            float4 _Tint;
            half _Exposure;
            
            struct appdata
            {
                float4 vertex : POSITION;
            };
            
            struct v2f
            {
                float4 vertex : SV_POSITION;
            };
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                return fixed4(0, 0, 0, 1); // Pure black
            }
            ENDCG
        }
    }
}
```

## Collision Considerations
- Void Black surfaces should have colliders
- Use BoxCollider or MeshCollider
- Consider invisible walls for safety
- Trigger volumes for void detection

## Integration with Void System
- Combine with InfiniteVoid.cs script
- Place trigger volumes below void surfaces
- Set voidThreshold appropriately
- Test respawn mechanics

## Lighting Setup
When using Void Black:
1. Disable all ambient lighting in scene
2. Use only directional/point lights for features
3. Keep skybox pure black
4. Bake with black ambient color
5. Test visibility of other elements

## Quest Optimization
- Void Black is extremely efficient on Quest
- Consider using for large background areas
- Reduces pixel shader load significantly
- Ideal for performance optimization

## Visual Tricks
### Creating Depth Illusion
- Layer multiple Void Black planes at different Z depths
- Add subtle teal fog between layers
- Parallax effect with camera movement
- Particle systems for "depth" indicators

### Edge Highlighting
- Thin teal lines at void edges
- Helps players identify boundaries
- Prevents disorientation
- Uses PlasmaTeal material

## Integration
1. Create material in Assets/Materials/Palette/
2. Name: "VoidBlack.mat"
3. Apply to void planes and skybox
4. Configure colliders for safety
5. Test with InfiniteVoid script
6. Verify no light leaking
7. Test on Quest (should be pure black)

## Safety Considerations
- Always pair with safety colliders
- Add void rescue system
- Visual indicators at edges
- Test player orientation
- Consider motion sickness factors
