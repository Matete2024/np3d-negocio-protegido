using UnityEngine;

namespace NP3D
{
    /// Uma medida de protecção que se pode comprar com o orçamento.
    [CreateAssetMenu(menuName = "NP3D/Medida")]
    public class Medida : ScriptableObject
    {
        public string titulo;
        [TextArea(2, 3)] public string descricao;
        [Tooltip("Custo fictício em kwanzas.")] public int custo;
        public FuncaoNIST funcao;
        [Tooltip("Só funciona se esta outra medida também for escolhida.")] public Medida requer;
    }
}
