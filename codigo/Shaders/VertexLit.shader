Shader "YSPS/VertexLit"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        _Smooth ("Smoothness", Range(0,1)) = 0.22
        _Emis ("Ambient lift", Color) = (0.03,0.022,0.04,1)
        _Rim ("Rim", Color) = (0.7,0.5,1,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _FORWARD_PLUS
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float _Smooth;
                float4 _Emis;
                float4 _Rim;
            CBUFFER_END

            struct A { float4 pos : POSITION; float3 nor : NORMAL; float4 col : COLOR; };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; float4 col : COLOR; float fog : TEXCOORD2; };

            V vert(A i)
            {
                V o;
                VertexPositionInputs p = GetVertexPositionInputs(i.pos.xyz);
                VertexNormalInputs n = GetVertexNormalInputs(i.nor);
                o.cs = p.positionCS; o.ws = p.positionWS; o.n = n.normalWS; o.col = i.col;
                o.fog = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            half4 frag(V i) : SV_Target
            {
                InputData id = (InputData)0;
                id.positionWS = i.ws;
                id.normalWS = normalize(i.n);
                id.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.ws);
                id.shadowCoord = TransformWorldToShadowCoord(i.ws);
                id.fogCoord = i.fog;
                id.bakedGI = SampleSH(id.normalWS);
                id.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs);
                id.shadowMask = half4(1,1,1,1);

                half3 c = i.col.rgb * _Tint.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                c = SRGBToLinear(c);
                #endif

                SurfaceData s = (SurfaceData)0;
                s.albedo = c;
                s.metallic = 0;
                s.smoothness = _Smooth;
                s.occlusion = 1;
                s.emission = _Emis.rgb + c * 0.07;
                s.alpha = 1;
                s.normalTS = half3(0,0,1);

                half4 col = UniversalFragmentPBR(id, s);
                float rim = pow(1.0 - saturate(dot(id.normalWS, id.viewDirectionWS)), 3.0);
                col.rgb += _Rim.rgb * rim * 0.22;
                col.rgb = MixFog(col.rgb, i.fog);
                col.a = 1;
                return col;
            }
            ENDHLSL
        }
    }
}
