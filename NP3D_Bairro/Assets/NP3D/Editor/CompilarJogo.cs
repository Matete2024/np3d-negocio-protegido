#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace NP3D.EditorTools
{
    /// Menu NP3D > Gerar versão Windows: cria o executável em Builds/Windows.
    public static class CompilarJogo
    {
        /// Menu NP3D > Gerar versão Android: cria o APK em Builds/Android. Precisa do módulo Android do Unity.
        [MenuItem("NP3D/Gerar versão Android")]
        public static void GerarAndroid()
        {
            UsarFerramentas();
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.grupog8.np3d");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
            PlayerSettings.Android.renderOutsideSafeArea = false;      // não fica nada por baixo da câmara do telefone
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = PlayerSettings.allowedAutorotateToLandscapeRight = true;
            EditorUserBuildSettings.buildAppBundle = false;
            string pasta = Path.Combine(Directory.GetCurrentDirectory(), "Builds", "Android");
            Directory.CreateDirectory(pasta);
            var r = BuildPipeline.BuildPlayer(new[] { ConstruirBairro.CaminhoCena }, Path.Combine(pasta, "NP3D.apk"), BuildTarget.Android, BuildOptions.None);
            Debug.Log("NP3D: versão Android " + r.summary.result + ", " + r.summary.totalErrors + " erros");
            if (r.summary.result != BuildResult.Succeeded && Application.isBatchMode) EditorApplication.Exit(1);
        }

        /// Se existir a pasta AndroidUnity na pasta do utilizador, usa o SDK, o NDK e o JDK que lá estão.
        /// Sem ela, ficam as ferramentas instaladas pelo Unity Hub.
        static void UsarFerramentas()
        {
            string raiz = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile), "AndroidUnity");
            if (!Directory.Exists(Path.Combine(raiz, "SDK"))) return;
            System.Type tipo = null;
            foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) tipo = tipo ?? a.GetType("UnityEditor.Android.AndroidExternalToolsSettings");
            if (tipo == null) { Debug.LogError("NP3D: falta o módulo Android do Unity"); return; }
            tipo.GetProperty("jdkRootPath").SetValue(null, Path.Combine(raiz, "OpenJDK"));
            tipo.GetProperty("sdkRootPath").SetValue(null, Path.Combine(raiz, "SDK"));
            tipo.GetProperty("ndkRootPath").SetValue(null, Path.Combine(raiz, "NDK"));
        }

        /// Menu NP3D > Gerar versão Web: cria em Builds/Web a pasta que se publica num site (ex.: GitHub Pages).
        [MenuItem("NP3D/Gerar versão Web")]
        public static void GerarWeb()
        {
            // Gzip com descompressão no próprio jogo: funciona em qualquer servidor, incluindo o GitHub Pages
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.None;
            PlayerSettings.WebGL.template = "PROJECT:NP3D";   // Assets/WebGLTemplates/NP3D: página em ecrã inteiro, em português
            PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, UnityEditor.Build.Il2CppCodeGeneration.OptimizeSize);
            // Sem isto o Unity tira da versão Web o módulo da interface (UI Toolkit) e o menu não aparece
            PlayerSettings.stripEngineCode = false;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Minimal);
            string pasta = Path.Combine(Directory.GetCurrentDirectory(), "Builds", "Web");
            if (Directory.Exists(pasta)) Directory.Delete(pasta, true);
            var r = BuildPipeline.BuildPlayer(new[] { ConstruirBairro.CaminhoCena }, pasta, BuildTarget.WebGL, BuildOptions.None);
            Debug.Log("NP3D: versão Web " + r.summary.result + ", " + r.summary.totalErrors + " erros");
            if (r.summary.result != BuildResult.Succeeded && Application.isBatchMode) EditorApplication.Exit(1);
        }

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
