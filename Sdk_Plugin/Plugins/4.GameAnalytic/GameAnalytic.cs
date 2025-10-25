using System;
using System.Threading.Tasks;
using Actionfit_Plugin.Sdk_Plugin.Scripts;
#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
    #if USE_GAMEANALYTICS
    using GameAnalyticsSDK;
    using GameAnalyticsSDK.Events;
    #endif
#endif
using Games.SDK;
using UnityEngine;
using Debug = Actionfit_Plugin.Core.Debug;

namespace Actionfit_Plugin.Sdk_Plugin.Plugins._4.GameAnalytic
{
    public class GameAnalytic 
#if USE_DEFAULT_PACKAGE
        : Abstract_SDK
#else
        : ActionBehaviour
#endif
    {
#if USE_DEFAULT_PACKAGE
        private readonly TaskCompletionSource<bool> _initializationTcs = new();
     
        public override void Awake()
        {
            Type = SDK_Manager.SDK_Type.GameAnalytics;
        }
        
        public override async UniTask Initialize()
        {
            #if USE_GAMEANALYTICS
            GameAnalytics.onInitialize += OnInitializeComplete;
            gameObject.AddComponent<GameAnalytics>();
            gameObject.AddComponent<GA_SpecialEvents>();
            GameAnalytics.Initialize();
            #else
            initializationTcs.TrySetResult(true);
            #endif
            await _initializationTcs.Task;
        }

        public void OnInitializeComplete(object sender, bool complete)
        {
            #if USE_GAMEANALYTICS
            #if USE_GAMEANALYTICS_ILRD
            GameAnalyticsILRD.SubscribeMaxImpressions();
            #endif
            _initializationTcs.TrySetResult(complete);
            #endif
        }

        private void OnDisable()
        {
            #if USE_GAMEANALYTICS
            GameAnalytics.onInitialize -= OnInitializeComplete;
            #endif
        }
#endif
    }
}