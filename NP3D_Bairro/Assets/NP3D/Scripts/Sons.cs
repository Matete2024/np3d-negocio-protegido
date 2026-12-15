using UnityEngine;

namespace NP3D
{
    /// Sons curtos feitos por código, para não depender de ficheiros de terceiros.
    [RequireComponent(typeof(AudioSource))]
    public class Sons : MonoBehaviour
    {
        AudioSource fonte;
        AudioClip clique, certo, rever, alerta, fim;

        void Awake()
        {
            fonte = GetComponent<AudioSource>();
            clique = Criar("clique", 0.06f, 660f);
            certo = Criar("certo", 0.13f, 523f, 784f);
            rever = Criar("rever", 0.16f, 392f, 330f);
            alerta = Criar("alerta", 0.14f, 587f, 587f, 784f);
            fim = Criar("fim", 0.15f, 523f, 659f, 784f, 1047f);
            AudioListener.volume = Progresso.Som ? 1f : 0f;
        }

        static AudioClip Criar(string nome, float duracao, params float[] notas)
        {
            const int f = 22050;
            int porNota = Mathf.RoundToInt(duracao * f), cauda = f / 8;
            var d = new float[porNota * notas.Length + cauda];
            for (int n = 0; n < notas.Length; n++)
                for (int i = 0; i < porNota + cauda; i++)
                {
                    float t = i / (float)f, env = Mathf.Min(1f, t * 200f) * Mathf.Exp(-t * 14f);
                    int k = n * porNota + i;
                    if (k < d.Length) d[k] += (Mathf.Sin(2f * Mathf.PI * notas[n] * t) + 0.25f * Mathf.Sin(4f * Mathf.PI * notas[n] * t)) * env * 0.22f;
                }
            var c = AudioClip.Create(nome, d.Length, 1, f, false);
            c.SetData(d, 0);
            return c;
        }

        public void Clique() { fonte.PlayOneShot(clique, 0.5f); }
        public void Certo() { fonte.PlayOneShot(certo); }
        public void Rever() { fonte.PlayOneShot(rever); }
        public void Alerta() { fonte.PlayOneShot(alerta); }
        public void Fim() { fonte.PlayOneShot(fim); }
    }
}
