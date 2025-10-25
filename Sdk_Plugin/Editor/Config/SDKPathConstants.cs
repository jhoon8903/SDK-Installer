using System.IO;
using UnityEngine;
using Debug = Actionfit_Plugin.Core.Debug;
namespace Actionfit_Plugin.Sdk_Plugin.Editor.Config
{
    public static class SDKPathConstants
    {
        // .unitypackage 파일들이 저장될 경로
        private const string SDK_PACKAGES_FOLDER = "SDK_Custom_Packages";
        
        // 프로젝트 루트 기준 전체 경로 가져오기
        public static string GetSDKPackagesPath()
        {
            string projectPath = Path.GetDirectoryName(Application.dataPath);
            return Path.Combine(projectPath, SDK_PACKAGES_FOLDER).Replace("\\", "/");
        }

        // .unitypackage 파일의 전체 경로 가져오기
        public static string GetPackagePath(string packageFileName)
        {
            return Path.Combine(GetSDKPackagesPath(), packageFileName).Replace("\\", "/");
        }

        // SDK 패키지 폴더 생성
        public static void EnsureSDKPackagesFolderExists()
        {
            string packagesPath = GetSDKPackagesPath();
            if (!Directory.Exists(packagesPath))
            {
                Directory.CreateDirectory(packagesPath);
                Debug.Log($"Created SDK packages folder at: {packagesPath}");

                // README 파일 생성
                string readmePath = Path.Combine(packagesPath, "README.md");
                File.WriteAllText(readmePath, 
                    "# SDK Packages\n\n" +
                    "This folder contains .unitypackage files for custom SDK installations.\n" +
                    "Place your SDK package files here and reference them in the SDK Manager.");
            }
        }

        // 패키지 파일 존재 확인
        public static bool ValidatePackagePath(string packagePath, out string fullPath)
        {
            fullPath = !Path.IsPathRooted(packagePath) ? GetPackagePath(packagePath) : packagePath;
            if (File.Exists(fullPath)) return true;
            Debug.LogError($"Unity package not found at: {fullPath}");
            return false;

        }
    }
}