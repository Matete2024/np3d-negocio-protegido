using UnityEngine;

namespace NP3D
{
    /// Percorre um caminho fechado, sempre à mesma velocidade. Serve para carros e para peões.
    public class CarroAutomatico : MonoBehaviour
    {
        public Vector3[] percurso;
        public float velocidade = 6f;       // metros por segundo
        public float distanciaInicial;
        public float comprimento = 2.8f;
        public bool paraPeloJogador = true;

        /// Quando um carro pára, param todos. Assim nunca se encostam uns aos outros.
        static int quadroParado = -10;
        static Transform jogador;
        float d, v;

        public static void DefinirJogador(Transform t) { jogador = t; }

        void Start() { d = distanciaInicial; v = velocidade; }

        void Update()
        {
            if (paraPeloJogador && jogador != null)
            {
                Vector3 l = transform.InverseTransformPoint(jogador.position);
                if (Mathf.Abs(l.x) < 1.6f && l.z > -1f && l.z < 8f) quadroParado = Time.frameCount;
            }
            bool parar = paraPeloJogador && Time.frameCount - quadroParado < 3;
            v = Mathf.MoveTowards(v, parar ? 0f : velocidade, Time.deltaTime * (parar ? 18f : 5f));
            d += v * Time.deltaTime;
            Colocar(d);
        }

        /// Coloca o objecto a uma certa distância (em metros) do início do percurso.
        public void Colocar(float metros)
        {
            if (percurso == null || percurso.Length < 2) return;
            Vector3 frente = Ponto(metros + comprimento / 2f), tras = Ponto(metros - comprimento / 2f);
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
