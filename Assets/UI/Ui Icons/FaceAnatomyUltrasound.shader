Shader "Custom/FaceAnatomyUltrasound"
{
    Properties
    {
        _FaceTex ("Face Texture", 2D) = "white" {}
        _AnatomyTex ("Anatomy Texture", 2D) = "white" {}
        _UltraTex ("Ultrasound Texture", 2D) = "black" {}

        _RevealStrength ("Reveal Strength", Range(0,2)) = 1
        _Threshold ("Reveal Threshold", Range(0,1)) = 0.3
        _Softness ("Edge Softness", Range(0.001,0.5)) = 0.1
        _AnatomyTint ("Anatomy Tint", Color) = (0,1,0,1)
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            sampler2D _FaceTex;
            sampler2D _AnatomyTex;
            sampler2D _UltraTex;

            float _RevealStrength;
            float _Threshold;
            float _Softness;
            float4 _AnatomyTint;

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

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // Base textures
                fixed4 face = tex2D(_FaceTex, uv);
                fixed4 anatomy = tex2D(_AnatomyTex, uv);
                fixed4 ultra = tex2D(_UltraTex, uv);

                // Ultrasound intensity
                float intensity =
                    dot(ultra.rgb, float3(0.299,0.587,0.114));

                // Smooth reveal mask
                float mask = smoothstep(
                    _Threshold - _Softness,
                    _Threshold + _Softness,
                    intensity
                );

                // Tint anatomy
                anatomy.rgb *= _AnatomyTint.rgb;

                // Blend anatomy onto face
                float3 result =
                    lerp(face.rgb,
                         anatomy.rgb,
                         mask * _RevealStrength);

                return float4(result,1);
            }
            ENDCG
        }
    }
}