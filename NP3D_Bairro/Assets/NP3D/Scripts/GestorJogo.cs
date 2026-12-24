using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NP3D
{
    public enum Estado { Menu, Questionario, Rua, Conversa, Diagnostico, Plano, Imprevistos, Resultado, Fim }

    /// Conduz o jogo de um estado para o outro: menu, rua, diagnóstico, plano, dia de imprevistos e resultado.
    public class GestorJogo : MonoBehaviour
    {
        [Header("Conteúdos")]
        public Negocio[] negocios;
        public Medida[] medidas;
        public Questionario questionario;

        [Header("Cena (pela mesma ordem dos negócios)")]
        public Sala[] salas;
        public Transform[] entradas;
        public GameObject[] marcadores;
        public GameObject[] marcadoresFeitos;

        [Header("Ligações")]
        public Jogador jogador;
        public CamaraJogo camara;
        public InterfaceJogo ui;
        public Sons sons;

        public Estado Actual { get; private set; }
        public bool Ocupado { get; private set; }
        public int Indice { get; private set; }

        Negocio negocio;
        int[] respostas;
        readonly HashSet<Medida> plano = new HashSet<Medida>();
        readonly List<ResultadoImprevisto> dia = new List<ResultadoImprevisto>();
        int dados, actividade, confianca, perto = -1;
        float rolo;
        bool emPausa, janelaAberta;

        void Start()
        {
            QualitySettings.vSyncCount = 0;          // em placas integradas, o vSync baixa para 30 imagens por segundo
            Application.targetFrameRate = Progresso.Web ? -1 : 60;   // o navegador decide o ritmo
            ecraNativo = new Vector2Int(Screen.width, Screen.height);
            if (Progresso.Movel) Screen.sleepTimeout = SleepTimeout.NeverSleep;
            AplicarImagem();
            camara.sobreInterface = ui.SobreInterface;
            ui.aoClicar = sons.Clique;
            CarroAutomatico.DefinirJogador(jogador.transform);
            foreach (var s in salas) s.gameObject.SetActive(false);
            MostrarMenu();
        }

        Vector2Int ecraNativo;

        void AplicarImagem()
        {
            if (Application.isMobilePlatform && !Progresso.Web)
            {
                // Os telefones têm ecrãs com muitos pontos: desenhar menos poupa bateria e dá fluidez
                int lado = Mathf.Min(ecraNativo.x, ecraNativo.y), altura = Mathf.Min(lado, Progresso.ImagemRapida ? 720 : 1080);
                Screen.SetResolution(Mathf.RoundToInt(Mathf.Max(ecraNativo.x, ecraNativo.y) * altura / (float)lado), altura, true);
            }
            QualitySettings.antiAliasing = Progresso.ImagemRapida ? 0 : 2;
            camara.GetComponent<AcabamentoImagem>().DefinirRapido(Progresso.ImagemRapida);
            camara.AcertarSombras();
        }

        int Feitos { get { int n = 0; foreach (var x in negocios) if (Progresso.Estrelas(x) > 0) n++; return n; } }
        int TotalEstrelas { get { int n = 0; foreach (var x in negocios) n += Progresso.Estrelas(x); return n; } }

        /// Fecha a cortina, faz a mudança e volta a abrir.
        void Mudar(Action accao)
        {
            if (Ocupado) return;
            StartCoroutine(FazerMudanca(accao));
        }

        IEnumerator FazerMudanca(Action accao)
        {
            Ocupado = true;
            jogador.activo = false;
            ui.Cortina(true);
            yield return new WaitForSecondsRealtime(0.32f);
            Ocupado = false;
            accao();
            yield return null;
            ui.Cortina(false);
        }

        // ---------- Menu ----------

        void MostrarMenu()
        {
            Actual = Estado.Menu;
            SairDaSala();
            jogador.activo = false;
            camara.VerMaqueta();
            AcertarMarcadores();
            bool tem = Feitos > 0;
            ui.Menu(tem, Feitos, negocios.Length, TotalEstrelas, Jogar, ComoJogar, Sobre,
                () => ui.Confirmar("Recomeçar do zero?", "As estrelas e as respostas guardadas neste computador serão apagadas.", "Apagar", () => { Progresso.Apagar(negocios); MostrarMenu(); }, MostrarMenu),
                Progresso.Web ? (Action)null : Sair);      // no navegador fecha-se o separador
        }

        static void Sair()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }

        void Jogar()
        {
            if (Progresso.ViuConvite) { Mudar(() => MostrarRua(true)); return; }
            Actual = Estado.Questionario;
            ui.ConviteQuestionario(true, () => { Progresso.ViuConvite = true; Perguntar(true, 0, new int[questionario.perguntas.Length]); },
                () => { Progresso.ViuConvite = true; Mudar(() => MostrarRua(true)); });
        }

        void ComoJogar()
        {
            ui.Informacao("Como jogar", new[]
            {
                (Progresso.Movel ? "1. Ande pela Rua do Comércio com a alavanca e aproxime-se de um negócio com o marcador vermelho. Toque em \"Entrar\"."
                                 : "1. Ande pela Rua do Comércio (WASD ou setas) e aproxime-se de um negócio com o marcador vermelho. Carregue em E para entrar.") + " Também pode escolher em \"Negócios\".",
                "2. Diagnóstico: converse com a pessoa e investigue os seis pontos marcados com \"?\". Decida se cada um é um risco ou se está bem.",
                "3. Plano: escolha as medidas que cabem no orçamento. O dinheiro não chega para tudo, por isso pense no que protege aquilo de que o negócio depende.",
                "4. Dia de imprevistos: decida o que fazer em quatro situações. No fim vê o que o plano evitou.",
                "Pode repetir cada negócio com outro plano. Não há castigos: errar aqui serve para acertar no negócio a sério.",
                Progresso.Movel ? "Toques: empurre a alavanca até ao fim para correr. Arraste um dedo no ecrã para rodar a vista e afaste dois dedos para aproximar. Se o jogo estiver lento, mude a imagem para \"rápida\" na pausa." :
                "Teclas: Shift corre, Q e R (ou arrastar o rato) rodam a vista, a roda aproxima, Esc abre a pausa, e os números escolhem as respostas. Se o jogo estiver lento, mude a imagem para \"rápida\" na pausa."
            }, "Percebi", MostrarMenu);
        }

        void Sobre()
        {
            ui.Informacao("Sobre o projecto", new[]
            {
                "NP3D: Negócio Protegido é um protótipo de software educativo do Grupo G8, da disciplina de Software Educativo III do ISCED-Huíla, ano lectivo 2026/2027.",
                Progresso.Web ? "Versão para o navegador, publicada pelo grupo." : "Grupo: Chaquira Caunda, Bruno Kaluwawala, Domingos Luemba e Nelson Matete. Docente: Tomás Lucas Selombo.",
                "Os conteúdos seguem as seis funções do NIST Cybersecurity Framework 2.0 (Small Business Quick-Start Guide, NIST SP 1300): Governar, Identificar, Proteger, Detectar, Responder e Recuperar. A protecção de dados pessoais em Angola é regulada pela Lei n.º 22/11, de 17 de Junho.",
                "Todas as pessoas, negócios, mensagens, preços e acontecimentos são fictícios. Os ataques são apenas representados: o jogo não contém código malicioso nem usa redes reais.",
                Progresso.Web ? "O progresso fica guardado só neste navegador. Não pedimos nomes, contas nem palavras-passe."
                              : "O jogo funciona sem internet. O progresso e um registo anónimo de pontos ficam só neste computador, em: " + Progresso.FicheiroRegisto.Replace('/', '\\')
            }, "Fechar", MostrarMenu);
        }

        // ---------- Questionário ----------

        void Perguntar(bool antes, int i, int[] r)
        {
            Actual = Estado.Questionario;
            if (i < r.Length)
            {
                ui.PerguntaQuestionario(questionario.perguntas[i], i + 1, r.Length, e => { r[i] = e; Perguntar(antes, i + 1, r); });
                return;
            }
            int certas = 0;
            for (int k = 0; k < r.Length; k++) if (r[k] == questionario.perguntas[k].certa) certas++;
            Progresso.Registar(antes ? "questionario_antes" : "questionario_depois", "", -1, -1, -1, certas);
            if (antes) { Progresso.Antes = certas; Mudar(() => MostrarRua(true)); return; }
            Progresso.Depois = certas;
            sons.Fim();
            ui.ResultadoQuestionario(questionario, r, Progresso.Antes, certas, MostrarFim);
        }

        // ---------- Rua ----------

        void MostrarRua(bool inicio)
        {
            Actual = Estado.Rua;
            SairDaSala();
            AcertarMarcadores();
            if (inicio) jogador.IrPara(new Vector3(-2.2f, 0.3f, -5.2f), 0f);
            perto = -1;
            camara.VerRua(jogador.transform);
            jogador.activo = true;
            ui.Rua(Feitos, negocios.Length, TotalEstrelas, AbrirLista, TerminarSessao, Pausar);
            if (inicio && Feitos == 0) ui.Avisar("Bem-vindo à Rua do Comércio! Os marcadores vermelhos mostram quem precisa de ajuda.");
        }

        void AcertarMarcadores()
        {
            for (int i = 0; i < marcadores.Length; i++) 
            {
                bool f = Progresso.Estrelas(negocios[i]) > 0;
                marcadores[i].SetActive(!f);
                marcadoresFeitos[i].SetActive(f);
                // O primeiro filho é o marcador do telhado (visto no menu) e o segundo é o da porta (visto na rua)
                foreach (var m in new[] { marcadores[i].transform, marcadoresFeitos[i].transform })
                {
                    m.GetChild(0).gameObject.SetActive(Actual == Estado.Menu);
                    m.GetChild(1).gameObject.SetActive(Actual != Estado.Menu);
                }
            }
        }

        void AbrirLista()
        {
            if (Ocupado || emPausa) return;
            janelaAberta = true; jogador.activo = false;
            ui.ListaNegocios(negocios, Progresso.Estrelas, i => { janelaAberta = false; Entrar(i); }, () => { janelaAberta = false; jogador.activo = true; });
        }

        void Update()
        {
            camara.podeArrastar = ui.teclado && !janelaAberta && !emPausa && (Application.isMobilePlatform || !ui.RatoNaInterface());
            jogador.alavanca = ui.Alavanca;
            if (Ocupado) return;
            bool tecla = ui.teclado;
            if (tecla && emPausa && Input.GetKeyDown(KeyCode.Escape)) { ui.Clicar("continuar"); return; }
            if (tecla && Input.GetKeyDown(KeyCode.Escape) && !emPausa && !janelaAberta && Actual != Estado.Menu && Actual != Estado.Questionario && Actual != Estado.Resultado && Actual != Estado.Fim) Pausar();
            if (Actual != Estado.Rua || janelaAberta || emPausa) return;

            int melhor = -1;
            float d = 3.4f;
            for (int i = 0; i < entradas.Length; i++)
            {
                float x = Vector3.Distance(jogador.transform.position, entradas[i].position);
                if (x < d) { d = x; melhor = i; }
            }
            if (melhor != perto)
            {
                perto = melhor;
                ui.ConviteEntrar(null, null);
                if (melhor >= 0) ui.ConviteEntrar(negocios[melhor].nome, () => Entrar(melhor));
            }
            if (tecla && perto >= 0 && Input.GetKeyDown(KeyCode.E)) Entrar(perto);
        }

        void Pausar()
        {
            if (emPausa || Ocupado) return;
            emPausa = true; jogador.activo = false;
            Action refazer = Actual == Estado.Rua ? () => jogador.activo = true : Redesenhar;
            ui.Pausa(Actual == Estado.Rua, Progresso.Som, Progresso.ImagemRapida, () => { emPausa = false; refazer(); },
                s => { Progresso.Som = s; AudioListener.volume = s ? 1f : 0f; },
                r => { Progresso.ImagemRapida = r; AplicarImagem(); },
                () => { emPausa = false; Mudar(() => MostrarRua(false)); },
                () => { emPausa = false; Mudar(MostrarMenu); });
        }

        /// Volta a desenhar o ecrã do estado actual (depois da pausa).
        Action Redesenhar = () => { };

        void Desenhar(Action ecra) { Redesenhar = ecra; ecra(); }

        // ---------- Dentro do negócio ----------

        void Entrar(int i)
        {
            Mudar(() =>
            {
                Indice = i;
                negocio = negocios[i];
                respostas = new int[negocio.pontos.Length];
                for (int k = 0; k < respostas.Length; k++) respostas[k] = -1;
                plano.Clear();
                var e = entradas[i];
                jogador.IrPara(e.position + Vector3.up * 0.3f, e.eulerAngles.y);
                for (int k = 0; k < salas.Length; k++) salas[k].gameObject.SetActive(k == i);
                camara.margemDireita = 0f;
                camara.VerSala(salas[i].transform.position);
                Conversar(0);
            });
        }

        void SairDaSala()
        {
            foreach (var s in salas) s.gameObject.SetActive(false);
        }

        void Conversar(int fala)
        {
            Actual = Estado.Conversa;
            Desenhar(() => ui.Conversa(negocio, fala, () => { if (fala + 1 < negocio.conversa.Length) Conversar(fala + 1); else Diagnosticar(); }, Pausar));
        }

        void Diagnosticar()
        {
            Actual = Estado.Diagnostico;
            camara.margemDireita = 0.33f;
            Desenhar(() => ui.Diagnostico(negocio, respostas, salas[Indice].Ancora, Investigar, () => Planear(true), Pausar));
        }

        void Investigar(int i)
        {
            var p = negocio.pontos[i];
            ui.PontoDiagnostico(p, respostas[i], risco =>
            {
                respostas[i] = risco ? 1 : 0;
                if (risco == p.risco) sons.Certo(); else sons.Rever();
                ui.PontoDiagnostico(p, respostas[i], null, Diagnosticar);
            }, Diagnosticar);
        }

        int PontosDiagnostico()
        {
            int c = 0;
            for (int i = 0; i < respostas.Length; i++) if ((respostas[i] == 1) == negocio.pontos[i].risco) c++;
            return Mathf.RoundToInt(100f * c / respostas.Length);
        }

        void Planear(bool doInicio)
        {
            Actual = Estado.Plano;
            if (doInicio) rolo = 0f;
            var sugeridas = new HashSet<Medida>();
            foreach (var p in negocio.pontos) if (p.risco && p.medida != null) sugeridas.Add(p.medida);
            Desenhar(() => ui.Plano(negocio, medidas, plano, sugeridas, AlternarMedida, ComecarDia, Pausar, rolo, v => rolo = v));
        }

        void AlternarMedida(Medida m)
        {
            if (plano.Remove(m)) plano.RemoveWhere(x => x.requer == m);      // sem cópias não há nada para testar
            else if (Simulacao.Custo(plano) + m.custo <= negocio.orcamento && (m.requer == null || plano.Contains(m.requer))) plano.Add(m);
            Planear(false);
        }

        void ComecarDia()
        {
            if (plano.Count == 0)
            {
                ui.Confirmar("Começar sem plano?", "Ainda não escolheu nenhuma medida. O dia vai ser mais difícil.", "Começar assim", IniciarDia, () => Planear(false));
                return;
            }
            IniciarDia();
        }

        void IniciarDia()
        {
            dia.Clear();
            dados = actividade = confianca = 100;
            Actual = Estado.Imprevistos;
            camara.margemDireita = 0.37f;
            Acontecer(0);
        }

        void Acontecer(int i)
        {
            if (i >= negocio.dia.Length) { MostrarResultado(); return; }
            sons.Alerta();
            var o = negocio.dia[i];
            Desenhar(() => ui.Acontecimento(o, i + 1, negocio.dia.Length, dados, actividade, confianca, e => Decidir(i, e), Pausar));
        }

        void Decidir(int i, int opcao)
        {
            var r = Simulacao.Resolver(negocio.dia[i], plano, opcao);
            dia.Add(r);
            dados = Mathf.Max(0, dados - r.dados);
            actividade = Mathf.Max(0, actividade - r.actividade);
            confianca = Mathf.Max(0, confianca - r.confianca);
            if (r.escolha.qualidade == 2) sons.Certo(); else sons.Rever();
            Desenhar(() => ui.ResultadoAcontecimento(r, i == negocio.dia.Length - 1, dados, actividade, confianca, () => Acontecer(i + 1), Pausar));
        }

        void MostrarResultado()
        {
            Actual = Estado.Resultado;
            int d = PontosDiagnostico(), p = Simulacao.PontosPlano(dia), r = Simulacao.PontosResposta(dia), f = Simulacao.PontosFinais(d, p, r), antes = Progresso.Pontos(negocio);
            Progresso.Guardar(negocio, f);
            Progresso.Registar("negocio", negocio.nome, d, p, r, f);
            sons.Fim();
            ui.Resultado(negocio, d, p, r, dia, dados, actividade, confianca, antes, () => Planear(true), () => Mudar(() => MostrarRua(false)));
        }

        // ---------- Fim ----------

        void TerminarSessao()
        {
            if (Ocupado) return;
            jogador.activo = false;
            Actual = Estado.Questionario;
            ui.ConviteQuestionario(false, () => Perguntar(false, 0, new int[questionario.perguntas.Length]), MostrarFim);
        }

        void MostrarFim()
        {
            Actual = Estado.Fim;
            ui.Fim(negocios, Progresso.Estrelas, Progresso.Antes, Progresso.Depois, questionario.perguntas.Length, () => Mudar(() => MostrarRua(false)), () => Mudar(MostrarMenu));
        }
    }
}
