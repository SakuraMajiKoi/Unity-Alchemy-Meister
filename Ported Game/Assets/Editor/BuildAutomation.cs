using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Kamidori.Editor
{

public static class BuildAutomation
{
    public static void BuildWindowsTitleSlice()
        => BuildWindowsTitleSlice(BuildOptions.Development);

    public static void BuildWindowsTitleSliceRelease()
        => BuildWindowsTitleSlice(BuildOptions.None);

    private static void BuildWindowsTitleSlice(BuildOptions options)
    {
        const string scenePath = "Assets/Scenes/Bootstrap.unity";
        Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorSceneManager.SaveScene(scene, scenePath);

        PlayerSettings.productName = "Kamidori Alchemy Meister Port";
        PlayerSettings.companyName = "Kamidori Port Project";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = UnityEngine.FullScreenMode.Windowed;
        PlayerSettings.runInBackground = true;
        PlayerSettings.SplashScreen.show = false;
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { scenePath },
            locationPathName = "Build/KamidoriPort.exe",
            target = BuildTarget.StandaloneWindows64,
            options = options
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException($"Build failed: {report.summary.result}, errors={report.summary.totalErrors}");
    }
}
}
