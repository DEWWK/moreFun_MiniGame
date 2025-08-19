Shader "Unlit/GadgetSprite"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _GlowIntensity ("Glow Intensity", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue" = "Transparent" }
        LOD 100

        Pass
        {
            Blend SrcAlpha One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float2 texcoord : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float _GlowIntensity;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = v.texcoord;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col = tex2D(_MainTex, i.texcoord);
                 // 如果采样到透明，直接返回透明
                if (col.a == 0)
                {
                    return fixed4(0, 0, 0, 0);
                }

                // 有颜色的地方加上发光
                fixed3 glow = col.rgb * _GlowIntensity;
                col.rgb += glow;
                return col;
            }
            ENDCG
        }
    }
}
