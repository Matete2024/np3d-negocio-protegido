// Acabamento da imagem: sombras suaves nos cantos (oclusão ambiente), tom e vinheta.
Shader "Hidden/NP3D/Acabamento"
{
    Properties { _MainTex ("Imagem", 2D) = "white" {} }
    CGINCLUDE
    #include "UnityCG.cginc"
    sampler2D _MainTex; float4 _MainTex_TexelSize;
    sampler2D_float _CameraDepthTexture;
    sampler2D _CameraDepthNormalsTexture;
    sampler2D _OclusaoTex; float4 _OclusaoTex_TexelSize;
    float4 _Campo;      // xy = tangente de meio campo de visão
    float _Raio, _Forca, _Saturacao, _Vinheta, _Exposicao;

    struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float2 uvD : TEXCOORD1; };
    v2f vert (appdata_img v)
    {
        v2f o;
        o.pos = UnityObjectToClipPos(v.vertex);
        o.uv = v.texcoord; o.uvD = v.texcoord;
        #if UNITY_UV_STARTS_AT_TOP
        if (_MainTex_TexelSize.y < 0) o.uvD.y = 1 - o.uvD.y;
        #endif
        return o;
    }
    float Prof (float2 uv) { return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_LOD(_CameraDepthTexture, float4(uv,0,0))); }
    float3 Pos (float2 uv, float d) { return float3((uv * 2 - 1) * _Campo.xy * d, -d); }

    float4 fragAO (v2f i) : SV_Target
    {
        float d = Prof(i.uvD);
        if (d > _ProjectionParams.z * 0.95) return 1;
        float3 p = Pos(i.uvD, d);
        float3 n; float dn;
        DecodeDepthNormal(tex2D(_CameraDepthNormalsTexture, i.uvD), dn, n);
        n = normalize(n);
        p += n * (0.02 + d * 0.0006);
        float ruido = frac(52.9829189 * frac(dot(floor(i.pos.xy), float2(0.06711056, 0.00583715))));
        float soma = 0;
        const int N = 10;
        [unroll] for (int k = 0; k < N; k++)
        {
            float u = (k + 0.5) / N;
            float fi = (k * 2.399963) + ruido * 6.2831853;
            float z = 1 - 2 * u;
            float3 dir = float3(cos(fi) * sqrt(1 - z * z), sin(fi) * sqrt(1 - z * z), z);
            dir = normalize(dir + n * 1.001);
            float3 s = p + dir * _Raio * lerp(0.12, 1, frac(k * 0.618 + ruido));
            float2 uv = (s.xy / (-s.z * _Campo.xy)) * 0.5 + 0.5;
            float ds = Prof(uv);
            float dif = -s.z - ds;
            soma += step(0.01 + d * 0.0004, dif) * smoothstep(0, 1, _Raio * 1.5 / max(dif, 1e-3) - 0.4);
        }
        return 1 - saturate(soma / N);
    }

    float4 fragDesfoque (v2f i) : SV_Target
    {
        float d0 = Prof(i.uvD), soma = 0, peso = 0;
        [unroll] for (int x = -2; x <= 2; x++)
        [unroll] for (int y = -2; y <= 2; y++)
        {
            float2 o = float2(x, y) * abs(_MainTex_TexelSize.xy);
            float w = saturate(1.05 - abs(Prof(i.uvD + o) - d0) * 1.5);
            soma += tex2Dlod(_MainTex, float4(i.uv + o, 0, 0)).r * w; peso += w;
        }
        return soma / max(peso, 1e-3);
    }

    // Curva suave: mantém os tons pastel e só comprime as zonas muito claras
    float3 Tom (float3 x) { return saturate(x * (1 + x * 0.35) / (0.92 + x * 0.48)); }

    float4 fragFinal (v2f i) : SV_Target
    {
        float3 c = tex2D(_MainTex, i.uv).rgb;
        float ao = tex2D(_OclusaoTex, i.uvD).r;
        // A sombra dos cantos puxa para o azul, como nas maquetas, em vez de preto
        c *= lerp(float3(1,1,1), lerp(float3(0.30, 0.29, 0.42), float3(1,1,1), ao), _Forca);
        c = Tom(c * _Exposicao);
        float l = dot(c, float3(0.2126, 0.7152, 0.0722));
        c = lerp(l.xxx, c, _Saturacao);
        float2 q = i.uv - 0.5;
        c *= 1 - dot(q, q) * _Vinheta;
        return float4(max(c, 0), 1);
    }
    ENDCG
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragAO
            #pragma target 3.0
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragDesfoque
            #pragma target 3.0
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragFinal
            #pragma target 3.0
            ENDCG }
    }
}
