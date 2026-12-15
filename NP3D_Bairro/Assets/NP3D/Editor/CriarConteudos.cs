#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using O = NP3D.ObjectoSala;

namespace NP3D.EditorTools
{
    /// Menu NP3D > Repor conteúdos originais.
    /// Escreve os textos e números do jogo em ficheiros (ScriptableObjects) na pasta Assets/NP3D/Dados.
    /// Depois disso, os textos podem ser mudados no Inspector, sem tocar em código.
    public static class CriarConteudos
    {
        public const string Pasta = "Assets/NP3D/Dados";
        static readonly Dictionary<string, Medida> medidas = new Dictionary<string, Medida>();
        static readonly Dictionary<string, Imprevisto> imprevistos = new Dictionary<string, Imprevisto>();

        [MenuItem("NP3D/Repor conteúdos originais")]
        static void Repor()
        {
            if (EditorUtility.DisplayDialog("NP3D", "Isto apaga as alterações feitas aos textos em Assets/NP3D/Dados. Continuar?", "Repor", "Cancelar")) Criar();
        }

        public static void CriarSeFaltar()
        {
            if (AssetDatabase.LoadAssetAtPath<Questionario>(Pasta + "/Questionario.asset") == null) Criar();
        }

        public static void Criar()
        {
            foreach (var p in new[] { "", "/Medidas", "/Imprevistos", "/Negocios" })
            {
                string c = Pasta + p;
                if (!AssetDatabase.IsValidFolder(c)) AssetDatabase.CreateFolder(System.IO.Path.GetDirectoryName(c).Replace('\\', '/'), System.IO.Path.GetFileName(c));
            }
            medidas.Clear();
            imprevistos.Clear();
            Medidas();
            Imprevistos();
            Negocios();
            Perguntas();
            AssetDatabase.SaveAssets();
            Debug.Log("NP3D: conteúdos criados em " + Pasta);
        }

        static T Obter<T>(string caminho) where T : ScriptableObject
        {
            caminho = Pasta + "/" + caminho + ".asset";
            var a = AssetDatabase.LoadAssetAtPath<T>(caminho);
            if (a == null) { a = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(a, caminho); }
            EditorUtility.SetDirty(a);
            return a;
        }

        // ---------- Medidas (custos fictícios) ----------

        static void M(string id, string titulo, int custo, FuncaoNIST f, string descricao, string requer = null)
        {
            var m = Obter<Medida>("Medidas/" + id);
            m.titulo = titulo; m.custo = custo; m.funcao = f; m.descricao = descricao;
            m.requer = requer == null ? null : medidas[requer];
            medidas[id] = m;
        }

        static void Medidas()
        {
            M("responsavel", "Responsável e regras simples", 5000, FuncaoNIST.Governar, "Uma pessoa fica encarregue da segurança e há uma folha com as regras da casa.");
            M("confirmar", "Confirmar pagamentos na conta", 5000, FuncaoNIST.Governar, "Nenhum produto sai sem o dinheiro aparecer na conta do negócio. O comprovativo do cliente não chega.");
            M("contas", "Uma conta para cada pessoa", 10000, FuncaoNIST.Proteger, "Cada colaborador entra com a sua conta e só vê o que precisa.");
            M("doispassos", "Verificação em dois passos", 5000, FuncaoNIST.Proteger, "Para entrar numa conta é preciso também um código ou uma confirmação no telemóvel.");
            M("actualizacoes", "Actualizações e antivírus", 15000, FuncaoNIST.Proteger, "Os programas actualizam-se sozinhos e os ficheiros são verificados.");
            M("formacao", "Formação da equipa contra burlas", 20000, FuncaoNIST.Proteger, "Uma sessão curta para toda a equipa reconhecer mensagens e chamadas falsas.");
            M("wifi", "Rede Wi-Fi separada para clientes", 15000, FuncaoNIST.Proteger, "Os clientes usam uma rede e os computadores do negócio usam outra.");
            M("cifrar", "Bloqueio e cifra dos equipamentos", 20000, FuncaoNIST.Proteger, "Quem levar o equipamento não consegue ler o que está lá dentro. Inclui um cabo de segurança.");
            M("armario", "Armário com chave para as fichas", 25000, FuncaoNIST.Proteger, "As fichas em papel ficam fechadas e só quem precisa tem a chave.");
            M("alertas", "Alertas e registo de acessos", 10000, FuncaoNIST.Detectar, "O sistema regista quem entrou e avisa quando há um acesso estranho.");
            M("camara", "Câmara de vigilância", 80000, FuncaoNIST.Detectar, "Grava a entrada do negócio. Ajuda a perceber o que aconteceu, mas não protege a informação.");
            M("plano", "Plano de continuidade em papel", 10000, FuncaoNIST.Responder, "Uma folha com os contactos, os primeiros passos e a forma de trabalhar sem computador.");
            M("copias", "Cópias de segurança semanais", 40000, FuncaoNIST.Recuperar, "Um disco externo, guardado noutro local, com uma cópia da informação importante.");
            M("restauro", "Testar a recuperação das cópias", 5000, FuncaoNIST.Recuperar, "Uma vez por mês recupera-se um ficheiro, para ter a certeza de que a cópia serve.", "copias");
            M("ups", "Bateria de reserva (UPS)", 45000, FuncaoNIST.Recuperar, "Dá tempo para guardar o trabalho e fechar tudo com calma quando a energia falta.");
            M("computador", "Computador novo topo de gama", 250000, FuncaoNIST.Proteger, "É rápido e bonito, mas sozinho não protege a informação.");
        }

        // ---------- Imprevistos ----------

        static Proteccao P(string id, float r, string efeito) { return new Proteccao { medida = medidas[id], reducao = r, efeito = efeito }; }
        static Opcao Op(int q, string texto, string comentario) { return new Opcao { qualidade = q, texto = texto, comentario = comentario }; }

        static void I(string id, string titulo, string descricao, int dados, int actividade, int confianca, Proteccao[] prot, Opcao[] opcoes, string aprender)
        {
            var i = Obter<Imprevisto>("Imprevistos/" + id);
            i.titulo = titulo; i.descricao = descricao;
            i.danoDados = dados; i.danoActividade = actividade; i.danoConfianca = confianca;
            i.proteccoes = prot; i.opcoes = opcoes; i.aprender = aprender;
            imprevistos[id] = i;
        }

        static void Imprevistos()
        {
            I("avaria", "O computador não arranca", "O ecrã ficou preto e ouve-se um estalido. O disco avariou.", 55, 35, 10,
                new[] { P("copias", 0.7f, "A cópia da semana passada estava guardada noutro local."), P("restauro", 0.5f, "A cópia já tinha sido testada e abriu à primeira."), P("plano", 0.3f, "A equipa passou logo ao registo em papel.") },
                new[] {
                    Op(0, "Ligar e desligar várias vezes até arrancar", "Insistir num disco avariado pode estragar o que ainda se podia salvar."),
                    Op(2, "Registar as vendas em papel e chamar um técnico", "O negócio continua aberto e o disco não sofre mais."),
                    Op(1, "Fechar as portas até o computador estar arranjado", "O disco fica protegido, mas perde-se um dia de trabalho.") },
                "Todos os discos avariam um dia. O que decide o prejuízo é haver uma cópia recente noutro local.");

            I("roubo", "Levaram o portátil", "Num momento de confusão, alguém saiu com o portátil do balcão.", 45, 25, 30,
                new[] { P("cifrar", 0.6f, "O portátil está cifrado: quem o levou não consegue ler nada."), P("copias", 0.35f, "A informação continua na cópia de segurança."), P("plano", 0.2f, "A folha de contactos dizia quem avisar primeiro."), P("camara", 0.15f, "A gravação ajudou a polícia a perceber a hora e o modo.") },
                new[] {
                    Op(2, "Participar à polícia, mudar os acessos e avisar quem foi afectado", "Agir depressa corta o acesso às contas e mostra respeito pelos clientes."),
                    Op(1, "Comprar outro portátil e continuar a trabalhar", "O trabalho recomeça, mas as contas continuam abertas no portátil roubado."),
                    Op(0, "Pôr nas redes sociais o nome de um suspeito", "Acusar sem provas pode prejudicar um inocente e não recupera nada.") },
                "O equipamento substitui-se. A informação que lá estava é que precisa de estar cifrada e copiada.");

            I("burla", "Mensagem urgente do \"banco\"", "Chega uma mensagem: a conta será bloqueada em 30 minutos se não for enviado o código que acabou de chegar.", 20, 40, 25,
                new[] { P("formacao", 0.6f, "A equipa reconheceu a pressa e o pedido de código como sinais de burla."), P("doispassos", 0.4f, "Sem a segunda confirmação, não conseguiram entrar na conta.") },
                new[] {
                    Op(0, "Enviar o código para não perder a conta", "Um código de confirmação nunca se partilha. Nenhum banco o pede por mensagem."),
                    Op(1, "Apagar a mensagem e não dizer nada", "Não caiu na burla, mas o resto da equipa pode cair amanhã."),
                    Op(2, "Ligar para o número oficial do banco e avisar a equipa", "Confirmar por um canal conhecido desfaz a burla e protege os colegas.") },
                "Pressa, medo e pedido de códigos são os três sinais mais comuns de burla.");

            I("comprovativo", "Um comprovativo que parece certo", "Um cliente com pressa mostra no telemóvel o comprovativo de uma transferência de 85 000 Kz.", 0, 50, 15,
                new[] { P("confirmar", 0.75f, "A regra da casa é clara: só conta o que aparece na conta do negócio."), P("formacao", 0.3f, "A equipa sabe que uma imagem pode ser alterada.") },
                new[] {
                    Op(2, "Ver na conta do negócio se o dinheiro entrou", "Leva um minuto e evita o prejuízo. Um cliente sério compreende."),
                    Op(0, "Entregar já, porque há fila", "A imagem era falsa e o produto já saiu."),
                    Op(1, "Recusar todos os pagamentos por transferência", "Evita esta burla, mas afasta muitos clientes honestos.") },
                "Um comprovativo é só uma imagem. O que conta é o dinheiro na conta.");

            I("energia", "Faltou a energia", "A luz foi-se a meio do trabalho e não se sabe quando volta.", 20, 50, 10,
                new[] { P("ups", 0.65f, "A bateria deu tempo para guardar tudo e atender quem estava na fila."), P("plano", 0.35f, "Os impressos em papel estavam prontos a usar."), P("copias", 0.15f, "O que se perdeu hoje estava quase todo na cópia.") },
                new[] {
                    Op(1, "Mandar os clientes embora e esperar", "Ninguém se engana nas contas, mas o dia pára."),
                    Op(2, "Guardar o trabalho, desligar os aparelhos e atender em papel", "Protege os aparelhos quando a energia voltar e mantém o serviço."),
                    Op(0, "Deixar tudo ligado para continuar quando voltar", "O pico do regresso da energia pode queimar os aparelhos.") },
                "A falta de energia não é azar, é um risco conhecido. Pode ser preparada.");

            I("malicioso", "Os ficheiros não abrem", "Alguém ligou uma pen desconhecida. Agora os ficheiros têm nomes estranhos e um aviso pede dinheiro para os devolver.", 55, 40, 15,
                new[] { P("copias", 0.55f, "Os ficheiros bons estavam no disco externo, desligado do computador."), P("actualizacoes", 0.5f, "O antivírus travou o programa antes de chegar a todos os ficheiros."), P("alertas", 0.15f, "O aviso chegou cedo e poupou tempo.") },
                new[] {
                    Op(0, "Pagar o que pedem", "Pagar não garante nada e mostra que vale a pena voltar a atacar."),
                    Op(1, "Apagar tudo e começar do zero", "Limpa o computador, mas destrói ficheiros que talvez se salvassem."),
                    Op(2, "Desligar da rede, não mexer mais e chamar um técnico", "Isolar o computador impede que o problema passe para os outros.") },
                "Pen de origem desconhecida não se liga. E uma cópia fora do computador vale mais do que qualquer resgate.");

            I("partilhada", "Quem apagou os registos?", "Faltam registos de ontem. Toda a gente entra com a mesma conta, por isso ninguém sabe o que se passou.", 30, 20, 30,
                new[] { P("contas", 0.65f, "Com contas individuais, viu-se logo que foi um engano e quem podia ajudar a corrigi-lo."), P("alertas", 0.35f, "O registo de acessos mostrou a hora exacta."), P("responsavel", 0.15f, "Havia uma pessoa encarregue de tratar do assunto.") },
                new[] {
                    Op(0, "Acusar o colaborador mais novo", "Sem provas, perde-se a confiança da equipa e o erro repete-se."),
                    Op(2, "Reunir a equipa, perceber o que aconteceu e separar os acessos", "Procura-se a causa e não um culpado. Assim as pessoas falam dos erros."),
                    Op(1, "Escrever os registos de novo e seguir em frente", "O trabalho fica feito, mas a causa continua lá.") },
                "Quando a conta é de todos, a responsabilidade não é de ninguém.");

            I("fichas", "Uma ficha à vista de todos", "Um visitante fotografou uma ficha com dados pessoais que estava em cima do balcão.", 20, 5, 60,
                new[] { P("armario", 0.65f, "As fichas estavam fechadas. À vista ficou só um papel sem dados importantes."), P("responsavel", 0.3f, "As regras da casa diziam como agir nestes casos.") },
                new[] {
                    Op(2, "Falar com a pessoa da ficha, explicar e guardar as restantes", "Dizer a verdade cedo protege a pessoa e a reputação do negócio."),
                    Op(0, "Fingir que não aconteceu", "Quando a pessoa souber por outros, a confiança perde-se de vez."),
                    Op(1, "Pedir ao visitante para apagar a fotografia", "É um bom começo, mas a pessoa da ficha tem o direito de saber.") },
                "Os dados pessoais pertencem às pessoas. Em Angola, a Lei n.º 22/11 protege-os.");

            I("visitante", "Um curioso na rede", "Um cliente ligado ao Wi-Fi encontrou a pasta partilhada do negócio e abriu ficheiros.", 40, 10, 30,
                new[] { P("wifi", 0.7f, "Na rede dos clientes não se vê nenhum computador do negócio."), P("contas", 0.25f, "A pasta pedia uma conta, e a maior parte ficou fechada."), P("alertas", 0.2f, "Apareceu um aviso de acesso estranho.") },
                new[] {
                    Op(1, "Desligar o Wi-Fi para sempre", "Resolve hoje, mas os clientes perdem um serviço útil."),
                    Op(0, "Não fazer nada, era só um curioso", "Hoje foi um curioso. Amanhã pode ser alguém com más intenções."),
                    Op(2, "Fechar a partilha, mudar a chave do Wi-Fi e ver o que foi aberto", "Primeiro fecha-se a porta e depois percebe-se o que saiu.") },
                "Quem se liga à mesma rede fica dentro de casa. Os clientes devem ter uma rede só para eles.");

            I("conta", "O WhatsApp do negócio foi tomado", "Os clientes estão a receber pedidos de dinheiro enviados do número do negócio.", 15, 30, 55,
                new[] { P("doispassos", 0.7f, "O PIN de confirmação impediu que registassem a conta noutro telemóvel."), P("formacao", 0.3f, "A equipa não partilhou o código que chegou por SMS."), P("plano", 0.2f, "A lista de contactos em papel permitiu avisar os clientes.") },
                new[] {
                    Op(0, "Esperar que passe", "Enquanto se espera, mais clientes podem perder dinheiro."),
                    Op(2, "Avisar os clientes por outro meio e recuperar a conta na aplicação", "O aviso rápido é o que mais protege os clientes."),
                    Op(1, "Arranjar um número novo sem avisar", "O negócio volta a comunicar, mas a burla continua no número antigo.") },
                "Para muitos negócios, o telemóvel é a loja. Merece o mesmo cuidado que a porta da rua.");
        }

        // ---------- Negócios ----------

        static Ponto Risco(O o, string titulo, string obs, string expl, string medida)
        { return new Ponto { objecto = o, titulo = titulo, observacao = obs, risco = true, explicacao = expl, medida = medidas[medida] }; }
        static Ponto Bem(O o, string titulo, string obs, string expl)
        { return new Ponto { objecto = o, titulo = titulo, observacao = obs, risco = false, explicacao = expl }; }
        static Ocorrencia H(string hora, string id, string contexto) { return new Ocorrencia { hora = hora, imprevisto = imprevistos[id], contexto = contexto }; }

        static void N(string id, string nome, string pessoa, string papel, int orcamento, string depende, string[] conversa, Ponto[] pontos, Ocorrencia[] dia)
        {
            var n = Obter<Negocio>("Negocios/" + id);
            n.nome = nome; n.pessoa = pessoa; n.papel = papel; n.orcamento = orcamento; n.depende = depende;
            n.conversa = conversa; n.pontos = pontos; n.dia = dia;
        }

        static void Negocios()
        {
            N("Farmacia", "Farmácia Vida+", "Dona Rosa", "Dona da farmácia", 100000, "A facturação, o stock de medicamentos e as encomendas que chegam pelo WhatsApp.",
                new[] { "Bem-vindo! Sou a Rosa. Tenho três colaboradores e um computador que faz tudo: facturas, stock e encomendas.",
                        "Na semana passada a farmácia da outra rua perdeu os registos de um ano. Fiquei a pensar: e se fosse comigo?",
                        "Veja à vontade e diga-me o que está bem e o que me pode trazer problemas. O dinheiro é pouco, por isso quero saber o que fazer primeiro." },
                new[] {
                    Risco(O.Computador, "Computador do balcão", "É o único computador. As facturas e o stock estão só aqui.", "Se este computador avariar, perde-se tudo. É preciso uma cópia guardada noutro local.", "copias"),
                    Risco(O.Telemovel, "Telemóvel das encomendas", "O WhatsApp recebe encomendas todo o dia. Nunca foi activado o PIN de confirmação.", "Sem o segundo passo, quem conseguir o código de SMS fica com a conta.", "doispassos"),
                    Risco(O.Tomada, "Extensão eléctrica", "O computador e o frigorífico estão na mesma extensão. Quando a luz falta, o computador apaga-se.", "Um corte a meio de uma factura pode estragar ficheiros e parar as vendas.", "ups"),
                    Bem(O.Arquivo, "Arquivo das receitas", "As receitas em papel estão num arquivo fechado. Só a Dona Rosa tem a chave.", "Muito bem. Os dados de saúde são sensíveis e estão guardados."),
                    Bem(O.Router, "Router da internet", "A chave do Wi-Fi é longa, foi mudada na instalação e não é dada aos clientes.", "Muito bem. Só a equipa usa esta rede."),
                    Risco(O.Papel, "Aviso na parede", "Um papel diz: \"Se o banco mandar mensagem, responder logo para não bloquear a conta\".", "Este conselho ajuda os burlões. A equipa precisa de saber reconhecer mensagens falsas.", "formacao") },
                new[] { H("08:30", "burla", "A Dona Rosa está a abrir a caixa."), H("11:00", "avaria", "Há cinco clientes na fila."), H("14:20", "conta", "Uma cliente antiga liga, preocupada."), H("17:10", "energia", "Todo o bairro ficou às escuras.") });

            N("Reprografia", "Reprografia Copia Já", "Edson", "Colaborador da reprografia", 85000, "Os ficheiros dos clientes, a impressora e o registo dos trabalhos a entregar.",
                new[] { "Olá! Eu sou o Edson. Aqui passam estudantes o dia inteiro, cada um com a sua pen.",
                        "Somos três a usar o mesmo computador. Na confusão, às vezes desaparece um trabalho e ninguém sabe como.",
                        "O patrão deu um orçamento pequeno. Ajude-me a mostrar-lhe por onde começar." },
                new[] {
                    Risco(O.Disco, "Pens dos clientes", "As pens são abertas directamente no computador principal. Não há antivírus activo.", "Uma pen pode trazer um programa malicioso. É preciso verificar antes de abrir.", "actualizacoes"),
                    Risco(O.Computador, "Computador da loja", "A conta chama-se \"loja\" e é usada por todos, com a sessão sempre aberta.", "Com uma conta única não se sabe quem fez o quê, e todos podem apagar tudo.", "contas"),
                    Risco(O.Telemovel, "Pagamentos por transferência", "Os clientes mostram o comprovativo no telemóvel e levam logo o trabalho.", "Um comprovativo pode ser falso. O que conta é o dinheiro entrar na conta.", "confirmar"),
                    Bem(O.Papel, "Tabela de preços", "Na parede está só a tabela de preços e o horário.", "Está bem. Não há informação sensível à vista."),
                    Bem(O.Porta, "Porta das traseiras", "Tem fechadura nova e fica sempre trancada durante o dia.", "Muito bem. A segurança também passa pelas portas."),
                    Risco(O.Arquivo, "Trabalhos guardados", "As teses e os trabalhos dos clientes estão só no disco do computador.", "Se o disco avariar, perdem-se os trabalhos de muita gente.", "copias") },
                new[] { H("09:00", "partilhada", "Um estudante vem buscar um trabalho que já não aparece."), H("10:45", "comprovativo", "São 200 cópias encadernadas."), H("13:30", "malicioso", "Era a pen de um cliente com pressa."), H("16:00", "avaria", "É véspera de entrega de trabalhos.") });

            N("CyberCafe", "Cyber Ponto Net", "Senhor Paulino", "Dono do cyber café", 95000, "A ligação à internet, os computadores dos clientes e o programa que conta o tempo.",
                new[] { "Boa tarde! Paulino, às ordens. Tenho aqui computadores para os clientes e Wi-Fi para quem traz telemóvel.",
                        "É tudo a mesma rede, assim dá menos trabalho. Mas ultimamente a internet anda estranha.",
                        "Quero que os clientes se sintam seguros aqui. O que tenho de mudar?" },
                new[] {
                    Risco(O.Router, "Router e Wi-Fi", "Os clientes e o computador da caixa usam a mesma rede, com a mesma chave.", "Quem está no Wi-Fi consegue ver o computador da caixa. As redes devem estar separadas.", "wifi"),
                    Risco(O.Computador, "Computador da caixa", "Aparece um aviso: \"Actualizações em atraso há 14 meses\".", "Os programas antigos têm falhas conhecidas. Actualizar é barato e evita muita coisa.", "actualizacoes"),
                    Risco(O.Papel, "Folha colada no monitor", "A folha tem a conta de administrador, igual para todos os funcionários.", "Qualquer cliente pode ler a folha. Cada pessoa deve ter a sua conta.", "contas"),
                    Risco(O.Tomada, "Quadro eléctrico", "Quando a energia falta, os computadores desligam-se todos de repente.", "O corte súbito estraga ficheiros e deixa os clientes sem o que pagaram.", "ups"),
                    Bem(O.Porta, "Entrada", "A porta vê-se bem do balcão e os computadores estão virados para a sala.", "Está bem. É fácil ajudar os clientes e notar algo estranho."),
                    Bem(O.Arquivo, "Registo de clientes", "Só é pedido o primeiro nome. A folha é destruída no fim do dia.", "Muito bem. Guardar só os dados necessários reduz o risco.") },
                new[] { H("09:15", "visitante", "Era um estudante no Wi-Fi."), H("12:00", "malicioso", "Aconteceu no computador número 2."), H("15:10", "partilhada", "Faltam duas horas de registo da caixa."), H("18:00", "energia", "A sala está cheia.") });

            N("Clinica", "Clínica Bem-Estar", "Doutora Helena", "Directora da clínica", 110000, "As fichas dos doentes, a agenda das consultas e o portátil do consultório.",
                new[] { "Bom dia, sou a Helena. Os doentes contam-nos coisas que não contam a mais ninguém.",
                        "A recepção está sempre cheia e as fichas andam de mão em mão. Isso tira-me o sono.",
                        "Precisamos de proteger as pessoas, e não só os computadores." },
                new[] {
                    Risco(O.Arquivo, "Fichas dos doentes", "O arquivo está aberto e há fichas em cima do balcão, à vista de quem espera.", "São dados de saúde. A Lei n.º 22/11 exige cuidado especial com eles.", "armario"),
                    Risco(O.Computador, "Portátil do consultório", "O portátil não pede nada para abrir e vai para casa todos os dias.", "Se for roubado, qualquer pessoa lê as fichas. Deve estar bloqueado e cifrado.", "cifrar"),
                    Risco(O.Papel, "Plano de emergência", "Há um plano para incêndio, mas nada sobre o que fazer se o sistema parar.", "Uma folha com contactos e passos simples mantém as consultas a andar.", "plano"),
                    Risco(O.Tomada, "Tomadas do consultório", "A agenda electrónica apaga-se quando a energia falta.", "Sem agenda, as consultas param. Uma bateria de reserva dá tempo para reagir.", "ups"),
                    Bem(O.Disco, "Disco de cópias", "Há uma cópia semanal, guardada num cofre fora da clínica, e foi testada este mês.", "Excelente. Uma cópia testada e noutro local é a melhor garantia."),
                    Bem(O.Router, "Rede da clínica", "Os visitantes têm uma rede própria, separada da rede do consultório.", "Muito bem. Assim ninguém chega às fichas pela sala de espera.") },
                new[] { H("08:15", "fichas", "A sala de espera está cheia."), H("10:30", "burla", "A mensagem chegou à recepção."), H("13:45", "roubo", "Foi à hora do almoço."), H("16:30", "energia", "Faltam quatro consultas.") });

            N("Colegio", "Colégio Saber Mais", "Professor Abel", "Director do colégio", 115000, "As notas, as fichas dos alunos e os contactos dos encarregados de educação.",
                new[] { "Seja bem-vindo ao colégio! Sou o Abel. Temos 180 alunos e uma secretaria muito pequena.",
                        "As notas estão num portátil, as fichas estão em pastas e toda a gente usa o mesmo Wi-Fi.",
                        "São dados de crianças. Quero poder olhar os pais nos olhos e dizer que estão protegidos." },
                new[] {
                    Risco(O.Computador, "Portátil das notas", "Anda entre a secretaria e as salas. Não tem cifra nem cabo de segurança.", "É fácil de levar. Cifrado e bloqueado, quem o roubar não vê as notas.", "cifrar"),
                    Risco(O.Arquivo, "Fichas dos alunos", "As pastas, com moradas e contactos, estão numa estante aberta do corredor.", "São dados pessoais de menores. Devem estar fechados à chave.", "armario"),
                    Risco(O.Router, "Wi-Fi do colégio", "Alunos, professores e secretaria usam a mesma rede.", "A pasta da secretaria fica ao alcance de todos. As redes devem estar separadas.", "wifi"),
                    Risco(O.Disco, "Pen do director", "A única cópia das notas está numa pen, no mesmo saco do portátil.", "Se o saco desaparecer, vai tudo junto. A cópia deve ficar noutro local.", "copias"),
                    Bem(O.Papel, "Regras da sala de informática", "Estão afixadas, são curtas e os alunos ajudaram a escrevê-las.", "Excelente. As regras que todos entendem são as que se cumprem."),
                    Bem(O.Telemovel, "Telefone da secretaria", "Os pedidos de informação sobre alunos só são respondidos depois de confirmar quem liga.", "Muito bem. Confirmar a identidade evita que se entreguem dados a estranhos.") },
                new[] { H("07:50", "visitante", "Foi antes da primeira aula."), H("10:00", "fichas", "Há reunião de pais."), H("12:30", "roubo", "O saco estava na sala dos professores."), H("15:00", "avaria", "Faltam dois dias para entregar as notas.") });

            N("Mercearia", "Mercearia do Bairro", "Tia Joaquina", "Dona da mercearia", 60000, "O telemóvel das vendas, o caderno das dívidas e os pagamentos por transferência.",
                new[] { "Entra, entra! Eu sou a Joaquina. Computador não tenho muito, é mais o telemóvel e o meu caderno.",
                        "Mas olha que o telemóvel é a minha vida: é lá que recebo, que encomendo e que falo com as clientes.",
                        "Essas coisas de segurança são só para as grandes empresas, não são? Mostra-me lá." },
                new[] {
                    Risco(O.Telemovel, "Telemóvel das vendas", "Não tem bloqueio de ecrã e a conta do WhatsApp não tem PIN de confirmação.", "O telemóvel é o negócio. Activar o segundo passo é quase gratuito.", "doispassos"),
                    Risco(O.Papel, "Caderno das dívidas", "É o único registo do que os clientes devem. Anda sempre em cima do balcão.", "Se o caderno se perder, perde-se o dinheiro. Um plano com uma cópia semanal em papel resolve.", "plano"),
                    Risco(O.Computador, "Comprovativos no ecrã", "A sobrinha aceita as fotografias de comprovativos que os clientes mandam.", "Uma imagem pode ser alterada. É preciso confirmar sempre na conta.", "confirmar"),
                    Risco(O.Tomada, "Arca frigorífica e balança", "Tudo depende da mesma tomada. Quando a luz falta, as vendas param.", "Com impressos em papel e uma bateria de reserva, o negócio continua.", "ups"),
                    Bem(O.Porta, "Porta da loja", "Tem boa fechadura e a vizinha fica com uma chave de reserva.", "Está bem. A vizinhança de confiança também é segurança."),
                    Bem(O.Arquivo, "Facturas dos fornecedores", "Estão por ordem, numa gaveta fechada.", "Muito bem. É fácil encontrar um papel quando é preciso.") },
                new[] { H("08:00", "comprovativo", "São dois sacos de arroz e óleo."), H("10:20", "conta", "A comadre ligou a perguntar se era verdade."), H("13:00", "energia", "A arca começa a aquecer."), H("16:40", "burla", "A sobrinha é quem está ao telemóvel.") });
        }

        // ---------- Questionário antes e depois ----------

        static void Perguntas()
        {
            var q = Obter<Questionario>("Questionario");
            q.perguntas = new[]
            {
                Q("Onde deve ficar a cópia de segurança da informação importante?", 1, "Se a cópia estiver no mesmo local, um roubo ou um incêndio leva as duas.", "No mesmo computador, noutra pasta", "Noutro local, separada do computador", "Não é preciso, se o computador for novo"),
                Q("Chega uma mensagem do banco a pedir, com urgência, o código recebido por SMS. O que faz?", 2, "Um código de confirmação nunca se partilha. Confirma-se sempre pelo número oficial.", "Envia o código para não perder a conta", "Responde a pedir mais tempo", "Não envia e liga para o número oficial"),
                Q("Porque deve cada colaborador ter a sua própria conta?", 0, "Com contas individuais percebe-se o que aconteceu e cada um só acede ao que precisa.", "Para se saber quem fez o quê e limitar acessos", "Para o computador ficar mais rápido", "Porque é obrigatório comprar várias licenças"),
                Q("Um cliente mostra o comprovativo de uma transferência. Quando entrega o produto?", 1, "Um comprovativo é uma imagem e pode ser falso.", "Assim que vir o comprovativo", "Quando o dinheiro aparecer na conta do negócio", "Depois de fotografar o comprovativo"),
                Q("O dinheiro só chega para algumas medidas. Por onde se começa?", 2, "Protege-se primeiro aquilo de que o negócio depende e o que é mais provável correr mal.", "Pela medida mais cara", "Por um computador novo", "Pelo que protege a informação de que o negócio depende"),
                Q("Os ficheiros deixaram de abrir e um aviso pede dinheiro. Qual é o primeiro passo?", 0, "Isolar o computador impede que o problema se espalhe. Pagar não garante nada.", "Desligar o computador da rede e chamar um técnico", "Pagar depressa", "Ligar o disco das cópias a esse computador")
            };
        }

        static Pergunta Q(string texto, int certa, string explicacao, params string[] opcoes)
        { return new Pergunta { texto = texto, certa = certa, explicacao = explicacao, opcoes = opcoes }; }
    }
}
#endif
