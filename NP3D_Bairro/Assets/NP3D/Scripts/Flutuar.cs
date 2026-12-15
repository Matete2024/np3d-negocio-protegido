using UnityEngine;

namespace NP3D
{
    /// Faz um marcador (ex.: ponto de diagnóstico) subir, descer e rodar devagar.
    public class Flutuar : MonoBehaviour
    {
        public float amplitude = 0.25f;
        public float velocidade = 2f;
        public float rotacao = 60f;
        Vector3 inicio;

        void Start() { inicio = transform.position; }

        void Update()
        {
            transform.position = inicio + Vector3.up * Mathf.Sin(Time.time * velocidade) * amplitude;
            transform.Rotate(0f, rotacao * Time.deltaTime, 0f, Space.World);
        }
    }
}
