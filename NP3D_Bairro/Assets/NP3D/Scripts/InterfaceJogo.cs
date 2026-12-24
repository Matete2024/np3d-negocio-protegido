using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace NP3D
{
    /// Desenha todos os ecrãs do jogo com UI Toolkit. As cores e os tamanhos estão em Interface.uss.
    /// Esta classe só mostra e avisa quando se carrega num botão. Quem decide é o GestorJogo.
    [RequireComponent(typeof(UIDocument))]
    public class InterfaceJogo : MonoBehaviour
    {
        public StyleSheet estilo;
        public Action aoClicar;
        /// Falso durante o teste automático, para ignorar as teclas.
        [NonSerialized] public bool teclado = true;

        VisualElement raiz, camada, janela, cortina, aviso;
        readonly List<KeyValuePair<VisualElement, Transform>> seguidores = new List<KeyValuePair<VisualElement, Transform>>();
        readonly List<Button> teclas = new List<Button>();
        Button principal;
        bool fechado;
        IVisualElementScheduledItem fimAviso;

        public static readonly string[] NomesFuncao = { "Governar", "Identificar", "Proteger", "Detectar", "Responder", "Recuperar" };

        void OnEnable()
        {
            raiz = GetComponent<UIDocument>().rootVisualElement;
            raiz.Clear();
            raiz.styleSheets.Add(estilo);
            raiz.AddToClassList("raiz");
            if (Progresso.Movel)
            {
                // Letras e botões maiores em relação ao ecrã, para se usarem com os dedos
                raiz.AddToClassList("movel");
                GetComponent<UIDocument>().panelSettings.referenceResolution = new Vector2Int(960, 540);
            }
            raiz.pickingMode = PickingMode.Ignore;
            camada = Caixa(raiz, "camada"); camada.pickingMode = PickingMode.Ignore;
            janela = Caixa(raiz, "camada"); janela.pickingMode = PickingMode.Ignore;
            aviso = Caixa(raiz, "aviso"); aviso.pickingMode = PickingMode.Ignore;
            cortina = Caixa(raiz, "cortina"); cortina.pickingMode = PickingMode.Ignore;
        }

        // ---------- Peças ----------

        public static string Kz(int v) { return v.ToString("#,0", System.Globalization.CultureInfo.InvariantCulture).Replace(",", " ") + " Kz"; }

        static VisualElement Caixa(VisualElement pai, string classes)
        {
            var e = new VisualElement();
            foreach (var c in classes.Split(' ')) e.AddToClassList(c);
            if (pai != null) pai.Add(e);
            return e;
        }

        static Label Texto(VisualElement pai, string texto, string classes)
        {
            var e = new Label(texto);
            foreach (var c in classes.Split(' ')) e.AddToClassList(c);
            e.pickingMode = PickingMode.Ignore;
            pai.Add(e);
            return e;
        }

        Button Botao(VisualElement pai, string nome, string texto, string classes, Action accao)
        {
            Action tudo = () => { if (aoClicar != null) aoClicar(); accao(); };
            var b = new Button(tudo) { text = texto, name = nome, userData = tudo, focusable = false };
            b.AddToClassList("botao");
            foreach (var c in classes.Split(' ')) if (c != "") b.AddToClassList(c);
            pai.Add(b);
            return b;
        }

        static void Estrelas(VisualElement pai, int cheias, float tamanho)
        {
            var linha = Caixa(pai, "estrelas");
            for (int i = 0; i < 3; i++)
            {
                bool cheia = i < cheias;
                var e = Caixa(linha, "estrela");
                e.style.width = tamanho; e.style.height = tamanho;
                e.generateVisualContent += ctx =>
                {
                    var p = ctx.painter2D;
                    float r = tamanho / 2f;
                    p.fillColor = cheia ? new Color32(245, 177, 60, 255) : new Color32(205, 199, 190, 255);
                    p.BeginPath();
                    for (int k = 0; k < 10; k++)
                    {
                        float a = Mathf.PI * k / 5f - Mathf.PI / 2f, q = k % 2 == 0 ? r : r * 0.48f;
                        var v = new Vector2(r + Mathf.Cos(a) * q, r + Mathf.Sin(a) * q);
                        if (k == 0) p.MoveTo(v); else p.LineTo(v);
                    }
                    p.ClosePath();
                    p.Fill();
                };
            }
        }

        static void Barra(VisualElement pai, string nome, int valor, string classe)
        {
            var linha = Caixa(pai, "barra-linha");
            Texto(linha, nome, "barra-nome");
            var fundo = Caixa(linha, "barra-fundo");
            var cheio = Caixa(fundo, "barra-cheia " + classe);
            cheio.style.width = Length.Percent(Mathf.Clamp(valor, 0, 100));
            Texto(linha, valor.ToString(), "barra-valor");
        }

        void Limpar()
        {
            Alavanca = Vector2.zero; punho = null;
            camada.Clear(); janela.Clear(); seguidores.Clear(); teclas.Clear(); principal = null;
        }

        void LimparJanela() { Empurrar(Vector2.zero); janela.Clear(); teclas.Clear(); principal = null; }

        VisualElement Modal(string classes)
        {
            LimparJanela();
            var fundo = Caixa(janela, "modal-fundo");
            var cartao = Caixa(fundo, "cartao entra " + classes);
            cartao.schedule.Execute(() => cartao.RemoveFromClassList("entra")).StartingIn(20);
            return cartao;
        }

        // ---------- Serviços ----------

        /// Verdadeiro se o rato estiver por cima de um botão ou painel.
        public bool RatoNaInterface()
        {
            return SobreInterface(Input.mousePosition);
        }

        public bool SobreInterface(Vector2 ecra)
        {
            if (raiz == null || raiz.panel == null) return false;
            var p = RuntimePanelUtils.ScreenToPanel(raiz.panel, new Vector2(ecra.x, Screen.height - ecra.y));
            var e = raiz.panel.Pick(p);
            return e != null && e != raiz;
        }

        public void Cortina(bool fechada) { fechado = fechada; cortina.EnableInClassList("cortina-fechada", fechada); cortina.pickingMode = fechada ? PickingMode.Position : PickingMode.Ignore; }

        public void Avisar(string texto)
        {
            aviso.Clear();
            Texto(aviso, texto, "aviso-texto");
            aviso.AddToClassList("aviso-visivel");
            if (fimAviso != null) fimAviso.Pause();
            fimAviso = aviso.schedule.Execute(() => aviso.RemoveFromClassList("aviso-visivel")).StartingIn(4500);
        }

        /// Carrega num botão pelo nome, como se fosse o rato (usado no teste automático).
        public bool Clicar(string nome)
        {
            var b = raiz.Q<Button>(nome);
            if (b == null || !b.enabledInHierarchy) return false;
            ((Action)b.userData)();
            return true;
        }

        public bool Existe(string nome) { return raiz.Q<Button>(nome) != null; }

        void Update()
        {
            if (fechado || !teclado) return;
            for (int i = 0; i < teclas.Count && i < 9; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i)) { ((Action)teclas[i].userData)(); return; }
            if (principal != null && principal.enabledInHierarchy && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space)))
                ((Action)principal.userData)();
        }

        void LateUpdate()
        {
            var cam = Camera.main;
            if (cam == null || raiz == null || raiz.panel == null) return;
            foreach (var s in seguidores)
            {
                Vector3 v = cam.WorldToViewportPoint(s.Value.position);
                bool visivel = v.z > 0f && v.x > -0.1f && v.x < 1.1f && v.y > -0.1f && v.y < 1.1f;
                s.Key.style.display = visivel ? DisplayStyle.Flex : DisplayStyle.None;
                if (!visivel) continue;
                Vector2 p = RuntimePanelUtils.CameraTransformWorldToPanel(raiz.panel, s.Value.position, cam);
                s.Key.style.left = p.x; s.Key.style.top = p.y;
            }
        }

        // ---------- Menu ----------

        public void Menu(bool temProgresso, int feitos, int total, int estrelas, Action jogar, Action comoJogar, Action sobre, Action apagar, Action sair)
        {
            Limpar();
            var p = Caixa(camada, "menu");
            Texto(p, "NP3D", "menu-marca");
            Texto(p, "Negócio Protegido", "menu-titulo");
            Texto(p, "Seja o consultor de segurança da Rua do Comércio. Descubra os riscos, faça um plano com pouco dinheiro e enfrente um dia de imprevistos.", "menu-texto");
            if (temProgresso) Texto(p, feitos + " de " + total + " negócios protegidos  ·  " + estrelas + " de " + total * 3 + " estrelas", "menu-progresso");
            principal = Botao(p, "jogar", temProgresso ? "Continuar" : "Jogar", "principal grande", jogar);
            Botao(p, "como", "Como jogar", "", comoJogar);
            Botao(p, "sobre", "Sobre o projecto", "", sobre);
            if (temProgresso) Botao(p, "apagar", "Recomeçar do zero", "", apagar);
            if (sair != null) Botao(p, "sair", "Sair", "discreto", sair);
            Texto(camada, "Todas as pessoas, negócios, mensagens e valores são fictícios.", "rodape");
        }

        public void Informacao(string titulo, string[] paragrafos, string botao, Action fechar)
        {
            var c = Modal("largo");
            Texto(c, titulo, "titulo");
            var s = new ScrollView(ScrollViewMode.Vertical); s.AddToClassList("rolo"); c.Add(s);
            foreach (var t in paragrafos) Texto(s, t, "paragrafo");
            principal = Botao(c, "fechar", botao, "principal", () => { LimparJanela(); fechar(); });
        }

        public void Confirmar(string titulo, string texto, string sim, Action aceitar, Action recusar)
        {
            var c = Modal("");
            Texto(c, titulo, "titulo");
            Texto(c, texto, "paragrafo");
            var l = Caixa(c, "linha-botoes");
            Botao(l, "nao", "Cancelar", "", () => { LimparJanela(); recusar(); });
            Botao(l, "sim", sim, "principal", () => { LimparJanela(); aceitar(); });
        }

        public void Pausa(bool naRua, bool som, bool rapida, Action continuar, Action<bool> mudarSom, Action<bool> mudarImagem, Action voltarRua, Action menu)
        {
            var c = Modal("estreito");
            Texto(c, "Pausa", "titulo");
            principal = Botao(c, "continuar", "Continuar", "principal", () => { LimparJanela(); continuar(); });
            Button b = null;
            b = Botao(c, "som", som ? "Som: ligado" : "Som: desligado", "", () => { som = !som; b.text = som ? "Som: ligado" : "Som: desligado"; mudarSom(som); });
            Button q = null;
            q = Botao(c, "qualidade", rapida ? "Imagem: rápida" : "Imagem: bonita", "", () => { rapida = !rapida; q.text = rapida ? "Imagem: rápida" : "Imagem: bonita"; mudarImagem(rapida); });
            if (!naRua) Botao(c, "paraRua", "Sair deste negócio", "", () => { LimparJanela(); voltarRua(); });
            Botao(c, "paraMenu", "Menu inicial", "", () => { LimparJanela(); menu(); });
        }

        // ---------- Questionário ----------

        public void ConviteQuestionario(bool antes, Action responder, Action saltar)
        {
            Limpar();
            var c = Modal("");
            Texto(c, antes ? "Antes de começar" : "Para terminar", "titulo");
            Texto(c, antes ? "São 6 perguntas rápidas, para sabermos o ponto de partida. Não é um exame: se não souber, escolha o que lhe parecer melhor."
                           : "São as mesmas 6 perguntas do início. Assim pode ver o que mudou.", "paragrafo");
            Texto(c, "As respostas são anónimas e ficam só neste computador. Nunca pedimos nomes, contas nem palavras-passe.", "nota");
            var l = Caixa(c, "linha-botoes");
            Botao(l, "saltar", "Saltar", "", saltar);
            principal = Botao(l, "responder", "Responder", "principal", responder);
        }

        public void PerguntaQuestionario(Pergunta q, int numero, int total, Action<int> responder)
        {
            Limpar();
            var c = Modal("largo");
            Texto(c, "Pergunta " + numero + " de " + total, "etiqueta");
            Texto(c, q.texto, "titulo menor");
            for (int i = 0; i < q.opcoes.Length; i++)
            {
                int k = i;
                teclas.Add(Botao(c, "opcao" + i, (i + 1) + ".  " + q.opcoes[i], "opcao", () => responder(k)));
            }
        }

        public void ResultadoQuestionario(Questionario q, int[] respostas, int antes, int depois, Action fechar)
        {
            Limpar();
            var c = Modal("largo");
            Texto(c, "O que mudou", "titulo");
            if (antes >= 0) Barra(c, "Antes", Mathf.RoundToInt(100f * antes / q.perguntas.Length), "cinza");
            Barra(c, "Depois", Mathf.RoundToInt(100f * depois / q.perguntas.Length), "verde");
            var s = new ScrollView(ScrollViewMode.Vertical); s.AddToClassList("rolo"); c.Add(s);
            for (int i = 0; i < q.perguntas.Length; i++)
            {
                bool certa = respostas[i] == q.perguntas[i].certa;
                var l = Caixa(s, "item " + (certa ? "item-bom" : "item-rever"));
                Texto(l, q.perguntas[i].texto, "item-titulo");
                Texto(l, (certa ? "Respondeu bem. " : "Resposta certa: " + q.perguntas[i].opcoes[q.perguntas[i].certa] + ". ") + q.perguntas[i].explicacao, "item-texto");
            }
            principal = Botao(c, "fechar", "Continuar", "principal", fechar);
        }

        // ---------- Rua ----------

        VisualElement convite;

        public void Rua(int feitos, int total, int estrelas, Action lista, Action terminar, Action pausa)
        {
            Limpar();
            var topo = Caixa(camada, "topo"); topo.pickingMode = PickingMode.Ignore;
            var o = Caixa(topo, "objectivo");
            Texto(o, feitos == 0 ? "Visite um negócio com o marcador vermelho" : feitos < total ? "Escolha o próximo negócio a proteger" : "A rua está protegida!", "objectivo-titulo");
            Texto(o, feitos + " de " + total + " negócios  ·  " + estrelas + " estrelas", "objectivo-texto");
            var d = Caixa(topo, "topo-direita");
            Botao(d, "lista", "Negócios", "", lista);
            if (feitos > 0) Botao(d, "terminar", "Terminar sessão", feitos == total ? "principal" : "", terminar);
            Botao(d, "pausa", "Pausa", "", pausa);
            if (Progresso.Movel) { CriarAlavanca(); Texto(camada, "Alavanca: andar   ·   Um dedo: rodar a vista   ·   Dois dedos: aproximar", "dica"); }
            else Texto(camada, "WASD ou setas: andar   ·   Shift: correr   ·   Arrastar o rato: rodar a vista   ·   Roda: aproximar", "dica");
            convite = null;
        }

        /// Direcção pedida na alavanca do ecrã, de -1 a 1 em cada eixo.
        public Vector2 Alavanca { get; private set; }
        VisualElement punho;

        void CriarAlavanca()
        {
            var zona = Caixa(camada, "alavanca-zona");
            zona.name = "alavanca";
            var aro = Caixa(zona, "alavanca"); aro.pickingMode = PickingMode.Ignore;
            punho = Caixa(aro, "alavanca-punho"); punho.pickingMode = PickingMode.Ignore;
            Action<Vector2> mover = p =>
            {
                Vector2 d = (p - aro.worldBound.center) / (aro.worldBound.width * 0.5f);
                Empurrar(new Vector2(d.x, -d.y));
            };
            zona.RegisterCallback<PointerDownEvent>(e => { zona.CapturePointer(e.pointerId); mover(e.position); });
            zona.RegisterCallback<PointerMoveEvent>(e => { if (zona.HasPointerCapture(e.pointerId)) mover(e.position); });
            zona.RegisterCallback<PointerUpEvent>(e => zona.ReleasePointer(e.pointerId));
            zona.RegisterCallback<PointerCaptureOutEvent>(e => Empurrar(Vector2.zero));
        }

        public void Empurrar(Vector2 v)
        {
            v = Vector2.ClampMagnitude(v, 1f);
            Alavanca = v.magnitude < 0.15f ? Vector2.zero : v;
            if (punho != null) punho.style.translate = new Translate(v.x * 42f, -v.y * 42f);
        }

        public void ConviteEntrar(string nome, Action entrar)
        {
            if (nome == null) { if (convite != null) { convite.RemoveFromHierarchy(); convite = null; principal = null; } return; }
            if (convite != null) return;
            convite = Caixa(camada, "convite"); convite.pickingMode = PickingMode.Ignore;
            Botao(convite, "entrar", (Progresso.Movel ? "Entrar: " : "E   Entrar: ") + nome, "principal grande", entrar);
        }

        public void ListaNegocios(Negocio[] negocios, Func<Negocio, int> estrelas, Action<int> visitar, Action fechar)
        {
            var c = Modal("largo");
            Texto(c, "Negócios da Rua do Comércio", "titulo");
            var s = new ScrollView(ScrollViewMode.Vertical); s.AddToClassList("rolo"); c.Add(s);
            for (int i = 0; i < negocios.Length; i++)
            {
                int k = i;
                var l = Caixa(s, "negocio");
                var t = Caixa(l, "cresce");
                Texto(t, negocios[i].nome, "item-titulo");
                Texto(t, negocios[i].pessoa + "  ·  orçamento " + Kz(negocios[i].orcamento), "item-texto");
                Estrelas(l, estrelas(negocios[i]), 24);
                Botao(l, "visitar" + i, "Visitar", "", () => { LimparJanela(); visitar(k); });
            }
            Botao(c, "fechar", "Fechar", "", () => { LimparJanela(); fechar(); });
        }

        // ---------- Conversa ----------

        public void Conversa(Negocio n, int fala, Action seguinte, Action pausa)
        {
            Limpar();
            BotaoPausa(pausa);
            var c = Caixa(camada, "conversa");
            var t = Caixa(c, "linha");
            Texto(t, n.pessoa, "conversa-nome");
            Texto(t, n.papel, "conversa-papel");
            Texto(c, n.conversa[fala], "conversa-texto");
            bool fim = fala == n.conversa.Length - 1;
            principal = Botao(c, "seguinte", fim ? "Começar o diagnóstico" : "Continuar", "principal direita", seguinte);
        }

        void BotaoPausa(Action pausa)
        {
            var d = Caixa(camada, "canto"); d.pickingMode = PickingMode.Ignore;
            Botao(d, "pausa", "Pausa", "", pausa);
        }

        static void Passos(VisualElement pai, int actual)
        {
            var l = Caixa(pai, "passos");
            string[] n = { "1  Diagnóstico", "2  Plano", "3  Imprevistos" };
            for (int i = 0; i < 3; i++) Texto(l, n[i], "passo" + (i == actual ? " passo-actual" : i < actual ? " passo-feito" : ""));
        }

        // ---------- Diagnóstico ----------

        public void Diagnostico(Negocio n, int[] respostas, Func<ObjectoSala, Transform> onde, Action<int> investigar, Action concluir, Action pausa)
        {
            Limpar();
            int feitos = 0;
            for (int i = 0; i < n.pontos.Length; i++)
            {
                int k = i;
                bool feito = respostas[i] >= 0;
                if (feito) feitos++;
                var h = Caixa(camada, "seguidor"); h.pickingMode = PickingMode.Ignore;
                var b = Botao(h, "ponto" + i, feito ? (n.pontos[i].risco ? "!" : "OK") : "?", "ponto" + (!feito ? "" : n.pontos[i].risco ? " ponto-risco" : " ponto-bem"), () => investigar(k));
                b.tooltip = n.pontos[i].titulo;
                seguidores.Add(new KeyValuePair<VisualElement, Transform>(h, onde(n.pontos[i].objecto)));
            }
            var p = Caixa(camada, "painel");
            Passos(p, 0);
            var s = new ScrollView(ScrollViewMode.Vertical); s.AddToClassList("rolo-painel"); p.Add(s);
            Texto(s, n.nome, "titulo");
            Texto(s, "O negócio depende de: " + n.depende, "nota");
            Texto(s, "Lista de verificação", "etiqueta");
            for (int i = 0; i < n.pontos.Length; i++)
            {
                int k = i;
                bool feito = respostas[i] >= 0;
                string estado = !feito ? "por ver" : n.pontos[i].risco ? "risco" : "está bem";
                var b = Botao(s, "lista" + i, "", "verificacao", () => investigar(k));
                Texto(b, n.pontos[i].titulo, "cresce verificacao-nome");
                Texto(b, estado, "selo" + (!feito ? "" : n.pontos[i].risco ? " selo-risco" : " selo-bem"));
            }
            var c = Botao(p, "concluir", feitos < n.pontos.Length ? "Faltam " + (n.pontos.Length - feitos) + " por ver" : "Fazer o plano", "principal", concluir);
            c.SetEnabled(feitos == n.pontos.Length);
            if (feitos == n.pontos.Length) principal = c;
            BotaoPausaPainel(p, pausa);
        }

        void BotaoPausaPainel(VisualElement p, Action pausa) { Botao(p, "pausa", "Pausa", "discreto", pausa); }

        public void PontoDiagnostico(Ponto q, int resposta, Action<bool> responder, Action fechar)
        {
            var c = Modal("");
            Texto(c, q.titulo, "titulo");
            Texto(c, q.observacao, "paragrafo");
            if (resposta < 0)
            {
                Texto(c, "O que acha?", "etiqueta");
                var l = Caixa(c, "linha-botoes");
                teclas.Add(Botao(l, "bem", "1   Está bem assim", "verde metade", () => responder(false)));
                teclas.Add(Botao(l, "risco", "2   É um risco", "vermelho metade", () => responder(true)));
                return;
            }
            bool certo = (resposta == 1) == q.risco;
            var r = Caixa(c, "item " + (certo ? "item-bom" : "item-rever"));
            Texto(r, (certo ? "Bem visto! " : "Veja outra vez. ") + (q.risco ? "É um risco." : "Está bem assim."), "item-titulo");
            Texto(r, q.explicacao, "item-texto");
            if (q.risco && q.medida != null) Texto(r, "Medida que pode ajudar: " + q.medida.titulo, "item-texto forte");
            principal = Botao(c, "fechar", "Continuar", "principal", () => { LimparJanela(); fechar(); });
        }

        // ---------- Plano ----------

        public void Plano(Negocio n, Medida[] medidas, HashSet<Medida> escolhidas, HashSet<Medida> sugeridas, Action<Medida> alternar, Action comecar, Action pausa, float rolo, Action<float> guardarRolo)
        {
            Limpar();
            var f = Caixa(camada, "ecra");
            var c = Caixa(f, "cartao plano");
            Passos(c, 1);
            int gasto = Simulacao.Custo(escolhidas), resta = n.orcamento - gasto;
            var topo = Caixa(c, "linha");
            var t = Caixa(topo, "cresce");
            Texto(t, "Plano para: " + n.nome, "titulo");
            Texto(t, "Escolha as medidas que cabem no orçamento. As sugeridas respondem a riscos que encontrou. O dinheiro não chega para tudo.", "nota");
            var o = Caixa(topo, "orcamento");
            Texto(o, "Ainda tem", "orcamento-nome");
            Texto(o, Kz(resta), "orcamento-valor");
            var bf = Caixa(o, "barra-fundo larga");
            Caixa(bf, "barra-cheia laranja").style.width = Length.Percent(100f * gasto / n.orcamento);

            var s = new ScrollView(ScrollViewMode.Vertical); s.AddToClassList("rolo-plano"); c.Add(s);
            var grelha = Caixa(s, "grelha");
            foreach (var m in medidas)
            {
                var med = m;
                bool tem = escolhidas.Contains(m), cabe = tem || m.custo <= resta, falta = m.requer != null && !escolhidas.Contains(m.requer);
                var b = Botao(grelha, "medida_" + m.name, "", "medida" + (tem ? " medida-escolhida" : ""), () => { guardarRolo(s.scrollOffset.y); alternar(med); });
                b.SetEnabled(cabe && (tem || !falta));
                var l = Caixa(b, "linha"); l.pickingMode = PickingMode.Ignore;
                Texto(l, m.titulo, "medida-titulo cresce");
                Texto(l, Kz(m.custo), "medida-custo");
                Texto(b, m.descricao, "medida-texto");
                var e = Caixa(b, "linha"); e.pickingMode = PickingMode.Ignore;
                Texto(e, NomesFuncao[(int)m.funcao], "selo selo-funcao");
                if (sugeridas.Contains(m)) Texto(e, "sugerida", "selo selo-risco");
                if (falta) Texto(e, "precisa de: " + m.requer.titulo, "selo");
                else if (!cabe) Texto(e, "não cabe no orçamento", "selo");
                if (tem) Texto(e, "escolhida", "selo selo-bem");
            }
            s.schedule.Execute(() => s.scrollOffset = new Vector2(0, rolo)).StartingIn(30);
            var r = Caixa(c, "linha-botoes");
            Botao(r, "pausa", "Pausa", "discreto", pausa);
            Caixa(r, "cresce");
            Botao(r, "comecar", "Começar o dia de trabalho", "principal", comecar);
        }

        // ---------- Dia de imprevistos ----------

        void PainelDia(VisualElement p, string hora, int dados, int actividade, int confianca)
        {
            Passos(p, 2);
            var l = Caixa(p, "linha");
            Texto(l, hora, "relogio");
            var b = Caixa(l, "cresce");
            Barra(b, "Dados", dados, "azul");
            Barra(b, "Actividade", actividade, "laranja");
            Barra(b, "Confiança", confianca, "verde");
        }

        public void Acontecimento(Ocorrencia o, int numero, int total, int dados, int actividade, int confianca, Action<int> decidir, Action pausa)
        {
            Limpar();
            var p = Caixa(camada, "painel largo-painel");
            PainelDia(p, o.hora, dados, actividade, confianca);
            var s = new ScrollView(ScrollViewMode.Vertical); s.AddToClassList("rolo-painel"); p.Add(s);
            Texto(s, "Imprevisto " + numero + " de " + total, "etiqueta");
            Texto(s, o.imprevisto.titulo, "titulo");
            Texto(s, o.contexto + " " + o.imprevisto.descricao, "paragrafo");
            Texto(s, "O que faz?", "etiqueta");
            for (int i = 0; i < o.imprevisto.opcoes.Length; i++)
            {
                int k = i;
                teclas.Add(Botao(s, "opcao" + i, (i + 1) + ".  " + o.imprevisto.opcoes[i].texto, "opcao", () => decidir(k)));
            }
            BotaoPausaPainel(p, pausa);
        }

        public void ResultadoAcontecimento(ResultadoImprevisto r, bool ultimo, int dados, int actividade, int confianca, Action seguinte, Action pausa)
        {
            Limpar();
            var p = Caixa(camada, "painel largo-painel");
            PainelDia(p, r.ocorrencia.hora, dados, actividade, confianca);
            var s = new ScrollView(ScrollViewMode.Vertical); s.AddToClassList("rolo-painel"); p.Add(s);
            Texto(s, r.ocorrencia.imprevisto.titulo, "titulo menor");
            var d = Caixa(s, "item " + (r.escolha.qualidade == 2 ? "item-bom" : r.escolha.qualidade == 1 ? "item-meio" : "item-rever"));
            Texto(d, r.escolha.qualidade == 2 ? "Boa decisão" : r.escolha.qualidade == 1 ? "Ajudou em parte" : "Há um caminho melhor", "item-titulo");
            Texto(d, r.escolha.comentario, "item-texto");
            if (r.ajudaram.Count > 0)
            {
                Texto(s, "O que o plano evitou", "etiqueta");
                foreach (var a in r.ajudaram) { var l = Caixa(s, "item item-bom"); Texto(l, a.medida.titulo, "item-titulo"); Texto(l, a.efeito, "item-texto"); }
            }
            else Texto(s, "O plano não tinha nada para este caso. É normal: o orçamento não chega para tudo.", "nota");
            if (r.faltaram.Count > 0)
            {
                string f = "";
                foreach (var a in r.faltaram) f += (f == "" ? "" : ", ") + a.medida.titulo.ToLower();
                Texto(s, "Também teria ajudado: " + f + ".", "nota");
            }
            Texto(s, "Para levar consigo: " + r.ocorrencia.imprevisto.aprender, "paragrafo forte");
            principal = Botao(p, "seguinte", ultimo ? "Ver o resultado do dia" : "Continuar o dia", "principal", seguinte);
            BotaoPausaPainel(p, pausa);
        }

        // ---------- Resultado ----------

        public void Resultado(Negocio n, int diag, int plano, int resposta, List<ResultadoImprevisto> dia, int dados, int actividade, int confianca, int melhorAntes, Action repetir, Action rua)
        {
            Limpar();
            int final = Simulacao.PontosFinais(diag, plano, resposta);
            var f = Caixa(camada, "ecra");
            var c = Caixa(f, "cartao plano resultado");
            var topo = Caixa(c, "linha");
            var t = Caixa(topo, "cresce");
            Texto(t, n.nome + ": fim do dia", "titulo");
            string frase = final >= 85 ? "O negócio continuou a funcionar. " + n.pessoa + " pode descansar esta noite."
                         : final >= 60 ? "O negócio aguentou-se, com alguns sustos. Há medidas que ainda podem ajudar."
                         : "Foi um dia difícil, mas agora sabe-se onde estão os riscos. Vale a pena tentar outro plano.";
            Texto(t, frase, "paragrafo");
            var e = Caixa(topo, "centro");
            Estrelas(e, Simulacao.Estrelas(final), 46);
            Texto(e, final + " pontos" + (melhorAntes > final ? "  (melhor: " + melhorAntes + ")" : ""), "nota");

            var col = Caixa(c, "colunas");
            var a = Caixa(col, "coluna");
            Texto(a, "Como se calculam os pontos", "etiqueta");
            Barra(a, "Diagnóstico", diag, "azul");
            Barra(a, "Plano", plano, "laranja");
            Barra(a, "Decisões", resposta, "verde");
            Texto(a, "Como ficou o negócio", "etiqueta");
            Barra(a, "Dados", dados, "azul");
            Barra(a, "Actividade", actividade, "laranja");
            Barra(a, "Confiança", confianca, "verde");
            var s = new ScrollView(ScrollViewMode.Vertical); s.AddToClassList("coluna"); col.Add(s);
            Texto(s, "O dia, hora a hora", "etiqueta");
            foreach (var r in dia)
            {
                int evitado = Mathf.Clamp(Mathf.RoundToInt(100f * (1f - r.Total / (float)r.semPlano)), 0, 100);
                var l = Caixa(s, "item " + (evitado >= 75 ? "item-bom" : evitado >= 45 ? "item-meio" : "item-rever"));
                Texto(l, r.ocorrencia.hora + "  " + r.ocorrencia.imprevisto.titulo, "item-titulo");
                Proteccao melhor = null;
                foreach (var x in r.faltaram) if (melhor == null || x.reducao > melhor.reducao) melhor = x;
                Texto(l, "Evitou " + evitado + "% dos danos." + (evitado < 75 && melhor != null ? " Na próxima, pense em: " + melhor.medida.titulo.ToLower() + "." : ""), "item-texto");
            }
            var b = Caixa(c, "linha-botoes");
            Botao(b, "repetir", "Tentar outro plano", "", repetir);
            Caixa(b, "cresce");
            principal = Botao(b, "rua", "Voltar à rua", "principal", rua);
        }

        // ---------- Fim da sessão ----------

        public void Fim(Negocio[] negocios, Func<Negocio, int> estrelas, int antes, int depois, int totalPerguntas, Action rua, Action menu)
        {
            Limpar();
            var c = Modal("largo");
            int soma = 0, feitos = 0;
            foreach (var n in negocios) { int e = estrelas(n); soma += e; if (e > 0) feitos++; }
            Texto(c, feitos == negocios.Length ? "A Rua do Comércio está protegida!" : "Bom trabalho, consultor!", "titulo");
            Texto(c, "Ajudou " + feitos + " de " + negocios.Length + " negócios e ganhou " + soma + " de " + negocios.Length * 3 + " estrelas.", "paragrafo");
            if (depois >= 0)
            {
                if (antes >= 0) Barra(c, "Antes", Mathf.RoundToInt(100f * antes / totalPerguntas), "cinza");
                Barra(c, "Depois", Mathf.RoundToInt(100f * depois / totalPerguntas), "verde");
            }
            Texto(c, "Comece já no seu negócio", "etiqueta");
            foreach (var t in new[] { "Faça hoje uma cópia da informação de que o negócio depende e guarde-a noutro local.", "Active a verificação em dois passos no WhatsApp e no correio electrónico.",
                                      "Escreva numa folha quem avisar e como trabalhar se o computador parar." })
                Texto(Caixa(c, "item item-bom"), t, "item-texto");
            var l = Caixa(c, "linha-botoes");
            Botao(l, "rua", "Continuar a jogar", "", rua);
            Caixa(l, "cresce");
            principal = Botao(l, "menu", "Menu inicial", "principal", menu);
        }
    }
}
