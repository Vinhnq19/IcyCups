// Draws the grain grid in one quad. The texture is data: flavour in the high four bits, shade in the low four.
Shader "IcyCups/ShavedIce"
{
    Properties
    {
        [PerRendererData] _MainTex ("Grains", 2D) = "black" {}
        _ShadeDepth ("Shade depth", Range(0, 0.5)) = 0.12
        _SlopeLight ("Slope light", Range(0, 1)) = 0.35
        _SlopeShadow ("Slope shadow", Range(0, 1)) = 0.35
        _Sparkle ("Sparkle", Range(0, 1)) = 0.6
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            sampler2D_float _MainTex;
            float4 _MainTex_TexelSize;
            float4 _FlavourColors[10];
            float _ShadeDepth, _SlopeLight, _SlopeShadow, _Sparkle;

            struct Attributes { float4 position : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 position : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.position);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            // 1 where that neighbour is empty. Beyond the picture the texture repeats its edge, so a wall casts nothing.
            float IsEmpty(float2 uv, float x, float y)
            {
                return tex2D(_MainTex, uv + float2(x, y) * _MainTex_TexelSize.xy).r * 255.0 < 15.5;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                uint packed = (uint)(tex2D(_MainTex, input.uv).r * 255.0 + 0.5);
                uint flavour = packed >> 4, grain = packed & 15;
                float shade = grain / 15.0;
                clip((float)flavour - 0.5);
                float3 color = _FlavourColors[min(flavour, 9)].rgb * (1.0 - _ShadeDepth * shade);

                // Light falls from the top left: a slope facing it is lit, one facing away is in shadow.
                // Looking one row down skips the bumps of a single grain, which would speckle a flat top.
                float shadowed = max(IsEmpty(input.uv, 2, -1), 0.5 * IsEmpty(input.uv, 3, -1));
                float lit = max(IsEmpty(input.uv, -2, -1), 0.7 * IsEmpty(input.uv, 0, 1) * (1.0 - shadowed));
                shadowed *= 1.0 - lit;
                color = lerp(color, 1, lit * _SlopeLight) * (1.0 - shadowed * _SlopeShadow);

                // Only the palest grains glint, each at its own moment; a falling grain changes its moment as it moves.
                float2 cell = floor(input.uv * _MainTex_TexelSize.zw);
                float moment = frac(sin(dot(cell, float2(127.1, 311.7))) * 43758.5453);
                float glint = pow(0.5 + 0.5 * sin(_Time.y * 2.4 + moment * 6.2832), 24.0);
                color = lerp(color, 1, (grain == 0) * glint * _Sparkle);
                return half4(color, 1) * input.color;
            }
            ENDHLSL
        }
    }
}
