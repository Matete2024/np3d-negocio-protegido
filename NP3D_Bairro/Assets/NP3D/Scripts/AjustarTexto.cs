using UnityEngine;

namespace NP3D
{
    /// Mantém a textura da fonte actualizada no material do texto 3D
    /// (o Unity pode recriar a textura da fonte durante o jogo).
    [ExecuteAlways]
    [RequireComponent(typeof(TextMesh))]
    public class AjustarTexto : MonoBehaviour
    {
        void OnEnable() { Font.textureRebuilt += AoReconstruir; Aplicar(); }
        void OnDisable() { Font.textureRebuilt -= AoReconstruir; }
        void AoReconstruir(Font f) { Aplicar(); }

        void Aplicar()
        {
            var tm = GetComponent<TextMesh>();
            var r = GetComponent<MeshRenderer>();
            if (tm != null && tm.font != null && r != null && r.sharedMaterial != null)
                r.sharedMaterial.mainTexture = tm.font.material.mainTexture;
        }
    }
}
