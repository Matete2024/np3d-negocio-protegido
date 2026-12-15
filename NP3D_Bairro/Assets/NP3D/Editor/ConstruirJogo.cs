#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using M = NP3D.EditorTools.Modelos;

namespace NP3D.EditorTools
{
    /// Segunda parte do construtor: personagens, interiores, interface e ligações do jogo.
    public static partial class ConstruirBairro
    {
        /// A ordem dos negócios no jogo. Salas, entradas e marcadores seguem esta lista.
        static readonly string[] Ids = { "Farmacia", "Reprografia", "CyberCafe", "Clinica", "Colegio", "Mercearia" };
        static readonly float[] XLoja = { -19f, -8f, 4.2f, 17f, -15.5f, 10f };
        static readonly int[] LadoLoja = { 1, 1, 1, 1, -1, -1 };
        static readonly float[] AltMarcador = { 6.6f, 9.6f, 16.2f, 13.4f, 9.6f, 10.2f };

        static void PrefabsJogo()
        {
            Guardar(PessoaAnimada("Jogador", "2F4E7E", "3A3C4E", "7A4E38", "2B211E", false, true));
            Guardar(PessoaAnimada("Peao_1", "E2A83B", "4F6A8F", "6A4230", "2B211E", true, false));
            Guardar(PessoaAnimada("Peao_2", "C8574A", "3A3C4E", "8A5A40", "1F1815", false, false));
            Guardar(PessoaAnimada("Peao_3", "6FAFB3", "6E5A48", "5A3828", "2B211E", true, false));
            Guardar(PessoaAnimada("Pessoa_Farmacia", "F1ECE2", "4FA37B", "6A4230", "3A2A24", true, false));
            Guardar(PessoaAnimada("Pessoa_Reprografia", "D9773F", "3F4F6E", "7A4E38", "1F1815", false, false));
            Guardar(PessoaAnimada("Pessoa_CyberCafe", "7B7DB8", "3A3C4E", "5A3828", "8D8B90", false, false));
            Guardar(PessoaAnimada("Pessoa_Clinica", "F1ECE2", "5BA3A8", "8A5A40", "2B211E", true, false));
            Guardar(PessoaAnimada("Pessoa_Colegio", "3F6C9E", "6B5A4A", "6A4230", "B9B6B2", false, false));
            Guardar(PessoaAnimada("Pessoa_Mercearia", "C8534A", "8A5F9E", "5A3828", "E2A83B", true, false));

            var r = new System.Random(5);
            string[,] c = { { "DCE9DD", "E6E1D4", "6DB893" }, { "F3DFB0", "D8CDB8", "D9773F" }, { "8A8CC0", "A9A4B8", "C96A9E" },
                            { "DDEBEC", "E4E6E2", "5BA3A8" }, { "EFD9C6", "D6B68E", "3F6C9E" }, { "EFE2C0", "C9A982", "6F9C6A" } };
            for (int i = 0; i < Ids.Length; i++)
                Guardar(Modelo("Sala_" + Ids[i], M.Sala(Ids[i], M.Hex(c[i, 0]), M.Hex(c[i, 1]), M.Hex(c[i, 2]), r), false));
            foreach (ObjectoSala o in System.Enum.GetValues(typeof(ObjectoSala))) Guardar(Modelo("Objecto_" + o, M.Objecto(o), false));

            var feito = Modelo("Marcador_Feito", M.MarcadorFeito(), false);
            feito.AddComponent<VirarParaCamara>();
            Guardar(feito);
        }

        /// Pessoa com pernas e braços que se mexem. A frente do conjunto é +Z.
        static GameObject PessoaAnimada(string nome, string camisa, string calcas, string pele, string cabelo, bool comprido, bool consultor)
        {
            Color a = M.Hex(camisa), b = M.Hex(calcas), p = M.Hex(pele);
            var raizPessoa = new GameObject(nome);
            var modelo = new GameObject("Modelo").transform;
            modelo.SetParent(raizPessoa.transform, false);
            modelo.localRotation = Quaternion.Euler(0, 180f, 0);
            System.Func<string, ConstrutorMalha, Vector3, Transform> parte = (n, malha, pos) =>
            {
                var t = Modelo(nome + "_" + n, malha, false).transform;
                t.name = n;
                t.SetParent(modelo, false);
                t.localPosition = pos;
                return t;
            };
            var an = raizPessoa.AddComponent<AnimarPessoa>();
            an.corpo = parte("Corpo", M.CorpoPessoa(a, p, M.Hex(cabelo), comprido, consultor), Vector3.zero);
            an.pernaE = parte("PernaE", M.Perna(b), new Vector3(-0.13f, 0.8f, 0));
            an.pernaD = parte("PernaD", M.Perna(b), new Vector3(0.13f, 0.8f, 0));
            an.bracoE = parte("BracoE", M.Braco(a, p, false), new Vector3(-0.35f, 1.4f, 0));
            an.bracoD = parte("BracoD", M.Braco(a, p, consultor), new Vector3(0.35f, 1.4f, 0));
            return raizPessoa;
        }

        static void Peoes()
        {
            for (int s = -1; s <= 1; s += 2)
            {
                // Vão por uma faixa do passeio e voltam pela outra
                float fora = s * 4.35f, dentro = s * 5.75f, y = AltPasseio;
                var volta = new[] { new Vector3(-22f, y, dentro), new Vector3(22f, y, dentro), new Vector3(22.5f, y, (fora + dentro) / 2), new Vector3(22f, y, fora),
                                    new Vector3(-22f, y, fora), new Vector3(-22.5f, y, (fora + dentro) / 2) };
                for (int i = 0; i < 4; i++)
                {
                    var c = Por("Peao_" + ((i + (s > 0 ? 0 : 1)) % 3 + 1), 0, 0, 0, 0, 0.95f + 0.04f * i, false).AddComponent<CarroAutomatico>();
                    c.percurso = volta;
                    c.velocidade = 1.35f;
                    c.comprimento = 0.5f;
                    c.paraPeloJogador = false;
                    c.distanciaInicial = i * 22f + (s > 0 ? 0f : 9f);
                    c.Colocar(c.distanciaInicial);
                }
            }
        }

        static Transform Vazio(string nome, Transform pai, Vector3 pos, float rot = 0f)
        {
            var t = new GameObject(nome).transform;
            t.SetParent(pai, false);
            t.localPosition = pos;
            t.localRotation = Quaternion.Euler(0, rot, 0);
            return t;
        }

        static void LigarJogo(CamaraJogo camara)
        {
            CriarConteudos.CriarSeFaltar();
            var gestor = new GameObject("Jogo").AddComponent<GestorJogo>();
            var pasta = CriarConteudos.Pasta;
            int n = Ids.Length;
            gestor.negocios = new Negocio[n];
            gestor.salas = new Sala[n];
            gestor.entradas = new Transform[n];
            gestor.marcadores = new GameObject[n];
            gestor.marcadoresFeitos = new GameObject[n];
            var pontos = new GameObject("Entradas e marcadores").transform;
            var interiores = new GameObject("Interiores").transform;

            for (int i = 0; i < n; i++)
            {
                int s = LadoLoja[i];
                gestor.negocios[i] = AssetDatabase.LoadAssetAtPath<Negocio>(pasta + "/Negocios/" + Ids[i] + ".asset");
                gestor.entradas[i] = Vazio("Entrada_" + Ids[i], pontos, new Vector3(XLoja[i], AltPasseio, s * 5f), s > 0 ? 180f : 0f);

                // Um marcador no telhado, para o menu, e outro por cima da porta, para quem anda na rua
                var m = Vazio("Marcador_" + Ids[i], pontos, Vector3.zero).gameObject;
                var f = Vazio("Feito_" + Ids[i], pontos, Vector3.zero).gameObject;
                var alto = new Vector3(XLoja[i], AltMarcador[i], s * 8.4f);
                var porta = new Vector3(XLoja[i] + s * 3.5f, 4.3f, s * 4.9f);
                Por("Marcador_Risco", alto.x, alto.z, 0, alto.y, 1.1f, false).transform.SetParent(m.transform);
                Por("Marcador_Risco", porta.x, porta.z, 0, porta.y, 0.62f, false).transform.SetParent(m.transform);
                Por("Marcador_Feito", alto.x, alto.z, 0, alto.y, 1f, false).transform.SetParent(f.transform);
                Por("Marcador_Feito", porta.x, porta.z, 0, porta.y, 0.62f, false).transform.SetParent(f.transform);
                f.SetActive(false);
                gestor.marcadores[i] = m;
                gestor.marcadoresFeitos[i] = f;

                gestor.salas[i] = MontarSala(i, interiores);
            }

            var ids = AssetDatabase.FindAssets("t:Medida", new[] { pasta + "/Medidas" });
            var lista = new System.Collections.Generic.List<Medida>();
            foreach (var g in ids) lista.Add(AssetDatabase.LoadAssetAtPath<Medida>(AssetDatabase.GUIDToAssetPath(g)));
            lista.Sort((a, b) => a.funcao != b.funcao ? a.funcao.CompareTo(b.funcao) : a.custo != b.custo ? a.custo.CompareTo(b.custo) : string.CompareOrdinal(a.name, b.name));
            gestor.medidas = lista.ToArray();
            gestor.questionario = AssetDatabase.LoadAssetAtPath<Questionario>(pasta + "/Questionario.asset");

            // Jogador
            var j = Por("Jogador", -2.2f, -5.2f, 0f, 0.3f, 1f, false);
            j.transform.SetParent(null);
            var cc = j.AddComponent<CharacterController>();
            cc.center = new Vector3(0, 0.98f, 0); cc.height = 1.9f; cc.radius = 0.32f; cc.stepOffset = 0.35f;
            gestor.jogador = j.AddComponent<Jogador>();
            gestor.camara = camara;

            // Som e interface
            gestor.sons = gestor.gameObject.AddComponent<Sons>();
            gestor.GetComponent<AudioSource>().playOnAwake = false;
            gestor.ui = Interface();
        }

        static Sala MontarSala(int i, Transform pai)
        {
            var go = Por("Sala_" + Ids[i], 1000f + i * 60f, 0f, 0f, 0f, 1f, false);
            go.transform.SetParent(pai);
            var sala = go.AddComponent<Sala>();
            // Posição, rotação e altura do botão de cada objecto, pela ordem de ObjectoSala
            var pos = new[] { new Vector3(-0.6f, 1.05f, 0.8f), new Vector3(1.9f, 1.05f, 0.75f), new Vector3(2.1f, 1.6f, 3.93f), new Vector3(-3.2f, 0f, 3.5f),
                              new Vector3(-0.6f, 2.35f, 3.72f), new Vector3(-4.45f, 0f, 0.6f), new Vector3(-2.6f, 0.78f, -2f), new Vector3(-4.93f, 0f, -2.3f) };
            float[] rot = { 0, 0, 0, 0, 0, 0, 0, 0 }, alt = { 1.15f, 0.95f, 1.25f, 2.1f, 0.9f, 1.75f, 0.5f, 2.6f };
            if (Ids[i] == "Farmacia" || Ids[i] == "Colegio") pos[2] = new Vector3(3.9f, 1.6f, 3.93f);   // a parede do meio já tem a cruz ou o quadro
            sala.objectos = new Transform[pos.Length];
            sala.ancoras = new Transform[pos.Length];
            for (int k = 0; k < pos.Length; k++)
            {
                var o = Por("Objecto_" + (ObjectoSala)k, 0, 0, 0, 0, 1f, false).transform;
                o.SetParent(go.transform, false);
                o.localPosition = pos[k];
                o.localRotation = Quaternion.Euler(0, rot[k], 0);
                sala.objectos[k] = o;
                sala.ancoras[k] = Vazio("Ancora", o, new Vector3(0, alt[k], 0));
            }
            var dono = Por("Pessoa_" + Ids[i], 0, 0, 0, 0, 1.12f, false).transform;
            dono.SetParent(go.transform, false);
            dono.localPosition = new Vector3(0.75f, 0, 2.1f);
            dono.localRotation = Quaternion.Euler(0, 195f, 0);
            sala.pessoa = dono;
            var eu = Por("Jogador", 0, 0, 0, 0, 1.12f, false).transform;
            eu.name = "Consultor";
            eu.SetParent(go.transform, false);
            eu.localPosition = new Vector3(0.4f, 0, -1.2f);
            eu.localRotation = Quaternion.Euler(0, 8f, 0);
            return sala;
        }

        static InterfaceJogo Interface()
        {
            string pasta = Raiz + "/Interface";
            string caminho = pasta + "/Painel.asset";
            var painel = AssetDatabase.LoadAssetAtPath<PanelSettings>(caminho);
            if (painel == null) { painel = ScriptableObject.CreateInstance<PanelSettings>(); AssetDatabase.CreateAsset(painel, caminho); }
            painel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(pasta + "/Tema.tss");
            painel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            painel.referenceResolution = new Vector2Int(1280, 720);
            painel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            painel.match = 1f;
            EditorUtility.SetDirty(painel);
            var go = new GameObject("Interface");
            go.AddComponent<UIDocument>().panelSettings = painel;
            var ui = go.AddComponent<InterfaceJogo>();
            ui.estilo = AssetDatabase.LoadAssetAtPath<StyleSheet>(pasta + "/Interface.uss");
            if (ui.estilo == null || painel.themeStyleSheet == null) Debug.LogError("NP3D: falta o estilo da interface em " + pasta);
            return ui;
        }
    }
}
#endif
