/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public static class AutoBuilder
    {
        private const string MENU_BUILD_ALL = "Rush/Build/Build All (Android + PC + WebGL)";
        private const string MENU_BUILD_ANDROID = "Rush/Build/Build Android (APK IL2CPP)";
        private const string MENU_BUILD_WINDOWS = "Rush/Build/Build PC (Windows64 IL2CPP)";
        private const string MENU_BUILD_WEBGL = "Rush/Build/Build WebGL (Browser)";

        private const string BUILDS_ROOT = "Builds";
        private const string ANDROID_DIR = "Android";
        private const string PC_DIR = "PC";
        private const string WEBGL_DIR = "WebGL";
        private const string APK_EXTENSION = ".apk";
        private const string EXE_EXTENSION = ".exe";
        private const string DEFAULT_PRODUCT_NAME = "TiltyRush";
        private const string LOG_PREFIX = "[AutoBuilder]";

        [MenuItem(MENU_BUILD_ALL)]
        public static void BuildAll()
        {
            BuildTarget lPreviousTarget = EditorUserBuildSettings.activeBuildTarget;
            BuildTargetGroup lPreviousGroup = BuildPipeline.GetBuildTargetGroup(lPreviousTarget);

            bool lAndroidOk = BuildAndroidInternal();
            bool lWindowsOk = BuildWindowsInternal();
            bool lWebGLOk = BuildWebGLInternal();

            if (!Application.isBatchMode && EditorUserBuildSettings.activeBuildTarget != lPreviousTarget)
                EditorUserBuildSettings.SwitchActiveBuildTarget(lPreviousGroup, lPreviousTarget);

            if (!lAndroidOk || !lWindowsOk || !lWebGLOk)
            {
                Debug.LogError($"{LOG_PREFIX} BuildAll failed (Android={lAndroidOk}, Windows={lWindowsOk}, WebGL={lWebGLOk}).");
                if (Application.isBatchMode)
                    EditorApplication.Exit(1);
                return;
            }

            Debug.Log($"{LOG_PREFIX} BuildAll succeeded (Android + PC IL2CPP + WebGL).");
            if (Application.isBatchMode)
                EditorApplication.Exit(0);
        }

        [MenuItem(MENU_BUILD_ANDROID)]
        public static void BuildAndroid()
        {
            BuildTarget lPreviousTarget = EditorUserBuildSettings.activeBuildTarget;
            BuildTargetGroup lPreviousGroup = BuildPipeline.GetBuildTargetGroup(lPreviousTarget);

            bool lSuccess = BuildAndroidInternal();

            if (!Application.isBatchMode && EditorUserBuildSettings.activeBuildTarget != lPreviousTarget)
                EditorUserBuildSettings.SwitchActiveBuildTarget(lPreviousGroup, lPreviousTarget);

            if (!lSuccess && Application.isBatchMode)
                EditorApplication.Exit(1);
        }

        [MenuItem(MENU_BUILD_WINDOWS)]
        public static void BuildWindows()
        {
            BuildTarget lPreviousTarget = EditorUserBuildSettings.activeBuildTarget;
            BuildTargetGroup lPreviousGroup = BuildPipeline.GetBuildTargetGroup(lPreviousTarget);

            bool lSuccess = BuildWindowsInternal();

            if (!Application.isBatchMode && EditorUserBuildSettings.activeBuildTarget != lPreviousTarget)
                EditorUserBuildSettings.SwitchActiveBuildTarget(lPreviousGroup, lPreviousTarget);

            if (!lSuccess && Application.isBatchMode)
                EditorApplication.Exit(1);
        }

        [MenuItem(MENU_BUILD_WEBGL)]
        public static void BuildWebGL()
        {
            BuildTarget lPreviousTarget = EditorUserBuildSettings.activeBuildTarget;
            BuildTargetGroup lPreviousGroup = BuildPipeline.GetBuildTargetGroup(lPreviousTarget);

            bool lSuccess = BuildWebGLInternal();

            if (!Application.isBatchMode && EditorUserBuildSettings.activeBuildTarget != lPreviousTarget)
                EditorUserBuildSettings.SwitchActiveBuildTarget(lPreviousGroup, lPreviousTarget);

            if (!lSuccess && Application.isBatchMode)
                EditorApplication.Exit(1);
        }

        private static bool BuildAndroidInternal()
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            EditorUserBuildSettings.buildAppBundle = false;

            string lOutputPath = Path.Combine(BUILDS_ROOT, ANDROID_DIR, GetSanitizedProductName() + APK_EXTENSION);
            return ExecuteBuild(BuildTarget.Android, BuildTargetGroup.Android, lOutputPath);
        }

        private static bool BuildWindowsInternal()
        {
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.IL2CPP);

            string lOutputPath = Path.Combine(BUILDS_ROOT, PC_DIR, GetSanitizedProductName() + EXE_EXTENSION);
            return ExecuteBuild(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, lOutputPath);
        }

        private static bool BuildWebGLInternal()
        {
            string lOutputPath = Path.Combine(BUILDS_ROOT, WEBGL_DIR);
            return ExecuteBuild(BuildTarget.WebGL, BuildTargetGroup.WebGL, lOutputPath);
        }

        private static bool ExecuteBuild(BuildTarget pTarget, BuildTargetGroup pGroup, string pOutputPath)
        {
            string[] lScenes = GetEnabledScenes();
            if (lScenes.Length == 0)
            {
                Debug.LogError($"{LOG_PREFIX} No enabled scenes found in EditorBuildSettings.");
                return false;
            }

            string lDirectory = pTarget == BuildTarget.WebGL ? pOutputPath : Path.GetDirectoryName(pOutputPath);
            if (!string.IsNullOrEmpty(lDirectory))
                Directory.CreateDirectory(lDirectory);

            if (EditorUserBuildSettings.activeBuildTarget != pTarget)
                EditorUserBuildSettings.SwitchActiveBuildTarget(pGroup, pTarget);

            BuildPlayerOptions lOptions = new BuildPlayerOptions
            {
                scenes = lScenes,
                locationPathName = pOutputPath,
                target = pTarget,
                targetGroup = pGroup,
                options = BuildOptions.None
            };

            Debug.Log($"{LOG_PREFIX} Starting {pTarget} (IL2CPP) -> {pOutputPath}");
            BuildReport lReport = BuildPipeline.BuildPlayer(lOptions);
            BuildSummary lSummary = lReport.summary;

            if (lSummary.result == BuildResult.Succeeded)
            {
                Debug.Log($"{LOG_PREFIX} {pTarget} succeeded in {lSummary.totalTime.TotalSeconds:F1}s ({lSummary.totalSize / (1024f * 1024f):F2} MB) -> {pOutputPath}");
                return true;
            }

            Debug.LogError($"{LOG_PREFIX} {pTarget} failed: {lSummary.result} (Errors: {lSummary.totalErrors})");
            return false;
        }

        private static string[] GetEnabledScenes()
        {
            List<string> lScenes = new List<string>();
            foreach (EditorBuildSettingsScene lScene in EditorBuildSettings.scenes)
            {
                if (lScene.enabled && !string.IsNullOrEmpty(lScene.path))
                    lScenes.Add(lScene.path);
            }

            return lScenes.ToArray();
        }

        private static string GetSanitizedProductName()
        {
            string lName = string.IsNullOrWhiteSpace(PlayerSettings.productName)
                ? DEFAULT_PRODUCT_NAME
                : PlayerSettings.productName.Replace(" ", string.Empty);

            foreach (char lInvalid in Path.GetInvalidFileNameChars())
                lName = lName.Replace(lInvalid.ToString(), string.Empty);

            return string.IsNullOrEmpty(lName) ? DEFAULT_PRODUCT_NAME : lName;
        }
    }
}
