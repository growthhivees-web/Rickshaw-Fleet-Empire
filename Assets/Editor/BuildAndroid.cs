using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Rickshaw Fleet Empire - Android APK build, self-hosted Windows runner ke liye.
/// Ise Unity Editor mein batch mode se chalaya jata hai, koi license secret nahi chahiye,
/// kyunki machine par Unity Hub pehle se signed-in aur Personal license active hai.
///
/// Command (PowerShell, project folder mein):
/// & "C:\Program Files\Unity\Hub\Editor\2022.3.50f1\Editor\Unity.exe" -batchmode -nographics -quit -projectPath "." -executeMethod BuildAndroid.BuildAndroidAPK -logFile build.log
/// </summary>
public static class BuildAndroid
{
    public static void BuildAndroidAPK()
    {
        // 1. Scene - pehle SceneBuilder se bani hui MainScene
        string[] scenes = new string[]
        {
            "Assets/Scenes/MainScene.unity"
        };

        foreach (string scene in scenes)
        {
            if (!File.Exists(scene))
            {
                Debug.LogError("[BuildAndroid] Scene nahi mili: " + scene);
                EditorApplication.Exit(1);
                return;
            }
        }

        // 2. Player settings - project ke mutabiq
        PlayerSettings.companyName = "Digital Brand Hive";
        PlayerSettings.productName = "Rickshaw Fleet Empire";
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.applicationIdentifier = "com.digitalbrandhive.rickshawfleetempire";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;

        // 3. Output folder
        string outputPath = "build/Android/RickshawFleetEmpire.apk";
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // 4. Build
        Debug.Log("[BuildAndroid] Android APK build shuru: " + outputPath);
        BuildReport report = BuildPipeline.BuildPlayer(scenes, outputPath, BuildTarget.Android, BuildOptions.None);
        BuildSummary summary = report.summary;

        Debug.Log("[BuildAndroid] Result: " + summary.result + ", size: " + summary.totalSize + " bytes, errors: " + summary.totalErrors);

        if (summary.result != BuildResult.Succeeded || summary.totalErrors > 0)
        {
            Debug.LogError("[BuildAndroid] Build FAIL ho gaya.");
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log("[BuildAndroid] Build KAMYAB - APK tayyar: " + outputPath);
    }
}
