using System;
using System.Collections.Generic;
using System.IO;
using Actionfit_Plugin.Sdk_Plugin.Editor.Config;
using Actionfit_Plugin.Sdk_Plugin.Editor.Tracker;
#if USE_DEFAULT_PACKAGE
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
#endif
using UnityEditor;
using UnityEditor.PackageManager;
using Debug = Actionfit_Plugin.Core.Debug;

namespace Actionfit_Plugin.Sdk_Plugin.Editor.Handler
{
    public static partial class PackageInstallHandler
    {
#if USE_DEFAULT_PACKAGE
        public static void UninstallSDK(SDKDependencyConfig.SDKDependency sdk)
        {
            try
            {
                State.CurrentSDKType = sdk.SDKType.ToString();
                EditorUtility.SetDirty(State);
                AssetDatabase.SaveAssets();

                Debug.Log($"Starting uninstall process for {sdk.SDKType}");
                
                // manifest.json에서 패키지 제거
                RemovePackageFromManifest(sdk);
                
                // 심볼 제거
                RemoveDefineSymbol(sdk);

                // 타입별 언인스톨 처리
                switch (sdk.InstallType)
                {
                    case SDKDependencyConfig.InstallationType.Custom:
                        UninstallCustomPackage(sdk);
                        break;
                    case SDKDependencyConfig.InstallationType.Git when sdk.GitPackages != null:
                        UninstallGitPackages(sdk);
                        break;
                    case SDKDependencyConfig.InstallationType.Git:
                        UninstallSingleGitPackage(sdk);
                        break;
                    default:
                        UninstallUpmPackage(sdk);
                        break;
                }

                // 패키지 매니저 리프레시
                RefreshPackageManager(() =>
                {
                    // 설치 추적 정보 제거
                    PackageInstallTracker.UninstallPackage(sdk.SDKType.ToString());
                    State.CurrentSDKType = null;
                    EditorUtility.SetDirty(State);
                    AssetDatabase.SaveAssets();
                });
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to uninstall SDK {sdk.SDKType}: {e.Message}");
                State.CurrentSDKType = null;
                EditorUtility.SetDirty(State);
                AssetDatabase.SaveAssets();
            }
        }

        private static void RemovePackageFromManifest(SDKDependencyConfig.SDKDependency sdk)
        {
            try
            {
                if (!File.Exists(ManifestPath))
                {
                    Debug.LogError("Package manifest not found!");
                    return;
                }

                string manifestContent = File.ReadAllText(ManifestPath);
                var manifestJson = JObject.Parse(manifestContent);
                var dependencies = (JObject)manifestJson["dependencies"];
                var packagesToRemove = new List<string>();

                switch (sdk.InstallType)
                {
                    case SDKDependencyConfig.InstallationType.Git when sdk.GitPackages != null:
                        foreach (var package in sdk.GitPackages)
                        {
                            string packageName = GetPackageNameFromUrl(package.Url);
                            if (!string.IsNullOrEmpty(packageName) && dependencies[packageName] != null)
                            {
                                packagesToRemove.Add(packageName);
                            }
                        }
                        break;

                    case SDKDependencyConfig.InstallationType.Git:
                    case SDKDependencyConfig.InstallationType.OpenUPM:
                    case SDKDependencyConfig.InstallationType.PackageManager:
                        if (dependencies[sdk.Path] != null)
                        {
                            packagesToRemove.Add(sdk.Path);
                        }
                        break;
                }

                foreach (var package in packagesToRemove)
                {
                    dependencies.Remove(package);
                    Debug.Log($"Removed package from manifest: {package}");
                }

                manifestJson["dependencies"] = dependencies;
                File.WriteAllText(ManifestPath, manifestJson.ToString(Formatting.Indented));
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to remove package from manifest: {e.Message}");
            }
        }

        private static void RefreshPackageManager(Action onComplete = null)
        {
            _listRequest = Client.List(true);
            EditorApplication.update += () => CheckRefreshProgress(onComplete);
        }

        private static void CheckRefreshProgress(Action onComplete)
        {
            if (!_listRequest.IsCompleted) return;

            EditorApplication.update -= () => CheckRefreshProgress(onComplete);

            if (_listRequest.Status == StatusCode.Success)
            {
                UpdateInstalledPackages(() =>
                {
                    AssetDatabase.Refresh();
                    onComplete?.Invoke();
                });
            }
            else
            {
                Debug.LogError($"Failed to refresh Package Manager: {_listRequest.Error.message}");
                onComplete?.Invoke();
            }
        }

        private static void UninstallGitPackages(SDKDependencyConfig.SDKDependency sdk)
        {
            foreach (var package in sdk.GitPackages)
            {
                string packageName = GetPackageNameFromUrl(package.Url);
                if (!string.IsNullOrEmpty(packageName))
                {
                    Debug.Log($"Removing Git package: {packageName}");
                    Client.Remove(packageName);
                }
            }
        }

        private static void UninstallSingleGitPackage(SDKDependencyConfig.SDKDependency sdk)
        {
            string packageName = GetPackageNameFromUrl(sdk.Path);
            if (!string.IsNullOrEmpty(packageName))
            {
                Debug.Log($"Removing single Git package: {packageName}");
                Client.Remove(packageName);
            }
        }

        private static void UninstallUpmPackage(SDKDependencyConfig.SDKDependency sdk)
        {
            Debug.Log($"Removing UPM package: {sdk.Path}");
            Client.Remove(sdk.Path);
        }

        private static void RemoveDefineSymbol(SDKDependencyConfig.SDKDependency sdk)
        {
            try
            {
                var buildTargetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
                string symbol = $"USE_{sdk.SDKType.ToString().ToUpper()}";
                string symbols = PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);
                
                if (symbols.Contains(symbol))
                {
                    symbols = symbols.Replace(symbol, "")
                        .Replace(";;", ";")
                        .Trim(';');
                    PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTargetGroup, symbols);
                    Debug.Log($"Removed define symbol: {symbol}");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to remove define symbol: {e.Message}");
            }
        }
        
        private static void UninstallCustomPackage(SDKDependencyConfig.SDKDependency sdk)
        {
            if (SDKPathConstants.ValidatePackagePath(sdk.Path, out string fullPackagePath))
            {
                try
                {
                    // 설치 추적에서 경로 정보 가져오기
                    var installPaths = PackageInstallTracker.GetInstallPaths(sdk.SDKType.ToString());
                    if (installPaths != null)
                    {
                        foreach (var path in installPaths)
                        {
                            if (Directory.Exists(path))
                            {
                                Directory.Delete(path, true);
                                Debug.Log($"Deleted package directory: {path}");
                            }
                            if (File.Exists(path))
                            {
                                File.Delete(path);
                                Debug.Log($"Deleted package file: {path}");
                            }
                        }
                    }

                    if (Directory.Exists(fullPackagePath))
                    {
                        Directory.Delete(fullPackagePath, true);
                        Debug.Log($"Deleted custom package folder: {fullPackagePath}");
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Failed to delete custom package: {e.Message}");
                }
            }
            else
            {
                Debug.LogWarning($"Custom package path not found: {fullPackagePath}");
            }
        }
#endif
    }
}