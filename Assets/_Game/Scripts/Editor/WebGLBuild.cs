using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// CI entry point used by .github/workflows/deploy-pages.yml (GameCI).
// Generates the prototype scene first (it is not committed to the repo),
// then builds a WebGL player into build/WebGL for GitHub Pages.
public static class WebGLBuild
{
    public static void BuildWebGL()
    {
        GTAPrototypeBuilder.Build();

        string scenePath = "Assets/_Game/Scenes/GTAPrototype.unity";
        if (!File.Exists(scenePath))
            throw new Exception("Generated scene not found: " + scenePath);

        // GitHub Pages cannot send gzip/brotli Content-Encoding headers,
        // so ship the WebGL build uncompressed.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.runInBackground = true;

        var options = new BuildPlayerOptions
        {
            scenes = new[] { scenePath },
            locationPathName = "build/WebGL",
            targetGroup = BuildTargetGroup.WebGL,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("WebGL build result: " + report.summary.result +
                  " (" + report.summary.totalSize + " bytes, " +
                  report.summary.totalErrors + " errors)");

        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("WebGL build failed: " + report.summary.result);
    }
}
