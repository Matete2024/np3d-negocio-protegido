#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace NP3D.EditorTools
{
    /// Menu NP3D > Construir Rua do Comércio.
    /// Cria a primeira cena 3D do protótipo NP3D (Grupo G8) só com formas básicas do Unity.
    /// Todos os negócios e nomes são fictícios.
    public static class ConstruirRuaDoComercio
    {
        const string PastaMateriais = "Assets/NP3D/Materiais";
        const string PastaCenas = "Assets/NP3D/Cenas";
        const string CaminhoCena = PastaCenas + "/RuaDoComercio.unity";

        public static bool modoSilencioso;
        static Shader shaderBase;
        static Font fonte;
        static Material matTexto;

        [MenuItem("NP3D/Construir Rua do Comércio")]
        public static void Construir()
        {
            if (!modoSilencioso && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            CriarPasta("Assets/NP3D", "Materiais");
            CriarPasta("Assets/NP3D", "Cenas");

            shaderBase = GraphicsSettings.currentRenderPipeline != null
                ? Shader.Find("Universal Render Pipeline/Lit")
                : Shader.Find("Standard");
            if (shaderBase == null) shaderBase = Shader.Find("Standard");
            fonte = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            matTexto = MaterialTexto();

            Scene cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Luz e ambiente
            var luz = new GameObject("Sol").AddComponent<Light>();
            luz.type = LightType.Directional;
            luz.intensity = 1f;
            luz.shadows = LightShadows.Soft;
            luz.transform.rotation = Quaternion.Euler(45f, -35f, 0f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.48f, 0.48f, 0.53f);

            var raiz = new GameObject("RuaDoComercio").transform;

            // Chão, estrada e passeios
            Caixa("Chao", raiz, new Vector3(0, -0.05f, 0), new Vector3(90, 0.1f, 50), Mat("Terra", new Color(0.62f, 0.52f, 0.38f)));
            Caixa("Estrada", raiz, new Vector3(0, 0.01f, 0), new Vector3(80, 0.02f, 6), Mat("Asfalto", new Color(0.18f, 0.18f, 0.2f)));
            var passeio = Mat("Passeio", new Color(0.62f, 0.61f, 0.58f));
            Caixa("PasseioNorte", raiz, new Vector3(0, 0.08f, 4), new Vector3(80, 0.16f, 2), passeio);
            Caixa("PasseioSul", raiz, new Vector3(0, 0.08f, -4), new Vector3(80, 0.16f, 2), passeio);
            var faixa = Mat("Faixa", Color.white);
            for (float x = -36; x <= 36; x += 6)
                Caixa("Faixa", raiz, new Vector3(x, 0.03f, 0), new Vector3(2.5f, 0.02f, 0.2f), faixa);

            // Placa de entrada da rua
            Texto("PlacaRua", raiz, "RUA DO COMÉRCIO", new Vector3(-37, 4.2f, 3.4f), Quaternion.identity, 0.12f, Color.white, Mat("PlacaVerde", new Color(0.1f, 0.4f, 0.25f)), new Vector3(9, 1.1f, 0.15f));
            Caixa("PostePlaca", raiz, new Vector3(-37, 1.8f, 3.6f), new Vector3(0.2f, 3.6f, 0.2f), Mat("Metal", new Color(0.35f, 0.35f, 0.38f)));

            // Negócios fictícios: lado norte (frente virada para a estrada, z = 5)
            Loja(raiz, "Farmácia Vida+", new Vector3(-18, 0, 8.5f), true, new Color(0.2f, 0.65f, 0.35f), true);
            Loja(raiz, "Reprografia Copia Já", new Vector3(-6, 0, 8.5f), true, new Color(0.95f, 0.7f, 0.2f), false);
            Loja(raiz, "Cyber Café Ponto Net", new Vector3(6, 0, 8.5f), true, new Color(0.25f, 0.45f, 0.85f), true);
            Loja(raiz, "Clínica Bem-Estar", new Vector3(18, 0, 8.5f), true, new Color(0.3f, 0.65f, 0.68f), false);
            // Lado sul
            Loja(raiz, "Colégio Saber Mais", new Vector3(-12, 0, -8.5f), false, new Color(0.8f, 0.35f, 0.3f), true);
            Loja(raiz, "Mercearia do Bairro", new Vector3(2, 0, -8.5f), false, new Color(0.55f, 0.4f, 0.75f), false);
            Escritorio(raiz, new Vector3(16, 0, -8.5f));

            // Candeeiros e árvores
            var metal = Mat("Metal", new Color(0.35f, 0.35f, 0.38f));
            var lampada = Mat("Lampada", new Color(1f, 0.95f, 0.7f));
            // Nos intervalos entre as lojas, para não tapar os letreiros
            foreach (var x in new[] { -25f, -13f, -1f, 11f, 23f, 35f })
                Candeeiro(raiz, new Vector3(x, 0, 3.4f), metal, lampada);
            foreach (var x in new[] { -34f, -6.5f, 8f, 21f, 33f })
                Candeeiro(raiz, new Vector3(x, 0, -3.4f), metal, lampada);
            var tronco = Mat("Tronco", new Color(0.4f, 0.27f, 0.15f));
            var folhas = Mat("Folhas", new Color(0.2f, 0.55f, 0.2f));
            foreach (var x in new[] { -27.5f, 1f, 13f, 26f })
                Arvore(raiz, new Vector3(x, 0, 4.4f), tronco, folhas);
            foreach (var x in new[] { -4f, 10.5f })
                Arvore(raiz, new Vector3(x, 0, -4.4f), tronco, folhas);

            // O consultor de bairro (jogador)
            var consultor = Forma(PrimitiveType.Capsule, "Consultor", raiz, new Vector3(-17f, 1.04f, -2.5f), new Vector3(0.8f, 1f, 0.8f), Mat("Consultor", new Color(0.15f, 0.35f, 0.75f)));
            Forma(PrimitiveType.Cube, "Pasta", consultor.transform, consultor.transform.position + new Vector3(0.5f, -0.35f, 0), new Vector3(0.15f, 0.4f, 0.5f), Mat("Pasta", new Color(0.3f, 0.2f, 0.1f)));
            var etiqueta = new GameObject("EtiquetaConsultor");
            etiqueta.transform.SetParent(raiz);
            etiqueta.transform.position = consultor.transform.position + new Vector3(0, 1.5f, 0);
            Texto("Etiqueta", etiqueta.transform, "Consultor", etiqueta.transform.position, Quaternion.identity, 0.05f, Color.white,
                  Mat("LetreiroAzul", new Color(0.08f, 0.15f, 0.3f)), new Vector3(1.8f, 0.5f, 0.05f));
            etiqueta.AddComponent<VirarParaCamara>();

            // Câmara com volta automática de 30 s
            var camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            var cam = camGO.AddComponent<Camera>();
            cam.fieldOfView = 55f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.53f, 0.75f, 0.95f);
            camGO.AddComponent<AudioListener>();
            var volta = camGO.AddComponent<CameraTour>();
            volta.duracao = 30f;
            volta.pontos = new[]
            {
                new Vector3(-36, 10, -16), new Vector3(-24, 3.2f, -1.8f), new Vector3(-8, 3f, 1.8f),
                new Vector3(8, 3.2f, -1.8f), new Vector3(22, 5f, 0.5f), new Vector3(32, 14, -18)
            };
            volta.alvos = new[]
            {
                new Vector3(-24, 2, 4), new Vector3(-14, 3, 6), new Vector3(0, 3, -6),
                new Vector3(14, 3, 6), new Vector3(12, 2, -6), new Vector3(0, 0, 2)
            };
            camGO.transform.position = volta.pontos[0];
            camGO.transform.LookAt(volta.alvos[0]);
            camGO.AddComponent<TituloCena>();

            EditorSceneManager.SaveScene(cena, CaminhoCena);
            AdicionarAoBuild(CaminhoCena);
            AssetDatabase.SaveAssets();
            if (!modoSilencioso) EditorUtility.DisplayDialog("NP3D", "Cena criada em " + CaminhoCena + ".\nCarrega em Play para ver a volta de 30 segundos.", "OK");
        }

        // ---------- Elementos da cena ----------

        static void Loja(Transform raiz, string nome, Vector3 centro, bool norte, Color cor, bool comRisco)
        {
            var loja = new GameObject("Loja_" + nome).transform;
            loja.SetParent(raiz);
            float frente = norte ? -1f : 1f;                 // direcção da fachada (para a estrada)
            float zFachada = centro.z + frente * 3.5f;
            var rot = norte ? Quaternion.identity : Quaternion.Euler(0, 180, 0);

            Caixa("Edificio", loja, centro + new Vector3(0, 2.5f, 0), new Vector3(8, 5, 7), Mat("Parede_" + nome, cor));
            Caixa("Telhado", loja, centro + new Vector3(0, 5.15f, 0), new Vector3(8.4f, 0.3f, 7.4f), Mat("Telhado", new Color(0.45f, 0.2f, 0.15f)));
            Caixa("Porta", loja, new Vector3(centro.x, 1.2f, zFachada + frente * 0.06f), new Vector3(1.6f, 2.4f, 0.12f), Mat("Porta", new Color(0.3f, 0.2f, 0.12f)));
            var vidro = Mat("Vidro", new Color(0.6f, 0.8f, 0.95f));
            Caixa("Montra1", loja, new Vector3(centro.x - 2.6f, 1.6f, zFachada + frente * 0.06f), new Vector3(2f, 1.6f, 0.1f), vidro);
            Caixa("Montra2", loja, new Vector3(centro.x + 2.6f, 1.6f, zFachada + frente * 0.06f), new Vector3(2f, 1.6f, 0.1f), vidro);
            Texto("Letreiro", loja, nome, new Vector3(centro.x, 3.6f, zFachada + frente * 0.12f), rot, 0.09f, Color.black,
                  Mat("Letreiro", new Color(0.97f, 0.97f, 0.92f)), new Vector3(6.4f, 0.9f, 0.12f));

            // Balcão de atendimento com computador, à porta do negócio
            var pc = Mat("Computador", new Color(0.12f, 0.12f, 0.14f));
            Caixa("Balcao", loja, new Vector3(centro.x + 2.6f, 0.5f, zFachada + frente * 0.9f), new Vector3(1.8f, 1f, 0.6f), Mat("Balcao", new Color(0.5f, 0.35f, 0.2f)));
            Caixa("Monitor", loja, new Vector3(centro.x + 2.6f, 1.35f, zFachada + frente * 0.9f), new Vector3(0.7f, 0.5f, 0.06f), pc);

            if (comRisco)
            {
                // Marcador de diagnóstico: ponto onde o jogador vai investigar um risco
                var m = Forma(PrimitiveType.Sphere, "MarcadorDiagnostico", loja, new Vector3(centro.x, 6.6f, zFachada), Vector3.one * 0.9f, Mat("Alerta", new Color(0.9f, 0.15f, 0.1f)));
                m.AddComponent<Flutuar>().rotacao = 0f;
                m.AddComponent<VirarParaCamara>();
                Texto("Ponto", m.transform, "!", m.transform.position + new Vector3(0, 0, -0.5f), Quaternion.identity, 0.13f, Color.white, null, Vector3.zero);
            }
        }

        static void Escritorio(Transform raiz, Vector3 centro)
        {
            var e = new GameObject("Escritorio_Consultor").transform;
            e.SetParent(raiz);
            Caixa("Quiosque", e, centro + new Vector3(0, 1.5f, 1.5f), new Vector3(5, 3, 3), Mat("Quiosque", new Color(0.15f, 0.3f, 0.55f)));
            Texto("Letreiro", e, "Consultor de Bairro\nDiagnóstico · Plano · Imprevistos", centro + new Vector3(0, 3.6f, 3.05f), Quaternion.Euler(0, 180, 0), 0.05f, Color.white,
                  Mat("LetreiroAzul", new Color(0.08f, 0.15f, 0.3f)), new Vector3(5.6f, 1.2f, 0.1f));
        }

        static void Candeeiro(Transform raiz, Vector3 p, Material metal, Material lampada)
        {
            Forma(PrimitiveType.Cylinder, "Candeeiro", raiz, p + new Vector3(0, 2f, 0), new Vector3(0.15f, 2f, 0.15f), metal);
            Forma(PrimitiveType.Sphere, "Lampada", raiz, p + new Vector3(0, 4.1f, 0), Vector3.one * 0.45f, lampada);
        }

        static void Arvore(Transform raiz, Vector3 p, Material tronco, Material folhas)
        {
            Forma(PrimitiveType.Cylinder, "Tronco", raiz, p + new Vector3(0, 1.2f, 0), new Vector3(0.3f, 1.2f, 0.3f), tronco);
            Forma(PrimitiveType.Sphere, "Copa", raiz, p + new Vector3(0, 3f, 0), new Vector3(2.2f, 2f, 2.2f), folhas);
        }

        // ---------- Utilitários ----------

        static GameObject Caixa(string nome, Transform pai, Vector3 pos, Vector3 escala, Material m)
            => Forma(PrimitiveType.Cube, nome, pai, pos, escala, m);

        static GameObject Forma(PrimitiveType tipo, string nome, Transform pai, Vector3 pos, Vector3 escala, Material m)
        {
            var go = GameObject.CreatePrimitive(tipo);
            go.name = nome;
            go.transform.SetParent(pai, true);
            go.transform.position = pos;
            go.transform.localScale = escala;
            if (m != null) go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        static void Texto(string nome, Transform pai, string texto, Vector3 pos, Quaternion rot, float tamanho, Color cor, Material fundo, Vector3 tamanhoFundo)
        {
            if (fundo != null)
            {
                var placa = Caixa(nome + "_Fundo", pai, pos, tamanhoFundo, fundo);
                placa.transform.rotation = rot;
                pos += rot * new Vector3(0, 0, -(tamanhoFundo.z / 2f + 0.02f));
            }
            var go = new GameObject(nome);
            go.transform.SetParent(pai, true);
            go.transform.position = pos;
            go.transform.rotation = rot;
            var tm = go.AddComponent<TextMesh>();
            tm.text = texto;
            tm.font = fonte;
            tm.fontSize = 64;
            tm.characterSize = tamanho;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = cor;
            go.GetComponent<MeshRenderer>().sharedMaterial = matTexto;
            go.AddComponent<AjustarTexto>();
        }

        static Material Mat(string nome, Color cor)
        {
            string caminho = PastaMateriais + "/" + Limpar(nome) + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(caminho);
            if (m == null)
            {
                m = new Material(shaderBase);
                AssetDatabase.CreateAsset(m, caminho);
            }
            m.shader = shaderBase;
            m.color = cor;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", cor);
            if (m.HasProperty("_Color")) m.SetColor("_Color", cor);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.2f);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.2f);
            EditorUtility.SetDirty(m);
            return m;
        }

        static Material MaterialTexto()
        {
            var sh = Shader.Find("NP3D/Texto3D");
            if (sh == null) return fonte.material;
            string caminho = PastaMateriais + "/Texto3D.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(caminho);
            if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, caminho); }
            m.shader = sh;
            m.mainTexture = fonte.material.mainTexture;
            EditorUtility.SetDirty(m);
            return m;
        }

        static string Limpar(string s)
        {
            foreach (char c in System.IO.Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s.Replace(' ', '_').Replace('+', 'P');
        }

        static void CriarPasta(string pai, string nome)
        {
            if (!AssetDatabase.IsValidFolder(pai + "/" + nome)) AssetDatabase.CreateFolder(pai, nome);
        }

        static void AdicionarAoBuild(string caminho)
        {
            var lista = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!lista.Exists(s => s.path == caminho)) lista.Insert(0, new EditorBuildSettingsScene(caminho, true));
            EditorBuildSettings.scenes = lista.ToArray();
        }
    }
}
#endif
