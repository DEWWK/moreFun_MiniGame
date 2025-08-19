Shader "Unlit/Grid"
{
    Properties
    {
        _GridSize ("Grid Size", Float) = 10
        _LineWidth ("Line Width", Range(0, 0.5)) = 0.05
        _LineColor ("Line Color", Color) = (1,1,1,1)
        _BackgroundColor ("Background Color", Color) = (0,0,0,1)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            float _GridSize;
            float _LineWidth;
            float4 _LineColor;
            float4 _BackgroundColor;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv * _GridSize; // 缩放 UV 控制网格大小
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
               return fixed4(i.uv.x, 0,i.uv.y, 1);
            }
            ENDCG
        }
    }
}
