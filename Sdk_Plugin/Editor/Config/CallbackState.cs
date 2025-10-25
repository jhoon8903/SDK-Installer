using System;
using System.Collections.Generic;
using Actionfit_Plugin.Sdk_Plugin.Editor.Handler;
using Actionfit_Plugin.Sdk_Plugin.Editor.Provider;
using Games.SDK;
using UnityEditor;
using UnityEngine;
#if USE_DEFAULT_PACKAGE
using Debug = Actionfit_Plugin.Core.Debug;
using Newtonsoft.Json;
#endif
namespace Actionfit_Plugin.Sdk_Plugin.Editor.Config
{
    public class CallbackState : ScriptableObject
    {
        private const string PREFIX = "ActionFit_SDK_";
        private const string INSTALLING_KEY = PREFIX + "IsInstalling";
        private const string PROCESSING_KEY = PREFIX + "IsProcessing";
        private const string SDK_TYPE_KEY = PREFIX + "CurrentSDKType";
        private const string NEEDS_COMPLETION_KEY = PREFIX + "NeedsCompletion";
        private const string PENDING_PACKAGES_KEY = PREFIX + "PendingPackages";

        public bool IsInstalling
        {
            get => EditorPrefs.GetBool(INSTALLING_KEY, false);
            set => EditorPrefs.SetBool(INSTALLING_KEY, value);
        }

        public bool IsProcessing
        {
            get => EditorPrefs.GetBool(PROCESSING_KEY, false);
            set => EditorPrefs.SetBool(PROCESSING_KEY, value);
        }

        public string CurrentSDKType
        {
            get => EditorPrefs.GetString(SDK_TYPE_KEY, null);
            set
            {
                if (string.IsNullOrEmpty(value)) 
                    EditorPrefs.DeleteKey(SDK_TYPE_KEY);
                else 
                    EditorPrefs.SetString(SDK_TYPE_KEY, value);
            }
        }

        public bool NeedsCompletion
        {
            get => EditorPrefs.GetBool(NEEDS_COMPLETION_KEY, false);
            set => EditorPrefs.SetBool(NEEDS_COMPLETION_KEY, value);
        }

        public List<string> PendingPackages
        {
            get
            {
                string json = EditorPrefs.GetString(PENDING_PACKAGES_KEY, "[]");
                try
                {
#if USE_DEFAULT_PACKAGE
                    return JsonConvert.DeserializeObject<List<string>>(json) ?? new List<string>();
#else
                    return new List<string>();
#endif
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error deserializing pending packages: {e.Message}");
                    return new List<string>();
                }
            }
            private set
            {
                try
                {
#if USE_DEFAULT_PACKAGE
                    string json = JsonConvert.SerializeObject(value);
                    EditorPrefs.SetString(PENDING_PACKAGES_KEY, json);
#endif
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error serializing pending packages: {e.Message}");
                }
            }
        }
        
        public void AddPendingPackage(string packageUrl)
        {
            var packages = PendingPackages;
            packages.Add(packageUrl);
            PendingPackages = packages;
        }
        
        public string GetAndRemoveNextPendingPackage()
        {
            var packages = PendingPackages;
            if (packages.Count == 0) return null;

            string package = packages[0];
            packages.RemoveAt(0);
            PendingPackages = packages;
            return package;
        }
        
        public void ClearPendingPackages()
        {
            PendingPackages = new List<string>();
        }

        public void Clear()
        {
            IsInstalling = false;
            IsProcessing = false;
            CurrentSDKType = null;
            NeedsCompletion = false;
            ClearPendingPackages();
        }

        private void OnEnable()
        {
            if (NeedsCompletion && !string.IsNullOrEmpty(CurrentSDKType))
            {
#if USE_DEFAULT_PACKAGE
                EditorApplication.delayCall += HandlePendingCompletion;
#endif
            }
        }

#if USE_DEFAULT_PACKAGE
        private void HandlePendingCompletion()
        {
            try
            {
                if (!NeedsCompletion || string.IsNullOrEmpty(CurrentSDKType)) return;

                if (Enum.TryParse<SDK_Manager.SDK_Type>(CurrentSDKType, out SDK_Manager.SDK_Type sdkType))
                {
                    var dependencyConfig = SDKDependencyConfigProvider.GetConfig();
                    var sdk = dependencyConfig?.GetDependencyInfo(sdkType);
                    
                    if (sdk != null)
                    {
                        Debug.Log($"Resuming installation completion for {sdkType}");
                        PackageInstallHandler.CompleteInstallation(sdk, null);
                    }
                    else
                    {
                        Debug.LogError($"Could not find dependency info for {sdkType}");
                    }
                }
                else
                {
                    Debug.LogError($"Failed to parse SDK type: {CurrentSDKType}");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error handling pending completion: {e.Message}");
            }
            finally
            {
                Clear();
            }
        }
#endif
    }
}