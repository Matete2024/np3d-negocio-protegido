using System;
using System.IO;
using UnityEngine;

namespace NP3D
{
    /// Guarda o progresso neste computador e um registo anónimo para a avaliação do projecto.
    /// Nunca guarda nomes, contas, palavras-passe nem outros dados pessoais.
    public static class Progresso
    {
        /// Prefixo das chaves. O teste automático usa outro, para não mexer no progresso do jogador.
        public static string perfil = "np3d.";
        static string sessao;

        /// Verdadeiro num telefone, ou no Windows com a opção -movel (para testar sem telefone).
        public static readonly bool Movel = Application.isMobilePlatform || Opcao("-movel");

        /// Verdadeiro na versão para o navegador.
        public static readonly bool Web =
#if UNITY_WEBGL
            true;
#else
            false;
#endif

        /// Diz se o programa foi aberto com uma opção da linha de comandos. No navegador não há opções.
        public static bool Opcao(string nome)
        {
            if (Web) return false;
            try { return Array.IndexOf(Environment.GetCommandLineArgs(), nome) >= 0; }
            catch (Exception) { return false; }
        }

        public static bool Som { get { return PlayerPrefs.GetInt("np3d.som", 1) == 1; } set { PlayerPrefs.SetInt("np3d.som", value ? 1 : 0); } }
        public static bool ImagemRapida { get { return PlayerPrefs.GetInt("np3d.rapida", Movel || Web ? 1 : 0) == 1; } set { PlayerPrefs.SetInt("np3d.rapida", value ? 1 : 0); } }
        public static int Antes { get { return Ler("antes", -1); } set { Escrever("antes", value); } }
        public static int Depois { get { return Ler("depois", -1); } set { Escrever("depois", value); } }
        public static bool ViuConvite { get { return Ler("convite", 0) == 1; } set { Escrever("convite", value ? 1 : 0); } }

        public static int Pontos(Negocio n) { return Ler("pontos." + n.name, -1); }
        public static int Estrelas(Negocio n) { int p = Pontos(n); return p < 0 ? 0 : Simulacao.Estrelas(p); }
        public static void Guardar(Negocio n, int pontos) { if (pontos > Pontos(n)) Escrever("pontos." + n.name, pontos); }

        public static void Apagar(Negocio[] negocios)
        {
            foreach (var n in negocios) PlayerPrefs.DeleteKey(perfil + "pontos." + n.name);
            foreach (var c in new[] { "antes", "depois", "convite" }) PlayerPrefs.DeleteKey(perfil + c);
            PlayerPrefs.Save();
            sessao = null;
        }

        static int Ler(string c, int d) { return PlayerPrefs.GetInt(perfil + c, d); }
        static void Escrever(string c, int v) { PlayerPrefs.SetInt(perfil + c, v); PlayerPrefs.Save(); }

        public static string FicheiroRegisto { get { return Path.Combine(Application.persistentDataPath, "registo_np3d.csv"); } }

        /// Acrescenta uma linha ao registo: data, código aleatório da sessão, o que aconteceu e valores.
        public static void Registar(string acontecimento, string negocio = "", int diagnostico = -1, int plano = -1, int decisoes = -1, int final = -1)
        {
            if (perfil != "np3d." || Web) return;      // no navegador não se guarda o registo
            if (sessao == null) sessao = Guid.NewGuid().ToString("N").Substring(0, 6);
            try
            {
                if (!File.Exists(FicheiroRegisto)) File.WriteAllText(FicheiroRegisto, "data;sessao;acontecimento;negocio;diagnostico;plano;decisoes;final\n", new System.Text.UTF8Encoding(true));
                Func<int, string> v = x => x < 0 ? "" : x.ToString();
                File.AppendAllText(FicheiroRegisto, string.Join(";", DateTime.Now.ToString("yyyy-MM-dd HH:mm"), sessao, acontecimento, negocio, v(diagnostico), v(plano), v(decisoes), v(final)) + "\n");
            }
            catch (Exception e) { Debug.LogWarning("NP3D: não foi possível escrever o registo. " + e.Message); }
        }
    }
}
