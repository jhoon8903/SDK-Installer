using System;
using System.Collections.Generic;
using System.Linq;
using Actionfit_Plugin.Sdk_Plugin.Editor.Config;
using UnityEditor;
using UnityEditor.PackageManager;
using Debug = Actionfit_Plugin.Core.Debug;

namespace Actionfit_Plugin.Sdk_Plugin.Editor.Handler
{

    public static partial class PackageInstallHandler
    {
        private static readonly Queue<string> PackageQueue = new();
        private static bool _isProcessing;
#if USE_DEFAULT_PACKAGE
        private static void InstallGitPackages(SDKDependencyConfig.SDKDependency sdk, Action onComplete)
        {
            PackageQueue.Clear();

            foreach (var package in sdk.GitPackages.Where(package => package.IsRequired || package.IsSelected))
            {
                PackageQueue.Enqueue(package.Url);
            }

            if (PackageQueue.Count > 0 && !_isProcessing)
            {
                _isProcessing = true;
                InstallNextPackage();
            }
            else
            {
                onComplete?.Invoke();
            }
        }

        private static void InstallFromGit(SDKDependencyConfig.SDKDependency sdk, Action onComplete)
        {
            string gitUrl = sdk.Path;
            if (!string.IsNullOrEmpty(sdk.Version))
            {
                gitUrl += "#" + sdk.Version;
            }

            _addRequest = Client.Add(gitUrl);
            EditorApplication.update += () =>
            {
                if (!_addRequest.IsCompleted) return;

                EditorApplication.update -= CheckInstallProgress;

                if (_addRequest.Status == StatusCode.Success)
                {
                    Debug.Log($"Successfully installed Git package: {gitUrl}");
                    onComplete?.Invoke();
                }
                else
                {
                    Debug.LogError($"Failed to install Git package: {_addRequest.Error.message}");
                    onComplete?.Invoke();
                }
            };
        }
        
        private static void CheckInstallProgress()
        {
            if (!_addRequest.IsCompleted) return;
            EditorApplication.update -= CheckInstallProgress;
            if (_addRequest.Status == StatusCode.Success)
            {
                Debug.Log($"Successfully installed package: {_addRequest.Result.packageId}");
                _isResolvingPackages = true;
                Client.Resolve();
                EditorApplication.update += CheckResolveProgress;
            }
            else
            {
                Debug.LogError($"Failed to install package: {_addRequest.Error?.message}");
                CleanupAndInvokeCallback();
            }
        }
        
        private static void CheckResolveProgress()
        {
            Client.Resolve();
            EditorApplication.update -= CheckResolveProgress;
            _isResolvingPackages = false;
            CleanupAndInvokeCallback();
        }
        
        private static void CleanupAndInvokeCallback()
        {
            var callback = _pendingCallback;
            _pendingCallback = null;
            _isResolvingPackages = false;
            _addRequest = null;
            
            callback?.Invoke();
        }
        private static void InstallNextPackage()
        {
            if (PackageQueue.Count == 0)
            {
                _isProcessing = false;
                return;
            }

            string packageUrl = PackageQueue.Dequeue();
            _addRequest = Client.Add(packageUrl);
            EditorApplication.update += CheckGitPackageProgress;
        }

        private static void CheckGitPackageProgress()
        {
            if (!_addRequest.IsCompleted) return;

            EditorApplication.update -= CheckGitPackageProgress;

            if (_addRequest.Status == StatusCode.Success)
            {
                Debug.Log($"Successfully installed Git package: {_addRequest.Result.packageId}");
            }
            else
            {
                Debug.LogError($"Failed to install Git package: {_addRequest.Error.message}");
            }

            InstallNextPackage();
        }
#endif
    }
}