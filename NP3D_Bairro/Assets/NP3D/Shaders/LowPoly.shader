// Material único de todo o bairro: a cor vem dos vértices da malha
// e o canal alfa indica as faces que brilham (janelas, candeeiros, letreiros).
Shader "NP3D/LowPoly"
{
    Properties
    {
        _Brilho ("Brilho das luzes", Range(0,3)) = 1.15
        [Toggle(_ESBATIDO)] _Esbatido ("Pode ficar transparente", Float) = 0
        _Opacidade ("Opacidade (padrão de pontos)", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert vertex:vert addshadow noforwardadd nolightmap nodynlightmap nodirlightmap noshadowmask
        #pragma shader_feature_local _ESBATIDO
        #pragma target 3.0
        half _Brilho;
        float _Opacidade;
        struct Input
        {
            float4 cor;
            #ifdef _ESBATIDO
            float4 screenPos;
            #endif
        };
        void vert (inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.cor = v.color;
        }
        void surf (Input IN, inout SurfaceOutput o)
        {
            // Só o material "LowPolyEsbatido" usa isto: descartar pontos é caro em placas integradas
            #ifdef _ESBATIDO
            {
                // Padrão de Bayer 4x4: deixa ver através do edifício sem precisar de transparência real
                static const float4x4 bayer = { 0,8,2,10, 12,4,14,6, 3,11,1,9, 15,7,13,5 };
                uint2 p = (uint2)(IN.screenPos.xy / max(IN.screenPos.w, 1e-4) * _ScreenParams.xy) % 4;
                clip(_Opacidade - (bayer[p.x][p.y] + 0.5) / 16.0);
            }
            #endif
            half3 c = GammaToLinearSpace(IN.cor.rgb);
            o.Albedo = c * (1 - 0.7 * IN.cor.a);
            o.Emission = c * IN.cor.a * _Brilho;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
