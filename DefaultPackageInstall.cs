using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Plastic.Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using Debug = Actionfit_Plugin.Core.Debug;
namespace Actionfit_Plugin.Editor.Installer
{
    [InitializeOnLoad]
    public class PackageInstallerWindow : EditorWindow
    {
        static PackageInstallerWindow()
        {
            EditorApplication.delayCall += () =>
            {
                if (!EditorPrefs.GetBool(PREFS_NEEDS_SYMBOL_ADD, false) || EditorApplication.isCompiling) return;
                AddDefineSymbol();
                EditorPrefs.SetBool(PREFS_NEEDS_SYMBOL_ADD, false);
                EditorPrefs.SetInt(PREFS_INSTALLATION_STATE, (int)InstallationState.Completed);
            };
        }

        private GUIStyle headerStyle;
        private GUIStyle warningStyle;
        private Dictionary<string, bool> dependencyStatus = new();
        private const string DEFINE_SYMBOL = "USE_DEFAULT_PACKAGE";
        private bool isWaitingForCompilation = false;
        
        // EditorPrefs keys
        private const string PREFS_INSTALLATION_STATE = "ActionFit_InstallationState";
        private const string PREFS_INSTALL_START_TIME = "ActionFit_InstallStartTime";
        private const string PREFS_NEEDS_SYMBOL_ADD = "ActionFit_NeedsSymbolAdd";
        
        private enum InstallationState
        {
            None,
            Installing,
            WaitingForPackages,
            WaitingForCompilation,
            Completed
        }
        
        private double lastCheckTime;
        private const double CHECK_INTERVAL = 2.0;
        private const double PACKAGE_TIMEOUT = 300.0;

        
        [MenuItem("ActFit/ActionFit Package Installer")]
        public static void ShowWindow()
        {
            var window = GetWindow<PackageInstallerWindow>("Package Installer");
            window.minSize = new Vector2(500, 600); // 최소 윈도우 크기 설정
        }

        private void OnEnable()
        {
            headerStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 14,
                margin = new RectOffset(5, 5, 5, 5)
            };

            warningStyle = new GUIStyle(EditorStyles.helpBox)
            {
                normal = { textColor = Color.yellow },
                fontSize = 12,
                wordWrap = true
            };

            CheckDependencyStatus();
            EditorApplication.update += OnEditorUpdate;
        }

        private void OnDisable()
        {
            EditorApplication.update -= OnEditorUpdate;
        }

        private InstallationState CurrentState
        {
            get => (InstallationState)EditorPrefs.GetInt(PREFS_INSTALLATION_STATE, 0);
            set => EditorPrefs.SetInt(PREFS_INSTALLATION_STATE, (int)value);
        }

        private void OnEditorUpdate()
        {
            if (!(EditorApplication.timeSinceStartup - lastCheckTime >= CHECK_INTERVAL)) return;
            lastCheckTime = EditorApplication.timeSinceStartup;
            if (CurrentState is InstallationState.None or InstallationState.Completed) return;
            CheckInstallationProgress();
            Repaint();
        }
        
        private void CheckInstallationProgress()
        {
            switch (CurrentState)
            {
                case InstallationState.Installing:
                    CheckDependencyStatus();
                    CurrentState = InstallationState.WaitingForPackages;
                    EditorPrefs.SetFloat(PREFS_INSTALL_START_TIME, (float)EditorApplication.timeSinceStartup);
                    break;

                case InstallationState.WaitingForPackages:
                    CheckDependencyStatus();
                    float startTime = EditorPrefs.GetFloat(PREFS_INSTALL_START_TIME, 0);
                    
                    if (EditorApplication.timeSinceStartup - startTime > PACKAGE_TIMEOUT)
                    {
                        Debug.LogError("패키지 설치 시간이 초과되었습니다.");
                        CurrentState = InstallationState.None;
                        EditorUtility.DisplayDialog("설치 오류", 
                            "패키지 설치 시간이 초과되었습니다. 인터넷 연결을 확인하고 다시 시도해주세요.", "확인");
                    }
                    else if (AreAllDependenciesInstalled())
                    {
                        Debug.Log("패키지 설치가 완료되었습니다. 컴파일이 완료되면 심볼이 추가됩니다.");
                        EditorPrefs.SetBool(PREFS_NEEDS_SYMBOL_ADD, true);
                        CurrentState = InstallationState.WaitingForCompilation;
                        
                        EditorApplication.delayCall += () =>
                        {
                            AssetDatabase.Refresh();
                            EditorUtility.RequestScriptReload();
                        };
                    }
                    break;

                case InstallationState.WaitingForCompilation:
                    if (!EditorApplication.isCompiling)
                    {
                        // 첫 번째 컴파일 완료 후 추가 대기
                        if (!EditorPrefs.GetBool("FirstCompilationDone", false))
                        {
                            EditorPrefs.SetBool("FirstCompilationDone", true);
                            EditorApplication.delayCall += () =>
                            {
                                AssetDatabase.Refresh();
                                EditorUtility.RequestScriptReload();
                            };
                        }
                        // 두 번째 컴파일 완료 후 심볼 추가
                        else if (EditorPrefs.GetBool(PREFS_NEEDS_SYMBOL_ADD, false))
                        {
                            EditorApplication.delayCall += () =>
                            {
                                AddDefineSymbol();
                                EditorPrefs.SetBool(PREFS_NEEDS_SYMBOL_ADD, false);
                                EditorPrefs.SetBool("FirstCompilationDone", false); // 리셋
                                CurrentState = InstallationState.Completed;
                                Debug.Log("설치가 완료되었습니다.");
                                EditorUtility.DisplayDialog("설치 완료", 
                                    "모든 필수 패키지가 설치되고 초기 설정이 완료되었습니다.", "확인");
                            };
                        }
                    }
                    break;
            }
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(10);
            using (new EditorGUILayout.VerticalScope("box"))
            {
                // 타이틀
                EditorGUILayout.LabelField("ActionFit Package Installer", headerStyle, GUILayout.Height(30));
                EditorGUILayout.Space(5);

                bool isSymbolDefined = IsDefineSymbolExists();
                bool needsInstallation = !AreAllDependenciesInstalled() || !isSymbolDefined;

                // 현재 상태 표시
                string statusMessage = GetStatusMessage(needsInstallation);
                MessageType messageType = needsInstallation ? MessageType.Warning : MessageType.Info;
                EditorGUILayout.HelpBox(statusMessage, messageType);

                // 프로그레스 바 및 설치 버튼
                DrawProgressAndButton(needsInstallation);

                EditorGUILayout.Space(10);

                // 패키지 상태 목록
                DrawDependencyStatus();
            }
        }
        
        private string GetStatusMessage(bool needsInstallation)
        {
            switch (CurrentState)
            {
                case InstallationState.Installing:
                    return "패키지 설치를 시작합니다...";
                case InstallationState.WaitingForPackages:
                    return "패키지를 다운로드하고 설치하는 중입니다...";
                case InstallationState.WaitingForCompilation:
                    return "컴파일이 완료될 때까지 기다리는 중입니다...";
                default:
                    if (needsInstallation)
                    {
                        return !AreAllDependenciesInstalled()
                            ? "필수 패키지가 설치되지 않았습니다.\n패키지를 설치하려면 아래 버튼을 클릭하세요."
                            : "패키지는 설치되었지만, 초기 설정이 완료되지 않았습니다.";
                    }
                    return "모든 필수 패키지가 설치되어 있고 초기 설정이 완료되었습니다.";
            }
        }
        
        private void DrawProgressAndButton(bool needsInstallation)
        {
            EditorGUILayout.Space(5);

            // 프로그레스 바 표시
            if (CurrentState == InstallationState.WaitingForPackages)
            {
                float startTime = EditorPrefs.GetFloat(PREFS_INSTALL_START_TIME, 0);
                double progress = (EditorApplication.timeSinceStartup - startTime) / PACKAGE_TIMEOUT;
        
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField($"Installing... {Mathf.Floor((float)progress * 100)}%");
                Rect progressRect = EditorGUILayout.GetControlRect(false, 20);
                EditorGUI.ProgressBar(progressRect, Mathf.Min((float)progress, 1f), "");
                EditorGUILayout.EndVertical();
            }

            // 설치 버튼 표시 - 조건 수정
            if (EditorApplication.isCompiling || !needsInstallation || (CurrentState != InstallationState.None && CurrentState != InstallationState.Completed)) return;
            EditorGUILayout.Space(10);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();
            
                GUI.backgroundColor = Color.green; // 버튼 색상 추가
                if (GUILayout.Button("필수 패키지 설치하기", GUILayout.Width(200), GUILayout.Height(40)))
                {
                    GUI.backgroundColor = Color.white; // 색상 초기화
                    if (EditorUtility.DisplayDialog("패키지 설치",
                            "모든 필수 패키지를 설치하고 초기 설정을 진행하시겠습니까?", "설치", "취소"))
                    {
                        StartInstallation();
                    }
                }
                GUI.backgroundColor = Color.white; // 색상 초기화
            
                GUILayout.FlexibleSpace();
            }
        }
        
        private void DrawDependencyStatus()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            
            EditorGUILayout.LabelField("설치 상태", headerStyle);
            EditorGUI.indentLevel++;

            // Package Status
            EditorGUILayout.LabelField("패키지", EditorStyles.boldLabel);
            foreach (var dependency in GetAllDependencies())
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    bool isInstalled = dependencyStatus.ContainsKey(dependency.Key) && dependencyStatus[dependency.Key];
                    
                    // 아이콘 표시
                    GUILayout.Label(isInstalled ? "✓" : "✗", GUILayout.Width(20));
                    
                    // 패키지 이름
                    GUILayout.Label(dependency.Key, GUILayout.Width(300));
                    
                    // 상태 텍스트
                    GUIStyle statusStyle = new GUIStyle(EditorStyles.label)
                    {
                        normal =
                        {
                            textColor = isInstalled ? Color.green : Color.red
                        }
                    };
                    GUILayout.Label(isInstalled ? "설치됨" : "미설치", statusStyle);
                }
            }

            // Define Symbol Status
            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField("스크립트 정의", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                bool symbolExists = IsDefineSymbolExists();
                
                // 아이콘 표시
                GUILayout.Label(symbolExists ? "✓" : "✗", GUILayout.Width(20));
                
                // 심볼 이름
                GUILayout.Label(DEFINE_SYMBOL, GUILayout.Width(300));
                
                // 상태 텍스트
                GUIStyle statusStyle = new GUIStyle(EditorStyles.label)
                {
                    normal =
                    {
                        textColor = symbolExists ? Color.green : Color.red
                    }
                };
                GUILayout.Label(symbolExists ? "정의됨" : "미정의", statusStyle);
            }
            
            EditorGUI.indentLevel--;
            EditorGUILayout.EndVertical();
        }

        private Dictionary<string, string> GetAllDependencies()
        {
            var dependencies = new Dictionary<string, string>();

            // OpenUPM Dependencies
            var openUpmDeps = new Dictionary<string, string>
            {
                {"com.google.external-dependency-manager", "1.2.183"},
                {"com.cysharp.unitask", "2.5.10"},
                {"com.sabresaurus.playerprefseditor", "1.4.1"}
            };
            foreach (var dep in openUpmDeps) dependencies.Add(dep.Key, dep.Value);

            // Unity Dependencies
            var unityDeps = new Dictionary<string, string>
            {
                {"com.unity.device-simulator.devices","1.0.0"},
                {"com.unity.localization","1.5.3"},
                {"com.unity.mobile.notifications","2.3.2"},
                {"com.unity.purchasing","4.12.2"}
            };
            foreach (var dep in unityDeps) dependencies.Add(dep.Key, dep.Value);
            
            // Git Dependencies
            var gitDeps = new Dictionary<string, string>
            {
                {"com.benoitfreslon.vibration", "https://github.com/BenoitFreslon/Vibration.git"},
                {"com.brogrammist.jsam", "https://github.com/jackyyang09/Simple-Unity-Audio-Manager.git#master"},
                {"com.esotericsoftware.spine.spine-csharp", "https://github.com/EsotericSoftware/spine-runtimes.git?path=spine-csharp/src#4.2"},
                {"com.esotericsoftware.spine.spine-unity", "https://github.com/EsotericSoftware/spine-runtimes.git?path=spine-unity/Assets/Spine#4.2"},
                // {"com.actionfit.addressables", "https://github.com/ActionFitGames/ActFit-Framework-Addressable.git"},
                {"com.actionfit.resourcesystem", "https://github.com/ActionFitGames/Addressable-Management-Package.git"},
                {"com.ayellowpaper.serializedcollections", "https://github.com/ActionFitGames/SerializedDictionary.git"},
                {"me.qiankanglai.loopscrollrect","https://github.com/qiankanglai/LoopScrollRect.git"}
            };
            foreach (var dep in gitDeps) dependencies.Add(dep.Key, dep.Value);
            return dependencies;
        }

        private void CheckDependencyStatus()
        {
            string manifestPath = "Packages/manifest.json";
            if (!File.Exists(manifestPath))
            {
                Debug.LogError("manifest.json not found!");
                return;
            }

            string manifestContent = File.ReadAllText(manifestPath);
            JObject manifestJson = JObject.Parse(manifestContent);
            JObject dependencies = manifestJson["dependencies"] as JObject;

            dependencyStatus.Clear();
            foreach (var dep in GetAllDependencies())
            {
                dependencyStatus[dep.Key] = dependencies?.ContainsKey(dep.Key) ?? false;
            }
        }

        private bool AreAllDependenciesInstalled()
        {
            return dependencyStatus.Count > 0 && !dependencyStatus.ContainsValue(false);
        }

        private bool IsDefineSymbolExists()
        {
            var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(
                EditorUserBuildSettings.selectedBuildTargetGroup);
            return defines.Split(';').Contains(DEFINE_SYMBOL);
        }

        private static void AddDefineSymbol()
        {
            var targetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
            var defines = PlayerSettings.GetScriptingDefineSymbolsForGroup(targetGroup);
            
            if (!defines.Split(';').Contains(DEFINE_SYMBOL))
            {
                var newDefines = string.IsNullOrEmpty(defines) ? DEFINE_SYMBOL : defines + ";" + DEFINE_SYMBOL;
                PlayerSettings.SetScriptingDefineSymbolsForGroup(targetGroup, newDefines);
                Debug.Log($"스크립트 심볼 {DEFINE_SYMBOL}가 추가되었습니다.");
            }
        }

        private void StartInstallation()
        {
            EditorPrefs.SetBool(PREFS_NEEDS_SYMBOL_ADD, false);
            EditorPrefs.SetBool("FirstCompilationDone", false); // 초기화
            CurrentState = InstallationState.Installing;
            lastCheckTime = EditorApplication.timeSinceStartup;
            
            try
            {
                var manifestPath = "Packages/manifest.json";
                var manifestContent = File.ReadAllText(manifestPath);
                var manifestJson = JObject.Parse(manifestContent);

                // 먼저 Scoped Registries 설정
                var scopedRegistries = new JArray
                {
                    new JObject
                    {
                        {"name", "package.openupm.com"},
                        {"url", "https://package.openupm.com"},
                        {"scopes", new JArray
                            {
                                "com.google.external-dependency-manager",
                                "com.sabresaurus",
                                "com.cysharp.unitask",
                                "eu.netherlands3d.poly2tri"
                            }
                        }
                    }
                };
                manifestJson["scopedRegistries"] = scopedRegistries;

                // Scoped Registries 적용을 위한 첫 번째 저장 및 리프레시
                File.WriteAllText(manifestPath, manifestJson.ToString());
                AssetDatabase.Refresh();

                // 잠시 대기 후 dependencies 추가
                EditorApplication.delayCall += () =>
                {
                    try
                    {
                        manifestContent = File.ReadAllText(manifestPath);
                        manifestJson = JObject.Parse(manifestContent);
                        
                        var dependencies = manifestJson["dependencies"] as JObject ?? new JObject();
                        foreach (var dependency in GetAllDependencies())
                        {
                            dependencies[dependency.Key] = dependency.Value;
                        }
                        manifestJson["dependencies"] = dependencies;

                        File.WriteAllText(manifestPath, manifestJson.ToString());
                        AssetDatabase.Refresh();
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"dependencies 추가 중 오류 발생: {e.Message}");
                        CurrentState = InstallationState.None;
                    }
                };
            }
            catch (System.Exception e)
            {
                Debug.LogError($"패키지 설치 중 오류가 발생했습니다: {e.Message}");
                EditorUtility.DisplayDialog("설치 오류", 
                    "패키지 설치 중 오류가 발생했습니다. 콘솔에서 자세한 오류 내용을 확인하세요.", "확인");
                CurrentState = InstallationState.None;
            }
        }
    }
}