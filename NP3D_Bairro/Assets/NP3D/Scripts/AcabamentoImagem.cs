using UnityEngine;

namespace NP3D
{
    /// Aplica o acabamento da imagem na câmara: sombras suaves nos cantos, tom e vinheta.
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public class AcabamentoImagem : MonoBehaviour
    {
        public Shader sombreador;
        [Range(0.2f, 4f)] public float raio = 1.8f;
        [Range(0f, 1f)] public float forca = 0.8f;
        [Range(0.5f, 2f)] public float exposicao = 1f;
        [Range(0.5f, 1.5f)] public float saturacao = 1f;
        [Range(0f, 1.5f)] public float vinheta = 0.45f;
        Material mat;
        bool rapido;

        /// Modo rápido, para computadores mais fracos: sem sombras nos cantos.
        public void DefinirRapido(bool sim)
        {
            rapido = sim;
            GetComponent<Camera>().depthTextureMode = sim ? DepthTextureMode.None : DepthTextureMode.Depth | DepthTextureMode.DepthNormals;
        }

        void OnEnable() { DefinirRapido(rapido); }
        void OnDisable() { if (mat != null) DestroyImmediate(mat); }

        void OnRenderImage(RenderTexture origem, RenderTexture destino)
        {
            if (sombreador == null || !sombreador.isSupported) { Graphics.Blit(origem, destino); return; }
            if (mat == null) mat = new Material(sombreador) { hideFlags = HideFlags.HideAndDontSave };
            var cam = GetComponent<Camera>();
            float t = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            mat.SetVector("_Campo", new Vector4(t * cam.aspect, t, 0f, 0f));
            mat.SetFloat("_Raio", raio);
            mat.SetFloat("_Forca", rapido ? 0f : forca);
            mat.SetFloat("_Exposicao", exposicao);
            mat.SetFloat("_Saturacao", saturacao);
            mat.SetFloat("_Vinheta", vinheta);

            if (rapido) { mat.SetTexture("_OclusaoTex", Texture2D.whiteTexture); Graphics.Blit(origem, destino, mat, 2); return; }

            // A oclusão é calculada a metade do tamanho para ser leve em placas gráficas integradas
            int l = origem.width / 2, a = origem.height / 2;
            var f = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.R8) ? RenderTextureFormat.R8 : RenderTextureFormat.ARGB32;
            var ao = RenderTexture.GetTemporary(l, a, 0, f, RenderTextureReadWrite.Linear);
            var suave = RenderTexture.GetTemporary(l, a, 0, f, RenderTextureReadWrite.Linear);
            Graphics.Blit(origem, ao, mat, 0);
            Graphics.Blit(ao, suave, mat, 1);
            mat.SetTexture("_OclusaoTex", suave);
            Graphics.Blit(origem, destino, mat, 2);
            RenderTexture.ReleaseTemporary(ao);
            RenderTexture.ReleaseTemporary(suave);
        }
    }
}
