using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Experiment: builds a separate Android app that starts in the TTS benchmark scene and can switch to
/// XR_Home. Uses its own package id, so it installs next to the real app, and leaves the project's build
/// scene list and settings as they were.
/// </summary>
public static class TtsBenchmarkBuild
{
    private const string ApkPath = "Builds/TtsBenchmark.apk";

    private static readonly string[] Scenes =
    {
        "Assets/Scenes/Experiments/TtsBenchmark.unity",
        "Assets/Scenes/XR_Home.unity",
        "Assets/Scenes/House.unity"
    };

    [MenuItem("Tools/TTS Benchmark/Build Android APK")]
    private static void Build() => Build(BuildOptions.None);

    [MenuItem("Tools/TTS Benchmark/Build And Run On Phone")]
    private static void BuildAndRun() => Build(BuildOptions.AutoRunPlayer);

    private static void Build(BuildOptions options)
    {
        string originalId = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);
        string originalName = PlayerSettings.productName;
        bool originalFramePacing = PlayerSettings.Android.optimizedFramePacing;
        try
        {
            // Frame pacing adds a native CMake step whose paths exceed Windows' 260-character limit here.
            PlayerSettings.Android.optimizedFramePacing = false;

            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, originalId + ".ttsbench");
            PlayerSettings.productName = "Lumiere TTS Test";

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                options = options
            });

            BuildSummary summary = report.summary;
            Debug.Log($"[TtsBenchmarkBuild] {summary.result}: {summary.totalErrors} error(s), " +
                      $"{summary.totalSize / (1024 * 1024)} MB, {ApkPath}");
        }
        finally
        {
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, originalId);
            PlayerSettings.productName = originalName;
            PlayerSettings.Android.optimizedFramePacing = originalFramePacing;
            AssetDatabase.SaveAssets();
        }
    }
}
