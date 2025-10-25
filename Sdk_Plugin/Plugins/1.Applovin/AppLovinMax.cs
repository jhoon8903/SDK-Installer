using System.Threading.Tasks;
using Actionfit_Plugin.Sdk_Plugin.Scripts;
#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
    #if USE_APPLOVIN
        using Games.SDK.Advertisement.AppLovinMax;
    #endif
#endif
using Games.SDK;
using UnityEngine;
using UnityEngine.Serialization;
using Debug = Actionfit_Plugin.Core.Debug;

namespace Actionfit_Plugin.Sdk_Plugin.Plugins._1.Applovin
{     
    public class AppLovinMax 
        #if USE_DEFAULT_PACKAGE
        : Abstract_SDK
        #else
        :MonoBehaviour
        #endif
    {
        #region Field

        [SerializeField] private MaxTestKeySO keys;
        [SerializeField] private string interstitialKey;
        [SerializeField] private string rewardKey;
        [SerializeField] private string bannerKey;
        public string InterstitialKey => interstitialKey;
        public string RewardKey => rewardKey;
        public string BannerKey => bannerKey;

        #endregion
        
#if USE_DEFAULT_PACKAGE

        #region Initialize

        public override void Awake()
        {
            Type = SDK_Manager.SDK_Type.AppLovin;
        }
        
        public override async UniTask Initialize()
        {
            TaskCompletionSource<bool> initializationTcs = new TaskCompletionSource<bool>();
            #if USE_APPLOVIN
            MaxSdkBase.InvokeEventsOnUnityMainThread = true;
            MaxSdkCallbacks.OnSdkInitializedEvent += configuration =>
            {
                if (configuration.IsSuccessfullyInitialized)
                {
                    InitializeGdpr(configuration);
                    initializationTcs.TrySetResult(true);
                    return;
                }
                initializationTcs.TrySetResult(false);
            };
            
            if(keys == null) MaxSdk.SetTestDeviceAdvertisingIdentifiers(keys.GetKeyList());
            else Debug.LogWarning("Not Exist Ads Test Keys");
            MaxSdk.InitializeSdk();
            #else
            initializationTcs.TrySetResult(true);
            #endif
            await initializationTcs.Task;
        }
        
        #if USE_APPLOVIN
        private void InitializeGdpr(MaxSdkBase.SdkConfiguration config)
        {
            if (config.ConsentFlowUserGeography == MaxSdkBase.ConsentFlowUserGeography.Gdpr) {LoadAndShowCmpFlow();}
        }

        private void LoadAndShowCmpFlow()
        {
            MaxCmpService cmpService = MaxSdk.CmpService;
            cmpService.ShowCmpForExistingUser(error =>
            {
                if (error == null) Debug.Log("CMP dialog shown successfully.");
                else Debug.LogError("Failed to show CMP dialog: " + error.Message);
            });
        }
        #endif
        
        #endregion
        
#endif
    }
}