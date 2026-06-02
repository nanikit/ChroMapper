using System;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class LocalBuild
{
    public static void BuildWindows()
    {
        var outputPath = Environment.GetEnvironmentVariable("CM_BUILD_PATH");
        if (string.IsNullOrEmpty(outputPath))
        {
            Debug.LogError("CM_BUILD_PATH environment variable is not set.");
            EditorApplication.Exit(2);
            return;
        }

        AddressableAssetSettings.BuildPlayerContent();

        var scenes = (
            from scene in EditorBuildSettings.scenes
            where scene.enabled
            where !string.IsNullOrEmpty(scene.path)
            select scene.path
        ).ToArray();

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.CompressWithLz4 | BuildOptions.Development,
        };

        var report = BuildPipeline.BuildPlayer(options);
        var summary = report.summary;
        Debug.Log($"Build result: {summary.result}, size: {summary.totalSize} bytes, output: {summary.outputPath}");

        EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
