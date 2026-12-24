using System.Collections;
using System.IO;
using UnityEngine;

namespace NP3D
{
    /// Joga o jogo inteiro sozinho e guarda imagens de cada ecrã.
    /// Só corre quando o programa é aberto com:  NP3D.exe -autoteste "pasta das imagens"
    /// Usa um perfil próprio, para não mexer no progresso do jogador.
    public class TesteAutomatico : MonoBehaviour
    {
        string pasta;
        int falhas, imagem;
        GestorJogo jogo;
        InterfaceJogo ui;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Iniciar()
        {
            if (Progresso.Web) return;
            var a = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(a, "-autoteste");
            if (i < 0 || i + 1 >= a.Length) return;
            Progresso.perfil = "np3d.teste.";
            new GameObject("TesteAutomatico").AddComponent<TesteAutomatico>().pasta = a[i + 1];
        }

        IEnumerator Start()
        {
            Application.runInBackground = true;
            Directory.CreateDirectory(pasta);
            Application.logMessageReceived += (m, p, t) => { if (t == LogType.Error || t == LogType.Exception) falhas++; };
            jogo = FindFirstObjectByType<GestorJogo>();
            ui = jogo.ui;
            jogo.jogador.teclado = false;
            ui.teclado = false;                                        // só conta o que o teste faz
            Progresso.Apagar(jogo.negocios);
            yield return new WaitForSeconds(2f);

            yield return Foto("menu");
            yield return Clicar("como"); yield return Foto("como_jogar"); yield return Clicar("fechar");
            yield return Clicar("sobre"); yield return Foto("sobre"); yield return Clicar("fechar");
            yield return Clicar("jogar"); yield return Foto("convite_questionario");
            yield return Clicar("responder");
            yield return Foto("pergunta");
            for (int i = 0; i < jogo.questionario.perguntas.Length; i++) yield return Clicar("opcao" + (i % 2));
            yield return Esperar(Estado.Rua);
            yield return Foto("rua");

            // Anda até à Farmácia com a física normal, para provar que se chega lá a pé
            yield return Andar(jogo.entradas[0].position);
            yield return Foto("convite_entrar");
            yield return Fluidez("imagem bonita");

            for (int n = 0; n < jogo.negocios.Length; n++)
            {
                if (n == 0) yield return Clicar("entrar");
                else { yield return Clicar("lista"); if (n == 1) yield return Foto("lista"); yield return Clicar("visitar" + n); }
                yield return Esperar(Estado.Conversa);
                yield return Foto("conversa_" + jogo.negocios[n].name);
                yield return JogarNegocio(jogo.negocios[n], n);
            }
            // Entra outra vez e sai a meio, pela pausa
            yield return Clicar("lista"); yield return Clicar("visitar0"); yield return Esperar(Estado.Conversa);
            yield return Clicar("seguinte"); yield return Clicar("pausa"); yield return Clicar("continuar"); yield return Clicar("pausa"); yield return Clicar("paraRua");
            yield return Esperar(Estado.Rua);
            yield return Clicar("pausa"); yield return Foto("pausa");
            yield return Clicar("qualidade"); yield return Foto("imagem_rapida"); yield return Fluidez("imagem rápida"); yield return Clicar("qualidade"); yield return Clicar("continuar");
            yield return Clicar("terminar");
            yield return Clicar("responder");
            foreach (var p in jogo.questionario.perguntas) yield return Clicar("opcao" + p.certa);
            yield return Foto("o_que_mudou");
            yield return Clicar("fechar");
            yield return Foto("fim");
            yield return Clicar("menu");
            yield return Esperar(Estado.Menu);
            yield return Foto("menu_com_progresso");
            Progresso.Apagar(jogo.negocios);
            Debug.Log("NP3D TESTE: terminado com " + falhas + " falhas");
            Application.Quit(falhas == 0 ? 0 : 1);
        }

        IEnumerator JogarNegocio(Negocio n, int indice)
        {
            foreach (var f in n.conversa) yield return Clicar("seguinte");
            if (indice < 6) yield return Foto("diagnostico_" + n.name);
            for (int i = 0; i < n.pontos.Length; i++)
            {
                yield return Clicar("ponto" + i);
                if (indice == 0 && i == 0) yield return Foto("ponto");
                bool certo = indice != 1 || i > 0;                     // no segundo negócio erra uma de propósito
                yield return Clicar(n.pontos[i].risco == certo ? "risco" : "bem");
                if (indice <= 1 && i == 0) yield return Foto("ponto_resposta_" + indice);
                yield return Clicar("fechar");
            }
            if (indice == 0) yield return Foto("diagnostico_completo");
            yield return Clicar("concluir");
            int gasto = 0;
            foreach (var p in n.pontos)
                if (p.risco && p.medida != null && gasto + p.medida.custo <= n.orcamento) { gasto += p.medida.custo; yield return Clicar("medida_" + p.medida.name); }
            if (indice == 0) yield return Foto("plano");
            yield return Clicar("comecar");
            for (int i = 0; i < n.dia.Length; i++)
            {
                if (indice == 0 && i == 0) yield return Foto("imprevisto");
                int q = indice == 1 ? 1 : 2;
                var o = n.dia[i].imprevisto.opcoes;
                yield return Clicar("opcao" + System.Array.FindIndex(o, x => x.qualidade == q));
                if (indice == 0 && i < 2) yield return Foto("imprevisto_resultado_" + i);
                yield return Clicar("seguinte");
            }
            yield return Esperar(Estado.Resultado);
            if (indice < 2) yield return Foto("resultado_" + n.name);
            Debug.Log("NP3D TESTE: " + n.nome + " terminado com " + Progresso.Pontos(n) + " pontos");
            if (Progresso.Pontos(n) < 0) falhas++;
            if (indice == 5) yield return RepetirSemPlano(n);
            yield return Clicar("rua");
            yield return Esperar(Estado.Rua);
        }

        /// Repete o dia sem nenhuma medida e com as piores decisões: a melhor pontuação não se pode perder.
        IEnumerator RepetirSemPlano(Negocio n)
        {
            int antes = Progresso.Pontos(n), gasto = 0;
            yield return Clicar("repetir");
            foreach (var p in n.pontos)
                if (p.risco && p.medida != null && gasto + p.medida.custo <= n.orcamento) { gasto += p.medida.custo; yield return Clicar("medida_" + p.medida.name); }
            yield return Clicar("comecar");
            yield return Foto("sem_plano");
            yield return Clicar("sim");
            foreach (var o in n.dia)
            {
                yield return Clicar("opcao" + System.Array.FindIndex(o.imprevisto.opcoes, x => x.qualidade == 0));
                yield return Clicar("seguinte");
            }
            yield return Esperar(Estado.Resultado);
            yield return Foto("resultado_sem_plano");
            if (Progresso.Pontos(n) != antes) Falhou("a repetição alterou a melhor pontuação");
        }

        IEnumerator Fluidez(string modo)
        {
            yield return new WaitForSeconds(1f);
            float quadros = Time.frameCount, inicio = Time.realtimeSinceStartup;
            yield return new WaitForSeconds(4f);
            Debug.Log("NP3D TESTE: " + ((Time.frameCount - quadros) / (Time.realtimeSinceStartup - inicio)).ToString("0") + " imagens por segundo na rua, " + modo);
        }

        IEnumerator Andar(Vector3 destino)
        {
            float limite = Time.time + 25f;
            while (!ui.Existe("entrar") && Time.time < limite)
            {
                Vector3 d = destino - jogo.jogador.transform.position; d.y = 0f;
                // Vai primeiro para o meio da rua e depois até à porta, como faria uma pessoa
                if (Mathf.Abs(d.x) > 1.5f) d = new Vector3(d.x, 0f, (2.5f - jogo.jogador.transform.position.z) * 2f);
                d = Quaternion.Euler(0f, -Camera.main.transform.eulerAngles.y, 0f) * d.normalized;
                if (Progresso.Movel) ui.Empurrar(new Vector2(d.x, d.z) * 0.9f); else jogo.jogador.comando = new Vector2(d.x, d.z);
                yield return null;
            }
            jogo.jogador.comando = Vector2.zero;
            ui.Empurrar(Vector2.zero);
            if (!ui.Existe("entrar")) Falhou("não chegou a pé à porta da Farmácia");
        }

        IEnumerator Clicar(string nome)
        {
            float limite = Time.time + 4f;
            while (jogo.Ocupado || !ui.Clicar(nome))
            {
                if (Time.time > limite) { Falhou("não encontrou o botão " + nome + " no estado " + jogo.Actual); yield break; }
                yield return null;
            }
            yield return new WaitForSeconds(0.12f);
        }

        IEnumerator Esperar(Estado e)
        {
            float limite = Time.time + 5f;
            while (jogo.Actual != e && Time.time < limite) yield return null;
            if (jogo.Actual != e) Falhou("esperava o estado " + e + " e está em " + jogo.Actual);
        }

        void Falhou(string m) { Debug.LogError("NP3D TESTE FALHOU: " + m); }

        IEnumerator Foto(string nome)
        {
            yield return new WaitForSeconds(1.1f);
            ScreenCapture.CaptureScreenshot(Path.Combine(pasta, (++imagem).ToString("00") + "_" + nome + ".png"));
            yield return null; yield return null;
        }
    }
}
