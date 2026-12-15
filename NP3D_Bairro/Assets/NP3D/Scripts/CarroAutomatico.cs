using UnityEngine;

namespace NP3D
{
    /// Faz um carro dar voltas a um percurso fechado, sempre à mesma velocidade.
    public class CarroAutomatico : MonoBehaviour
    {
        public Vector3[] percurso;
        public float velocidade = 6f;       // metros por segundo
        public float distanciaInicial;
        float d;

        void Start() { d = distanciaInicial; }
        void Update() { d += velocidade * Time.deltaTime; Colocar(d); }

        /// Coloca o carro a uma certa distância (em metros) do início do percurso.
        public void Colocar(float metros)
        {
            if (percurso == null || percurso.Length < 2) return;
            Vector3 frente = Ponto(metros + 1.4f), tras = Ponto(metros - 1.4f);
            transform.localPosition = (frente + tras) / 2f;
            if ((frente - tras).sqrMagnitude > 0.001f) transform.localRotation = Quaternion.LookRotation(frente - tras, Vector3.up);
        }

        Vector3 Ponto(float metros)
        {
            float total = 0f;
            for (int i = 0; i < percurso.Length; i++) total += Vector3.Distance(percurso[i], percurso[(i + 1) % percurso.Length]);
            metros = Mathf.Repeat(metros, total);
            for (int i = 0; i < percurso.Length; i++)
            {
                Vector3 a = percurso[i], b = percurso[(i + 1) % percurso.Length];
                float c = Vector3.Distance(a, b);
                if (metros <= c && c > 0f) return Vector3.Lerp(a, b, metros / c);
                metros -= c;
            }
            return percurso[0];
        }
    }
}
