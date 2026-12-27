using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public static class AndroidBuildSetup
{
    private static bool _isBuilding = false;

    static AndroidBuildSetup()
    {
        ConfigureEnvironment();
        EditorApplication.update -= CheckBuildTrigger;
        EditorApplication.update += CheckBuildTrigger;
    }

    private static void CheckBuildTrigger()
    {
        if (_isBuilding) return;

        string triggerPath = Path.Combine(Directory.GetCurrentDirectory(), "trigger_build.txt");
        if (File.Exists(triggerPath))
        {
            _isBuilding = true;
            try
            {
                File.Delete(triggerPath);
            }
            catch { }
            Debug.Log("[AndroidBuildSetup] Build trigger file detected! Executing Android APK build...");
            try
            {
                BuildAndroidPhase6CMenu();
            }
            catch (Exception ex)
            {
                Debug.LogError("[AndroidBuildSetup] Build exception: " + ex);
            }
            finally
            {
                _isBuilding = false;
            }
        }
    }

    public static void ConfigureEnvironment()
    {
        string openJdk = @"D:\Unity  Editor\6000.3.11f1\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK";
        if (Directory.Exists(openJdk))
        {
            Environment.SetEnvironmentVariable("JAVA_HOME", openJdk);
            Environment.SetEnvironmentVariable("SKIP_JDK_VERSION_CHECK", "1");
            Environment.SetEnvironmentVariable("JAVA_TOOL_OPTIONS", "");
            Environment.SetEnvironmentVariable("GRADLE_OPTS", "");
            string path = Environment.GetEnvironmentVariable("PATH") ?? "";
            string bin = Path.Combine(openJdk, "bin");
            if (!path.Contains(bin))
            {
                Environment.SetEnvironmentVariable("PATH", bin + ";" + path);
            }
        }
    }

    [MenuItem("Build/Build Android Phase 6C APK")]
    public static void BuildAndroidPhase6CMenu()
    {
        string path = "Builds/Android/GlowOrbit_Phase6C_InterstitialAds.apk";
        BuildReport report = PerformBuild(path, true);
        if (report.summary.result == BuildResult.Succeeded)
        {
            string rootPath = "GlowOrbit_Phase6C_InterstitialAds.apk";
            File.Copy(path, rootPath, true);
            Debug.Log($"[AndroidBuildSetup] Build succeeded! Copied APK to project root: {rootPath}");
        }
    }

    [MenuItem("Build/Build Android Phase 6B APK")]
    public static void BuildAndroidPhase6BMenu()
    {
        string path = "Builds/Android/GlowOrbit_Phase6B_RewardedAds.apk";
        BuildReport report = PerformBuild(path, true);
        if (report.summary.result == BuildResult.Succeeded)
        {
            string rootPath = "GlowOrbit_Phase6B_RewardedAds.apk";
            File.Copy(path, rootPath, true);
            Debug.Log($"[AndroidBuildSetup] Build succeeded! Copied APK to project root: {rootPath}");
        }
    }

    [MenuItem("Build/Build Android Phase 5B APK")]
    public static void BuildAndroidPhase5BMenu()
    {
        string path = "Builds/Android/GlowOrbit_Phase5B.apk";
        BuildReport report = PerformBuild(path, true);
        if (report.summary.result == BuildResult.Succeeded)
        {
            string rootPath = "GlowOrbit_Phase5B.apk";
            File.Copy(path, rootPath, true);
            Debug.Log($"[AndroidBuildSetup] Build succeeded! Copied APK to project root: {rootPath}");
        }
    }

    [MenuItem("Build/Build Android Test APK")]
    public static void BuildAndroidMenu()
    {
        string path = "Builds/Android/GlowOrbit_Phase5B.apk";
        BuildReport report = PerformBuild(path, true);
        if (report.summary.result == BuildResult.Succeeded)
        {
            string rootPath = "GlowOrbit_Phase5B.apk";
            File.Copy(path, rootPath, true);
            Debug.Log($"[AndroidBuildSetup] Build succeeded! Copied APK to project root: {rootPath}");
        }
    }

    [MenuItem("Build/Build Android Phase 5A Fix APK")]
    public static void BuildAndroidPhase5AFixMenu()
    {
        string path = "Builds/Android/GlowOrbit_Phase5A_Fix.apk";
        BuildReport report = PerformBuild(path, true);
        if (report.summary.result == BuildResult.Succeeded)
        {
            string rootPath = "GlowOrbit_Phase5A_Fix.apk";
            File.Copy(path, rootPath, true);
            Debug.Log($"[AndroidBuildSetup] Build succeeded! Copied APK to project root: {rootPath}");
        }
    }

    public static BuildReport PerformBuild(string outputPath, bool developmentBuild = true)
    {
        ConfigureEnvironment();

        // Release configuration safety validation
        bool isValid = GlowOrbit.Monetization.AdConfiguration.ValidateConfiguration(!developmentBuild, out string validationMsg);
        if (!developmentBuild && !isValid)
        {
            Debug.LogError($"[AndroidBuildSetup] BUILD VALIDATION ALERT: {validationMsg}");
        }

        string outputDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SampleScene.unity" },
            locationPathName = outputPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = developmentBuild ? (BuildOptions.Development | BuildOptions.AllowDebugging) : BuildOptions.None
        };

        Debug.Log($"[AndroidBuildSetup] Starting Android build: {outputPath} (dev={developmentBuild})...");
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"[AndroidBuildSetup] Build result: {report.summary.result} ({report.summary.totalSize / (1024 * 1024)} MB)");
        return report;
    }
}

public class ReleaseBuildValidator : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        bool isRelease = (report.summary.options & BuildOptions.Development) == 0;
        GlowOrbit.Monetization.AdConfiguration.ValidateConfiguration(isRelease, out _);
    }
}
