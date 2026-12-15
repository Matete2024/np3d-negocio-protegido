#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NP3D.EditorTools
{
    /// Menu NP3D > Capturar imagens: guarda vistas do bairro na pasta Capturas do projecto.
    public static class CapturarBairro
    {
        struct Vista
        {
            public string nome; public Vector3 alvo; public float dist, rot, incl, campo;
            public Vista(string n, Vector3 a, float d, float r, float i, float c) { nome = n; alvo = a; dist = d; rot = r; incl = i; campo = c; }
        }

        /// Para linha de comandos: constrói a cena e tira as imagens.
        public static void ConstruirECapturar() { ConstruirBairro.Construir(); Capturar(); }

        [MenuItem("NP3D/Capturar imagens")]
        public static void Capturar()
        {
            EditorSceneManager.OpenScene(ConstruirBairro.CaminhoCena, OpenSceneMode.Single);
            var orb = Object.FindFirstObjectByType<CamaraJogo>();
            var cam = orb.GetComponent<Camera>();
            string destino = Path.Combine(Directory.GetCurrentDirectory(), "Capturas");
            Directory.CreateDirectory(destino);
            var vistas = new[]
            {
                new Vista("01_bairro", new Vector3(3, 0, -5), 205f, -35f, 34f, 28f),
                new Vista("02_rua_do_comercio", new Vector3(-2, 3.5f, 7), 58f, -14f, 30f, 32f),
                new Vista("03_lado_sul", new Vector3(1, 2, -8), 62f, 150f, 26f, 28f),
                new Vista("04_casas", new Vector3(32, 1, 24), 60f, -40f, 28f, 28f),
                new Vista("05_nivel_da_rua", new Vector3(-4, 3.4f, 6), 24f, -62f, 7f, 48f),
                new Vista("06_interior_farmacia", new Vector3(1000, 1.4f, 0.4f), 24f, -32f, 30f, 28f),
                new Vista("07_interior_cyber", new Vector3(1120, 1.4f, 0.4f), 24f, -32f, 30f, 28f),
                new Vista("08_interior_colegio", new Vector3(1240, 1.4f, 0.4f), 24f, -32f, 30f, 28f),
            };
            const int L = 1920, A = 1080;
            // Desenha ao dobro do tamanho e reduz, para contornos limpos
            var grande = new RenderTexture(L * 2, A * 2, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var final = new RenderTexture(L, A, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var tex = new Texture2D(L, A, TextureFormat.RGB24, false);
            cam.aspect = L / (float)A;
            foreach (var v in vistas)
            {
                orb.alvo = v.alvo; orb.distancia = v.dist; orb.rotacao = v.rot; orb.inclinacao = v.incl;
                cam.fieldOfView = v.campo;
                orb.Saltar();
                foreach (var m in Object.FindObjectsByType<VirarParaCamara>(FindObjectsSortMode.None)) m.Virar(cam);
                cam.targetTexture = grande;
                cam.Render();
                Graphics.Blit(grande, final);
                RenderTexture.active = final;
                tex.ReadPixels(new Rect(0, 0, L, A), 0, 0);
                tex.Apply();
                File.WriteAllBytes(Path.Combine(destino, v.nome + ".png"), tex.EncodeToPNG());
            }
            cam.targetTexture = null;
            RenderTexture.active = null;
            Debug.Log("NP3D: " + vistas.Length + " imagens guardadas em " + destino);
        }
    }
}
#endif
