using UnityEngine;

namespace NP3D
{
    /// Câmara de maqueta: roda devagar à volta do bairro.
    /// Arrastar com o rato roda, a roda do rato aproxima, e as setas ou WASD deslocam o ponto de vista.
    public class CamaraOrbital : MonoBehaviour
    {
        public Vector3 alvo = new Vector3(3f, 0f, -5f);
        public float distancia = 205f;
        public float rotacao = -35f;
        public float inclinacao = 33f;
        public float velocidadeAutomatica = 2.5f;   // graus por segundo
        public Vector2 limitesDistancia = new Vector2(25f, 240f);
        public Vector2 limitesAlvo = new Vector2(45f, 40f);
        float pausa;

        void Start() { Posicionar(); }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (Input.GetMouseButton(0))
            {
                rotacao += Input.GetAxis("Mouse X") * 3f;
                inclinacao = Mathf.Clamp(inclinacao - Input.GetAxis("Mouse Y") * 2f, 10f, 80f);
                pausa = 4f;
            }
            distancia = Mathf.Clamp(distancia * (1f - Input.mouseScrollDelta.y * 0.08f), limitesDistancia.x, limitesDistancia.y);
            var passo = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
            if (passo.sqrMagnitude > 0.001f)
            {
                alvo += Quaternion.Euler(0f, rotacao, 0f) * passo * distancia * 0.4f * dt;
                alvo.x = Mathf.Clamp(alvo.x, -limitesAlvo.x, limitesAlvo.x);
                alvo.z = Mathf.Clamp(alvo.z, -limitesAlvo.y, limitesAlvo.y);
                pausa = 4f;
            }
            pausa -= dt;
            if (pausa <= 0f) rotacao += velocidadeAutomatica * dt;
            Posicionar();
        }

        public void Posicionar()
        {
            transform.rotation = Quaternion.Euler(inclinacao, rotacao, 0f);
            transform.position = alvo - transform.forward * distancia;
        }
    }
}
