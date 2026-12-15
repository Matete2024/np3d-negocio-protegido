using UnityEngine;

namespace NP3D
{
    /// O consultor de bairro: anda com WASD ou setas, em relação à câmara.
    [RequireComponent(typeof(CharacterController))]
    public class Jogador : MonoBehaviour
    {
        public float velocidade = 5.5f;
        public Vector2 limites = new Vector2(52f, 46f);
        public bool activo;
        /// Permite conduzir a personagem por código (usado no teste automático).
        [System.NonSerialized] public Vector2 comando;
        [System.NonSerialized] public bool teclado = true;
        /// Alavanca no ecrã, usada nos telefones.
        [System.NonSerialized] public Vector2 alavanca;

        CharacterController corpo;
        float queda;

        void Awake() { corpo = GetComponent<CharacterController>(); }

        void Update()
        {
            Vector2 e = Vector2.zero;
            if (activo) e = teclado ? new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")) : comando;
            bool correr = teclado && Input.GetKey(KeyCode.LeftShift);
            if (activo && alavanca != Vector2.zero) { e = alavanca; correr = alavanca.magnitude > 0.95f; }
            Vector3 d = Vector3.zero;
            if (e.sqrMagnitude > 0.01f && Camera.main != null)
            {
                d = Quaternion.Euler(0f, Camera.main.transform.eulerAngles.y, 0f) * new Vector3(e.x, 0f, e.y);
                d = Vector3.ClampMagnitude(d, 1f);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(d), 600f * Time.deltaTime);
            }
            queda = corpo.isGrounded ? -1f : queda - 18f * Time.deltaTime;
            float v = activo && correr ? velocidade * 1.7f : velocidade;
            corpo.Move((d * v + Vector3.up * queda) * Time.deltaTime);

            Vector3 p = transform.position;
            if (Mathf.Abs(p.x) > limites.x || Mathf.Abs(p.z) > limites.y || p.y < -3f)
                IrPara(new Vector3(Mathf.Clamp(p.x, -limites.x, limites.x), Mathf.Max(p.y, 0.3f), Mathf.Clamp(p.z, -limites.y, limites.y)), transform.eulerAngles.y);
        }

        public void IrPara(Vector3 p, float rot)
        {
            corpo.enabled = false;
            transform.position = p;
            transform.rotation = Quaternion.Euler(0f, rot, 0f);
            corpo.enabled = true;
            queda = 0f;
        }
    }
}
