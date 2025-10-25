
#if UNITY_EDITOR

using System.Collections.Generic;
using System.IO;
using Actionfit_Plugin.Sdk_Plugin.Scripts;
using UnityEditor;
#if USE_DEFAULT_PACKAGE
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
#endif
using UnityEngine;
using Debug = Actionfit_Plugin.Core.Debug;

namespace Actionfit_Plugin.Sdk_Plugin.Editor.Test_Keys
{
    public class MaxTestKeyEditor : UnityEditor.Editor
    {
        private const string DataPath = "Assets/@Actionfit_Plugin/Sdk_Plugin/Editor/Test_Keys/";
        private const string OutputPath = "Assets/@Game/SDK/Assets/";

        [MenuItem("AppLovin/MaxTestKey", priority = 1)]
        public static void CreateAppLovinMaxTestKey()
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(DataPath);
            FileInfo[] csvFiles = directoryInfo.GetFiles("*.csv");
            switch (csvFiles.Length)
            {
                case 0:
                    Debug.LogError("No CSV files found in the directory.");
                    return;
                case >= 2:
                    Debug.LogError("Too many CSV files found in the directory.");
                    return;
            }

            string relativePath = DataPath + csvFiles[0].Name;
            TextAsset csvFile = AssetDatabase.LoadAssetAtPath<TextAsset>(relativePath);
            if (csvFile == null)
            {
                return;
            }
        
            List<string> data = ParseCsv(csvFile.text);
            string[] dataArray = data.ToArray();

            var maxTestKey = CreateInstance<MaxTestKeySO>();
            maxTestKey.keyList = dataArray;

            if (!Directory.Exists(OutputPath))
            {
                Directory.CreateDirectory(OutputPath);
            }

            string assetPath = Path.Combine(OutputPath, "MaxTestKey.asset");
            AssetDatabase.CreateAsset(maxTestKey, assetPath);
            AssetDatabase.SaveAssets();
#if USE_DEFAULT_PACKAGE
            AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
            RegisterAsset(settings, assetPath);
#endif
            AssetDatabase.Refresh();
        
            Debug.Log("SDK Key Generated");
        }
    
        private static List<string> ParseCsv(string csvText)
        {
            List<string> dataList = new List<string>();
            var lines = csvText.Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length <= 1) return dataList;

            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i];
                var columns = line.Split(',');
                if (columns.Length < 2) continue;
                string csvData = columns[1];
                dataList.Add(csvData);
            }

            return dataList;
        }
#if USE_DEFAULT_PACKAGE
        private static void RegisterAsset(AddressableAssetSettings settings, string assetPath)
        {
            AddressableAssetEntry entry = settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(assetPath), settings.DefaultGroup);
            entry.address = "MaxTestKey.so"; 
            entry.labels.Add("Preload");
            settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryModified, entry, true);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
#endif
    }
}

#endif