using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace IcyCups.Tools
{
    /// <summary>
    /// Builds from the command line, so every build uses the same settings:
    /// Unity -batchmode -buildTarget WebGL -executeMethod IcyCups.Tools.PlayerBuilds.Web -buildOutput folder
    /// </summary>
    public static class PlayerBuilds
    {
        private static readonly string[] Scenes = { "Assets/Scenes/Main.unity" };

        // Slower than a normal build. The Profiler of the open Editor connects to it by itself.
        private const BuildOptions ForProfiler = BuildOptions.Development | BuildOptions.ConnectWithProfiler;

        public static void Web() => BuildWeb("Build/Web", BuildOptions.None);

        public static void WebDevelopment() => BuildWeb("Build/WebDevelopment", ForProfiler);

        public static void Android() => BuildAndroid("Build/Android", "IcyCups.apk", BuildOptions.None);

        public static void AndroidDevelopment() =>
            BuildAndroid("Build/AndroidDevelopment", "IcyCups-development.apk", ForProfiler);

        private static void BuildWeb(string folder, BuildOptions options)
        {
            // GitHub Pages does not say that a file is compressed, so the page has to unpack it by itself.
            PlayerSettings.WebGL.decompressionFallback = true;
            // A browser may keep old files for a while. New names keep it from mixing two builds.
            PlayerSettings.WebGL.nameFilesAsHashes = true;
            PlayerSettings.WebGL.template = "PROJECT:IcyCups";
            Build(BuildTarget.WebGL, Output(folder), options);
        }

        private static void BuildAndroid(string folder, string file, BuildOptions options)
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.buildAppBundle = false;
            Build(BuildTarget.Android, Path.Combine(Output(folder), file), options);
        }

        private static void Build(BuildTarget target, string path, BuildOptions options)
        {
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Scenes, target = target, targetGroup = BuildPipeline.GetBuildTargetGroup(target),
                locationPathName = path, options = options
            });
            BuildSummary summary = report.summary;
            Debug.Log($"[build] {target} {summary.result}, {summary.totalErrors} errors, {summary.totalTime.TotalSeconds:0} s, {path}");
            if (summary.result == BuildResult.Succeeded) LogSizes(path);
            if (Application.isBatchMode) EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        private static void LogSizes(string path)
        {
            string[] files = File.Exists(path) ? new[] { path } : Directory.GetFiles(path, "*", SearchOption.AllDirectories);
            long total = 0;
            foreach (string file in files)
            {
                long size = new FileInfo(file).Length;
                total += size;
                Debug.Log($"[build] {size / 1024f / 1024f:0.00} MB {Path.GetFileName(file)}");
            }

            Debug.Log($"[build] {total / 1024f / 1024f:0.00} MB in total");
        }

        private static string Output(string fallback)
        {
            string[] arguments = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(arguments, "-buildOutput");
            string folder = index >= 0 && index + 1 < arguments.Length ? arguments[index + 1] : fallback;
            Directory.CreateDirectory(folder);
            return folder;
        }
    }
}
