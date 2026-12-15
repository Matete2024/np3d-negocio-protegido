using UnityEngine;

namespace NP3D
{
    /// As mesmas perguntas são feitas antes e depois do jogo, para comparar.
    [CreateAssetMenu(menuName = "NP3D/Questionário")]
    public class Questionario : ScriptableObject
    {
        public Pergunta[] perguntas;
    }
}
