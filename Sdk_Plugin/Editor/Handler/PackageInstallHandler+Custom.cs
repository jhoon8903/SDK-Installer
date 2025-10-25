using System;
using Actionfit_Plugin.Sdk_Plugin.Editor.Config;
using Actionfit_Plugin.Sdk_Plugin.Editor.Tracker;
using UnityEditor;
using Debug = Actionfit_Plugin.Core.Debug;


namespace Actionfit_Plugin.Sdk_Plugin.Editor.Handler
{
    public static partial class PackageInstallHandler
    {
#if USE_DEFAULT_PACKAGE
        private static void InstallCustomPackage(SDKDependencyConfig.SDKDependency sdk, Action onComplete)
        {
            try
            {
                SDKPathConstants.EnsureSDKPackagesFolderExists();

                if (!SDKPathConstants.ValidatePackagePath(sdk.Path, out string fullPackagePath))
                {
                    Debug.LogError($"Invalid package path for {sdk.SDKType}");
                    CompleteInstallation(sdk, onComplete);
                    return;
                }

                string defaultPath = sdk.GetEffectiveInstallPath();
                if (string.IsNullOrEmpty(defaultPath))
                {
                    Debug.LogError("Selected path is empty");
                    CompleteInstallation(sdk, onComplete);
                    return;
                }

                if (!PackageInstallTracker.HasInstallationHistory(sdk.SDKType.ToString()))
                {
                    void ImportComplete(string packageName)
                    {
                        try
                        {
                            AssetDatabase.Refresh();
                            CompleteInstallation(sdk, onComplete);
                        }
                        finally
                        {
                            AssetDatabase.importPackageCompleted -= ImportComplete;
                        }
                    }

                    Debug.Log($"Starting import of {fullPackagePath}");
                    AssetDatabase.importPackageCompleted += ImportComplete;
                    
                    EditorApplication.delayCall += () =>
                    {
                        try
                        {
                            AssetDatabase.ImportPackage(fullPackagePath, true);
                        }
                        catch (Exception e)
                        {
                            Debug.LogError($"Error importing package: {e.Message}");
                            AssetDatabase.importPackageCompleted -= ImportComplete;
                            CompleteInstallation(sdk, onComplete);
                        }
                    };
                }
                else
                {
                    Debug.Log($"Package {sdk.SDKType} is already installed");
                    CompleteInstallation(sdk, onComplete);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error in custom package installation: {e.Message}");
                CompleteInstallation(sdk, onComplete);
            }
        }
#endif
    }
}