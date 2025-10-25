using System;
using System.IO;
using System.Linq;
using Actionfit_Plugin.Sdk_Plugin.Editor.Config;
#if USE_DEFAULT_PACKAGE
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
#endif
using Debug = Actionfit_Plugin.Core.Debug;
using UnityEditor;
using UnityEditor.PackageManager;

namespace Actionfit_Plugin.Sdk_Plugin.Editor.Handler
{
    public static partial class PackageInstallHandler
    {
        private const string OpenUpmURL = "https://package.openupm.com";
        
#if USE_DEFAULT_PACKAGE
        private static void InstallFromOpenUpm(SDKDependencyConfig.SDKDependency sdk, Action onComplete)
        {
            try
            {
                string scope = GetPackageScope(sdk.Path);
                if (string.IsNullOrEmpty(scope))
                {
                    Debug.LogError($"Failed to get scope from package path: {sdk.Path}");
                    CompleteInstallation(sdk, onComplete);
                    return;
                }

                var registryInfo = new SDKDependencyConfig.PackageRegistryInfo
                {
                    Name = "package.openupm.com",
                    Url = OpenUpmURL,
                    Scopes = new[] { scope }
                };

                SetupOpenUpmRegistry(registryInfo);
                string packageId = !string.IsNullOrEmpty(sdk.Version) ? $"{sdk.Path}@{sdk.Version}" : sdk.Path;
                
                Debug.Log($"Installing OpenUPM package: {packageId}");
                _addRequest = Client.Add(packageId);
                EditorApplication.update += () => CheckOpenUpmInstallProgress(sdk, onComplete);
            }
            catch (Exception e)
            {
                Debug.LogError($"Error in OpenUPM installation: {e.Message}");
                CompleteInstallation(sdk, onComplete);
            }
        }

        private static void CheckOpenUpmInstallProgress(SDKDependencyConfig.SDKDependency sdk, Action onComplete)
        {
            if (!_addRequest.IsCompleted) return;
            
            EditorApplication.update -= () => CheckOpenUpmInstallProgress(sdk, onComplete);

            if (_addRequest.Status == StatusCode.Success)
            {
                Debug.Log($"Successfully installed OpenUPM package: {_addRequest.Result.packageId}");
                _isResolvingPackages = true;
                Client.Resolve();
                EditorApplication.update += () => CheckOpenUpmResolveProgress(sdk, onComplete);
            }
            else
            {
                Debug.LogError($"Failed to install OpenUPM package: {_addRequest.Error?.message}");
                CompleteInstallation(sdk, onComplete);
            }
        }

        private static void CheckOpenUpmResolveProgress(SDKDependencyConfig.SDKDependency sdk, Action onComplete)
        {
            Client.Resolve();
            EditorApplication.update -= () => CheckOpenUpmResolveProgress(sdk, onComplete);
            _isResolvingPackages = false;
            CompleteInstallation(sdk, onComplete);
        }

        private static void SetupOpenUpmRegistry(SDKDependencyConfig.PackageRegistryInfo registryInfo)
        {
            try
            {
                if (!File.Exists(ManifestPath))
                {
                    Debug.LogError("Package manifest not found!");
                    return;
                }

                string manifestContent = File.ReadAllText(ManifestPath);
                JObject manifestJson = JObject.Parse(manifestContent);
                JArray scopedRegistries = (JArray)manifestJson["scopedRegistries"] ?? new JArray();
                JObject openUpmRegistry = scopedRegistries.Children<JObject>().FirstOrDefault(r => r["url"]?.ToString() == OpenUpmURL);

                if (openUpmRegistry != null)
                {
                    JArray existingScopes = (JArray)openUpmRegistry["scopes"];
                    bool scopesUpdated = false;
                    foreach (var scope in registryInfo.Scopes)
                    {
                        if (existingScopes != null && existingScopes.Any(s => s.ToString() == scope)) continue;
                        existingScopes?.Add(scope);
                        scopesUpdated = true;
                        Debug.Log($"Added new scope to OpenUPM registry: {scope}");
                    }
                    if (scopesUpdated) Debug.Log("Updated existing OpenUPM registry scopes");
                }
                else
                {
                    // 새 OpenUPM 레지스트리 생성
                    var newRegistry = new JObject
                    {
                        ["name"] = registryInfo.Name,
                        ["url"] = registryInfo.Url,
                        ["scopes"] = new JArray(registryInfo.Scopes)
                    };
                    scopedRegistries.Add(newRegistry);
                    Debug.Log($"Created new OpenUPM registry with scopes: {string.Join(", ", registryInfo.Scopes)}");
                }
                manifestJson["scopedRegistries"] = scopedRegistries;
                File.WriteAllText(ManifestPath, manifestJson.ToString(Formatting.Indented));
                Debug.Log("Updated manifest.json with OpenUPM registry settings");
                EditorApplication.delayCall += () =>
                {
                    try
                    {
                        Client.Resolve();
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"Error resolving after OpenUPM registry update: {e.Message}");
                    }
                };
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to setup OpenUPM registry: {e.Message}");
            }
        }

        private static string GetPackageScope(string packageId)
        {
            if (string.IsNullOrEmpty(packageId))
            {
                Debug.LogError("Package ID is empty");
                return string.Empty;
            }

            try
            {
                string scope = packageId;
                int versionIndex = scope.IndexOf('@');
                if (versionIndex >= 0) scope = scope.Substring(0, versionIndex);
                int lastDotIndex = scope.LastIndexOf('.');
                if (lastDotIndex > 0)
                {
                    Debug.Log($"Extracted scope '{scope}' from package '{packageId}'");
                    return scope;
                }
                
                Debug.LogWarning($"Using full package ID as scope: {packageId}");
                return packageId;
            }
            catch (Exception e)
            {
                Debug.LogError($"Error extracting scope from package ID: {e.Message}");
                return string.Empty;
            }
        }
#endif
    }
}