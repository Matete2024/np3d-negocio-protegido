#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace NP3D.EditorTools
{
    /// Menu NP3D > Gerar versão Windows: cria o executável em Builds/Windows.
    public static class CompilarJogo
    {
        [MenuItem("NP3D/Gerar versão Windows")]
        public static void Gerar()
        {
            string pasta = Path.Combine(Directory.GetCurrentDirectory(), "Builds", "Windows");
            Directory.CreateDirectory(pasta);
            var r = BuildPipeline.BuildPlayer(new[] { ConstruirBairro.CaminhoCena }, Path.Combine(pasta, "NP3D.exe"), BuildTarget.StandaloneWindows64, BuildOptions.None);
            Debug.Log("NP3D: versão Windows " + r.summary.result + ", " + r.summary.totalSize / 1048576 + " MB, " + r.summary.totalErrors + " erros");
            if (r.summary.result != BuildResult.Succeeded && Application.isBatchMode) EditorApplication.Exit(1);
        }
    }
}
#endif
