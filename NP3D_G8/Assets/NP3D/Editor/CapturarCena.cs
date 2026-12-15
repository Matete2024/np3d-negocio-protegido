#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Media;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NP3D.EditorTools
{
    /// Ferramentas para gerar a cena, as imagens e o vídeo sem intervenção (modo -batchmode).
    public static class CapturarCena
    {
        const string Cena = "Assets/NP3D/Cenas/RuaDoComercio.unity";
        const string NomeVideo = "G8_E2_cena3D.mp4";
        const int Fps = 25;

        /// Constrói a cena sem janelas de diálogo.
        public static void ConstruirBatch()
        {
            ConstruirRuaDoComercio.modoSilencioso = true;
            ConstruirRuaDoComercio.Construir();
        }

        /// 8 imagens ao longo da volta, na pasta Capturas do projecto.
        [MenuItem("NP3D/Capturar imagens da volta")]
        public static void CapturarImagens()
        {
            CameraTour tour = AbrirCena();
            string destino = Path.Combine(Directory.GetCurrentDirectory(), "Capturas");
            Directory.CreateDirectory(destino);
            const int quantidade = 8;
            Renderizar(tour, 1920, 1080, quantidade, TextureFormat.RGB24, i => tour.duracao * i / (quantidade - 1f), false,
                (tex, i) => File.WriteAllBytes(Path.Combine(destino, string.Format("cena_{0:D4}.png", i)), tex.EncodeToPNG()));
            Debug.Log("NP3D: " + quantidade + " imagens guardadas em " + destino);
        }

        /// Vídeo MP4 (H.264) de 30 s, com o codificador do próprio Unity.
        [MenuItem("NP3D/Gravar vídeo de 30 segundos")]
        public static void GravarVideo()
        {
            CameraTour tour = AbrirCena();
            string destino = Path.Combine(Directory.GetCurrentDirectory(), NomeVideo);
            int quantidade = Mathf.RoundToInt(tour.duracao * Fps);
            var faixa = new VideoTrackAttributes
            {
                frameRate = new MediaRational(Fps),
                width = 1280,
                height = 720,
                includeAlpha = false,
                bitRateMode = VideoBitrateMode.High
            };
            using (var codificador = new MediaEncoder(destino, faixa))
            {
                Renderizar(tour, 1280, 720, quantidade, TextureFormat.RGBA32, i => i / (float)Fps, true,
                    (tex, i) =>
                    {
                        if (!codificador.AddFrame(tex)) throw new IOException("Falha ao codificar a imagem " + i);
                    });
            }
            Debug.Log("NP3D: vídeo com " + quantidade + " imagens guardado em " + destino);
        }

        static CameraTour AbrirCena()
        {
            if (!File.Exists(Cena)) ConstruirBatch();
            EditorSceneManager.OpenScene(Cena, OpenSceneMode.Single);
            return Object.FindFirstObjectByType<CameraTour>();
        }

        static void Renderizar(CameraTour tour, int largura, int altura, int quantidade, TextureFormat formato,
            System.Func<int, float> tempoDaImagem, bool animar, System.Action<Texture2D, int> guardar)
        {
            var cam = tour.GetComponent<Camera>();
            cam.aspect = largura / (float)altura;
            GameObject titulo = CriarTitulo(cam);

            // O Update não corre no editor: a flutuação dos marcadores é calculada aqui.
            var marcadores = Object.FindObjectsByType<Flutuar>(FindObjectsSortMode.None);
            var virados = Object.FindObjectsByType<VirarParaCamara>(FindObjectsSortMode.None);
            var inicio = new Vector3[marcadores.Length];
            for (int m = 0; m < marcadores.Length; m++) inicio[m] = marcadores[m].transform.position;

            var rt = new RenderTexture(largura, altura, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            var tex = new Texture2D(largura, altura, formato, false);
            cam.targetTexture = rt;
            for (int i = 0; i < quantidade; i++)
            {
                float tempo = tempoDaImagem(i);
                tour.Posicionar(tempo);
                if (animar)
                {
                    for (int m = 0; m < marcadores.Length; m++)
                    {
                        Flutuar f = marcadores[m];
                        f.transform.position = inicio[m] + Vector3.up * Mathf.Sin(tempo * f.velocidade) * f.amplitude;
                    }
                }
                foreach (var v in virados) v.Virar(cam);
                cam.Render();
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, largura, altura), 0, 0);
                tex.Apply();
                guardar(tex, i);
            }
            cam.targetTexture = null;
            RenderTexture.active = null;
            Object.DestroyImmediate(titulo);
            Object.DestroyImmediate(tex);
            Object.DestroyImmediate(rt);
        }

        // ---------- Faixa de título (o OnGUI de TituloCena não aparece em Camera.Render) ----------

        static GameObject CriarTitulo(Camera cam)
        {
            const float distancia = 1f;
            float altura = 2f * distancia * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float largura = altura * cam.aspect;
            float alturaFaixa = altura * 0.09f;

            var raiz = new GameObject("TituloCaptura");
            raiz.transform.SetParent(cam.transform, false);
            raiz.transform.localPosition = new Vector3(0f, (altura - alturaFaixa) * 0.5f, distancia);

            var sombreador = Shader.Find("NP3D/Texto3D");
            var faixa = GameObject.CreatePrimitive(PrimitiveType.Quad);
            faixa.transform.SetParent(raiz.transform, false);
            faixa.transform.localScale = new Vector3(largura * 1.02f, alturaFaixa, 1f);
            faixa.GetComponent<Renderer>().sharedMaterial =
                new Material(sombreador) { color = new Color(0f, 0f, 0f, 0.6f), renderQueue = 3100 };

            var go = new GameObject("Texto");
            go.transform.SetParent(raiz.transform, false);
            go.transform.localPosition = new Vector3(-largura * 0.48f, 0f, -0.01f);
            var tm = go.AddComponent<TextMesh>();
            tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tm.text = "NP3D: Negócio Protegido · Rua do Comércio · Grupo G8";
            tm.fontSize = 64;
            tm.characterSize = alturaFaixa * 0.5f * 10f / 64f;
            tm.anchor = TextAnchor.MiddleLeft;
            tm.color = Color.white;
            go.GetComponent<MeshRenderer>().sharedMaterial = new Material(sombreador) { renderQueue = 3101 };
            go.AddComponent<AjustarTexto>();
            return raiz;
        }
    }
}
#endif
