using System.Collections.Generic;
using UnityEngine;

namespace NP3D
{
    /// O que aconteceu num imprevisto depois de contar com o plano e com a decisão do jogador.
    public class ResultadoImprevisto
    {
        public Ocorrencia ocorrencia;
        public Opcao escolha;
        public int dados, actividade, confianca;                     // danos sofridos
        public int semPlano;                                          // danos totais se não houvesse nada
        public float evitadoPeloPlano;                                // de 0 a 1, sem contar com a decisão
        public readonly List<Proteccao> ajudaram = new List<Proteccao>();
        public readonly List<Proteccao> faltaram = new List<Proteccao>();
        public int Total { get { return dados + actividade + confianca; } }
    }

    /// Regras do jogo, sem gráficos nem interface. Assim podem ser testadas à parte.
    public static class Simulacao
    {
        /// Peso da decisão tomada na hora: agrava, aceitável, boa.
        static readonly float[] PesoEscolha = { 1.25f, 0.85f, 0.5f };

        public static bool Activa(Medida m, ICollection<Medida> plano)
        {
            return m != null && plano.Contains(m) && (m.requer == null || plano.Contains(m.requer));
        }

        public static int Custo(IEnumerable<Medida> plano)
        {
            int t = 0;
            foreach (var m in plano) t += m.custo;
            return t;
        }

        public static ResultadoImprevisto Resolver(Ocorrencia o, ICollection<Medida> plano, int opcao)
        {
            var i = o.imprevisto;
            var r = new ResultadoImprevisto { ocorrencia = o, escolha = i.opcoes[opcao] };
            float resta = 1f;
            foreach (var p in i.proteccoes)
            {
                if (Activa(p.medida, plano)) { resta *= 1f - p.reducao; r.ajudaram.Add(p); }
                else r.faltaram.Add(p);
            }
            r.evitadoPeloPlano = 1f - resta;
            float k = resta * PesoEscolha[r.escolha.qualidade];
            r.dados = Mathf.RoundToInt(i.danoDados * k);
            r.actividade = Mathf.RoundToInt(i.danoActividade * k);
            r.confianca = Mathf.RoundToInt(i.danoConfianca * k);
            r.semPlano = i.danoDados + i.danoActividade + i.danoConfianca;
            return r;
        }

        /// Um plano que evita 65% dos danos já vale 100 pontos: o orçamento não chega para tudo.
        const float PlanoCompleto = 0.65f;

        /// Danos que o plano evitou por si só, de 0 a 100.
        public static int PontosPlano(List<ResultadoImprevisto> dia)
        {
            float evitado = 0f, max = 0f;
            foreach (var r in dia) { evitado += r.evitadoPeloPlano * r.semPlano; max += r.semPlano; }
            return max <= 0f ? 100 : Mathf.Clamp(Mathf.RoundToInt(100f * evitado / max / PlanoCompleto), 0, 100);
        }

        public static int PontosResposta(List<ResultadoImprevisto> dia)
        {
            int s = 0;
            foreach (var r in dia) s += r.escolha.qualidade;
            return dia.Count == 0 ? 0 : Mathf.RoundToInt(100f * s / (2f * dia.Count));
        }

        public static int PontosFinais(int diagnostico, int plano, int resposta)
        {
            return Mathf.RoundToInt(diagnostico * 0.25f + plano * 0.5f + resposta * 0.25f);
        }

        public static int Estrelas(int pontos) { return pontos >= 85 ? 3 : pontos >= 60 ? 2 : 1; }
    }
}
