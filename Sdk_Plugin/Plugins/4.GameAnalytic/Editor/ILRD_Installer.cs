using UnityEngine;
using UnityEditor;
using System.IO;

namespace Actionfit_Plugin.Sdk_Plugin.Plugins._4.GameAnalytic.Editor
{
    [CustomEditor(typeof(GameAnalytic))]
    public class ILRD_Installer : UnityEditor.Editor
    {
        private const string PackagePath = "SDK_Custom_Packages/GAN_ILRD.unitypackage";
        private bool _isGameAnalyticsInstalled;

        private void OnEnable()
        {
            _isGameAnalyticsInstalled = CheckIfGameAnalyticsInstalled();
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space(10);
            
            GUI.enabled = _isGameAnalyticsInstalled;

            if (GUILayout.Button("Install ILRD Package", GUILayout.Height(30)))
            {
                InstallILRDPackage();
            }

            if (!_isGameAnalyticsInstalled)
            {
                EditorGUILayout.HelpBox("GameAnalytics SDK must be installed first.", MessageType.Warning);
            }
            else if (!File.Exists(Path.Combine(Application.dataPath, "..", PackagePath)))
            {
                EditorGUILayout.HelpBox($"Package not found at path: {PackagePath}", MessageType.Error);
            }

            GUI.enabled = true;
        }

        private bool CheckIfGameAnalyticsInstalled()
        {
            string defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup);
            return defines.Contains("USE_GAMEANALYTICS");
        }

        private void InstallILRDPackage()
        {
            string fullPath = Path.Combine(Application.dataPath, "..", PackagePath);
            
            if (File.Exists(fullPath))
            {
                AssetDatabase.ImportPackage(PackagePath, true);
                string symbol = "USE_GAMEANALYTICS_ILRD";
                BuildTargetGroup buildTargetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
                string symbols = PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);
                if (!symbols.Contains(symbol))
                {
                    symbols = string.IsNullOrEmpty(symbols) ? symbol : $"{symbols};{symbol}";
                    PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTargetGroup, symbols);
                    Debug.Log($"Added scripting define symbol: {symbol}");
                }
                Debug.Log("Installing ILRD Package...");
            }
            else
            {
                Debug.LogError($"Package not found at path: {fullPath}");
            }
        }
    }
}