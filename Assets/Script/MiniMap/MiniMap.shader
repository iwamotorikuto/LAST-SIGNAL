Shader "Unlit/MiniMap"
{
    Properties
    {
       [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
       _Color("Tint", Color) = (1,1,1,1)
       _FadeStart("フェード開始の半径", Range(0.0, 0.5)) = 0.3
       _FadeEnd("フェード終了の半径", Range(0.0,0.5)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "IgnoreR+Projector" = "True" "RenderType" = "Transparent" "PreviewType " = "Plane" "CanUseSpriteAtlas" = "True" }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            fixed4 _Color;
            float _FadeStart;
            float _FadeEnd;

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * i.color;

                //画像の中心(0.5,0.5)からの距離
                float dist = distance(i.uv, float2(0.5,0.5));

                //開始の半径は不透明(1),終了の半径は完全透明
                float fade = 1.0f - smoothstep(_FadeStart, _FadeEnd, dist);

                col.a *= fade;
                return col;
            }
            ENDCG
        }
    }
}
