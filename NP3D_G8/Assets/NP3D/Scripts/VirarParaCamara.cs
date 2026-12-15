using UnityEngine;

namespace NP3D
{
    /// Mantém etiquetas e marcadores virados para a câmara, para se lerem de qualquer ponto da rua.
    public class VirarParaCamara : MonoBehaviour
    {
        void LateUpdate() { Virar(Camera.main); }

        public void Virar(Camera cam)
        {
            if (cam == null) return;
            Vector3 d = transform.position - cam.transform.position;
            d.y = 0f;
            if (d.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(d, Vector3.up);
        }
    }
}
