using System;
using System.Collections.Generic;
using System.IO;
#if USE_DEFAULT_PACKAGE
using Newtonsoft.Json;
#endif
using Debug = Actionfit_Plugin.Core.Debug;

namespace Actionfit_Plugin.Sdk_Plugin.Editor.Tracker
{
    [Serializable]
    public class PackageInstallInfo
    {
        public string SDKType;
        public HashSet<string> InstallPaths = new();
        public string SymbolName;
        public DateTime InstallDate;
    }

    public static class PackageInstallTracker
    {
#if USE_DEFAULT_PACKAGE
        private const string TRACKER_FILE = "Library/PackageInstallTracker.json";
        private static readonly Dictionary<string, PackageInstallInfo> InstallationHistory = new();
        private static bool _isInitialized;

        private static void EnsureInitialized()
        {
            if (_isInitialized) return;
            LoadInstallationHistory();
            _isInitialized = true;
        }

        public static void SetInfo(string sdk, HashSet<string> paths, Action callback)
        {
            EnsureInitialized();

            if (paths == null || paths.Count == 0)
            {
                Debug.LogWarning("No paths provided for package tracking");
                callback?.Invoke();
                return;
            }

            try
            {
                var info = new PackageInstallInfo
                {
                    SDKType = sdk,
                    InstallPaths = new HashSet<string>(paths),
                    SymbolName = $"USE_{sdk.ToUpper()}",
                    InstallDate = DateTime.UtcNow
                };

                InstallationHistory[sdk] = info;
                Debug.Log($"Tracking package installation - SDK: {sdk}, Paths: {string.Join(", ", paths)}");

                SaveInstallationHistory();
                callback?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to set package info: {e.Message}");
                callback?.Invoke();
            }
        }

        private static void LoadInstallationHistory()
        {
            try
            {
                if (!File.Exists(TRACKER_FILE)) return;
                string json = File.ReadAllText(TRACKER_FILE);
                Dictionary<string, PackageInstallInfo> loadedHistory = JsonConvert.DeserializeObject<Dictionary<string, PackageInstallInfo>>(json);
                if (loadedHistory == null) return;
                InstallationHistory.Clear();
                foreach (var entry in loadedHistory)
                {
                    InstallationHistory[entry.Key] = entry.Value;
                    Debug.Log($"Loaded installation info - SDK: {entry.Key}, Paths: {string.Join(", ", entry.Value.InstallPaths)}");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load installation history: {e.Message}");
                InstallationHistory.Clear();
            }
        }

        private static void SaveInstallationHistory()
        {
            try
            {
                string json = JsonConvert.SerializeObject(InstallationHistory, Formatting.Indented);
                File.WriteAllText(TRACKER_FILE, json);
                Debug.Log($"Saved installation history - Total entries: {InstallationHistory.Count}");
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to save installation history: {e.Message}");
            }
        }

        public static void UninstallPackage(string sdkType)
        {
            EnsureInitialized();

            try
            {
                if (InstallationHistory.Remove(sdkType))
                {
                    Debug.Log($"Removed installation tracking for SDK: {sdkType}");
                    SaveInstallationHistory();
                }
                else
                {
                    Debug.LogWarning($"No installation history found for SDK: {sdkType}");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to uninstall package {sdkType}: {e.Message}");
            }
        }

        public static bool HasInstallationHistory(string sdkType)
        {
            EnsureInitialized();
            return InstallationHistory.ContainsKey(sdkType);
        }

        public static HashSet<string> GetInstallPaths(string sdkType)
        {
            EnsureInitialized();
            return InstallationHistory.TryGetValue(sdkType, out var info) ? info.InstallPaths : null;
        }
#endif
    }
}