Shader "Unlit/GlitchyFlash"
{
    Properties
    {
        _CellSize ("Cell Size", Float) = 0.1
        _ColorCount ("Color Count", Int) = 4
        _Color0 ("Color0", Color) = (1,0,0,1)
        _Color1 ("Color1", Color) = (0,1,0,1)
        _Color2 ("Color2", Color) = (0,0,1,1)
        _Color3 ("Color3", Color) = (1,1,0,1)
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
            #include "UnityCG.cginc"

            float _CellSize;
            int _ColorCount;
            fixed4 _Color0, _Color1, _Color2, _Color3;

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

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 345.45));
                p += dot(p, p + 34.345);
                return frac(p.x * p.y);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 cell = floor(i.uv / _CellSize);

                float rnd = hash21(cell);

                int idx = (int)floor(rnd * _ColorCount);

                fixed4 c;
                if (idx == 0) c = _Color0;
                else if (idx == 1) c = _Color1;
                else if (idx == 2) c = _Color2;
                else c = _Color3;

                return c;
            }
            
            ENDCG
        }
    }
}
