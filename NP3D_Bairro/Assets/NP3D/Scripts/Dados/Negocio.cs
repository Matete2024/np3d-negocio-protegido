using UnityEngine;

namespace NP3D
{
    /// Um negócio fictício da Rua do Comércio: conversa, diagnóstico, orçamento e dia de imprevistos.
    [CreateAssetMenu(menuName = "NP3D/Negócio")]
    public class Negocio : ScriptableObject
    {
        public string nome;
        public string pessoa;
        public string papel;
        [TextArea(2, 4)] public string[] conversa;
        [TextArea(1, 3)] public string depende;
        [Tooltip("Orçamento fictício em kwanzas.")] public int orcamento;
        public Ponto[] pontos;
        public Ocorrencia[] dia;
    }
}
