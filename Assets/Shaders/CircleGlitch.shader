Shader "Unlit/CircleGlitch"
{
    Properties
    {
        _GlitchMap ("Glitch Map", 2D) = "white" {}
        _Center  ("Circle Center (world XZ)", Vector) = (0, 0, 0, 0)
        _Radius ("Radius", Float) = 0
        _MaxRadius ("Max Radius", Float) = 5
        _TextureSize ("Texture Size", Vector) = (8, 16, 0, 0)
        _Seed ("Random Seed", Float) = 1
        _EmissionIntensity ("Emission", Range(0, 5)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue" = "Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _GlitchMap;
            float4 _Center;
            float _Radius;
            float _MaxRadius;
            float4 _TextureSize;
            float _Seed;

            float _EmissionIntensity;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD1;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            float rand(float2 co)
            {
                return frac(sin(dot(co.xy, float2(12.9898, 78.122))) * 43758.5453);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 gridPos = floor(i.worldPos.xz);

                float distToCenter = distance(gridPos, _Center.xz);

                if (abs(distToCenter - _Radius) > 0.5 || _Radius < 0 || _Radius >= _MaxRadius)
                    return fixed4(0, 0, 0, 0);
                float t = saturate(_Radius / _MaxRadius);
                float prob = 0.5 * (cos(t * UNITY_PI) + 1.0);

                if (rand(gridPos + _Seed) > prob)
                    return fixed4(0, 0, 0, 0);

                float tileXCnt = _TextureSize.x;
                float tileYCnt = _TextureSize.y;

                float randomX = floor(rand(gridPos + _Seed * 13.1) * tileXCnt);
                float randomY = floor(rand(gridPos + _Seed * 13.1) * tileYCnt);

                float2 insideUV = frac(i.worldPos.xz);
                float2 tileUV = insideUV / _TextureSize.xy;
                float2 glitchUV = (float2(randomX, randomY)) / _TextureSize.xy + tileUV;

                fixed4 glitchColor =  tex2D(_GlitchMap, glitchUV);
                fixed3 emission = glitchColor.rgb * _EmissionIntensity;

                return fixed4(glitchColor.rgb + emission, glitchColor.a);
            }
            ENDCG
        }
    }
}
