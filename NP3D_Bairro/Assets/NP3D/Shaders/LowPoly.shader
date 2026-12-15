// Material único de todo o bairro: a cor vem dos vértices da malha
// e o canal alfa indica as faces que brilham (janelas, candeeiros, letreiros).
Shader "NP3D/LowPoly"
{
    Properties
    {
        _Brilho ("Brilho das luzes", Range(0,3)) = 1.15
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert vertex:vert fullforwardshadows
        #pragma target 3.0
        half _Brilho;
        struct Input { float4 cor; };
        void vert (inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.cor = v.color;
        }
        void surf (Input IN, inout SurfaceOutput o)
        {
            half3 c = GammaToLinearSpace(IN.cor.rgb);
            o.Albedo = c * (1 - 0.7 * IN.cor.a);
            o.Emission = c * IN.cor.a * _Brilho;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
