#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using M = NP3D.EditorTools.Modelos;

namespace NP3D.EditorTools
{
    /// Menu NP3D > Construir bairro.
    /// Cria os modelos (prefabs) e monta a cena do bairro à volta da Rua do Comércio.
    /// Todos os negócios e nomes são fictícios.
    public static partial class ConstruirBairro
    {
        const string Raiz = "Assets/NP3D";
        public const string CaminhoCena = Raiz + "/Cenas/Bairro.unity";
        const float MeioX = 54f, MeioZ = 48f, AltPasseio = 0.16f, AltRelva = 0.2f;

        static readonly Color Fundo = M.Hex("5A607A");
        static Material matLowPoly, matEsbatido, matTexto;
        static Font fonte;
        static Transform raiz;
        static ConstrutorMalha terreno;
        static readonly List<Rect> ocupado = new List<Rect>();

        [MenuItem("NP3D/Construir bairro")]
        public static void Construir()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            foreach (var p in new[] { "Cenas", "Malhas", "Materiais", "Prefabs" })
                if (!AssetDatabase.IsValidFolder(Raiz + "/" + p)) AssetDatabase.CreateFolder(Raiz, p);

            ConfigurarProjecto();
            ocupado.Clear();
            fonte = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            matLowPoly = ObterMaterial("LowPoly", "NP3D/LowPoly");
            matEsbatido = ObterMaterial("LowPolyEsbatido", "NP3D/LowPoly");
            matEsbatido.EnableKeyword("_ESBATIDO");
            matEsbatido.SetFloat("_Esbatido", 1f);
            EditorUtility.SetDirty(matEsbatido);
            matTexto = ObterMaterial("Texto3D", "NP3D/Texto3D");

            CriarPrefabs();
            PrefabsJogo();

            var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Iluminacao();
            raiz = new GameObject("Bairro").transform;
            Terreno();
            Comercio();
            Casas();
            Vedacoes();
            Mobiliario();
            Vegetacao();
            Transito();
            Peoes();
            LigarJogo(Camara());

            EditorSceneManager.SaveScene(cena, CaminhoCena);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(CaminhoCena, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("NP3D: cena criada em " + CaminhoCena);
        }

        static void ConfigurarProjecto()
        {
            PlayerSettings.companyName = "Grupo G8";
            PlayerSettings.productName = "NP3D Negócio Protegido";
            var icone = AssetDatabase.LoadAssetAtPath<Texture2D>(Raiz + "/Interface/Icone.png");
            if (icone != null) PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { icone }, IconKind.Any);
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowResolution = ShadowResolution.VeryHigh;
            QualitySettings.shadowProjection = ShadowProjection.CloseFit;
            QualitySettings.shadowCascades = 2;
            QualitySettings.shadowDistance = 320f;
            QualitySettings.antiAliasing = 4;
        }

        // ---------- Prefabs ----------

        static void CriarPrefabs()
        {
            var r = new System.Random(8);

            // Comércio
            foreach (var f in Lojas())
            {
                var loja = Modelo("Loja_" + f.ficheiro, M.Loja(f, r), true);
                // O colisor segue as paredes: pode-se andar por baixo do toldo
                var cx = loja.GetComponent<BoxCollider>();
                float alto = cx.center.y + cx.size.y / 2f;
                cx.size = new Vector3(f.largura, alto, f.fundo);
                cx.center = new Vector3(0, alto / 2f, 0);
                loja.AddComponent<EsbaterEdificio>().materialEsbatido = matEsbatido;
                Texto(loja.transform, f.letreiro, new Vector3(0, 3.58f, -f.fundo / 2 - 0.29f), 0.66f);
                Guardar(loja);
            }
            var q = Modelo("Quiosque_Consultor", M.Quiosque(), true);
            q.AddComponent<EsbaterEdificio>().materialEsbatido = matEsbatido;
            Texto(q.transform, "Consultor", new Vector3(0, 2.7f, -2.11f), 0.66f);
            Guardar(q);

            // Casas: cor da parede, do telhado e da porta
            string[,] c = { { "F0EBDF", "8E7FA8", "C8574A" }, { "B9CBB0", "B8564A", "E9DCC3" }, { "E8C39A", "A8693F", "3F6C9E" },
                            { "A9BCD3", "5F6B86", "E4B04A" }, { "EBD9B4", "5E8C6A", "8A4F3D" }, { "E5B5A8", "6E6A78", "3D7A78" } };
            for (int i = 0; i < 6; i++)
                Guardar(Modelo("Casa_" + (i + 1), M.Casa(M.Hex(c[i, 0]), M.Hex(c[i, 1]), M.Hex(c[i, 2]), i % 3 == 2 ? 2 : 1, i % 2 == 0, i != 3, r), true));

            // Natureza
            Guardar(Modelo("Arvore_1", M.Arvore(M.Hex("5E9150"), 5f, r), false));
            Guardar(Modelo("Arvore_2", M.Arvore(M.Hex("7BA653"), 4.2f, r), false));
            Guardar(Modelo("Jacaranda", M.Arvore(M.Hex("9C82C9"), 5f, r), false));
            Guardar(Modelo("Pinheiro", M.Pinheiro(M.Hex("3F7A5E")), false));
            Guardar(Modelo("Arbusto", M.Arbusto(M.Hex("6B9A50"), r), false));

            // Carros
            string[] cores = { "E2A83B", "C8534A", "4F7FB5", "EDE8DD" };
            for (int i = 0; i < cores.Length; i++) Guardar(Modelo("Carro_" + (i + 1), M.Carro(M.Hex(cores[i])), true));
            Guardar(Modelo("Carrinha", M.Carrinha(M.Hex("5B8F7B")), true));
            Guardar(Modelo("Candongueiro", M.Candongueiro(), true));

            // Rua e pessoas
            Guardar(Modelo("Candeeiro", M.Candeeiro(), false));
            Guardar(Modelo("Banco", M.Banco(), false));
            Guardar(Modelo("Floreira", M.Floreira(r), false));
            Guardar(Modelo("Lixo", M.Lixo(), false));
            Guardar(Modelo("CaixaCorreio", M.CaixaCorreio(), false));
            var placa = Modelo("PlacaRua", M.PlacaRua(), false);
            Texto(placa.transform, "Rua do Comércio", new Vector3(0, 2.4f, -0.16f), 0.62f);
            Guardar(placa);
            Guardar(Modelo("Pessoa_1", M.Pessoa(M.Hex("E2A83B"), M.Hex("4F6A8F"), M.Hex("6A4230"), false), false));
            Guardar(Modelo("Pessoa_2", M.Pessoa(M.Hex("C8574A"), M.Hex("3A3C4E"), M.Hex("8A5A40"), false), false));
            Guardar(Modelo("Pessoa_3", M.Pessoa(M.Hex("F0EBDF"), M.Hex("6E8C6A"), M.Hex("5A3828"), false), false));
            var marcador = Modelo("Marcador_Risco", M.Marcador(), false);
            marcador.AddComponent<VirarParaCamara>();
            marcador.AddComponent<Flutuar>().rotacao = 0f;
            Guardar(marcador);
        }

        static FichaLoja[] Lojas()
        {
            return new[]
            {
                new FichaLoja { ficheiro = "Farmacia", letreiro = "Farmácia Vida+", largura = 10f,
                    parede = M.Hex("EDEBE0"), piso2 = M.Hex("DDE8DC"), telha = M.Hex("8FBF9F"), toldoA = M.Hex("4FA37B"), toldoB = M.Branco, placa = M.Hex("2F7A5B"),
                    cruz = true, corCruz = M.Hex("5FE08F") },
                new FichaLoja { ficheiro = "Reprografia", letreiro = "Reprografia Copia Já", largura = 9f, pisos = 2, telhado = Telhado.QuatroAguas,
                    parede = M.Hex("E8BE6A"), piso2 = M.Hex("F0D596"), telha = M.Terracota, toldoA = M.Hex("D9773F"), toldoB = M.Creme, placa = M.Hex("8A4128") },
                new FichaLoja { ficheiro = "CyberCafe", letreiro = "Cyber Ponto Net", largura = 8f, pisos = 4, antena = true, letreiroVertical = true,
                    parede = M.Hex("5C5F94"), piso2 = M.Hex("7B7DB8"), telha = M.Hex("474A78"), toldoA = M.Hex("C96A9E"), toldoB = M.Hex("474A78"), placa = M.Hex("33355C") },
                new FichaLoja { ficheiro = "Clinica", letreiro = "Clínica Bem-Estar", largura = 12f, pisos = 3, varandas = true,
                    parede = M.Hex("D8E3E4"), piso2 = M.Hex("EEF0EA"), telha = M.Hex("6FAFB3"), toldoA = M.Hex("5BA3A8"), toldoB = M.Branco, placa = M.Hex("2F7C85"),
                    cruz = true, corCruz = M.Hex("F0605A") },
                new FichaLoja { ficheiro = "Colegio", letreiro = "Colégio Saber Mais", largura = 16f, pisos = 2, relogio = true,
                    parede = M.Hex("C9705C"), piso2 = M.Hex("E0937C"), telha = M.Hex("F0E3CE"), toldoA = M.Hex("3F6C9E"), toldoB = M.Branco, placa = M.Hex("2F4E7E") },
                new FichaLoja { ficheiro = "Mercearia", letreiro = "Mercearia do Bairro", largura = 10f, telhado = Telhado.DuasAguas, fruta = true,
                    parede = M.Hex("E9D6AE"), piso2 = M.Creme, telha = M.Hex("6F9C6A"), toldoA = M.Hex("C8534A"), toldoB = M.Branco, placa = M.Hex("6B4832") },
                new FichaLoja { ficheiro = "Contabilidade", letreiro = "Contas Certas", largura = 7.5f, pisos = 3, telhado = Telhado.QuatroAguas, varandas = true,
                    parede = M.Hex("B5AFC4"), piso2 = M.Hex("CFC8D8"), telha = M.Hex("6C6486"), toldoA = M.Hex("6C6486"), toldoB = M.Creme, placa = M.Hex("4A4468") },
            };
        }

        static GameObject Modelo(string nome, ConstrutorMalha b, bool colisor)
        {
            var go = new GameObject(nome);
            go.AddComponent<MeshFilter>().sharedMesh = GuardarMalha(nome, b);
            go.AddComponent<MeshRenderer>().sharedMaterial = matLowPoly;
            if (colisor) go.AddComponent<BoxCollider>();
            return go;
        }

        /// Actualiza a malha existente em vez de a substituir, para não partir referências.
        static Mesh GuardarMalha(string nome, ConstrutorMalha b)
        {
            string caminho = Raiz + "/Malhas/" + nome + ".asset";
            var malha = AssetDatabase.LoadAssetAtPath<Mesh>(caminho);
            bool nova = malha == null;
            if (nova) malha = new Mesh { name = nome };
            b.Preencher(malha);
            if (nova) AssetDatabase.CreateAsset(malha, caminho);
            else EditorUtility.SetDirty(malha);
            return malha;
        }

        static void Guardar(GameObject go)
        {
            PrefabUtility.SaveAsPrefabAsset(go, Raiz + "/Prefabs/" + go.name + ".prefab");
            Object.DestroyImmediate(go);
        }

        static Material ObterMaterial(string nome, string sombreador)
        {
            string caminho = Raiz + "/Materiais/" + nome + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(caminho);
            if (mat == null) { mat = new Material(Shader.Find(sombreador)); AssetDatabase.CreateAsset(mat, caminho); }
            return mat;
        }

        static void Texto(Transform pai, string texto, Vector3 pos, float altura)
        {
            var go = new GameObject("Letreiro");
            go.transform.SetParent(pai, false);
            go.transform.localPosition = pos;
            var tm = go.AddComponent<TextMesh>();
            tm.font = fonte;
            tm.text = texto;
            tm.fontSize = 72;
            tm.characterSize = altura * 10f / 72f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.fontStyle = FontStyle.Bold;
            tm.color = Color.white;
            go.GetComponent<MeshRenderer>().sharedMaterial = matTexto;
            go.AddComponent<AjustarTexto>();
        }

        // ---------- Montagem da cena ----------

        static GameObject Por(string prefab, float x, float z, float rot = 0f, float y = AltPasseio, float escala = 1f, bool estatico = true)
        {
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>(Raiz + "/Prefabs/" + prefab + ".prefab");
            var go = (GameObject)PrefabUtility.InstantiatePrefab(pf);
            go.transform.SetParent(raiz, false);
            go.transform.localPosition = new Vector3(x, y, z);
            go.transform.localRotation = Quaternion.Euler(0, rot, 0);
            go.transform.localScale = Vector3.one * escala;
            if (estatico) GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
            return go;
        }

        static GameObject PorMalha(string nome, ConstrutorMalha b)
        {
            var go = Modelo(nome, b, false);
            go.transform.SetParent(raiz, false);
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
            return go;
        }

        static void Ocupar(float x, float z, float lx, float lz) { ocupado.Add(new Rect(x - lx / 2, z - lz / 2, lx, lz)); }

        static void Iluminacao()
        {
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional;
            sol.color = new Color(1f, 0.91f, 0.78f);
            sol.intensity = 1.2f;
            sol.shadows = LightShadows.Soft;
            sol.shadowStrength = 0.68f;
            sol.shadowBias = 0.04f;
            sol.shadowNormalBias = 0.3f;
            sol.transform.rotation = Quaternion.Euler(46f, 38f, 0f);
            RenderSettings.sun = sol;
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.74f, 0.77f, 0.90f);
            RenderSettings.ambientEquatorColor = new Color(0.68f, 0.65f, 0.72f);
            RenderSettings.ambientGroundColor = new Color(0.50f, 0.45f, 0.46f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = Fundo;
            RenderSettings.fogStartDistance = 260f;
            RenderSettings.fogEndDistance = 560f;
        }

        /// Rectângulo com cantos redondos do lado da estrada e rectos na borda da maqueta.
        static Vector2[] Arredondado(float x0, float x1, float z0, float z1, float raio)
        {
            var pts = new List<Vector2>();
            var cantos = new[] { new Vector2(x1, z1), new Vector2(x0, z1), new Vector2(x0, z0), new Vector2(x1, z0) };
            for (int c = 0; c < 4; c++)
            {
                Vector2 p = cantos[c];
                if (Mathf.Abs(p.x) > MeioX - 0.1f || Mathf.Abs(p.y) > MeioZ - 0.1f) { pts.Add(p); continue; }
                var centro = new Vector2(p.x + (c == 0 || c == 3 ? -raio : raio), p.y + (c < 2 ? -raio : raio));
                for (int i = 0; i <= 6; i++)
                {
                    float a = (c * 90f + i * 15f) * Mathf.Deg2Rad;
                    pts.Add(centro + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * raio);
                }
            }
            return pts.ToArray();
        }

        static void Terreno()
        {
            var b = new ConstrutorMalha();
            b.Caixa(0, -3f, 0, MeioX * 2 + 1.2f, 2.6f, MeioZ * 2 + 1.2f, M.Hex("8A6A55"));
            b.Caixa(0, -0.5f, 0, MeioX * 2, 0.5f, MeioZ * 2, M.Asfalto);

            // Quarteirões: o asfalto fica por baixo e os passeios assentam em cima, por isso os cruzamentos aparecem sozinhos
            float[,] xs = { { -MeioX, -33f }, { -27f, 27f }, { 33f, MeioX } };
            float[,] zs = { { -MeioZ, -35f }, { -29f, -4f }, { 4f, 29f }, { 35f, MeioZ } };
            const float p = 2f;
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 4; j++)
                {
                    float x0 = xs[i, 0], x1 = xs[i, 1], z0 = zs[j, 0], z1 = zs[j, 1];
                    b.Laje(-0.1f, AltPasseio, M.Passeio, Arredondado(x0, x1, z0, z1, 3f));
                    float rx0 = i == 0 ? x0 : x0 + p, rx1 = i == 2 ? x1 : x1 - p, rz0 = j == 0 ? z0 : z0 + p, rz1 = j == 3 ? z1 : z1 - p;
                    // A faixa das lojas é toda calçada
                    if (i == 1 && j == 1) rz1 = -15.4f;
                    if (i == 1 && j == 2) rz0 = 15.4f;
                    b.Laje(0f, AltRelva, (i + j) % 2 == 0 ? M.Relva : M.Relva * 0.96f, Arredondado(rx0, rx1, rz0, rz1, 1.6f));
                }

            // Marcas na estrada
            Color tinta = M.Hex("E6E2D8");
            for (float x = -51f; x <= 51.5f; x += 3.6f)
            {
                float aoCruzamento = Mathf.Abs(Mathf.Abs(x) - 30f);
                if (aoCruzamento > 6.4f && Mathf.Abs(x + 0.5f) > 2.4f) b.Caixa(x, 0, 0, 1.9f, 0.015f, 0.2f, tinta);
                if (aoCruzamento > 4f) foreach (float z in new[] { -32f, 32f }) b.Caixa(x, 0, z, 1.7f, 0.015f, 0.15f, tinta);
            }
            for (float z = -45f; z <= 45.5f; z += 3.6f)
            {
                if (Mathf.Abs(z) < 7f || Mathf.Abs(Mathf.Abs(z) - 32f) < 4f) continue;
                foreach (float x in new[] { -30f, 30f }) b.Caixa(x, 0, z, 0.15f, 0.015f, 1.7f, tinta);
            }
            // Passadeiras da Rua do Comércio
            foreach (float x in new[] { -25f, 25f, -0.5f })
                for (float z = -3.4f; z <= 3.5f; z += 0.85f) b.Caixa(x, 0, z, 2.2f, 0.02f, 0.45f, tinta);

            terreno = b;    // as entradas das casas são acrescentadas em Casas()
        }

        static void Comercio()
        {
            // Lado norte: frente para -Z (estrada). Lado sul: rodado 180 graus.
            PorLoja("Farmacia", -19f, 1, 10f);
            PorLoja("Reprografia", -8f, 1, 9f);
            PorLoja("CyberCafe", 4.2f, 1, 8f);
            PorLoja("Clinica", 17f, 1, 12f);
            PorLoja("Colegio", -15.5f, -1, 16f);
            PorLoja("Mercearia", 10f, -1, 10f);
            PorLoja("Contabilidade", 20.5f, -1, 7.5f);

            // Praça do consultor
            Por("Quiosque_Consultor", -0.5f, -10.5f, 180f, AltPasseio, 1f, false);
            Ocupar(-0.5f, -10f, 10f, 11f);
            Por("Banco", -4.8f, -9.8f, -90f);
            Por("Banco", 3.6f, -9.8f, 90f);
            Por("Floreira", -4.6f, -6.9f);
            Por("Floreira", 3.4f, -6.9f);
            Por("Jacaranda", -4.8f, -13f, 40f, AltPasseio, 1.1f);
            Por("Jacaranda", 3.4f, -13f, 150f);

            Por("PlacaRua", -22.4f, 5f);
            Por("PlacaRua", 22.8f, -5f, 180f);
            Por("Pessoa_1", -9f, 5.1f, 110f); Por("Pessoa_2", 1.6f, -6.2f, 200f); Por("Pessoa_3", 13f, 5f, -60f);
            Por("Pessoa_2", -17f, 5f, 30f); Por("Pessoa_3", 7.4f, -5.2f, 170f); Por("Pessoa_1", -13f, -5.1f, 90f);
        }

        static void PorLoja(string nome, float x, int lado, float largura)
        {
            float z = lado * 10.7f;
            Por("Loja_" + nome, x, z, lado > 0 ? 0f : 180f, AltPasseio, 1f, false);
            Ocupar(x, z, largura + 1.5f, 11f);
        }

        static void Casas()
        {
            int n = 0;
            int[] ordem = { 1, 4, 3, 6, 5, 2 };
            System.Action<float, float, float> casa = (x, z, rot) =>
            {
                int v = ordem[n++ % 6];
                Por("Casa_" + v, x, z, rot, AltRelva);
                Ocupar(x, z, 12.6f, 12.6f);
                // Caminho da porta, entrada da garagem, caixa do correio, arbustos e carro estacionado
                var q = Quaternion.Euler(0, rot, 0);
                var pos = new Vector3(x, 0, z);
                bool garagem = v % 2 == 1;
                float xPorta = garagem ? 0.6f : -1f;
                terreno.Entrar(pos, rot);
                terreno.Caixa(xPorta, 0, -4.95f, 1.2f, AltRelva + 0.03f, 2.9f, M.Passeio);
                if (garagem) terreno.Caixa(-3.9f, 0, -4.2f, 3.1f, AltRelva + 0.04f, 4.4f, M.BetaoEscuro);
                terreno.Sair();
                Vector3 c = pos + q * new Vector3(xPorta + 1f, 0, -6f);
                Por("CaixaCorreio", c.x, c.z, rot, AltRelva);
                foreach (float s in new[] { 2.6f, 4.4f })
                {
                    Vector3 a = pos + q * new Vector3(garagem ? s : s - 1.2f, 0, -5.1f);
                    Por("Arbusto", a.x, a.z, s * 80f, AltRelva, 0.8f);
                }
                if (garagem && n % 3 != 0)
                {
                    Vector3 p = pos + q * new Vector3(-3.9f, 0, -4.5f);
                    string[] carros = { "Carro_1", "Carro_3", "Carrinha", "Carro_2", "Carro_4" };
                    Por(carros[n % 5], p.x, p.z, rot + (n % 2) * 180f, AltRelva + 0.04f);
                }
            };
            foreach (float x in new[] { -18.8f, -6.3f, 6.3f, 18.8f }) { casa(x, 20.8f, 180f); casa(x, -20.8f, 0f); }
            foreach (float x in new[] { -43.5f, -18.8f, -6.3f, 6.3f, 18.8f, 43.5f }) { casa(x, 43.2f, 0f); casa(x, -43.2f, 180f); }
            foreach (float z in new[] { -22.6f, -10.2f, 10.2f, 22.6f }) { casa(41.2f, z, 90f); casa(-41.2f, z, -90f); }

            PorMalha("Terreno", terreno).AddComponent<MeshCollider>();

            // Mesa onde assenta a maqueta, da cor do fundo
            var mesa = new ConstrutorMalha();
            mesa.Caixa(0, -3.1f, 0, 1600f, 0.1f, 1600f, Fundo);
            PorMalha("Mesa", mesa);
        }

        static void Vedacoes()
        {
            var b = new ConstrutorMalha();
            System.Action<float, float, float, float> v = (x0, z0, x1, z1) =>
            {
                var d = new Vector3(x1 - x0, 0, z1 - z0);
                float comp = d.magnitude;
                b.Entrar(new Vector3(x0, AltRelva, z0), Quaternion.LookRotation(d));
                int n = Mathf.RoundToInt(comp / 0.42f);
                for (int i = 0; i <= n; i++) b.Caixa(0, 0, comp * i / n, 0.07f, 1.2f, 0.28f, M.Branco);
                foreach (float y in new[] { 0.3f, 0.85f }) b.Caixa(0.06f, y, comp / 2, 0.06f, 0.12f, comp, M.Branco * 0.94f);
                b.Sair();
            };
            foreach (float s in new[] { -1f, 1f })
            {
                // Atrás das lojas e entre os quintais
                v(-24.6f, s * 15.8f, 24.6f, s * 15.8f);
                foreach (float x in new[] { -24.6f, -12.5f, 0f, 12.5f, 24.6f }) v(x, s * 15.8f, x, s * 22.5f);
                // Borda da maqueta
                v(-24.6f, s * 47.6f, 24.6f, s * 47.6f);
                foreach (float x in new[] { -12.5f, 0f, 12.5f }) v(x, s * 42.5f, x, s * 47.6f);
                foreach (float k in new[] { -1f, 1f })
                {
                    v(k * 53.6f, s * 47.6f, k * 35.4f, s * 47.6f);
                    v(k * 53.6f, s * 6.5f, k * 53.6f, s * 28.5f);
                    v(k * 42f, s * 16.4f, k * 53.6f, s * 16.4f);
                }
            }
            PorMalha("Vedacoes", b);
        }

        static void Mobiliario()
        {
            foreach (float x in new[] { -13.2f, -2.2f, 9.6f, 24f }) Por("Candeeiro", x, 4.6f);
            foreach (float x in new[] { -24.3f, -6.6f, 4.4f, 16.1f }) Por("Candeeiro", x, -4.6f, 180f);
            foreach (float x in new[] { -12.5f, 0f, 12.5f })
            {
                Por("Candeeiro", x, 28.4f, 180f); Por("Candeeiro", x, -28.4f);
                Por("Candeeiro", x, 35.6f); Por("Candeeiro", x, -35.6f, 180f);
            }
            foreach (float z in new[] { -16.4f, 16.4f }) { Por("Candeeiro", 33.6f, z, 90f); Por("Candeeiro", -33.6f, z, -90f); }
            Por("Lixo", -12.3f, 5.1f); Por("Lixo", 8.9f, 5.1f); Por("Lixo", 4.6f, -5.4f);
            Por("Floreira", -2.2f, 8.4f, 90f); Por("Floreira", 9.6f, 8.4f, 90f); Por("Floreira", 15.9f, -8.4f, 90f);
            Por("Banco", -2.2f, 6.4f); Por("Banco", 9.6f, 6.4f);
        }

        static void Vegetacao()
        {
            // Árvores de sombra junto à rua
            Por("Jacaranda", -13.2f, 9f);
            Por("Arvore_1", 24.8f, 10f, 60f);
            Por("Arvore_2", -25.2f, -9f, 10f);
            Por("Jacaranda", 25.5f, -10f, 200f, AltPasseio, 0.85f);
            Por("Arvore_1", -25.2f, 12f, 120f, AltPasseio, 0.9f);

            // O resto é espalhado pelos relvados, sempre da mesma maneira (semente fixa)
            var r = new System.Random(21);
            string[] tipos = { "Arvore_1", "Arvore_2", "Pinheiro", "Arvore_1", "Jacaranda", "Arvore_2", "Arbusto" };
            var postas = new List<Vector2>();
            for (int t = 0; t < 8000 && postas.Count < 80; t++)
            {
                float x = ((float)r.NextDouble() * 2 - 1) * (MeioX - 1.6f), z = ((float)r.NextDouble() * 2 - 1) * (MeioZ - 1.6f);
                float ax = Mathf.Abs(x), az = Mathf.Abs(z);
                bool emX = ax < 23.5f || ax > 36.5f;
                bool relva = emX && ((az > 17f && az < 25.8f) || az > 38.2f || (ax > 36.5f && az > 7.4f && az < 25.8f));
                if (!relva) continue;
                var p = new Vector2(x, z);
                // As casas ocupam cerca de 11 x 9 m: basta afastar do miolo do lote
                if (ocupado.Exists(o => Mathf.Abs(o.center.x - p.x) < o.width / 2 - 0.6f && Mathf.Abs(o.center.y - p.y) < o.height / 2 - 0.6f)) continue;
                if (postas.Exists(q => (q - p).sqrMagnitude < 9f)) continue;
                postas.Add(p);
                Por(tipos[r.Next(tipos.Length)], x, z, r.Next(360), AltRelva, 0.75f + (float)r.NextDouble() * 0.4f);
            }
            Debug.Log("NP3D: " + postas.Count + " árvores espalhadas");
        }

        // ---------- Trânsito (circula pela direita, como em Angola) ----------

        static Vector3[] Percurso(float x0, float x1, float z0, float z1)
        {
            var pts = new List<Vector3>();
            const float raio = 3.2f;
            // Sentido contrário ao dos ponteiros do relógio, visto de cima
            var cantos = new[] { new Vector2(x1, z0), new Vector2(x1, z1), new Vector2(x0, z1), new Vector2(x0, z0) };
            for (int c = 0; c < 4; c++)
            {
                var centro = new Vector2(cantos[c].x + (c < 2 ? -raio : raio), cantos[c].y + (c == 0 || c == 3 ? raio : -raio));
                for (int i = 0; i <= 8; i++)
                {
                    float a = (-90f + c * 90f + i * 11.25f) * Mathf.Deg2Rad;
                    pts.Add(new Vector3(centro.x + Mathf.Cos(a) * raio, 0f, centro.y + Mathf.Sin(a) * raio));
                }
            }
            return pts.ToArray();
        }

        static void Transito()
        {
            var norte = Percurso(-31.5f, 31.5f, -2f, 33.5f);
            var sul = Percurso(-31.5f, 31.5f, -33.5f, 2f);
            string[] n = { "Candongueiro", "Carro_2", "Carro_3" }, s = { "Carro_1", "Candongueiro", "Carrinha" };
            for (int i = 0; i < 3; i++)
            {
                PorCarro(n[i], norte, 63f * i + 168f);
                PorCarro(s[i], sul, 63f * i + 168f);
            }
        }

        static void PorCarro(string prefab, Vector3[] percurso, float inicio)
        {
            var c = Por(prefab, 0, 0, 0, 0, 1f, false).AddComponent<CarroAutomatico>();
            c.GetComponent<BoxCollider>().enabled = false;   // param antes de chegar ao jogador
            c.percurso = percurso;
            c.distanciaInicial = inicio;
            c.Colocar(inicio);
        }

        static CamaraJogo Camara()
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = go.AddComponent<Camera>();
            cam.fieldOfView = 28f;
            cam.nearClipPlane = 0.5f;
            cam.farClipPlane = 600f;
            cam.allowHDR = true;
            cam.renderingPath = RenderingPath.Forward;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(Fundo.r, Fundo.g, Fundo.b, 1f);
            go.AddComponent<AudioListener>();
            go.AddComponent<AcabamentoImagem>().sombreador = Shader.Find("Hidden/NP3D/Acabamento");
            var camara = go.AddComponent<CamaraJogo>();
            camara.Saltar();
            return camara;
        }
    }
}
#endif
