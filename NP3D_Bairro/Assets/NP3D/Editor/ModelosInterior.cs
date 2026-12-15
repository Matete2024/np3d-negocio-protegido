#if UNITY_EDITOR
using UnityEngine;

namespace NP3D.EditorTools
{
    /// Interiores dos negócios: salas abertas, como casas de bonecas, vistas do lado +X/-Z.
    /// A sala mede 10 x 8 metros e o centro do chão está na origem.
    public static partial class Modelos
    {
        public static ConstrutorMalha Sala(string id, Color parede, Color chao, Color destaque, System.Random r)
        {
            var b = new ConstrutorMalha();
            const float X = 5f, Z = 4f, A = 3.6f;

            // Base, chão em mosaico, paredes e rodapés
            b.Caixa(0, -0.6f, 0, 10.8f, 0.5f, 8.8f, Hex("8A6A55"));
            b.Caixa(0, -0.1f, 0, 10.8f, 0.08f, 8.8f, BetaoEscuro);
            for (int i = 0; i < 10; i++)
                for (int j = 0; j < 8; j++)
                    b.Caixa(-4.5f + i, -0.02f, -3.5f + j, 0.98f, 0.03f, 0.98f, (i + j) % 2 == 0 ? chao : chao * 0.94f);
            b.Caixa(-0.1f, 0, Z + 0.15f, 10.5f, A, 0.3f, parede);
            b.Caixa(-X - 0.15f, 0, 0.1f, 0.3f, A, 8.4f, parede * 0.97f);
            b.Caixa(0, 0, Z - 0.03f, 10f, 1f, 0.06f, destaque);
            b.Caixa(-X + 0.03f, 0, 0, 0.06f, 1f, 8f, destaque);
            b.Caixa(0, 1f, Z - 0.05f, 10f, 0.08f, 0.1f, Branco);
            b.Caixa(-X + 0.05f, 1f, 0, 0.1f, 0.08f, 8f, Branco);
            b.Caixa(-0.1f, A, Z + 0.15f, 10.7f, 0.14f, 0.5f, Branco);
            b.Caixa(-X - 0.15f, A, 0.1f, 0.5f, 0.14f, 8.6f, Branco);

            // Janela na parede da esquerda
            b.Entrar(new Vector3(-X + 0.06f, 1.5f, 2.8f), -90f);
            Janela(b, 0, 0, 0, 1.5f, 1.4f, true, Branco);
            b.Sair();

            // Balcão
            b.Caixa(0.6f, 0, 0.9f, 4.6f, 0.95f, 0.9f, destaque * 0.92f);
            b.Caixa(0.6f, 0.95f, 0.9f, 4.8f, 0.1f, 1.1f, Madeira);
            for (int i = 0; i < 4; i++) b.Caixa(-1.05f + i * 1.1f, 0.15f, 0.43f, 0.95f, 0.65f, 0.05f, destaque * 1.08f);

            // Prateleiras por trás do balcão
            Color[] c = Produtos(id);
            b.Caixa(-0.6f, 0, 3.7f, 3.4f, 1.75f, 0.12f, MadeiraEscura);
            for (int n = 0; n < 3; n++)
            {
                b.Caixa(-0.6f, 0.1f + n * 0.55f, 3.5f, 3.4f, 0.07f, 0.5f, Madeira);
                for (int i = 0; i < 9; i++)
                    if (r.NextDouble() < 0.85)
                        b.Caixa(-2.1f + i * 0.375f, 0.17f + n * 0.55f, 3.45f, 0.2f + 0.1f * (float)r.NextDouble(), 0.2f + 0.2f * (float)r.NextDouble(), 0.28f, c[r.Next(c.Length)]);
            }
            foreach (float s in Lados) b.Caixa(-0.6f + s * 1.7f, 0, 3.5f, 0.08f, 1.75f, 0.5f, Madeira);

            // Mesa pequena do lado esquerdo (onde fica o disco) e planta
            b.Caixa(-2.6f, 0.7f, -2f, 1.5f, 0.08f, 0.9f, Madeira);
            foreach (float s in Lados) foreach (float t in Lados) b.Caixa(-2.6f + s * 0.65f, 0, -2f + t * 0.35f, 0.08f, 0.7f, 0.08f, MadeiraEscura);
            b.Cilindro(-4.4f, 0, 3.4f, 0.22f, 0.3f, 0.45f, 8, Terracota);
            b.Esfera(new Vector3(-4.4f, 0.95f, 3.4f), new Vector3(0.42f, 0.6f, 0.42f), 1, Hex("5E9150"), 0.12f, r);

            // Tapete da entrada e candeeiro de tecto
            b.Caixa(-0.4f, 0.01f, -2f, 2.4f, 0.02f, 1.5f, destaque * 0.85f);
            b.Caixa(-0.4f, 0.03f, -2f, 2f, 0.01f, 1.1f, destaque * 1.1f);

            Decorar(b, id, destaque, r);
            return b;
        }

        static Color[] Produtos(string id)
        {
            switch (id)
            {
                case "Farmacia": return new[] { Hex("EDEBE0"), Hex("4FA37B"), Hex("7FB8D9"), Hex("E86A6A") };
                case "Reprografia": return new[] { Hex("EDE8DD"), Hex("D9773F"), Hex("F0D596"), Hex("7FA0B8") };
                case "CyberCafe": return new[] { Hex("63C7D0"), Hex("C96A9E"), Hex("FFD166"), Hex("474A78") };
                case "Clinica": return new[] { Hex("EEF0EA"), Hex("6FAFB3"), Hex("A9D3D6"), Hex("F0A8A0") };
                case "Colegio": return new[] { Hex("C8574A"), Hex("3F6C9E"), Hex("E2A83B"), Hex("5E8C6A") };
                default: return new[] { Hex("E4572E"), Hex("F3A712"), Hex("8BB84A"), Hex("B9814F") };
            }
        }

        /// O lado direito da sala é diferente em cada negócio.
        static void Decorar(ConstrutorMalha b, string id, Color destaque, System.Random r)
        {
            switch (id)
            {
                case "Farmacia":
                    b.Caixa(1.9f, 2f, 3.85f, 0.35f, 1.1f, 0.12f, Aceso(Hex("5FE08F"), 0.8f));
                    b.Caixa(1.9f, 2.375f, 3.85f, 1.1f, 0.35f, 0.121f, Aceso(Hex("5FE08F"), 0.8f));
                    for (int k = 0; k < 2; k++)
                    {
                        float z = -2.4f + k * 2.1f;
                        b.Caixa(4f, 0, z, 1f, 0.5f, 1.6f, Branco);
                        b.Caixa(4f, 0.5f, z, 0.7f, 0.45f, 1.6f, Branco * 0.96f);
                        for (int i = 0; i < 5; i++)
                        {
                            b.Caixa(3.65f, 0.5f, z - 0.62f + i * 0.31f, 0.2f, 0.28f, 0.2f, Produtos(id)[r.Next(4)]);
                            b.Caixa(4f, 0.95f, z - 0.62f + i * 0.31f, 0.24f, 0.32f, 0.2f, Produtos(id)[r.Next(4)]);
                        }
                    }
                    break;
                case "Reprografia":
                    b.Caixa(4f, 0, -0.9f, 1.3f, 1f, 1.5f, Hex("D9D6CF"));
                    b.Caixa(4f, 1f, -0.9f, 1.4f, 0.16f, 1.6f, Metal);
                    b.Caixa(3.3f, 0.6f, -0.9f, 0.5f, 0.06f, 1f, Branco);
                    b.Caixa(3.45f, 1.16f, -1.45f, 0.3f, 0.08f, 0.4f, Aceso(Hex("7FD4F0"), 0.8f));
                    b.Caixa(4.1f, 0, -2.9f, 1f, 0.7f, 1f, Madeira);
                    for (int i = 0; i < 3; i++) b.Caixa(3.85f + i * 0.02f, 0.7f + i * 0.14f, -2.9f, 0.5f, 0.12f, 0.7f, i % 2 == 0 ? Branco : Creme);
                    break;
                case "CyberCafe":
                    b.Entrar(new Vector3(7.7f, 0, -2.8f), 180f);     // ecrãs virados para quem joga
                    b.Caixa(4.2f, 0.72f, -1.2f, 1f, 0.08f, 4.6f, Madeira);
                    foreach (float z in new[] { -3.4f, 1f }) b.Caixa(4.2f, 0, z, 0.9f, 0.72f, 0.1f, MadeiraEscura);
                    for (int i = 0; i < 3; i++)
                    {
                        float z = -2.7f + i * 1.5f;
                        b.Caixa(4.4f, 0.8f, z, 0.1f, 0.18f, 0.2f, Escuro);
                        b.Caixa(4.35f, 0.95f, z, 0.08f, 0.55f, 0.9f, Escuro);
                        b.Caixa(4.3f, 1f, z, 0.04f, 0.45f, 0.8f, Aceso(i == 1 ? Hex("C96A9E") : Hex("63C7E0"), 0.85f));
                        b.Caixa(3.95f, 0.8f, z, 0.22f, 0.03f, 0.6f, Metal);
                        b.Cilindro(3.2f, 0, z, 0.25f, 0.1f, 0.12f, 8, Escuro);
                        b.Caixa(3.2f, 0.12f, z, 0.1f, 0.35f, 0.1f, Metal);
                        b.Caixa(3.2f, 0.47f, z, 0.5f, 0.08f, 0.5f, destaque);
                        b.Caixa(2.97f, 0.6f, z, 0.07f, 0.5f, 0.45f, destaque);
                    }
                    b.Sair();
                    break;
                case "Clinica":
                    b.Caixa(4f, 0.35f, -1.4f, 1.1f, 0.12f, 2.3f, Metal);
                    foreach (float s in Lados) foreach (float z in new[] { -2.4f, -0.4f }) b.Caixa(4f + s * 0.45f, 0, z, 0.08f, 0.35f, 0.08f, Metal);
                    b.Caixa(4f, 0.47f, -1.4f, 1.05f, 0.2f, 2.25f, Branco);
                    b.Caixa(4f, 0.67f, -0.65f, 0.8f, 0.12f, 0.45f, Hex("A9D3D6"));
                    b.Caixa(4f, 0.66f, -1.9f, 1.07f, 0.06f, 1.2f, Hex("6FAFB3"));
                    b.Caixa(4f, 2.3f, 0.2f, 1.6f, 0.06f, 0.06f, Metal);
                    for (int i = 0; i < 8; i++) b.Caixa(3.3f + i * 0.2f, 0.25f, 0.2f + (i % 2) * 0.07f, 0.19f, 2.08f, 0.05f, i % 2 == 0 ? Hex("F0B9B2") : Hex("F6D3CC"));
                    foreach (float x in new[] { 3.2f, 4.8f }) b.Caixa(x, 0, 0.2f, 0.06f, 2.36f, 0.06f, Metal);
                    break;
                case "Colegio":
                    b.Caixa(2f, 1.5f, 3.9f, 1.5f, 1.2f, 0.08f, Madeira);
                    b.Caixa(2f, 1.57f, 3.87f, 1.36f, 1.06f, 0.08f, Hex("3B5F4E"));
                    for (int i = 0; i < 3; i++) b.Caixa(1.8f + i * 0.05f, 2.35f - i * 0.28f, 3.82f, 0.8f - i * 0.18f, 0.05f, 0.04f, Branco);
                    for (int k = 0; k < 2; k++)
                    {
                        float z = -2.7f + k * 1.9f;
                        b.Caixa(3.9f, 0.65f, z, 0.8f, 0.07f, 1.2f, Madeira);
                        foreach (float s in Lados) b.Caixa(3.9f, 0, z + s * 0.5f, 0.6f, 0.65f, 0.07f, Metal);
                        b.Caixa(3.1f, 0.4f, z, 0.45f, 0.07f, 0.5f, destaque);
                        b.Caixa(2.9f, 0.4f, z, 0.07f, 0.55f, 0.5f, destaque);
                        b.Caixa(3.1f, 0, z, 0.35f, 0.4f, 0.4f, Metal);
                        b.Caixa(3.9f, 0.72f, z - 0.2f, 0.35f, 0.06f, 0.28f, Produtos(id)[k]);
                    }
                    break;
                default:
                    Color[] f = { Hex("E4572E"), Hex("F3A712"), Hex("8BB84A"), Hex("F6D04D") };
                    for (int k = 0; k < 4; k++)
                    {
                        float x = 3.35f + (k % 2) * 1.05f, z = -2.8f + (k / 2) * 1.2f;
                        b.Caixa(x, 0, z, 0.95f, 0.5f + (k % 2) * 0.3f, 1f, Madeira);
                        for (int i = 0; i < 9; i++)
                            b.Esfera(new Vector3(x - 0.28f + (i % 3) * 0.28f, 0.55f + (k % 2) * 0.3f, z - 0.3f + (i / 3) * 0.3f), Vector3.one * 0.16f, 0, f[k]);
                    }
                    for (int i = 0; i < 3; i++) b.Tronco(4.1f, i * 0.32f, 0.3f, 1.2f - i * 0.05f, 0.8f, 0.3f, 1.1f - i * 0.05f, 0.7f, i % 2 == 0 ? Creme : Hex("D9C49A"));
                    break;
            }
        }

        /// Os oito objectos que se podem investigar. A origem é o centro da base de cada um.
        public static ConstrutorMalha Objecto(ObjectoSala o)
        {
            var b = new ConstrutorMalha();
            switch (o)
            {
                case ObjectoSala.Computador:
                    b.Caixa(0, 0, 0.1f, 0.4f, 0.04f, 0.28f, Escuro);
                    b.Caixa(0, 0.04f, 0.12f, 0.08f, 0.2f, 0.06f, Escuro);
                    b.Caixa(0, 0.2f, 0.1f, 1f, 0.64f, 0.07f, Escuro);
                    b.Caixa(0, 0.25f, 0.05f, 0.9f, 0.54f, 0.05f, Aceso(Hex("6FC3E8"), 0.8f));
                    for (int i = 0; i < 3; i++) b.Caixa(-0.16f + i * 0.04f, 0.62f - i * 0.12f, 0.015f, 0.42f - i * 0.08f, 0.05f, 0.03f, Aceso(Color.white, 0.8f));
                    b.Caixa(0, 0, -0.3f, 0.75f, 0.04f, 0.24f, Metal);
                    b.Caixa(0.52f, 0, -0.3f, 0.12f, 0.05f, 0.18f, Metal);
                    break;
                case ObjectoSala.Telemovel:
                    b.Entrar(Vector3.zero, Quaternion.Euler(-28f, 0f, 0f));
                    b.Caixa(0, 0.04f, 0, 0.34f, 0.6f, 0.05f, Escuro);
                    b.Caixa(0, 0.08f, -0.02f, 0.29f, 0.52f, 0.04f, Aceso(Hex("7BD88F"), 0.8f));
                    b.Caixa(-0.03f, 0.42f, -0.035f, 0.18f, 0.09f, 0.03f, Aceso(Color.white, 0.8f));
                    b.Caixa(0.03f, 0.27f, -0.035f, 0.18f, 0.09f, 0.03f, Aceso(Color.white, 0.8f));
                    b.Sair();
                    b.Caixa(0, 0, 0.08f, 0.3f, 0.08f, 0.3f, Metal);
                    break;
                case ObjectoSala.Papel:
                    b.Caixa(0, 0, 0, 1.3f, 0.95f, 0.06f, Madeira);
                    b.Caixa(0, 0.06f, -0.02f, 1.18f, 0.83f, 0.06f, Hex("C9A06B"));
                    b.Caixa(-0.28f, 0.2f, -0.05f, 0.42f, 0.55f, 0.04f, Branco);
                    b.Caixa(0.28f, 0.36f, -0.05f, 0.4f, 0.4f, 0.04f, Hex("F6D04D"));
                    for (int i = 0; i < 4; i++) b.Caixa(-0.28f, 0.6f - i * 0.1f, -0.07f, 0.3f, 0.03f, 0.03f, Metal);
                    for (int i = 0; i < 2; i++) b.Caixa(0.28f, 0.6f - i * 0.12f, -0.07f, 0.26f, 0.04f, 0.03f, Escuro);
                    break;
                case ObjectoSala.Arquivo:
                    b.Caixa(0, 0, 0, 0.95f, 1.5f, 0.8f, Hex("8C93A6"));
                    for (int i = 0; i < 3; i++)
                    {
                        b.Caixa(0, 0.08f + i * 0.47f, -0.4f - (i == 2 ? 0.14f : 0f), 0.84f, 0.42f, 0.08f, Hex("A7AEC0"));
                        b.Caixa(0, 0.28f + i * 0.47f, -0.46f - (i == 2 ? 0.14f : 0f), 0.3f, 0.05f, 0.06f, Escuro);
                    }
                    for (int i = 0; i < 4; i++) b.Caixa(-0.28f + i * 0.18f, 1.5f, -0.1f, 0.14f, 0.32f, 0.42f, i % 2 == 0 ? Hex("E2A83B") : Hex("C8574A"));
                    break;
                case ObjectoSala.Router:
                    b.Caixa(0, 0, 0.05f, 0.9f, 0.06f, 0.4f, Madeira);
                    b.Caixa(0, 0.06f, 0, 0.62f, 0.14f, 0.3f, Branco);
                    foreach (float s in Lados) b.Caixa(s * 0.24f, 0.2f, 0.08f, 0.05f, 0.5f, 0.05f, Escuro);
                    for (int i = 0; i < 3; i++) b.Caixa(-0.14f + i * 0.14f, 0.1f, -0.16f, 0.06f, 0.05f, 0.03f, Aceso(i == 2 ? Hex("FFB84D") : Hex("6FE08A")));
                    break;
                case ObjectoSala.Tomada:
                    b.Caixa(0, 0, 0, 0.36f, 0.14f, 1.1f, Branco);
                    for (int i = 0; i < 3; i++)
                    {
                        b.Caixa(0, 0.14f, -0.35f + i * 0.35f, 0.2f, 0.02f, 0.2f, Escuro);
                        if (i != 1) { b.Caixa(0, 0.15f, -0.35f + i * 0.35f, 0.16f, 0.16f, 0.16f, Hex("3A3C4E")); b.Caixa(-0.2f, 0.05f, -0.35f + i * 0.35f, 0.4f, 0.05f, 0.05f, Hex("3A3C4E")); }
                    }
                    b.Caixa(0.14f, 0.14f, 0.5f, 0.08f, 0.05f, 0.08f, Aceso(Hex("F0483E")));
                    b.Caixa(-0.42f, 0, 0, 0.1f, 1.5f, 0.7f, Hex("C9CBD2"));
                    b.Caixa(-0.36f, 0.95f, 0, 0.04f, 0.42f, 0.42f, Hex("F3C13A"));
                    b.Caixa(-0.33f, 1.08f, 0.02f, 0.03f, 0.2f, 0.09f, Escuro);
                    break;
                case ObjectoSala.Disco:
                    b.Caixa(-0.15f, 0, 0, 0.5f, 0.14f, 0.36f, Hex("3F6C9E"));
                    b.Caixa(-0.32f, 0.05f, -0.185f, 0.06f, 0.05f, 0.02f, Aceso(Hex("7FD4F0")));
                    b.Caixa(0.4f, 0, -0.1f, 0.32f, 0.07f, 0.13f, Hex("C8483F"));
                    b.Caixa(0.6f, 0.015f, -0.1f, 0.1f, 0.04f, 0.09f, Hex("C9CBD2"));
                    break;
                default: // Porta, encostada à parede da esquerda e virada para +X
                    b.Caixa(0, 0, 0, 0.12f, 2.4f, 1.4f, Branco);
                    b.Caixa(0.04f, 0, 0, 0.12f, 2.28f, 1.16f, Madeira);
                    foreach (float y in new[] { 0.25f, 1.25f }) b.Caixa(0.08f, y, 0, 0.1f, 0.8f, 0.8f, Madeira * 1.12f);
                    b.Caixa(0.15f, 1.05f, -0.45f, 0.1f, 0.1f, 0.14f, Hex("D8B55B"));
                    break;
            }
            return b;
        }

        // ---------- Personagem com pernas e braços separados ----------

        public static ConstrutorMalha CorpoPessoa(Color camisa, Color pele, Color cabelo, bool cabeloComprido, bool consultor)
        {
            var b = new ConstrutorMalha();
            b.Tronco(0, 0.78f, 0, 0.48f, 0.28f, 0.66f, 0.56f, 0.3f, camisa);
            b.Caixa(0, 1.42f, 0, 0.16f, 0.1f, 0.14f, pele);
            b.Esfera(new Vector3(0, 1.7f, 0), new Vector3(0.25f, 0.28f, 0.25f), 1, pele);
            b.Esfera(new Vector3(0, 1.83f, 0.05f), new Vector3(0.28f, 0.21f, 0.27f), 1, cabelo);
            if (cabeloComprido) b.Esfera(new Vector3(0, 1.66f, 0.15f), new Vector3(0.28f, 0.28f, 0.17f), 1, cabelo);
            foreach (float s in Lados) b.Caixa(s * 0.09f, 1.69f, -0.235f, 0.045f, 0.06f, 0.03f, Escuro);
            if (consultor)
            {
                b.Caixa(0, 0.95f, -0.15f, 0.1f, 0.45f, 0.06f, Hex("D9483B"));
                foreach (float s in Lados) b.Caixa(s * 0.07f, 1.33f, -0.145f, 0.12f, 0.1f, 0.06f, Branco);
            }
            return b;
        }

        public static ConstrutorMalha Perna(Color calcas)
        {
            var b = new ConstrutorMalha();     // origem na anca
            b.Caixa(0, -0.72f, 0, 0.2f, 0.74f, 0.22f, calcas);
            b.Caixa(0, -0.8f, -0.05f, 0.21f, 0.1f, 0.34f, Escuro);
            return b;
        }

        public static ConstrutorMalha Braco(Color camisa, Color pele, bool pasta)
        {
            var b = new ConstrutorMalha();     // origem no ombro
            b.Caixa(0, -0.46f, 0, 0.15f, 0.5f, 0.2f, camisa);
            b.Caixa(0, -0.64f, 0, 0.13f, 0.18f, 0.16f, pele);
            if (pasta)
            {
                b.Caixa(0.02f, -1.02f, 0, 0.14f, 0.34f, 0.52f, Madeira);
                b.Caixa(0.02f, -0.68f, 0, 0.05f, 0.06f, 0.2f, MadeiraEscura);
            }
            return b;
        }
    }
}
#endif
