using UnityEngine;

namespace NP3D
{
    /// Balança as pernas e os braços conforme a distância percorrida.
    public class AnimarPessoa : MonoBehaviour
    {
        public Transform pernaE, pernaD, bracoE, bracoD, corpo;
        Vector3 antes;
        float fase, amplitude;

        void OnEnable() { antes = transform.position; }

        void LateUpdate()
        {
            Vector3 d = transform.position - antes;
            antes = transform.position;
            d.y = 0f;
            float dt = Mathf.Max(Time.deltaTime, 0.0001f), v = d.magnitude / dt;
            if (v > 30f) v = 0f;                                   // foi teletransportada, não andou
            amplitude = Mathf.MoveTowards(amplitude, Mathf.Clamp01(v / 3f), dt * 6f);
            fase += v * dt * 2.6f;
            float a = Mathf.Sin(fase) * 34f * amplitude;
            float respirar = Mathf.Sin(Time.time * 2f) * 3f * (1f - amplitude);
            pernaE.localRotation = Quaternion.Euler(a, 0, 0);
            pernaD.localRotation = Quaternion.Euler(-a, 0, 0);
            bracoE.localRotation = Quaternion.Euler(-a * 0.8f, 0, -respirar);
            bracoD.localRotation = Quaternion.Euler(a * 0.8f, 0, respirar);
            corpo.localPosition = Vector3.up * Mathf.Abs(Mathf.Cos(fase)) * 0.05f * amplitude;
        }
    }
}
