using UnityEngine;

namespace NP3D
{
    /// Um acontecimento do dia de imprevistos, com os danos que causa se não houver protecção.
    [CreateAssetMenu(menuName = "NP3D/Imprevisto")]
    public class Imprevisto : ScriptableObject
    {
        public string titulo;
        [TextArea(2, 4)] public string descricao;
        [Range(0, 60)] public int danoDados;
        [Range(0, 60)] public int danoActividade;
        [Range(0, 60)] public int danoConfianca;
        public Proteccao[] proteccoes;
        public Opcao[] opcoes;
        [TextArea(2, 3)] public string aprender;
    }
}
