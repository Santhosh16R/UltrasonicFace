Shader "Custom/FaceAnatomy5LayerEllipseMask"
{
    Properties
    {
        _FaceTex  ("Face Texture", 2D) = "white" {}
        _UltraTex ("Ultrasound Texture", 2D) = "black" {}
        _Softness ("Layer Softness", Range(0.001,0.5)) = 0.08

        [Header(Ellipse Mask Controls)]
        _MaskCenterX ("Mask Center X", Range(0,1)) = 0.5
        _MaskCenterY ("Mask Center Y", Range(0,1)) = 0.5
        _MaskRadiusX ("Mask Radius X", Range(0,1)) = 0.25
        _MaskRadiusY ("Mask Radius Y", Range(0,1)) = 0.25
        _MaskEdge    ("Mask Edge Softness", Range(0.001,0.3)) = 0.02

        // ---------- LAYER 1 ----------
        _L1Tex ("L1 Texture",2D)="white"{}
        _L1Color ("L1 Color",Color)=(1,0.82,0.70,1)
        _L1Threshold ("L1 Threshold",Range(0,1))=0.15
        _L1Strength ("L1 Strength",Range(0,1))=1
        [Toggle]_L1UseTex("L1 Use Texture",Float)=0

        // ---------- LAYER 2 ----------
        _L2Tex ("L2 Texture",2D)="white"{}
        _L2Color ("L2 Color",Color)=(0.85,0.25,0.10,1)
        _L2Threshold ("L2 Threshold",Range(0,1))=0.30
        _L2Strength ("L2 Strength",Range(0,1))=1
        [Toggle]_L2UseTex("L2 Use Texture",Float)=0

        // ---------- LAYER 3 ----------
        _L3Tex ("L3 Texture",2D)="white"{}
        _L3Color ("L3 Color",Color)=(1,0.88,0.20,1)
        _L3Threshold ("L3 Threshold",Range(0,1))=0.45
        _L3Strength ("L3 Strength",Range(0,1))=1
        [Toggle]_L3UseTex("L3 Use Texture",Float)=0

        // ---------- LAYER 4 ----------
        _L4Tex ("L4 Texture",2D)="white"{}
        _L4Color ("L4 Color",Color)=(0.30,0.55,0.90,1)
        _L4Threshold ("L4 Threshold",Range(0,1))=0.60
        _L4Strength ("L4 Strength",Range(0,1))=1
        [Toggle]_L4UseTex("L4 Use Texture",Float)=0

        // ---------- LAYER 5 ----------
        _L5Tex ("L5 Texture",2D)="white"{}
        _L5Color ("L5 Color",Color)=(0.92,0.92,0.85,1)
        _L5Threshold ("L5 Threshold",Range(0,1))=0.75
        _L5Strength ("L5 Strength",Range(0,1))=1
        [Toggle]_L5UseTex("L5 Use Texture",Float)=0
    }

    SubShader
    {
        Tags{ "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _FaceTex;
            sampler2D _UltraTex;
            float4 _FaceTex_ST;
            float4 _UltraTex_ST;

            sampler2D _L1Tex; float4 _L1Tex_ST;
            sampler2D _L2Tex; float4 _L2Tex_ST;
            sampler2D _L3Tex; float4 _L3Tex_ST;
            sampler2D _L4Tex; float4 _L4Tex_ST;
            sampler2D _L5Tex; float4 _L5Tex_ST;

            float4 _L1Color,_L2Color,_L3Color,_L4Color,_L5Color;
            float _L1Threshold,_L2Threshold,_L3Threshold,_L4Threshold,_L5Threshold;
            float _L1Strength,_L2Strength,_L3Strength,_L4Strength,_L5Strength;
            float _L1UseTex,_L2UseTex,_L3UseTex,_L4UseTex,_L5UseTex;

            float _Softness;

            float _MaskCenterX;
            float _MaskCenterY;
            float _MaskRadiusX;
            float _MaskRadiusY;
            float _MaskEdge;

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

            float3 blendLayer(
                float3 current,
                float2 baseUV,
                float lum,
                sampler2D layerTex,
                float4 layerST,
                float4 layerCol,
                float useTex,
                float threshold,
                float strength)
            {
                float lo = threshold - _Softness;
                float hi = threshold + _Softness;

                float mask = smoothstep(lo,hi,lum) * strength;

                float2 uv = baseUV * layerST.xy + layerST.zw;

                float3 texSample = tex2D(layerTex, uv).rgb;
                float3 layerRGB = lerp(layerCol.rgb,
                                       texSample * layerCol.rgb,
                                       useTex);

                return lerp(current, layerRGB, mask);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uvFace  = TRANSFORM_TEX(i.uv,_FaceTex);
                float2 uvUltra = TRANSFORM_TEX(i.uv,_UltraTex);

                // -------- Ellipse Mask --------
                float2 center=float2(_MaskCenterX,_MaskCenterY);
                float2 delta=i.uv-center;

                float2 scaled;
                scaled.x = delta.x / _MaskRadiusX;
                scaled.y = delta.y / _MaskRadiusY;

                float dist = length(scaled);

                float mask = 1.0 - smoothstep(
                    1.0 - _MaskEdge,
                    1.0 + _MaskEdge,
                    dist);

                // -------- Base Textures --------
                fixed4 face  = tex2D(_FaceTex,uvFace);
                fixed4 ultra = tex2D(_UltraTex,uvUltra);

                float lum = dot(ultra.rgb,float3(0.299,0.587,0.114));

                float3 anatomy = face.rgb;

                anatomy=blendLayer(anatomy,i.uv,lum,_L1Tex,_L1Tex_ST,_L1Color,_L1UseTex,_L1Threshold,_L1Strength);
                anatomy=blendLayer(anatomy,i.uv,lum,_L2Tex,_L2Tex_ST,_L2Color,_L2UseTex,_L2Threshold,_L2Strength);
                anatomy=blendLayer(anatomy,i.uv,lum,_L3Tex,_L3Tex_ST,_L3Color,_L3UseTex,_L3Threshold,_L3Strength);
                anatomy=blendLayer(anatomy,i.uv,lum,_L4Tex,_L4Tex_ST,_L4Color,_L4UseTex,_L4Threshold,_L4Strength);
                anatomy=blendLayer(anatomy,i.uv,lum,_L5Tex,_L5Tex_ST,_L5Color,_L5UseTex,_L5Threshold,_L5Strength);

                float3 finalRGB = lerp(face.rgb, anatomy, mask);

                return fixed4(finalRGB,1);
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}