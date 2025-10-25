using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Actionfit_Plugin.Sdk_Plugin.Editor.Config;
using Actionfit_Plugin.Sdk_Plugin.Editor.Provider;
using Actionfit_Plugin.Sdk_Plugin.Editor.Tracker;
using Games.SDK;
#if USE_DEFAULT_PACKAGE
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
#endif
using UnityEditor;
using UnityEngine;
using PackageInstallHandler = Actionfit_Plugin.Sdk_Plugin.Editor.Handler.PackageInstallHandler;
using Debug = Actionfit_Plugin.Core.Debug;

namespace Actionfit_Plugin.Sdk_Plugin.Editor
{
    [CustomEditor(typeof(SDK_Manager))]
    public class SDK_ManagerEditor : UnityEditor.Editor
    {
        private SerializedProperty sdksProperty;
        private SerializedProperty installSdksProperty;
        private SDKDependencyConfig dependencyConfig;
        private bool showInstallOptions;
        private GUIStyle headerStyle;
        private GUIStyle subHeaderStyle;
        private bool stylesInitialized;
        #if USE_DEFAULT_PACKAGE
        private void OnEnable()
        {
            sdksProperty = serializedObject.FindProperty("sdks");
            installSdksProperty = serializedObject.FindProperty("installSdks");
            dependencyConfig = SDKDependencyConfigProvider.GetConfig();
        
            // 초기 패키지 상태 업데이트
            EditorApplication.delayCall += () =>
            {
                PackageInstallHandler.UpdateInstalledPackages(() => 
                {
                    if (this != null) // 에디터 창이 아직 열려있는 경우에만
                    {
                        Repaint();
                    }
                });
            };
        }
        
        
        private void OnDisable()
        {
            serializedObject.Dispose();
        }

        private void InitializeGUIStyles()
        {
            if (stylesInitialized) return;
            
            headerStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 14,
                margin = new RectOffset(5, 5, 5, 5)
            };
            
            subHeaderStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 12,
                margin = new RectOffset(5, 5, 2, 2)
            };

            stylesInitialized = true;
        }

        public override void OnInspectorGUI()
        {
            // Initialize styles if needed
            if (!stylesInitialized)
            {
                InitializeGUIStyles();
            }

            serializedObject.Update();

            EditorGUILayout.Space(10);
            DrawHeader();
            EditorGUILayout.Space(5);
            DrawInstalledSDKs();
            EditorGUILayout.Space(5);
            DrawAvailableSDKs();

            if (GUI.changed)
            {
                UpdateInstallSdksList();
            }

            serializedObject.ApplyModifiedProperties();
        }

        private new void DrawHeader()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("SDK Manager", headerStyle);
            
            GUILayout.FlexibleSpace();
            
            if (GUILayout.Button("Refresh", GUILayout.Width(60)))
            {
                UpdateInstallSdksList();
                serializedObject.Update();
            }

            if (GUILayout.Button("Settings", GUILayout.Width(60)))
            {
                Selection.activeObject = dependencyConfig;
            }
            
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
        }

        private void DrawInstalledSDKs()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Installed SDKs", subHeaderStyle);
            EditorGUILayout.Space(5);
            IEnumerable<SDKDependencyConfig.SDKDependency> installedSDKs = dependencyConfig.Dependencies.Where(d => IsSDKInstalled(d.SDKType));
            List<SDKDependencyConfig.SDKDependency> sdkDependencies = installedSDKs.ToList();
            if (!sdkDependencies.Any()) EditorGUILayout.HelpBox("No SDKs installed.", MessageType.Info);
            else
            {
                foreach (var sdk in sdkDependencies)
                {
                    DrawSDKEntry(sdk, true);
                }
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawAvailableSDKs()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            showInstallOptions = EditorGUILayout.Foldout(showInstallOptions, "Available SDKs", true);
    
            if (showInstallOptions)
            {
                IEnumerable<SDKDependencyConfig.SDKDependency> availableSDKs = dependencyConfig.Dependencies.Where(d => !IsSDKInstalled(d.SDKType));
                IEnumerable<SDKDependencyConfig.SDKDependency> sdkDependencies = availableSDKs.ToList();
                if (sdkDependencies.Any())
                {
                    foreach (var sdk in sdkDependencies)
                    {
                        DrawSDKEntry(sdk, false);
                    }
                }
                else EditorGUILayout.HelpBox("No available SDKs to install.", MessageType.Info);
            }
    
            EditorGUILayout.EndVertical();
        }

        private void DrawSDKEntry(SDKDependencyConfig.SDKDependency sdk, bool isInstalled)
        {
            
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            {
                // Header
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(sdk.SDKType.ToString(), EditorStyles.boldLabel);

                bool hasGitPackages = sdk.GitPackages != null && sdk.GitPackages.Count > 0;

                if (isInstalled)
                {
                    if (sdk.InstallType == SDKDependencyConfig.InstallationType.Git && hasGitPackages)
                    {
                        if (GUILayout.Button("Add Packages", GUILayout.Width(100)))
                        {
                            ShowGitPackageSelectionWindow(sdk, true);
                        }
                    }

                    if (GUILayout.Button("Uninstall", GUILayout.Width(70)))
                    {
                        if (EditorUtility.DisplayDialog("Uninstall SDK",
                                $"Are you sure you want to uninstall {sdk.SDKType}?", "Yes", "No"))
                        {
                            PackageInstallHandler.UninstallSDK(sdk);
                            UpdateInstallSdksList();
                        }
                    }
                }
                else
                {
                    if (sdk.InstallType == SDKDependencyConfig.InstallationType.Git && hasGitPackages)
                    {
                        if (GUILayout.Button("Select Packages", GUILayout.Width(100)))
                        {
                            ShowGitPackageSelectionWindow(sdk, false);
                        }
                    }
                    else
                    {
                        if (GUILayout.Button("Install", GUILayout.Width(60)))
                        {
                            PackageInstallHandler.InstallSDK(sdk, () =>
                            {
                                OnSDKInstallComplete(sdk);
                            });
                        }
                    }
                }

                EditorGUILayout.EndHorizontal();

                // Installation Info
                if (sdk.InstallType == SDKDependencyConfig.InstallationType.Git && hasGitPackages)
                {
                    EditorGUILayout.Space(5);
                    EditorGUILayout.LabelField("Installed Packages:", EditorStyles.boldLabel);

                    foreach (var package in sdk.GitPackages)
                    {
                        bool isPackageInstalled = IsGitPackageInstalled(package);
                        using (new EditorGUILayout.HorizontalScope())
                        {
                            EditorGUILayout.LabelField($"• {package.Name}",
                                isPackageInstalled
                                    ? EditorStyles.label
                                    : new GUIStyle(EditorStyles.label) { normal = { textColor = Color.gray } });

                            if (isPackageInstalled)
                            {
                                EditorGUILayout.LabelField("(Installed)", EditorStyles.miniLabel);
                            }
                        }
                    }
                }
                else
                {
                    // 일반 패키지 정보 표시
                    EditorGUILayout.LabelField($"Type: {sdk.InstallType}");
                    EditorGUILayout.LabelField($"Path: {sdk.Path}");
                    if (!string.IsNullOrEmpty(sdk.Version))
                    {
                        EditorGUILayout.LabelField($"Version: {sdk.Version}");
                    }
                }

                // Symbol
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Symbol:", GUILayout.Width(50));
                EditorGUI.BeginDisabledGroup(true);
                EditorGUILayout.TextField($"USE_{sdk.SDKType.ToString().ToUpper()}");
                EditorGUI.EndDisabledGroup();
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(2);
        }
        
        private void ShowGitPackageSelectionWindow(SDKDependencyConfig.SDKDependency sdk, bool isAdditionalInstall)
        {
            GitPackageSelectionWindow window = GitPackageSelectionWindow.ShowWindow(sdk, isAdditionalInstall);
            window.onInstallCallback = () =>
            {
                PackageInstallHandler.InstallSDK(sdk, () =>
                {
                    OnSDKInstallComplete(sdk);
                });
            };
        }
        
        private bool IsGitPackageInstalled(SDKDependencyConfig.GitPackageInfo package)
        {
            string packageName = PackageInstallHandler.GetPackageNameFromUrl(package.Url);
            return PackageInstallHandler.IsPackageInstalled(packageName);
        }

        private void OnSDKInstallComplete(SDKDependencyConfig.SDKDependency sdk)
        {
            string symbol = $"USE_{sdk.SDKType.ToString().ToUpper()}";
            BuildTargetGroup buildTargetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
            string symbols = PlayerSettings.GetScriptingDefineSymbolsForGroup(buildTargetGroup);
            
            if (!symbols.Contains(symbol))
            {
                symbols = string.IsNullOrEmpty(symbols) ? symbol : $"{symbols};{symbol}";
                PlayerSettings.SetScriptingDefineSymbolsForGroup(buildTargetGroup, symbols);
                Debug.Log($"Crate Symbol : {symbols}");
            }

            serializedObject.Update();
            UpdateInstallSdksList();
            AssetDatabase.Refresh();
        }

        public void UpdateInstallSdksList()
        {
            // 직렬화 객체 업데이트
            serializedObject.Update();

            PackageInstallHandler.UpdateInstalledPackages(() =>
            {
                try
                {
                    if (this == null) return; // 에디터 창이 닫힌 경우
                
                    // 직렬화 객체가 유효한지 확인
                    if (serializedObject == null) return;

                    // 직렬화 객체 다시 업데이트
                    serializedObject.Update();

                    if (installSdksProperty == null || sdksProperty == null) return;

                    using (var so = new SerializedObject(target))
                    {
                        var installList = so.FindProperty("installSdks");
                        var sdksList = so.FindProperty("sdks");

                        if (installList != null && sdksList != null)
                        {
                            UpdateSDKsList(installList, sdksList);
                            so.ApplyModifiedProperties();
                        }
                    }

                    // UI 갱신
                    Repaint();
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error updating SDK list: {e.Message}");
                }
            });
        }
        
        private void UpdateSDKsList(SerializedProperty installList, SerializedProperty sdksList)
        {
            try
            {
                // 설치된 SDK 리스트 초기화
                installList.ClearArray();

                // entries 찾기
                var entries = sdksList.FindPropertyRelative("entries");
                if (entries == null) return;

                // 각 SDK 컴포넌트 확인 및 추가
                for (int i = 0; i < entries.arraySize; i++)
                {
                    SerializedProperty entry = entries.GetArrayElementAtIndex(i);
                    SerializedProperty valueProp = entry.FindPropertyRelative("Value");
                    if (valueProp == null || valueProp.objectReferenceValue == null) continue;
                    installList.arraySize++;
                    installList.GetArrayElementAtIndex(installList.arraySize - 1).objectReferenceValue = valueProp.objectReferenceValue;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error in UpdateSDKsList: {e.Message}");
            }
        }
        
        private bool IsSDKInstalled(SDK_Manager.SDK_Type sdkType)
        {
            var sdk = dependencyConfig.GetDependencyInfo(sdkType);
            if (sdk == null) return false;

            try
            {
                switch (sdk.InstallType)
                {
                    case SDKDependencyConfig.InstallationType.Git:
                        if (sdk.GitPackages is { Count: > 0 })
                        {
                            // 여러 Git 패키지가 있는 경우
                            var requiredPackages = sdk.GitPackages.Where(p => p.IsRequired);
                            return requiredPackages.All(pkg => PackageInstallHandler.IsPackageInstalled(
                                PackageInstallHandler.GetPackageNameFromUrl(pkg.Url)));
                        }
                        if (string.IsNullOrEmpty(sdk.Path)) return false;
                        string manifestContent = File.ReadAllText(PackageInstallHandler.ManifestPath);
                        var manifestJson = JsonConvert.DeserializeObject<JObject>(manifestContent);
                        if (manifestJson["dependencies"] is not JObject dependencies) return false;
                        foreach (var dependency in dependencies)
                        {
                            if (dependency.Value.ToString().Contains(sdk.Path)) return true;
                        }
                        return false;

                    case SDKDependencyConfig.InstallationType.PackageManager:
                    case SDKDependencyConfig.InstallationType.OpenUPM:
                        return !string.IsNullOrEmpty(sdk.Path) && PackageInstallHandler.IsPackageInstalled(sdk.Path);
                    case SDKDependencyConfig.InstallationType.Custom:
                        return PackageInstallTracker.HasInstallationHistory(sdk.SDKType.ToString());
                    default:
                        string symbol = $"USE_{sdkType.ToString().ToUpper()}";
                        string symbols = PlayerSettings.GetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup);
                        return symbols.Contains(symbol);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error checking SDK installation status: {e.Message}");
                return false;
            }
        }
#endif
    }
}