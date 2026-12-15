using UnityEngine;

namespace NP3D
{
    /// Câmara do jogo, com três modos: maqueta (menu), seguir (rua) e sala (interior).
    public class CamaraJogo : MonoBehaviour
    {
        public enum Modo { Maqueta, Seguir, Sala }

        public Modo modo = Modo.Maqueta;
        public Transform seguir;
        public Vector3 alvo = new Vector3(3f, 0f, -5f);
        public float distancia = 205f, rotacao = -35f, inclinacao = 34f;
        /// Falso quando o rato está por cima da interface.
        [System.NonSerialized] public bool podeArrastar = true;
        /// Espaço ocupado pela interface à direita (0 a 1), ou à esquerda se for negativo.
        [System.NonSerialized] public float margemDireita;

        /// Diz se um ponto do ecrã está por cima da interface.
        public System.Func<Vector2, bool> sobreInterface;
        readonly System.Collections.Generic.List<int> dedos = new System.Collections.Generic.List<int>();
        float afastamento;

        Vector3 alvoActual;
        float dist, rot, incl, zoom = 1f;

        void Start() { Saltar(); }

        public void VerMaqueta() { modo = Modo.Maqueta; alvo = new Vector3(3f, 0f, -5f); distancia = 215f; rotacao = -35f; inclinacao = 34f; margemDireita = -0.3f; Sombras(320f, true); Saltar(); }
        public void VerRua(Transform quem) { modo = Modo.Seguir; seguir = quem; distancia = 36f; rotacao = -16f; inclinacao = 47f; zoom = 1f; margemDireita = 0f; alvo = quem.position + Vector3.up; Sombras(75f, false); Saltar(); }
        public void VerSala(Vector3 centro) { modo = Modo.Sala; alvo = centro + new Vector3(0f, 1.1f, 0.4f); distancia = 25f; rotacao = -32f; inclinacao = 30f; Sombras(60f, false); Saltar(); }

        /// No menu vê-se o bairro todo e as sombras têm mais detalhe. Perto do chão chega um mapa mais pequeno.
        public void AcertarSombras() { Sombras(modo == Modo.Maqueta ? 320f : modo == Modo.Seguir ? 75f : 60f, modo == Modo.Maqueta); }

        static void Sombras(float distancia, bool detalhe)
        {
            QualitySettings.shadowDistance = distancia;
            QualitySettings.shadowCascades = detalhe ? 2 : 1;
            QualitySettings.shadowResolution = detalhe ? ShadowResolution.VeryHigh : Progresso.ImagemRapida ? ShadowResolution.Medium : ShadowResolution.High;
            QualitySettings.shadows = Progresso.ImagemRapida ? ShadowQuality.HardOnly : ShadowQuality.All;
        }

        public void Saltar()
        {
            alvoActual = alvo; dist = distancia; rot = rotacao; incl = inclinacao;
            Aplicar();
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (modo == Modo.Maqueta) rotacao += 2.5f * dt;
            if (modo == Modo.Seguir && seguir != null)
            {
                alvo = seguir.position + Vector3.up;
                if (Application.isMobilePlatform) Toques();
                else if (podeArrastar)
                {
                    if (Input.GetMouseButton(0) || Input.GetMouseButton(1))
                    {
                        rotacao += Input.GetAxis("Mouse X") * 3f;
                        inclinacao = Mathf.Clamp(inclinacao - Input.GetAxis("Mouse Y") * 2f, 25f, 70f);
                    }
                    zoom = Mathf.Clamp(zoom * (1f - Input.mouseScrollDelta.y * 0.08f), 0.55f, 2f);
                }
                if (Input.GetKey(KeyCode.Q)) rotacao += 90f * dt;
                if (Input.GetKey(KeyCode.R)) rotacao -= 90f * dt;
            }
            float k = 1f - Mathf.Exp(-9f * dt);
            alvoActual = Vector3.Lerp(alvoActual, alvo, k);
            dist = Mathf.Lerp(dist, distancia * (modo == Modo.Seguir ? zoom : 1f), k);
            rot = Mathf.LerpAngle(rot, rotacao, k);
            incl = Mathf.Lerp(incl, inclinacao, k);
            Aplicar();
        }

        /// Um dedo roda a vista e dois aproximam. Os dedos que começam na interface (ex.: na alavanca) não contam.
        void Toques()
        {
            Vector2 a = Vector2.zero, b = Vector2.zero, mexeu = Vector2.zero;
            int n = 0;
            for (int i = 0; i < Input.touchCount; i++)
            {
                var t = Input.GetTouch(i);
                if (t.phase == TouchPhase.Began && podeArrastar && (sobreInterface == null || !sobreInterface(t.position))) dedos.Add(t.fingerId);
                if (!dedos.Contains(t.fingerId)) continue;
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) { dedos.Remove(t.fingerId); continue; }
                if (n == 0) { a = t.position; mexeu = t.deltaPosition; } else if (n == 1) b = t.position;
                n++;
            }
            if (Input.touchCount == 0) dedos.Clear();
            if (!podeArrastar) n = 0;
            if (n == 1)
            {
                rotacao += mexeu.x / Screen.height * 160f;
                inclinacao = Mathf.Clamp(inclinacao - mexeu.y / Screen.height * 90f, 25f, 70f);
            }
            float d = n == 2 ? Vector2.Distance(a, b) : 0f;
            if (d > 1f && afastamento > 1f) zoom = Mathf.Clamp(zoom * afastamento / d, 0.55f, 2f);
            afastamento = d;
        }

        void Aplicar()
        {
            transform.rotation = Quaternion.Euler(incl, rot, 0f);
            transform.position = alvoActual - transform.forward * dist;
            // Desvia a imagem para o lado que a interface deixa livre (valores negativos: painel à esquerda)
            var cam = GetComponent<Camera>();
            float largura = 2f * dist * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * cam.aspect;
            transform.position += transform.right * largura * margemDireita * 0.5f;
        }
    }
}
