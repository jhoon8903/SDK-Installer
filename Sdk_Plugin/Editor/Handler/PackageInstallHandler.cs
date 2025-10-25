using System;
using System.Collections.Generic;
using System.IO;
using Actionfit_Plugin.Sdk_Plugin.Editor.Config;
#if USE_DEFAULT_PACKAGE
using Actionfit_Plugin.Sdk_Plugin.Editor.Tracker;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
#endif
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using Debug = Actionfit_Plugin.Core.Debug;

namespace Actionfit_Plugin.Sdk_Plugin.Editor.Handler
{
    public static partial class PackageInstallHandler
    {
        private static AddRequest _addRequest;
        private static ListRequest _listRequest;
        private static List<string> _installedPackages = new();
        private static bool _isCheckingPackages;
        private static bool _isResolvingPackages;
        private static event Action OnPackageListUpdated;
        private static Action _pendingCallback;
        public const string ManifestPath = "Packages/manifest.json";
        private static CallbackState _state;

        private static CallbackState State
        {
            get
            {
                if (_state != null) return _state;
                _state = AssetDatabase.LoadAssetAtPath<CallbackState>("Assets/@Actionfit_Plugin/Sdk_Plugin/Editor/TrackingAsset/SDKCallbackState.asset");
                if (_state != null) return _state;
                _state = ScriptableObject.CreateInstance<CallbackState>();
                string basePath = "Assets";
                string[] folders = { "@Actionfit_Plugin", "Sdk_Plugin", "Editor", "TrackingAsset" };
                string currentPath = basePath;

                foreach (string folder in folders)
                {
                    string nextPath = Path.Combine(currentPath, folder).Replace("\\", "/");
                    if (!AssetDatabase.IsValidFolder(nextPath)) AssetDatabase.CreateFolder(currentPath, folder);
                    currentPath = nextPath;
                }
                AssetDatabase.CreateAsset(_state, "Assets/@Actionfit_Plugin/Sdk_Plugin/Editor/TrackingAsset/SDKCallbackState.asset");
                AssetDatabase.SaveAssets();
                return _state;
            }
        }

#if USE_DEFAULT_PACKAGE
        public static void InstallSDK(SDKDependencyConfig.SDKDependency sdk, Action onComplete = null)
        {
            try
            {
                if (State.IsInstalling)
                {
                    Debug.LogWarning("Another installation in progress. Please wait.");
                    return;
                }

                State.IsInstalling = true;
                State.CurrentSDKType = sdk.SDKType.ToString();
                State.NeedsCompletion = true;  // 설치 완료 필요 상태 표시

                bool hasGitPackages = sdk.GitPackages is { Count: > 0 };
                Action completionHandler = () =>
                {
                    try
                    {
                        CompleteInstallation(sdk, onComplete);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"Error in completion handler: {e.Message}");
                        State.Clear();
                        onComplete?.Invoke();
                    }
                };

                switch (sdk.InstallType)
                {
                    case SDKDependencyConfig.InstallationType.Git when hasGitPackages:
                        InstallGitPackages(sdk, completionHandler);
                        break;
                    case SDKDependencyConfig.InstallationType.Git:
                        InstallFromGit(sdk, completionHandler);
                        break;
                    case SDKDependencyConfig.InstallationType.PackageManager:
                        InstallFromPackageManager(sdk, completionHandler);
                        break;
                    case SDKDependencyConfig.InstallationType.OpenUPM:
                        InstallFromOpenUpm(sdk, completionHandler);
                        break;
                    case SDKDependencyConfig.InstallationType.Custom:
                        InstallCustomPackage(sdk, completionHandler);
                        break;
                    case SDKDependencyConfig.InstallationType.None:
                        InstallNonePackage(sdk, completionHandler);
                        break;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to install SDK {sdk.SDKType}: {e.Message}");
                State.IsInstalling = false;
                EditorUtility.SetDirty(State);
                AssetDatabase.SaveAssets();
                onComplete?.Invoke();
            }
        }

        public static void CompleteInstallation(SDKDependencyConfig.SDKDependency sdk, Action onComplete)
        {
            try
            {
                Debug.Log($"Completing installation for {sdk.SDKType}");
        
                // Add scripting define symbol
                string symbol = $"USE_{sdk.SDKType.ToString().ToUpper()}";
                BuildTargetGroup buildTargetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
                string symbols = PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);
        
                if (!symbols.Contains(symbol))
                {
                    symbols = string.IsNullOrEmpty(symbols) ? symbol : $"{symbols};{symbol}";
                    PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTargetGroup, symbols);
                    Debug.Log($"Added scripting define symbol: {symbol}");
                }

                // 설치 경로 추적 설정
                var installPaths = new HashSet<string> { $"Assets/{sdk.SDKType}" };
                PackageInstallTracker.SetInfo(sdk.SDKType.ToString(), installPaths, () =>
                {
                    // 모든 작업 완료 후 상태 초기화
                    State.Clear();
                    AssetDatabase.Refresh();
                    onComplete?.Invoke();
                });
            }
            catch (Exception e)
            {
                Debug.LogError($"Error in CompleteInstallation: {e.Message}");
                State.Clear();
                onComplete?.Invoke();
            }
        }

        public static void UpdateInstalledPackages(Action onComplete = null)
        {
            if (_isCheckingPackages)
            {
                if (onComplete != null) OnPackageListUpdated += onComplete;
                return;
            }

            _isCheckingPackages = true;
            _listRequest = Client.List();
            EditorApplication.update += CheckPackageList;
            
            if (onComplete != null) OnPackageListUpdated += onComplete;
        }

        private static void CheckPackageList()
        {
            if (!_listRequest.IsCompleted) return;

            EditorApplication.update -= CheckPackageList;
            _isCheckingPackages = false;

            if (_listRequest.Status == StatusCode.Success)
            {
                _installedPackages = new List<string>();
                if (File.Exists(ManifestPath))
                {
                    try
                    {
                        string manifestContent = File.ReadAllText(ManifestPath);
                        JObject manifestJson = JsonConvert.DeserializeObject<JObject>(manifestContent);
                        if (manifestJson["dependencies"] is JObject dependencies) foreach (var dependency in dependencies) _installedPackages.Add(dependency.Key);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"Error reading manifest.json: {e.Message}");
                    }
                }
                foreach (var package in _listRequest.Result)
                {
                    if (!_installedPackages.Contains(package.name)) _installedPackages.Add(package.name);
                }
                OnPackageListUpdated?.Invoke();
            }
            else  Debug.LogError($"Failed to get package list: {_listRequest.Error.message}");
            OnPackageListUpdated = null;
        }

        public static bool IsPackageInstalled(string packageName)
        {
            try
            {
                if (string.IsNullOrEmpty(packageName)) return false;
                if (!File.Exists(ManifestPath)) return _installedPackages.Contains(packageName);
                string manifestContent = File.ReadAllText(ManifestPath);
                JObject manifestJson = JsonConvert.DeserializeObject<JObject>(manifestContent);
                if (manifestJson["dependencies"] is not JObject dependencies) return _installedPackages.Contains(packageName);
                return dependencies[packageName] != null || _installedPackages.Contains(packageName);
            }
            catch (Exception e)
            {
                Debug.LogError($"Error checking package installation status: {e.Message}");
                return false;
            }
        }

        public static string GetPackageNameFromUrl(string gitUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(gitUrl)) return string.Empty;
                
                string urlWithoutGit = gitUrl.Replace(".git", "");
                int queryIndex = urlWithoutGit.IndexOf('?');
                if (queryIndex >= 0)  urlWithoutGit = urlWithoutGit.Substring(0, queryIndex);
                string[] parts = urlWithoutGit.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
                return parts.Length > 0 ? parts[^1] : string.Empty;
            }
            catch (Exception e)
            {
                Debug.LogError($"Error parsing git URL: {e.Message}");
                return string.Empty;
            }
        }

        private static void InstallNonePackage(SDKDependencyConfig.SDKDependency sdk, Action onComplete)
        {
            AssetDatabase.Refresh();
            onComplete?.Invoke();
        }
#endif
    }
}