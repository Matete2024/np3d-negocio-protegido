using UnityEngine;

namespace NP3D
{
    /// Mostra o título do protótipo no canto do ecrã durante a gravação.
    public class TituloCena : MonoBehaviour
    {
        public string titulo = "NP3D: Negócio Protegido";
        public string subtitulo = "Rua do Comércio · primeira cena 3D (E2) · Grupo G8";
        GUIStyle s1, s2;

        void OnGUI()
        {
            if (s1 == null)
            {
                s1 = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(18, Screen.height / 28), fontStyle = FontStyle.Bold };
                s1.normal.textColor = Color.white;
                s2 = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(12, Screen.height / 48) };
                s2.normal.textColor = new Color(1f, 1f, 1f, 0.9f);
            }
            float h = Screen.height / 9f;
            GUI.color = new Color(0f, 0f, 0f, 0.55f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(20, h * 0.08f, Screen.width - 40, h * 0.55f), titulo, s1);
            GUI.Label(new Rect(20, h * 0.58f, Screen.width - 40, h * 0.4f), subtitulo, s2);
        }
    }
}
