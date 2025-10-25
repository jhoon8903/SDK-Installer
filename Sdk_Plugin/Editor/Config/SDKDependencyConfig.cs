using System.Collections.Generic;
using Games.SDK;
using UnityEngine;
using Debug = Actionfit_Plugin.Core.Debug;
namespace Actionfit_Plugin.Sdk_Plugin.Editor.Config
{
    [CreateAssetMenu(fileName = "SDKDependencyConfig", menuName = "SDK/Dependency Configuration")]
    public class SDKDependencyConfig : ScriptableObject
    {
#if USE_DEFAULT_PACKAGE
        [System.Serializable]
        public class SDKDependency
        {
            public SDK_Manager.SDK_Type SDKType;
            public InstallationType InstallType;
            public string Path;
            public string Version;
            public PackageRegistryInfo RegistryInfo;
            public List<GitPackageInfo> GitPackages;
            public string InstallationPath;
            public string GetEffectiveInstallPath()
            {
                return string.IsNullOrEmpty(InstallationPath) ? SDKType.ToString() : InstallationPath;
            }
        }
        
        [System.Serializable]
        public class GitPackageInfo
        {
            public string Name;
            public string Url;
            public bool IsRequired;
            public bool IsSelected;
        }
        
        [System.Serializable]
        public class PackageRegistryInfo
        {
            public string Name;
            public string Url;
            public string[] Scopes;
        }

        public enum InstallationType
        {
            PackageManager,
            OpenUPM,    // OpenUPM 패키지
            Git,        // Git Repository
            Custom,      // Local custom package
            None
        }

        public List<SDKDependency> Dependencies = new();

        public SDKDependency GetDependencyInfo(SDK_Manager.SDK_Type sdkType)
        {
            return Dependencies.Find(d => d.SDKType == sdkType);
        }
#endif
    }
}