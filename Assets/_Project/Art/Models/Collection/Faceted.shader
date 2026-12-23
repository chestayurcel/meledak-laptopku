Shader "Aetherfall/Faceted"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            half4 _Color;

            struct Interpolators
            {
                float4 pos : SV_POSITION;
                half3 normal : TEXCOORD0;
                half4 color : COLOR0;
                SHADOW_COORDS(1)
            };

            Interpolators vert(appdata_full v)
            {
                Interpolators o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.color = v.color;
                #ifndef UNITY_COLORSPACE_GAMMA
                    o.color.rgb = GammaToLinearSpace(o.color.rgb);
                #endif
                TRANSFER_SHADOW(o);
                return o;
            }

            half4 frag(Interpolators i) : SV_Target
            {
                half3 n = normalize(i.normal);
                half diffuse = saturate(dot(n, _WorldSpaceLightPos0.xyz));
                half3 sky = half3(0.29, 0.33, 0.43) + 0.11 * n.y;
                half3 light = sky + diffuse * SHADOW_ATTENUATION(i) * _LightColor0.rgb * 0.57;
                // Alpha vertex menyimpan intensitas cahaya kristal dan bara.
                return half4(i.color.rgb * _Color.rgb * (light + i.color.a * 0.45), 1);
            }
            ENDCG
        }
        UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
    }
    FallBack "Diffuse"
}
