using UnityEngine;

namespace NP3D
{
    /// Torna o edifício meio transparente quando fica entre a câmara e o jogador.
    [RequireComponent(typeof(BoxCollider))]
    public class EsbaterEdificio : MonoBehaviour
    {
        static readonly int Id = Shader.PropertyToID("_Opacidade");
        public Material materialEsbatido;
        Material materialNormal;
        MaterialPropertyBlock bloco;
        MeshRenderer desenho, letreiro;
        BoxCollider caixa;
        float opacidade = 1f;
        CamaraJogo camara;

        void Start()
        {
            bloco = new MaterialPropertyBlock();
            desenho = GetComponent<MeshRenderer>();
            materialNormal = desenho.sharedMaterial;
            if (transform.childCount > 0) letreiro = transform.GetChild(0).GetComponent<MeshRenderer>();
            caixa = GetComponent<BoxCollider>();
            camara = FindFirstObjectByType<CamaraJogo>();
        }

        void Update()
        {
            float alvo = 1f;
            if (camara != null && camara.modo == CamaraJogo.Modo.Seguir && camara.seguir != null)
            {
                // Cinco raios: para o jogador e para o chão à volta dele
                Vector3 a = camara.transform.position, lado = camara.transform.right * 7f, frente = Vector3.Cross(camara.transform.right, Vector3.up) * 4f;
                for (int i = 0; i < 5 && alvo > 0.9f; i++)
                {
                    Vector3 b = camara.seguir.position + Vector3.up + (i == 1 ? lado : i == 2 ? -lado : i == 3 ? frente : i == 4 ? -frente : Vector3.zero);
                    RaycastHit toque;
                    if (caixa.Raycast(new Ray(a, b - a), out toque, Vector3.Distance(a, b))) alvo = 0.2f;
                }
            }
            if (Mathf.Approximately(alvo, opacidade)) return;
            opacidade = Mathf.MoveTowards(opacidade, alvo, Time.deltaTime * 4f);
            desenho.sharedMaterial = opacidade > 0.99f ? materialNormal : materialEsbatido;
            bloco.SetFloat(Id, opacidade);
            desenho.SetPropertyBlock(bloco);
            if (letreiro != null) letreiro.enabled = opacidade > 0.6f;
        }
    }
}
