Shader "Unlit/Glitch"
{
    Properties
    {
        _GlitchMap ("Glitch Map", 2D) = "white" {}
        _MaxLine ("Max Line", Float) = 6
        // 一块格子的大小
//        _GridSize ("Grid Size", Float) = 1
        // 一个采样图的大小
//        _TileSize ("Tile Size", Vector) = (1, 1, 0, 0)
        _TextureSize ("Texture Size", Vector) = (8, 16, 0, 0)
        _Seed ("Random Seed", Float) = 1
//        _EmissionColor ("Emission Color", Color) = (1, 1, 1, 1)
        _EmissionIntensity ("Emission", Range(0, 5)) = 0.5
        _Frequency ("Time Frequency", Range(1, 10.0)) = 5.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue" = "Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _GlitchMap;
            float _MaxLine;
            // float _GridSize;
            // float4 _TileSize;
            float4 _TextureSize;
            float _Seed;

            // float4 _EmissionColor;
            float _EmissionIntensity;
            float _Frequency;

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

            // 将顶点变换到裁剪空间
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            // 根据输入坐标生成一个0~1的伪随机数
            float rand(float2 co)
            {
                return frac(sin(dot(co.xy, float2(12.9898, 78.122))) * 43758.5453);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 在第几个格子
                float2 gridPos = floor(i.worldPos.xz);

                float yDiff = gridPos.y - _MaxLine;

                fixed4 baseColor = (yDiff <= 0) ? fixed4(0, 0, 0, 1) : fixed4(0, 0, 0, 0);

                // 衰减概率
                float dist = abs(yDiff);
                if (dist > 7) return baseColor;
                float t = saturate(dist / 7.0);
                float prob = 0.5 * (cos(t * UNITY_PI) + 1.0);

                float timeSeed = _Seed + sin(floor(_Time.y * _Frequency));
                // 决定是否采样
                if (rand(gridPos + timeSeed) > prob)
                    return baseColor;

                // 纹理的X和Y方向上有多少个格子
                float tileXCnt = _TextureSize.x ;
                float tileYCnt = _TextureSize.y ;

                // 返回一个[0, tileXCnt)的小数
                float randomX = floor(rand(gridPos + timeSeed * 13.1) * tileXCnt);
                float randomY = floor(rand(gridPos + timeSeed * 91.7) * tileYCnt);

                // 格子内部坐标（0~1）
                float2 insideUV = frac(i.worldPos.xz);
                if (insideUV.x < 0.05 || insideUV.y < 0.05 || insideUV.x > 0.95 || insideUV.y > 0.95)
                    return fixed4(0, 0, 0, 1);
                float2 tileUV = insideUV / _TextureSize.xy;

                float2 glitchUV = (float2(randomX, randomY)) / _TextureSize.xy + tileUV;

                fixed4 glitchColor = tex2D(_GlitchMap, glitchUV);

                fixed3 emission = glitchColor.rgb * _EmissionIntensity;
                
                // return fixed4(glitchUV.x, glitchUV.y, 0.0, 1.0);
                // return glitchColor;

                return fixed4(glitchColor.rgb + emission, glitchColor.a);
            }
            ENDCG
        }
    }
}
