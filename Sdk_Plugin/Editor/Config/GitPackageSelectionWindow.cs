using System;
using System.Linq;
using Actionfit_Plugin.Sdk_Plugin.Editor.Handler;
using UnityEditor;
using UnityEngine;
using Debug = Actionfit_Plugin.Core.Debug;
namespace Actionfit_Plugin.Sdk_Plugin.Editor.Config
{
    public class GitPackageSelectionWindow : EditorWindow
    {
#if USE_DEFAULT_PACKAGE
        private SDKDependencyConfig.SDKDependency sdk;
        private Vector2 scrollPosition;
        private bool isAdditionalInstall;
        public Action onInstallCallback;
        private void OnEnable()
        {
            PackageInstallHandler.UpdateInstalledPackages(Repaint);
        }
        
        private bool IsGitPackageInstalled(SDKDependencyConfig.GitPackageInfo package)
        {
            string packageName = PackageInstallHandler.GetPackageNameFromUrl(package.Url);
            return PackageInstallHandler.IsPackageInstalled(packageName);
        }
        public static GitPackageSelectionWindow ShowWindow(SDKDependencyConfig.SDKDependency sdkDependency, bool additionalInstall)
        {
            var window = GetWindow<GitPackageSelectionWindow>(additionalInstall ? "Add Packages" : "Package Selection");
            window.sdk = sdkDependency;
            window.isAdditionalInstall = additionalInstall;
            window.minSize = new Vector2(400, 300);
            return window;
        }

        private void OnGUI()
        {
            if (sdk?.GitPackages == null) return;

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField($"Select {sdk.SDKType} Packages", EditorStyles.boldLabel);
            EditorGUILayout.Space(5);

            if (!isAdditionalInstall)
            {
                EditorGUILayout.HelpBox("Required packages will be automatically installed.", MessageType.Info);
                EditorGUILayout.Space(5);
            }

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            if (!isAdditionalInstall)
            {
                // Required packages (disabled)
                EditorGUILayout.LabelField("Required Packages:", EditorStyles.boldLabel);
                foreach (var package in sdk.GitPackages.Where(p => p.IsRequired))
                {
                    EditorGUI.BeginDisabledGroup(true);
                    EditorGUILayout.Toggle(package.Name, true);
                    EditorGUI.EndDisabledGroup();
                }

                EditorGUILayout.Space(10);
            }

            // Optional packages
            EditorGUILayout.LabelField(isAdditionalInstall ? "Available Packages:" : "Optional Packages:", EditorStyles.boldLabel);
            foreach (var package in sdk.GitPackages.Where(p => !p.IsRequired))
            {
                bool isInstalled = IsGitPackageInstalled(package);
                EditorGUI.BeginDisabledGroup(isAdditionalInstall && isInstalled);
                
                using (new EditorGUILayout.HorizontalScope())
                {
                    package.IsSelected = EditorGUILayout.Toggle(package.Name, package.IsSelected);
                    if (isInstalled)
                    {
                        EditorGUILayout.LabelField("(Installed)", EditorStyles.miniLabel);
                    }
                }
                
                EditorGUI.EndDisabledGroup();
            }

            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space(10);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(isAdditionalInstall ? "Install Selected" : "Install Packages", GUILayout.Height(30)))
                {
                    onInstallCallback?.Invoke();
                    Close();
                }

                if (GUILayout.Button("Cancel", GUILayout.Height(30)))
                {
                    Close();
                }
            }
        }
#endif
    }
}