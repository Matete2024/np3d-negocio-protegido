using UnityEngine;

namespace NP3D
{
    /// Percorre a Rua do Comércio numa volta automática de cerca de 30 segundos,
    /// para gravar a captura de vídeo do E2. Não usa teclado nem rato.
    public class CameraTour : MonoBehaviour
    {
        public Vector3[] pontos;           // posições da câmara
        public Vector3[] alvos;            // para onde a câmara olha em cada ponto
        public float duracao = 30f;        // segundos da volta completa
        public bool repetir = true;

        float t;

        void Update()
        {
            t += Time.deltaTime;
            if (t > duracao) { if (repetir) t = 0f; else t = duracao; }
            Posicionar(t);
        }

        /// Coloca a câmara no ponto da volta correspondente ao tempo indicado (em segundos).
        public void Posicionar(float tempo)
        {
            if (pontos == null || pontos.Length < 2 || alvos == null || alvos.Length != pontos.Length) return;
            t = tempo;

            float u = Mathf.Clamp01(t / duracao) * (pontos.Length - 1);
            int i = Mathf.Min(Mathf.FloorToInt(u), pontos.Length - 2);
            float f = Mathf.SmoothStep(0f, 1f, u - i);

            transform.position = Vector3.Lerp(pontos[i], pontos[i + 1], f);
            // Interpola os ângulos e não o alvo: assim a câmara nunca passa por cima do alvo nem mergulha para o chão.
            Vector3 a = Quaternion.LookRotation(alvos[i] - pontos[i], Vector3.up).eulerAngles;
            Vector3 b = Quaternion.LookRotation(alvos[i + 1] - pontos[i + 1], Vector3.up).eulerAngles;
            transform.rotation = Quaternion.Euler(Mathf.LerpAngle(a.x, b.x, f), Mathf.LerpAngle(a.y, b.y, f), 0f);
        }
    }
}
