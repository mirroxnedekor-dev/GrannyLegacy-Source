Shader "FX/Water" {
    Properties {
        _RefrColor ("Water Color (Near)", Color) = (0.08, 0.16, 0.18, 0.45)
        _HorizonColor ("Depth Color (Far)", Color) = (0.03, 0.08, 0.10, 0.88)
        _MainTex ("Water Texture", 2D) = "white" {}
        _BumpMap ("Normalmap", 2D) = "bump" {}
        _WaveScale ("Wave scale", Range(0.02, 1.0)) = 0.25
        _BumpStrength ("Wave Strength", Range(0.0, 2.0)) = 0.7
        _FresnelPower ("Fresnel Power", Range(0.5, 5.0)) = 2.0
        WaveSpeed ("Wave speed", Vector) = (15, 8, -12, -6)
    }

    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 200
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float2 mainUV : TEXCOORD0;
                float2 worldUV : TEXCOORD1;
                float3 viewDir : TEXCOORD2;
                UNITY_FOG_COORDS(3)
            };

            fixed4 _RefrColor;
            fixed4 _HorizonColor;
            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _BumpMap;
            float _WaveScale;
            float _BumpStrength;
            float _FresnelPower;
            float4 WaveSpeed;

            v2f vert (appdata v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);

                // TRANSFORM_TEX учитывает Offset из скрипта Water.cs
                o.mainUV = TRANSFORM_TEX(v.uv, _MainTex);

                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldUV = worldPos.xz * _WaveScale;
                o.viewDir = _WorldSpaceCameraPos - worldPos;

                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                fixed3 mainTex = tex2D(_MainTex, i.mainUV).rgb;

                float2 uv1 = i.worldUV + _Time.y * (WaveSpeed.xy * 0.002);
                float2 uv2 = i.worldUV * 1.35 + _Time.y * (WaveSpeed.zw * 0.002);

                fixed3 n1 = UnpackNormal(tex2D(_BumpMap, uv1));
                fixed3 n2 = UnpackNormal(tex2D(_BumpMap, uv2));
                fixed3 bump = normalize(n1 + n2);

                float3 worldNormal = normalize(float3(bump.x * _BumpStrength, 1.0, bump.y * _BumpStrength));
                float3 viewDir = normalize(i.viewDir);

                float ndotv = saturate(dot(worldNormal, viewDir));
                float fresnel = pow(1.0 - ndotv, _FresnelPower);
                float ripple = saturate(dot(worldNormal, normalize(float3(0.4, 1.0, 0.4)))) * 0.15;

                fixed4 col = lerp(_RefrColor, _HorizonColor, fresnel);
                col.rgb = col.rgb * mainTex + _HorizonColor.rgb * ripple;
                col.a = lerp(_RefrColor.a, _HorizonColor.a, fresnel);

                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
    FallBack "Transparent/Diffuse"
}