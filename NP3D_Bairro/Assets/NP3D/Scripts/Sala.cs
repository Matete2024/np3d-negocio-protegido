using UnityEngine;

namespace NP3D
{
    /// O interior de um negócio. Só fica activo quando o jogador lá está.
    public class Sala : MonoBehaviour
    {
        [Tooltip("Pela ordem de ObjectoSala.")] public Transform[] objectos;
        [Tooltip("Ponto por cima de cada objecto, onde aparece o botão.")] public Transform[] ancoras;
        public Transform pessoa;

        public Transform Ancora(ObjectoSala o) { return ancoras[(int)o]; }
    }
}
