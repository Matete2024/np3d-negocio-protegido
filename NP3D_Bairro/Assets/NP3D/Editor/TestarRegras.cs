#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace NP3D.EditorTools
{
    /// Menu NP3D > Testar regras: experimenta todos os planos possíveis em todos os negócios
    /// e confirma que o jogo é justo (dá para ter 3 estrelas, mas não sem plano).
    public static class TestarRegras
    {
        [MenuItem("NP3D/Testar regras")]
        public static void Testar()
        {
            var gestor = new List<Negocio>();
            foreach (var g in AssetDatabase.FindAssets("t:Negocio", new[] { CriarConteudos.Pasta })) gestor.Add(AssetDatabase.LoadAssetAtPath<Negocio>(AssetDatabase.GUIDToAssetPath(g)));
            var medidas = new List<Medida>();
            foreach (var g in AssetDatabase.FindAssets("t:Medida", new[] { CriarConteudos.Pasta })) medidas.Add(AssetDatabase.LoadAssetAtPath<Medida>(AssetDatabase.GUIDToAssetPath(g)));
            int erros = 0;
            System.Action<bool, string> exigir = (ok, m) => { if (!ok) { erros++; Debug.LogError("NP3D: regra falhou: " + m); } };
            exigir(gestor.Count == 6 && medidas.Count == 16, "deviam existir 6 negócios e 16 medidas");

            foreach (var n in gestor)
            {
                exigir(n.pontos.Length == 6 && n.dia.Length == 4 && n.conversa.Length > 0, n.nome + " está incompleto");
                var objectos = new HashSet<ObjectoSala>();
                foreach (var p in n.pontos) { exigir(objectos.Add(p.objecto), n.nome + " repete o objecto " + p.objecto); exigir(!p.risco || p.medida != null, n.nome + ": risco sem medida"); }
                foreach (var o in n.dia)
                {
                    bool boa = false;
                    foreach (var x in o.imprevisto.opcoes) boa |= x.qualidade == 2;
                    exigir(o.imprevisto.opcoes.Length == 3 && boa, o.imprevisto.titulo + " precisa de 3 opções e uma boa");
                }
                int melhor = -1, tresEstrelas = 0, possiveis = 0;
                string qual = "";
                for (int mascara = 0; mascara < 1 << medidas.Count; mascara++)
                {
                    int custo = 0;
                    for (int k = 0; k < medidas.Count; k++) if ((mascara >> k & 1) == 1) custo += medidas[k].custo;
                    if (custo > n.orcamento) continue;
                    var plano = new HashSet<Medida>();
                    for (int k = 0; k < medidas.Count; k++) if ((mascara >> k & 1) == 1) plano.Add(medidas[k]);
                    int p = Simulacao.PontosPlano(Dia(n, plano, 2));
                    possiveis++;
                    if (Simulacao.PontosFinais(100, p, 100) >= 85) tresEstrelas++;
                    if (p > melhor) { melhor = p; qual = ""; foreach (var m in plano) qual += m.name + " "; }
                }
                var sugerido = new HashSet<Medida>();
                foreach (var p in n.pontos) if (p.risco && Simulacao.Custo(sugerido) + p.medida.custo <= n.orcamento) sugerido.Add(p.medida);
                int vazio = Simulacao.PontosPlano(Dia(n, new HashSet<Medida>(), 2)), sug = Simulacao.PontosPlano(Dia(n, sugerido, 2));
                int todas = 0; foreach (var p in n.pontos) if (p.risco) todas += p.medida.custo;
                int fVazio = Simulacao.PontosFinais(100, vazio, 100), fMau = Simulacao.PontosFinais(50, Simulacao.PontosPlano(Dia(n, new HashSet<Medida>(), 0)), 0);
                Debug.Log("NP3D: " + n.nome + ": melhor plano " + melhor + " (" + qual.Trim() + "), sugerido " + sug + " (todas as sugeridas custam " + todas + " de " + n.orcamento + "), sem plano " + vazio + " -> final " + fVazio + ", mau jogo " + fMau + "; " + (100 * tresEstrelas / possiveis) + "% dos planos dão 3 estrelas");
                exigir(Simulacao.PontosFinais(100, melhor, 100) >= 85, n.nome + ": não dá para ter 3 estrelas");
                exigir(fVazio < 60, n.nome + ": sem plano não pode dar mais de 1 estrela");
                exigir(fMau < 60, n.nome + ": jogar mal não pode dar 2 estrelas");
            }
            Debug.Log("NP3D: regras testadas, " + erros + " erros");
        }

        static List<ResultadoImprevisto> Dia(Negocio n, HashSet<Medida> plano, int qualidade)
        {
            var d = new List<ResultadoImprevisto>();
            foreach (var o in n.dia) d.Add(Simulacao.Resolver(o, plano, System.Array.FindIndex(o.imprevisto.opcoes, x => x.qualidade == qualidade)));
            return d;
        }
    }
}
#endif
