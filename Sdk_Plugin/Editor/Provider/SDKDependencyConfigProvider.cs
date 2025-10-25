using Actionfit_Plugin.Sdk_Plugin.Editor.Config;
using UnityEditor;
using UnityEngine;
using Debug = Actionfit_Plugin.Core.Debug;

namespace Actionfit_Plugin.Sdk_Plugin.Editor.Provider
{
    public static class SDKDependencyConfigProvider
    {
        private static SDKDependencyConfig config;
        private const string CONFIG_PATH = "Assets/Games/SDK/Editor/SDKDependencyConfig.asset";
        
        public static SDKDependencyConfig GetConfig()
        {
            if (config == null) config = LoadOrCreateConfig();
            return config;
        }

        private static SDKDependencyConfig LoadOrCreateConfig()
        {
            string[] guids = AssetDatabase.FindAssets("t:SDKDependencyConfig");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                return AssetDatabase.LoadAssetAtPath<SDKDependencyConfig>(path);
            }
            SDKDependencyConfig newConfig = ScriptableObject.CreateInstance<SDKDependencyConfig>();
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(CONFIG_PATH));
            AssetDatabase.CreateAsset(newConfig, CONFIG_PATH);
            AssetDatabase.SaveAssets();
            Debug.Log($"Created new SDK dependency config at {CONFIG_PATH}");
            return newConfig;
        }
    }
}