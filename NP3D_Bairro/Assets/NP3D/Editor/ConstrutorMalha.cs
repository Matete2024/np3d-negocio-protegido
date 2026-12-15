#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace NP3D.EditorTools
{
    /// Constrói uma malha low-poly juntando sólidos convexos simples.
    /// Cada triângulo tem os seus próprios vértices (faces planas, sem suavização) e a cor fica
    /// guardada no vértice. O canal alfa da cor diz quanto a face brilha (0 = nada, 1 = luz acesa).
    public class ConstrutorMalha
    {
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Color> cores = new List<Color>();
        readonly List<int> indices = new List<int>();
        readonly Stack<Matrix4x4> pilha = new Stack<Matrix4x4>();
        Matrix4x4 m = Matrix4x4.identity;

        public int Triangulos { get { return indices.Count / 3; } }

        // ---------- Referencial local ----------

        /// Passa a desenhar num referencial local (posição + rotação em graus).
        public void Entrar(Vector3 posicao, float rotY = 0f) { Entrar(posicao, Quaternion.Euler(0f, rotY, 0f)); }
        public void Entrar(Vector3 posicao, Quaternion rot)
        {
            pilha.Push(m);
            m = m * Matrix4x4.TRS(posicao, rot, Vector3.one);
        }
        public void Sair() { m = pilha.Pop(); }

        // ---------- Sólidos ----------

        public static Color Luz(Color c, float brilho = 1f) { c.a = brilho; return c; }

        /// Sólido convexo: as faces são viradas automaticamente para fora.
        public void Convexo(Color cor, params Vector3[][] faces)
        {
            Vector3 centro = Vector3.zero;
            int n = 0;
            foreach (var f in faces) foreach (var p in f) { centro += p; n++; }
            centro /= n;
            foreach (var f in faces)
                for (int i = 1; i < f.Length - 1; i++) Triangulo(f[0], f[i], f[i + 1], centro, cor);
        }

        void Triangulo(Vector3 a, Vector3 b, Vector3 c, Vector3 centro, Color cor)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a);
            if (normal.sqrMagnitude < 1e-10f) return;
            if (Vector3.Dot(normal, (a + b + c) / 3f - centro) < 0f) { var t = b; b = c; c = t; }
            int i = vertices.Count;
            vertices.Add(m.MultiplyPoint3x4(a)); vertices.Add(m.MultiplyPoint3x4(b)); vertices.Add(m.MultiplyPoint3x4(c));
            cores.Add(cor); cores.Add(cor); cores.Add(cor);
            indices.Add(i); indices.Add(i + 1); indices.Add(i + 2);
        }

        /// Seis faces a partir de 8 pontos: 0-3 em baixo e 4-7 em cima, pela mesma ordem.
        public void Hexaedro(Color cor, params Vector3[] p)
        {
            Convexo(cor,
                new[] { p[0], p[1], p[2], p[3] }, new[] { p[4], p[5], p[6], p[7] },
                new[] { p[0], p[1], p[5], p[4] }, new[] { p[1], p[2], p[6], p[5] },
                new[] { p[2], p[3], p[7], p[6] }, new[] { p[3], p[0], p[4], p[7] });
        }

        /// Caixa definida pelo centro da base.
        public void Caixa(float x, float y, float z, float lx, float ly, float lz, Color cor)
        {
            Tronco(x, y, z, lx, lz, ly, lx, lz, cor);
        }

        /// Caixa cuja base e topo podem ter tamanhos diferentes (telhados, cabinas de carros).
        public void Tronco(float x, float y, float z, float lx, float lz, float alt, float tx, float tz, Color cor, float desvioZ = 0f)
        {
            float a = lx / 2, b = lz / 2, c = tx / 2, d = tz / 2, t = y + alt, e = z + desvioZ;
            Hexaedro(cor,
                new Vector3(x - a, y, z - b), new Vector3(x + a, y, z - b), new Vector3(x + a, y, z + b), new Vector3(x - a, y, z + b),
                new Vector3(x - c, t, e - d), new Vector3(x + c, t, e - d), new Vector3(x + c, t, e + d), new Vector3(x - c, t, e + d));
        }

        /// Perfil convexo no plano (z, y) esticado ao longo de x.
        public void Perfil(float x0, float x1, Color cor, params Vector2[] zy)
        {
            int n = zy.Length;
            var faces = new Vector3[n + 2][];
            var a = new Vector3[n]; var b = new Vector3[n];
            for (int i = 0; i < n; i++) { a[i] = new Vector3(x0, zy[i].y, zy[i].x); b[i] = new Vector3(x1, zy[i].y, zy[i].x); }
            faces[0] = a; faces[1] = b;
            for (int i = 0; i < n; i++) { int j = (i + 1) % n; faces[i + 2] = new[] { a[i], a[j], b[j], b[i] }; }
            Convexo(cor, faces);
        }

        /// Contorno convexo no plano (x, z) levantado de y0 a y1.
        public void Laje(float y0, float y1, Color cor, params Vector2[] xz)
        {
            int n = xz.Length;
            var faces = new Vector3[n + 2][];
            var a = new Vector3[n]; var b = new Vector3[n];
            for (int i = 0; i < n; i++) { a[i] = new Vector3(xz[i].x, y0, xz[i].y); b[i] = new Vector3(xz[i].x, y1, xz[i].y); }
            faces[0] = a; faces[1] = b;
            for (int i = 0; i < n; i++) { int j = (i + 1) % n; faces[i + 2] = new[] { a[i], a[j], b[j], b[i] }; }
            Convexo(cor, faces);
        }

        /// Cilindro ou cone vertical com poucos lados.
        public void Cilindro(float x, float y, float z, float raioBase, float raioTopo, float alt, int lados, Color cor)
        {
            var faces = new Vector3[lados + 2][];
            var a = new Vector3[lados]; var b = new Vector3[lados];
            for (int i = 0; i < lados; i++)
            {
                float ang = 2f * Mathf.PI * (i + 0.5f) / lados;
                var d = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
                a[i] = new Vector3(x, y, z) + d * raioBase;
                b[i] = new Vector3(x, y + alt, z) + d * raioTopo;
            }
            faces[0] = a; faces[1] = b;
            for (int i = 0; i < lados; i++) { int j = (i + 1) % lados; faces[i + 2] = new[] { a[i], a[j], b[j], b[i] }; }
            Convexo(cor, faces);
        }

        /// Esfera facetada (icosaedro), com irregularidade opcional para as copas das árvores.
        public void Esfera(Vector3 centro, Vector3 raio, int divisoes, Color cor, float irregular = 0f, System.Random rnd = null)
        {
            float t = (1f + Mathf.Sqrt(5f)) / 2f;
            var v = new List<Vector3> {
                new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
                new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
                new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1) };
            var f = new List<int> { 0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11, 1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8,
                                    3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9, 4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1 };
            for (int i = 0; i < v.Count; i++) v[i] = v[i].normalized;
            for (int s = 0; s < divisoes; s++)
            {
                var meio = new Dictionary<long, int>();
                var nf = new List<int>();
                for (int i = 0; i < f.Count; i += 3)
                {
                    int a = f[i], b = f[i + 1], c = f[i + 2];
                    int ab = Meio(a, b, v, meio), bc = Meio(b, c, v, meio), ca = Meio(c, a, v, meio);
                    nf.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
                }
                f = nf;
            }
            for (int i = 0; i < v.Count; i++)
            {
                float k = rnd == null ? 1f : 1f + ((float)rnd.NextDouble() * 2f - 1f) * irregular;
                v[i] = centro + Vector3.Scale(v[i] * k, raio);
            }
            for (int i = 0; i < f.Count; i += 3)
            {
                Color c = cor;
                if (rnd != null)
                {
                    float k = 0.95f + (float)rnd.NextDouble() * 0.1f;
                    c = new Color(cor.r * k, cor.g * k, cor.b * k, cor.a);
                }
                Triangulo(v[f[i]], v[f[i + 1]], v[f[i + 2]], centro, c);
            }
        }

        static int Meio(int a, int b, List<Vector3> v, Dictionary<long, int> meio)
        {
            long chave = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
            int i;
            if (meio.TryGetValue(chave, out i)) return i;
            v.Add(((v[a] + v[b]) / 2f).normalized);
            meio[chave] = v.Count - 1;
            return v.Count - 1;
        }

        // ---------- Resultado ----------

        /// Escreve a geometria numa malha nova ou já existente.
        public void Preencher(Mesh malha)
        {
            malha.Clear();
            malha.indexFormat = vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            malha.SetVertices(vertices);
            malha.SetColors(cores);
            malha.SetTriangles(indices, 0);
            malha.RecalculateNormals();
            malha.RecalculateBounds();
        }
    }
}
#endif
