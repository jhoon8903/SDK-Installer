using System;
using System.IO;
using System.Linq;
using Actionfit_Plugin.Sdk_Plugin.Editor.Config;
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
        private static void InstallFromPackageManager(SDKDependencyConfig.SDKDependency sdk, Action onComplete)
        {
            try
            {
                if (sdk.RegistryInfo == null)
                {
                    Debug.LogError($"Registry info is missing for {sdk.SDKType}");
                    CompleteInstallation(sdk, onComplete);
                    return;
                }

                SetupCustomRegistry(sdk.RegistryInfo);
                string packageId = !string.IsNullOrEmpty(sdk.Version) ? $"{sdk.Path}@{sdk.Version}" : sdk.Path;
                Debug.Log($"Installing package from Package Manager: {packageId}");
                
                _addRequest = Client.Add(packageId);
                EditorApplication.update += () => CheckPackageManagerInstallProgress(sdk, onComplete);
            }
            catch (Exception e)
            {
                Debug.LogError($"Error in package manager installation: {e.Message}");
                CompleteInstallation(sdk, onComplete);
            }
        }

        private static void CheckPackageManagerInstallProgress(SDKDependencyConfig.SDKDependency sdk, Action onComplete)
        {
            if (!_addRequest.IsCompleted) return;
            
            EditorApplication.update -= () => CheckPackageManagerInstallProgress(sdk, onComplete);

            if (_addRequest.Status == StatusCode.Success)
            {
                Debug.Log($"Successfully installed Package Manager package: {_addRequest.Result.packageId}");
                _isResolvingPackages = true;
                Client.Resolve();
                EditorApplication.update += () => CheckPackageManagerResolveProgress(sdk, onComplete);
            }
            else
            {
                Debug.LogError($"Failed to install Package Manager package: {_addRequest.Error?.message}");
                CompleteInstallation(sdk, onComplete);
            }
        }

        private static void CheckPackageManagerResolveProgress(SDKDependencyConfig.SDKDependency sdk, Action onComplete)
        {
            Client.Resolve();
            EditorApplication.update -= () => CheckPackageManagerResolveProgress(sdk, onComplete);
            _isResolvingPackages = false;
            CompleteInstallation(sdk, onComplete);
        }

        private static void SetupCustomRegistry(SDKDependencyConfig.PackageRegistryInfo registryInfo)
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
                JObject existingRegistry = scopedRegistries.Children<JObject>().FirstOrDefault(r => r["url"]?.ToString() == registryInfo.Url);
                if (existingRegistry != null)
                {
                    existingRegistry["name"] = registryInfo.Name;
                    existingRegistry["scopes"] = JArray.FromObject(registryInfo.Scopes);
                    Debug.Log($"Updated existing registry: {registryInfo.Name}");
                }
                else
                {
                    JObject newRegistry = new JObject
                    {
                        ["name"] = registryInfo.Name,
                        ["url"] = registryInfo.Url,
                        ["scopes"] = JArray.FromObject(registryInfo.Scopes)
                    };
                    scopedRegistries.Add(newRegistry);
                    Debug.Log($"Added new registry: {registryInfo.Name}");
                }
                manifestJson["scopedRegistries"] = scopedRegistries;
                File.WriteAllText(ManifestPath, manifestJson.ToString(Formatting.Indented));
                Debug.Log($"Registry settings updated successfully for {registryInfo.Name}");
                EditorApplication.delayCall += () =>
                {
                    try
                    {
                        Client.Resolve();
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"Error resolving after registry update: {e.Message}");
                    }
                };
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to setup custom registry: {e.Message}");
            }
        }
#endif
    }
}