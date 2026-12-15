using System;
using UnityEngine;

namespace NP3D
{
    /// As seis funções do NIST CSF 2.0 (NIST SP 1300).
    public enum FuncaoNIST { Governar, Identificar, Proteger, Detectar, Responder, Recuperar }

    /// Objectos que existem em todas as salas e que podem ser investigados.
    public enum ObjectoSala { Computador, Telemovel, Papel, Arquivo, Router, Tomada, Disco, Porta }

    /// Uma coisa a investigar durante o diagnóstico.
    [Serializable]
    public class Ponto
    {
        public ObjectoSala objecto;
        public string titulo;
        [TextArea(2, 4)] public string observacao;
        public bool risco;
        [TextArea(2, 4)] public string explicacao;
        [Tooltip("Medida que responde a este risco (aparece como sugerida no plano).")]
        public Medida medida;
    }

    /// Quanto uma medida reduz os danos de um imprevisto (0 = nada, 1 = evita tudo).
    [Serializable]
    public class Proteccao
    {
        public Medida medida;
        [Range(0f, 1f)] public float reducao;
        [TextArea(1, 3)] public string efeito;
    }

    /// Uma decisão possível perante um imprevisto. Qualidade: 2 = boa, 1 = aceitável, 0 = agrava.
    [Serializable]
    public class Opcao
    {
        [TextArea(1, 2)] public string texto;
        [Range(0, 2)] public int qualidade;
        [TextArea(2, 4)] public string comentario;
    }

    /// Um imprevisto marcado para uma hora do dia de um negócio.
    [Serializable]
    public class Ocorrencia
    {
        public string hora;
        public Imprevisto imprevisto;
        [TextArea(1, 3)] public string contexto;
    }

    [Serializable]
    public class Pergunta
    {
        [TextArea(2, 3)] public string texto;
        public string[] opcoes;
        public int certa;
        [TextArea(2, 3)] public string explicacao;
    }
}
