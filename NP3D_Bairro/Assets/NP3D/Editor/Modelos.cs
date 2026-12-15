#if UNITY_EDITOR
using UnityEngine;

namespace NP3D.EditorTools
{
    public enum Telhado { Plano, DuasAguas, QuatroAguas }

    /// Descrição de um edifício do comércio. Mudar aqui um valor muda o edifício.
    public class FichaLoja
    {
        public string ficheiro, letreiro;
        public float largura = 10f, fundo = 8f;
        public int pisos = 1;
        public Color parede, piso2, telha, toldoA, toldoB, placa;
        public Telhado telhado = Telhado.Plano;
        public bool cruz, varandas, antena, fruta, relogio, letreiroVertical;
        public Color corCruz = Color.green;
    }

    /// Modelos 3D do bairro, todos feitos por código com formas simples.
    /// Convenção: a origem está no centro da base e a frente do edifício está virada para -Z.
    /// Nos carros, a frente está virada para +Z.
    public static partial class Modelos
    {
        // ---------- Paleta ----------

        public static Color Hex(string h) { Color c; ColorUtility.TryParseHtmlString("#" + h, out c); c.a = 0f; return c; }
        static Color Aceso(Color c, float brilho = 1f) { return ConstrutorMalha.Luz(c, brilho); }

        public static readonly Color Branco = Hex("F1ECE2"), Creme = Hex("E9DCC3"), Betao = Hex("B9B6B2"), BetaoEscuro = Hex("8D8B90"),
            Madeira = Hex("9A6B45"), MadeiraEscura = Hex("6B4832"), Metal = Hex("5B5E6B"), Escuro = Hex("2E3040"),
            VidroAceso = Hex("FFD793"), VidroDia = Hex("87A9C4"), VidroEscuro = Hex("4A607A"),
            Relva = Hex("7FA65A"), Asfalto = Hex("4C4E5C"), Passeio = Hex("C9C3BA"), Terracota = Hex("C2664A");

        static readonly float[] Lados = { -1f, 1f };

        // ---------- Peças ----------

        static void Janela(ConstrutorMalha b, float x, float y, float z, float l, float a, bool acesa, Color moldura)
        {
            b.Caixa(x, y - 0.12f, z, l + 0.26f, a + 0.24f, 0.14f, moldura);
            b.Caixa(x, y, z - 0.03f, l, a, 0.16f, acesa ? Aceso(VidroAceso, 0.85f) : VidroDia);
            b.Caixa(x, y, z - 0.06f, 0.07f, a, 0.16f, moldura);
            b.Caixa(x, y + a * 0.5f, z - 0.06f, l, 0.07f, 0.16f, moldura);
            b.Caixa(x, y - 0.2f, z - 0.1f, l + 0.4f, 0.1f, 0.3f, moldura);
        }

        static void Porta(ConstrutorMalha b, float x, float z, float l, float a, Color cor, Color moldura)
        {
            b.Caixa(x, 0.12f, z, l + 0.3f, a + 0.15f, 0.16f, moldura);
            b.Caixa(x, 0.12f, z - 0.04f, l, a, 0.16f, cor);
            b.Caixa(x, a * 0.6f, z - 0.07f, l * 0.55f, a * 0.28f, 0.16f, Aceso(VidroAceso, 0.7f));
            b.Caixa(x + l * 0.34f, a * 0.45f, z - 0.12f, 0.08f, 0.16f, 0.12f, Hex("D8B55B"));
            b.Caixa(x, 0f, z - 0.5f, l + 0.8f, 0.14f, 1f, Betao);
        }

        static void Toldo(ConstrutorMalha b, float x, float y, float z, float largura, float prof, Color c1, Color c2)
        {
            int n = Mathf.Max(3, Mathf.RoundToInt(largura / 0.55f));
            if (n % 2 == 0) n++;
            float p = largura / n, queda = prof * 0.42f, e = 0.08f;
            for (int i = 0; i < n; i++)
            {
                float x0 = x - largura / 2 + i * p, x1 = x0 + p;
                Color c = i % 2 == 0 ? c1 : c2;
                b.Hexaedro(c,
                    new Vector3(x0, y - queda, z - prof), new Vector3(x1, y - queda, z - prof), new Vector3(x1, y, z), new Vector3(x0, y, z),
                    new Vector3(x0, y - queda + e, z - prof), new Vector3(x1, y - queda + e, z - prof), new Vector3(x1, y + e, z), new Vector3(x0, y + e, z));
                b.Caixa((x0 + x1) / 2, y - queda - 0.24f, z - prof + 0.03f, p, 0.3f, 0.06f, c);
            }
        }

        /// Telhado de duas águas com a cumeeira ao longo de X. Inclui os triângulos das empenas.
        static void DuasAguas(ConstrutorMalha b, float y, float lx, float lz, float alt, float beiral, Color telha, Color parede)
        {
            b.Perfil(-lx / 2, lx / 2, parede, new Vector2(-lz / 2, y), new Vector2(lz / 2, y), new Vector2(0, y + alt));
            float m = alt / (lz / 2), e = 0.26f, x = lx / 2 + beiral * 0.8f, zb = lz / 2 + beiral, yb = y - beiral * m;
            foreach (float s in Lados)
                b.Hexaedro(telha,
                    new Vector3(-x, yb, s * zb), new Vector3(x, yb, s * zb), new Vector3(x, y + alt, 0), new Vector3(-x, y + alt, 0),
                    new Vector3(-x, yb + e, s * zb), new Vector3(x, yb + e, s * zb), new Vector3(x, y + alt + e, 0), new Vector3(-x, y + alt + e, 0));
            b.Caixa(0, y + alt + e - 0.1f, 0, lx + beiral * 1.6f + 0.1f, 0.2f, 0.36f, telha * 0.86f);
        }

        static void QuatroAguas(ConstrutorMalha b, float y, float lx, float lz, float alt, float beiral, Color telha)
        {
            float x = lx + 2 * beiral, z = lz + 2 * beiral, c = Mathf.Max(0.5f, lx - lz);
            b.Caixa(0, y, 0, x, 0.22f, z, telha * 0.86f);
            b.Tronco(0, y + 0.22f, 0, x, z, alt, c, 0.4f, telha);
            b.Caixa(0, y + 0.16f + alt, 0, c + 0.3f, 0.18f, 0.5f, telha * 0.86f);
        }

        static void ArCondicionado(ConstrutorMalha b, float x, float y, float z)
        {
            b.Caixa(x, y, z, 1.5f, 0.9f, 1.1f, Branco * 0.93f);
            b.Cilindro(x, y + 0.9f, z, 0.4f, 0.4f, 0.08f, 8, Metal);
            b.Caixa(x, y + 0.15f, z - 0.52f, 1.1f, 0.6f, 0.1f, BetaoEscuro);
        }

        // ---------- Comércio ----------

        public static float LarguraLetreiro(string t) { return t.Length * 0.3f + 1f; }

        public static ConstrutorMalha Loja(FichaLoja f, System.Random r)
        {
            var b = new ConstrutorMalha();
            float L = f.largura, P = f.fundo, frente = -P / 2, hT = 3.4f, hP = 3f;
            float altura = hT + (f.pisos - 1) * hP;

            b.Caixa(0, 0, 0, L + 0.3f, 0.3f, P + 0.3f, BetaoEscuro);
            b.Caixa(0, 0, 0, L, hT, P, f.parede);
            if (f.pisos > 1)
            {
                b.Caixa(0, hT, 0, L, altura - hT, P, f.piso2);
                for (int i = 1; i < f.pisos; i++) b.Caixa(0, hT + (i - 1) * hP - 0.1f, 0, L + 0.24f, 0.2f, P + 0.24f, Branco);
            }

            // Montra e porta do rés-do-chão
            float lm = (L - 3.6f) / 2f;
            foreach (float s in Lados)
            {
                float x = s * (1.25f + lm / 2f);
                b.Caixa(x, 0.45f, frente, lm + 0.25f, 2f, 0.16f, Escuro);
                b.Caixa(x, 0.57f, frente - 0.04f, lm, 1.76f, 0.16f, Aceso(VidroAceso, 0.9f));
                // Silhuetas das prateleiras por trás do vidro
                for (int k = 0; k < 3; k++)
                    b.Caixa(x - lm * 0.3f + k * lm * 0.3f, 0.57f, frente - 0.06f, lm * 0.2f, 0.45f + 0.5f * (float)r.NextDouble(), 0.16f, Hex("B9814F"));
                b.Caixa(x, 0.57f, frente - 0.08f, 0.08f, 1.76f, 0.16f, Escuro);
            }
            Porta(b, 0, frente, 1.3f, 2.3f, f.placa, Escuro);
            Toldo(b, 0, 2.95f, frente, L * 0.92f, 1.5f, f.toldoA, f.toldoB);

            // Letreiro (o texto é acrescentado em ConstruirBairro)
            float lp = Mathf.Min(L - 0.8f, LarguraLetreiro(f.letreiro));
            b.Caixa(0, 3.1f, frente - 0.1f, lp + 0.16f, 0.96f, 0.24f, Branco);
            b.Caixa(0, 3.18f, frente - 0.14f, lp, 0.8f, 0.24f, f.placa);

            // Janelas nas quatro faces
            for (int lado = 0; lado < 4; lado++)
            {
                float face = lado % 2 == 0 ? L : P, recuo = lado % 2 == 0 ? P / 2 : L / 2;
                b.Entrar(Vector3.zero, lado * 90f);
                int n = Mathf.Max(2, Mathf.FloorToInt(face / 2.6f));
                for (int p = lado == 0 ? 1 : 0; p < f.pisos; p++)
                    for (int i = 0; i < n; i++)
                    {
                        float x = (i + 0.5f) * face / n - face / 2;
                        float y = p == 0 ? 1.2f : hT + (p - 1) * hP + (lado == 0 ? 1.05f : 0.8f);
                        Janela(b, x, y, -recuo, 1.25f, 1.35f, r.NextDouble() < 0.55, Branco);
                        if (!f.varandas || lado != 0 || p < 2) continue;   // no 1.º andar tapariam o letreiro
                        b.Caixa(x, y - 0.4f, -recuo - 0.5f, 1.9f, 0.14f, 1f, Branco);
                        b.Caixa(x, y - 0.26f, -recuo - 0.96f, 1.9f, 0.55f, 0.08f, f.toldoA);
                        b.Caixa(x - 0.6f, y - 0.26f, -recuo - 0.7f, 0.5f, 0.4f, 0.35f, Relva);
                    }
                b.Sair();
            }

            // Cobertura
            if (f.telhado == Telhado.Plano)
            {
                b.Caixa(0, altura, 0, L - 0.4f, 0.12f, P - 0.4f, BetaoEscuro);
                foreach (float s in Lados)
                {
                    b.Caixa(0, altura, s * (P / 2 - 0.1f), L + 0.3f, 0.75f, 0.35f, f.telha);
                    b.Caixa(s * (L / 2 - 0.1f), altura, 0, 0.35f, 0.74f, P + 0.28f, f.telha);
                }
                ArCondicionado(b, -L * 0.22f, altura + 0.1f, P * 0.18f);
                if (L > 9f) ArCondicionado(b, L * 0.05f, altura + 0.1f, P * 0.18f);
                b.Caixa(L * 0.3f, altura + 0.1f, P * 0.12f, 1.9f, 1.9f, 2f, f.piso2);
                b.Caixa(L * 0.3f, altura + 2f, P * 0.12f, 2.2f, 0.18f, 2.3f, f.telha);
            }
            else if (f.telhado == Telhado.QuatroAguas)
            {
                QuatroAguas(b, altura, L, P, 2.6f, 0.8f, f.telha);
            }
            else
            {
                b.Entrar(Vector3.zero, 90f);
                DuasAguas(b, altura, P, L, 3.4f, 0.75f, f.telha, f.parede);
                b.Sair();
                Janela(b, 0, altura + 1.25f, frente, 1.1f, 0.95f, true, Branco);
            }

            if (f.cruz)
            {
                float y = altura + 0.9f, z = frente + 0.3f;
                b.Caixa(0, altura, z, 0.2f, 1.4f, 0.2f, Metal);
                b.Caixa(0, y, z, 0.6f, 1.9f, 0.4f, Aceso(f.corCruz, 0.75f));
                b.Caixa(0, y + 0.65f, z, 1.9f, 0.6f, 0.41f, Aceso(f.corCruz, 0.75f));
            }
            if (f.antena)
            {
                float ax = -L * 0.3f, az = -P * 0.2f;
                b.Cilindro(ax, altura, az, 0.09f, 0.05f, 4.2f, 6, Metal);
                for (int i = 0; i < 3; i++) b.Caixa(ax, altura + 2.2f + i * 0.7f, az, 1.5f - i * 0.35f, 0.07f, 0.07f, Metal);
                b.Esfera(new Vector3(ax, altura + 4.3f, az), Vector3.one * 0.2f, 0, Aceso(Hex("FF5A4F")));
                b.Cilindro(L * 0.05f, altura, -P * 0.15f, 0.12f, 0.12f, 0.9f, 6, Metal);
                b.Entrar(new Vector3(L * 0.05f, altura + 1.1f, -P * 0.15f), Quaternion.Euler(-50f, 20f, 0f));
                b.Cilindro(0, 0, 0, 0.25f, 0.85f, 0.3f, 10, Branco);
                b.Sair();
            }
            if (f.letreiroVertical)
            {
                float h = altura - hT - 1f, x = -L / 2 - 0.55f, z = frente + 0.7f;
                b.Caixa(x, hT + 0.6f, z, 0.8f, h, 0.3f, f.placa);
                Color[] neon = { Hex("FF7BC0"), Hex("63E0E8"), Hex("FFD166"), Hex("9BE36B") };
                int n = Mathf.FloorToInt(h / 1.05f);
                for (int i = 0; i < n; i++) b.Caixa(x, hT + 0.8f + i * 1.05f, z, 0.5f, 0.7f, 0.36f, Aceso(neon[i % 4], 0.85f));
            }
            if (f.relogio)
            {
                b.Caixa(0, altura, frente + 0.5f, 3f, 2.4f, 1f, f.piso2);
                b.Caixa(0, altura + 2.4f, frente + 0.5f, 3.4f, 0.22f, 1.4f, f.telha);
                b.Entrar(new Vector3(0, altura + 1.25f, frente), Quaternion.Euler(-90f, 0f, 0f));
                b.Cilindro(0, 0, 0, 0.85f, 0.85f, 0.14f, 12, Escuro);
                b.Cilindro(0, 0.02f, 0, 0.7f, 0.7f, 0.16f, 12, Aceso(Branco, 0.35f));
                b.Sair();
                b.Caixa(0, altura + 1.22f, frente - 0.2f, 0.09f, 0.5f, 0.05f, Escuro);
                b.Caixa(0.17f, altura + 1.2f, frente - 0.2f, 0.4f, 0.09f, 0.05f, Escuro);
            }
            if (f.fruta)
            {
                Color[] cores = { Hex("E4572E"), Hex("F3A712"), Hex("8BB84A"), Hex("F6D04D") };
                for (int i = 0; i < 4; i++)
                {
                    float x = (i < 2 ? -1f : 1f) * (1.75f + (i % 2) * 1.35f);
                    b.Caixa(x, 0f, frente - 0.95f, 1.15f, 0.55f, 0.8f, Madeira);
                    for (int k = 0; k < 6; k++)
                        b.Esfera(new Vector3(x - 0.36f + (k % 3) * 0.36f, 0.62f, frente - 1.12f + (k / 3) * 0.34f), Vector3.one * 0.2f, 0, cores[i]);
                }
            }
            return b;
        }

        /// Quiosque do consultor de bairro (o ponto de partida do jogador).
        public static ConstrutorMalha Quiosque()
        {
            var b = new ConstrutorMalha();
            Color azul = Hex("3F6C9E");
            b.Caixa(0, 0, 0, 5.4f, 0.3f, 4.4f, Betao);
            b.Caixa(0, 0.3f, 0.3f, 4.6f, 1f, 3.2f, azul);
            b.Caixa(0, 1.3f, 0.3f, 4.2f, 1.5f, 2.8f, Aceso(VidroAceso, 0.8f));
            foreach (float x in new[] { -2.2f, 0f, 2.2f })
                foreach (float z in new[] { -1.2f, 1.8f }) b.Caixa(x, 1.3f, z, 0.2f, 1.5f, 0.2f, Branco);
            b.Caixa(0, 1.2f, -1.55f, 4.9f, 0.14f, 0.9f, Madeira);
            b.Caixa(1.1f, 1.34f, -1.5f, 0.8f, 0.06f, 0.5f, Metal);
            b.Caixa(1.1f, 1.4f, -1.28f, 0.8f, 0.5f, 0.06f, Aceso(Hex("7FD4F0"), 0.8f));
            b.Caixa(0, 2.8f, 0.3f, 4.8f, 0.2f, 3.4f, Branco);
            b.Entrar(new Vector3(0, 0, 0.3f));
            QuatroAguas(b, 2.95f, 4.6f, 3.2f, 1.3f, 0.5f, azul);
            b.Sair();
            b.Caixa(0, 2.3f, -2f, 4f, 0.8f, 0.18f, Escuro);
            return b;
        }

        // ---------- Casas ----------

        public static ConstrutorMalha Casa(Color parede, Color telha, Color porta, int pisos, bool garagem, bool empenaFrente, System.Random r)
        {
            var b = new ConstrutorMalha();
            float L = 7.6f, P = 6.8f, h = 3f * pisos, f = -P / 2, desvio = garagem ? 1.6f : 0f;
            b.Entrar(new Vector3(desvio, 0, 0));
            b.Caixa(0, 0, 0, L + 0.3f, 0.28f, P + 0.3f, BetaoEscuro);
            b.Caixa(0, 0, 0, L, h, P, parede);
            if (pisos > 1) b.Caixa(0, 2.95f, 0, L + 0.2f, 0.18f, P + 0.2f, Branco);
            DuasAguas(b, h, L, P, 2.3f, 0.6f, telha, parede);

            // Corpo avançado com a empena virada para a rua
            if (empenaFrente)
            {
                b.Caixa(1.9f, 0, f - 0.5f, 3.2f, h, 1.4f, parede);
                b.Entrar(new Vector3(1.9f, 0, f + 0.6f), 90f);
                DuasAguas(b, h - 0.02f, 3.6f, 3.2f, 1.45f, 0.4f, telha, parede);
                b.Sair();
                Janela(b, 1.9f, 1.05f, f - 1.2f, 1.6f, 1.3f, true, Branco);
                if (pisos > 1) Janela(b, 1.9f, 4.05f, f - 1.2f, 1.4f, 1.2f, r.NextDouble() < 0.5, Branco);
            }
            else Janela(b, 2f, 1.05f, f, 1.6f, 1.3f, true, Branco);

            const float xp = -1f;
            Porta(b, xp, f, 1.1f, 2.15f, porta, Branco);
            b.Caixa(xp, 2.55f, f - 0.55f, 2f, 0.14f, 1.2f, telha);
            foreach (float s in Lados) b.Caixa(xp + s * 0.85f, 0.1f, f - 1f, 0.12f, 2.45f, 0.12f, Branco);
            Janela(b, -2.75f, 1.05f, f, 1.1f, 1.2f, r.NextDouble() < 0.5, Branco);
            if (pisos > 1)
            {
                Janela(b, -2.4f, 4.05f, f, 1.2f, 1.2f, r.NextDouble() < 0.6, Branco);
                Janela(b, -0.6f, 4.05f, f, 1.2f, 1.2f, r.NextDouble() < 0.4, Branco);
            }

            for (int lado = 1; lado < 4; lado++)
            {
                float face = lado == 2 ? L : P, recuo = lado == 2 ? P / 2 : L / 2;
                b.Entrar(Vector3.zero, lado * 90f);
                for (int p = 0; p < pisos; p++)
                    foreach (float s in Lados)
                        if (!(garagem && lado == 1 && p == 0)) Janela(b, s * face * 0.25f, 1.05f + p * 3f, -recuo, 1.2f, 1.2f, r.NextDouble() < 0.4, Branco);
                b.Sair();
            }
            b.Caixa(-2.1f, h + 0.9f, 1.3f, 0.8f, 2.1f, 0.8f, Hex("A9705A"));
            b.Caixa(-2.1f, h + 3f, 1.3f, 1f, 0.2f, 1f, Betao);
            b.Sair();

            if (garagem)
            {
                const float gx = -3.9f;
                b.Caixa(gx, 0, 0.6f, 3.4f, 2.6f, 5.2f, parede * 0.97f);
                b.Entrar(new Vector3(gx, 0, 0.6f), 90f);
                DuasAguas(b, 2.6f, 5.2f, 3.4f, 1.2f, 0.35f, telha, parede);
                b.Sair();
                b.Caixa(gx, 0.05f, -2f, 2.7f, 2.2f, 0.14f, Branco);
                for (int i = 0; i < 4; i++) b.Caixa(gx, 0.12f + i * 0.53f, -2.05f, 2.45f, 0.46f, 0.14f, Hex("D9D3C8"));
            }
            return b;
        }

        // ---------- Natureza ----------

        public static ConstrutorMalha Arvore(Color copa, float alt, System.Random r)
        {
            var b = new ConstrutorMalha();
            b.Cilindro(0, 0, 0, 0.24f, 0.15f, alt * 0.5f, 6, MadeiraEscura);
            float y = alt * 0.62f, k = alt * 0.3f;
            b.Esfera(new Vector3(0, y, 0), new Vector3(k, k * 0.95f, k), 1, copa, 0.09f, r);
            b.Esfera(new Vector3(k * 0.55f, y - k * 0.25f, k * 0.25f), Vector3.one * k * 0.66f, 1, copa * 0.94f, 0.09f, r);
            b.Esfera(new Vector3(-k * 0.5f, y - k * 0.1f, -k * 0.35f), Vector3.one * k * 0.7f, 1, copa * 1.04f, 0.09f, r);
            b.Esfera(new Vector3(-k * 0.1f, y + k * 0.62f, k * 0.1f), Vector3.one * k * 0.6f, 1, copa * 1.08f, 0.09f, r);
            return b;
        }

        public static ConstrutorMalha Pinheiro(Color copa)
        {
            var b = new ConstrutorMalha();
            b.Cilindro(0, 0, 0, 0.22f, 0.18f, 1f, 6, MadeiraEscura);
            b.Cilindro(0, 0.8f, 0, 1.5f, 0.55f, 1.7f, 8, copa * 0.9f);
            b.Cilindro(0, 2.1f, 0, 1.2f, 0.4f, 1.6f, 8, copa);
            b.Cilindro(0, 3.3f, 0, 0.9f, 0.04f, 1.9f, 8, copa * 1.08f);
            return b;
        }

        public static ConstrutorMalha Arbusto(Color c, System.Random r)
        {
            var b = new ConstrutorMalha();
            b.Esfera(new Vector3(0, 0.4f, 0), new Vector3(0.65f, 0.55f, 0.6f), 1, c, 0.1f, r);
            b.Esfera(new Vector3(0.55f, 0.3f, 0.1f), new Vector3(0.45f, 0.4f, 0.45f), 1, c * 0.93f, 0.1f, r);
            return b;
        }

        // ---------- Carros (frente em +Z) ----------

        static void Rodas(ConstrutorMalha b, float lx, float z0, float z1)
        {
            foreach (float z in new[] { z0, z1 })
                foreach (float s in Lados)
                {
                    b.Entrar(new Vector3(s * lx / 2, 0.36f, z), Quaternion.Euler(0, 0, 90f));
                    b.Cilindro(0, -0.13f, 0, 0.36f, 0.36f, 0.26f, 10, Hex("26262E"));
                    b.Cilindro(0, -0.15f, 0, 0.18f, 0.18f, 0.3f, 8, Hex("C9CBD2"));
                    b.Sair();
                }
        }

        static void Farois(ConstrutorMalha b, float lx, float y, float zFrente, float zTras)
        {
            foreach (float s in Lados)
            {
                b.Caixa(s * lx * 0.34f, y, zFrente, 0.34f, 0.18f, 0.08f, Aceso(Hex("FFF3C9")));
                b.Caixa(s * lx * 0.36f, y, zTras, 0.3f, 0.18f, 0.08f, Aceso(Hex("E0473C"), 0.7f));
            }
            b.Caixa(0, y - 0.28f, zFrente, lx * 0.96f, 0.16f, 0.14f, Metal);
            b.Caixa(0, y - 0.28f, zTras, lx * 0.96f, 0.16f, 0.14f, Metal);
        }

        public static ConstrutorMalha Carro(Color c)
        {
            var b = new ConstrutorMalha();
            const float l = 1.8f;
            b.Perfil(-l / 2, l / 2, c, new Vector2(-2.05f, 0.32f), new Vector2(2.05f, 0.32f), new Vector2(2.1f, 0.72f),
                new Vector2(0.95f, 0.98f), new Vector2(-1.75f, 0.98f), new Vector2(-2.1f, 0.85f));
            b.Tronco(0, 0.95f, -0.35f, l * 0.92f, 2.5f, 0.55f, l * 0.76f, 1.5f, VidroEscuro);
            b.Tronco(0, 1.48f, -0.35f, l * 0.78f, 1.55f, 0.1f, l * 0.7f, 1.35f, c);
            foreach (float s in Lados) b.Caixa(s * l * 0.41f, 0.95f, -0.35f, 0.12f, 0.55f, 0.12f, c);
            Rodas(b, l, -1.3f, 1.3f);
            Farois(b, l, 0.6f, 2.07f, -2.07f);
            return b;
        }

        public static ConstrutorMalha Carrinha(Color c)
        {
            var b = new ConstrutorMalha();
            const float l = 1.9f;
            b.Caixa(0, 0.36f, 0, l, 0.5f, 4.8f, c);
            b.Perfil(-l / 2, l / 2, c, new Vector2(0.95f, 0.8f), new Vector2(2.4f, 0.8f), new Vector2(2.35f, 1.05f), new Vector2(0.95f, 1.15f));
            b.Tronco(0, 0.85f, 0.3f, l * 0.96f, 1.7f, 0.85f, l * 0.8f, 1.1f, VidroEscuro);
            b.Tronco(0, 1.68f, 0.3f, l * 0.82f, 1.15f, 0.1f, l * 0.74f, 1f, c);
            foreach (float s in Lados) b.Caixa(s * (l / 2 - 0.06f), 0.85f, -1.45f, 0.12f, 0.4f, 1.85f, c);
            b.Caixa(0, 0.85f, -2.35f, l, 0.4f, 0.12f, c);
            b.Caixa(0.3f, 0.86f, -1.5f, 0.9f, 0.5f, 0.9f, Madeira);
            Rodas(b, l, -1.5f, 1.55f);
            Farois(b, l, 0.6f, 2.4f, -2.4f);
            return b;
        }

        /// Candongueiro azul e branco, o táxi colectivo das cidades angolanas.
        public static ConstrutorMalha Candongueiro()
        {
            var b = new ConstrutorMalha();
            const float l = 1.95f;
            Color azul = Hex("4A90C9");
            b.Caixa(0, 0.34f, 0, l, 0.72f, 4.9f, azul);
            b.Perfil(-l / 2, l / 2, Branco, new Vector2(-2.45f, 1.06f), new Vector2(2.4f, 1.06f), new Vector2(1.75f, 2.05f), new Vector2(-2.35f, 2.05f));
            b.Caixa(0, 2.05f, -0.3f, l * 0.9f, 0.1f, 3.8f, Branco);
            foreach (float s in Lados)
                for (int i = 0; i < 4; i++) b.Caixa(s * l / 2, 1.2f, -1.85f + i, 0.06f, 0.58f, 0.82f, VidroEscuro);
            b.Hexaedro(VidroEscuro,
                new Vector3(-0.85f, 1.14f, 2.25f), new Vector3(0.85f, 1.14f, 2.25f), new Vector3(0.85f, 1.14f, 2.39f), new Vector3(-0.85f, 1.14f, 2.39f),
                new Vector3(-0.8f, 1.92f, 1.75f), new Vector3(0.8f, 1.92f, 1.75f), new Vector3(0.8f, 1.92f, 1.88f), new Vector3(-0.8f, 1.92f, 1.88f));
            b.Caixa(0, 1.2f, -2.42f, 1.5f, 0.6f, 0.1f, VidroEscuro);
            Rodas(b, l, -1.55f, 1.55f);
            Farois(b, l, 0.66f, 2.46f, -2.46f);
            return b;
        }

        // ---------- Rua ----------

        public static ConstrutorMalha Candeeiro()
        {
            var b = new ConstrutorMalha();
            b.Cilindro(0, 0, 0, 0.2f, 0.14f, 0.4f, 8, Escuro);
            b.Cilindro(0, 0.4f, 0, 0.08f, 0.06f, 4f, 6, Escuro);
            b.Caixa(0, 4.3f, -0.45f, 0.09f, 0.09f, 1f, Escuro);
            b.Cilindro(0, 4.12f, -0.9f, 0.3f, 0.12f, 0.3f, 8, Escuro);
            b.Esfera(new Vector3(0, 4.05f, -0.9f), Vector3.one * 0.2f, 1, Aceso(Hex("FFE9B0")));
            return b;
        }

        public static ConstrutorMalha Banco()
        {
            var b = new ConstrutorMalha();
            foreach (float s in Lados) { b.Caixa(s * 0.75f, 0, 0, 0.12f, 0.45f, 0.5f, Escuro); b.Caixa(s * 0.75f, 0.45f, 0.32f, 0.08f, 0.5f, 0.06f, Escuro); }
            for (int i = 0; i < 3; i++) b.Caixa(0, 0.45f, -0.18f + i * 0.18f, 1.9f, 0.07f, 0.14f, Madeira);
            for (int i = 0; i < 2; i++) b.Caixa(0, 0.65f + i * 0.2f, 0.27f, 1.9f, 0.14f, 0.06f, Madeira);
            return b;
        }

        public static ConstrutorMalha Floreira(System.Random r)
        {
            var b = new ConstrutorMalha();
            b.Caixa(0, 0, 0, 1.6f, 0.45f, 0.7f, Terracota);
            b.Caixa(0, 0.42f, 0, 1.4f, 0.06f, 0.5f, MadeiraEscura);
            Color[] f = { Hex("E86A8A"), Hex("F2C14E"), Hex("F4F0E6") };
            for (int i = 0; i < 5; i++)
            {
                float x = -0.56f + i * 0.28f;
                b.Esfera(new Vector3(x, 0.58f, 0), new Vector3(0.22f, 0.2f, 0.24f), 0, Relva * 0.9f, 0.1f, r);
                b.Esfera(new Vector3(x, 0.8f, (i % 2) * 0.16f - 0.08f), Vector3.one * 0.12f, 0, f[i % 3]);
            }
            return b;
        }

        public static ConstrutorMalha Lixo()
        {
            var b = new ConstrutorMalha();
            b.Cilindro(0, 0, 0, 0.26f, 0.32f, 0.8f, 8, Hex("4F8A6B"));
            b.Cilindro(0, 0.8f, 0, 0.36f, 0.2f, 0.14f, 8, Escuro);
            return b;
        }

        public static ConstrutorMalha CaixaCorreio()
        {
            var b = new ConstrutorMalha();
            b.Caixa(0, 0, 0, 0.1f, 0.95f, 0.1f, Madeira);
            b.Caixa(0, 0.95f, 0, 0.34f, 0.34f, 0.55f, Hex("C8483F"));
            return b;
        }

        public static ConstrutorMalha PlacaRua()
        {
            var b = new ConstrutorMalha();
            foreach (float s in Lados) b.Caixa(s * 2.3f, 0, 0, 0.16f, 2.9f, 0.16f, Metal);
            b.Caixa(0, 1.9f, -0.02f, 5.4f, 1f, 0.16f, Branco);
            b.Caixa(0, 1.98f, -0.05f, 5.2f, 0.84f, 0.16f, Hex("2F7A5B"));
            return b;
        }

        public static ConstrutorMalha Pessoa(Color camisa, Color calcas, Color pele, bool consultor)
        {
            var b = new ConstrutorMalha();
            foreach (float s in Lados)
            {
                b.Caixa(s * 0.13f, 0.08f, 0, 0.2f, 0.72f, 0.22f, calcas);
                b.Caixa(s * 0.13f, 0, -0.05f, 0.21f, 0.1f, 0.34f, Escuro);
                b.Caixa(s * 0.35f, 0.95f, 0, 0.15f, 0.48f, 0.2f, camisa);
                b.Caixa(s * 0.35f, 0.78f, 0, 0.13f, 0.18f, 0.16f, pele);
            }
            b.Tronco(0, 0.78f, 0, 0.48f, 0.28f, 0.66f, 0.56f, 0.3f, camisa);
            b.Esfera(new Vector3(0, 1.68f, 0), new Vector3(0.23f, 0.26f, 0.23f), 1, pele);
            b.Esfera(new Vector3(0, 1.8f, 0.05f), new Vector3(0.25f, 0.2f, 0.24f), 1, Hex("2B211E"));
            if (consultor)
            {
                b.Caixa(0, 0.95f, -0.15f, 0.1f, 0.45f, 0.06f, Hex("D9483B"));
                b.Caixa(0.42f, 0.42f, 0, 0.14f, 0.36f, 0.52f, Madeira);
                b.Caixa(0.42f, 0.78f, 0, 0.06f, 0.06f, 0.2f, MadeiraEscura);
            }
            return b;
        }

        /// Marcador vermelho dos pontos de diagnóstico de risco.
        public static ConstrutorMalha Marcador()
        {
            var b = new ConstrutorMalha();
            Color v = Aceso(Hex("F0483E"), 0.8f);
            b.Esfera(Vector3.zero, Vector3.one * 0.85f, 1, v);
            b.Cilindro(0, -1.5f, 0, 0.02f, 0.42f, 0.8f, 8, v);
            b.Caixa(0, -0.1f, -0.82f, 0.2f, 0.58f, 0.14f, Aceso(Color.white));
            b.Caixa(0, -0.42f, -0.82f, 0.2f, 0.2f, 0.14f, Aceso(Color.white));
            return b;
        }

        /// Marcador verde com um visto: negócio já protegido.
        public static ConstrutorMalha MarcadorFeito()
        {
            var b = new ConstrutorMalha();
            Color v = Aceso(Hex("3FA66B"), 0.8f);
            b.Esfera(Vector3.zero, Vector3.one * 0.85f, 1, v);
            b.Cilindro(0, -1.5f, 0, 0.02f, 0.42f, 0.8f, 8, v);
            b.Entrar(new Vector3(-0.1f, -0.3f, -0.84f), Quaternion.Euler(0, 0, -40f));
            b.Caixa(0, 0, 0, 0.17f, 0.75f, 0.14f, Aceso(Color.white));
            b.Sair();
            b.Entrar(new Vector3(-0.1f, -0.3f, -0.84f), Quaternion.Euler(0, 0, 50f));
            b.Caixa(0, 0, 0, 0.17f, 0.36f, 0.14f, Aceso(Color.white));
            b.Sair();
            return b;
        }
    }
}
#endif
