Shader "Custom/FaceAnatomyMask_UI"
{
    Properties
    {
        // ---------- TEXTURES ----------
        _FaceTex ("Face Texture", 2D) = "white" {}
        _AnatomyTex ("Anatomy Texture", 2D) = "white" {}

        // ---------- FACE TRANSFORM ----------
        _FaceOffsetX ("Face Offset X", Float) = 0
        _FaceOffsetY ("Face Offset Y", Float) = 0
        _FaceScaleX ("Face Scale X", Float) = 1
        _FaceScaleY ("Face Scale Y", Float) = 1

        // ---------- ANATOMY TRANSFORM ----------
        _AnatomyOffsetX ("Anatomy Offset X", Float) = 0
        _AnatomyOffsetY ("Anatomy Offset Y", Float) = 0
        _AnatomyScaleX ("Anatomy Scale X", Float) = 1
        _AnatomyScaleY ("Anatomy Scale Y", Float) = 1

        // ---------- APPEARANCE ----------
        _AnatomyOpacity ("Anatomy Opacity", Range(0,1)) = 0.6
        _AnatomyColor ("Anatomy Tint", Color) = (0,1,0,1)

        // ---------- MASK ----------
        _MaskPosX ("Mask Position X", Range(0,1)) = 0.5
        _MaskPosY ("Mask Position Y", Range(0,1)) = 0.5
        _MaskScaleX ("Mask Scale X", Range(0.01,2)) = 0.3
        _MaskScaleY ("Mask Scale Y", Range(0.01,2)) = 0.3
        _EdgeSoftness ("Edge Softness", Range(0.001,0.5)) = 0.05

        // ---------- UNITY UI MASK SUPPORT ----------
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "CanUseSpriteAtlas"="True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        // ===== UI MASK SUPPORT =====
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _FaceTex;
            sampler2D _AnatomyTex;

            float _FaceOffsetX;
            float _FaceOffsetY;
            float _FaceScaleX;
            float _FaceScaleY;

            float _AnatomyOffsetX;
            float _AnatomyOffsetY;
            float _AnatomyScaleX;
            float _AnatomyScaleY;

            float _AnatomyOpacity;
            float4 _AnatomyColor;

            float _MaskPosX;
            float _MaskPosY;
            float _MaskScaleX;
            float _MaskScaleY;
            float _EdgeSoftness;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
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

                // ----- FACE UV -----
                float2 faceUV =
                    uv * float2(_FaceScaleX,_FaceScaleY) +
                    float2(_FaceOffsetX,_FaceOffsetY);

                // ----- ANATOMY UV -----
                float2 anatomyUV =
                    uv * float2(_AnatomyScaleX,_AnatomyScaleY) +
                    float2(_AnatomyOffsetX,_AnatomyOffsetY);

                fixed4 face = tex2D(_FaceTex, faceUV);
                fixed4 anatomy = tex2D(_AnatomyTex, anatomyUV);

                // Tint anatomy
                anatomy.rgb *= _AnatomyColor.rgb;

                // ----- MASK -----
                float2 maskUV =
                    (uv - float2(_MaskPosX,_MaskPosY)) /
                    float2(_MaskScaleX,_MaskScaleY);

                float dist = length(maskUV);

                float mask =
                    smoothstep(
                        1.0,
                        1.0 - _EdgeSoftness,
                        dist);
                // ⭐ THIS LINE WAS MISSING
                float reveal = mask * _AnatomyOpacity;
                // ----- BLEND -----
                float3 finalColor =
                    lerp(face.rgb, anatomy.rgb, reveal);

                float finalAlpha =
                    lerp(face.a, anatomy.a, reveal);

                return float4(finalColor, finalAlpha);
            }
            ENDCG
        }
    }
}