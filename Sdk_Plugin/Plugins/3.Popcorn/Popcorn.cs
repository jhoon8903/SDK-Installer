using System.Threading.Tasks;
using System;
using UnityEngine;
using Actionfit_Plugin.Sdk_Plugin.Scripts;
using Games.SDK;
using Debug = Actionfit_Plugin.Core.Debug;
#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
    #if USE_ADPOPCORN
    using AdPopcornSSP;
    using AdPopcornSSP.Common;
    using Games.Scripts.SDK._3.Popcorn;
    #endif
#endif

namespace Actionfit_Plugin.Sdk_Plugin.Plugins._3.Popcorn
{
    public class Popcorn 
        #if USE_DEFAULT_PACKAGE
        : Abstract_SDK
        #else
        : ActionBehaviout
        #endif
        #if USE_ADPOPCORN
        , IInitEventCallbackListener, IRewardPlusSettingEventCallbackListener, IPopcornPlusReward
        #endif
    {
#if USE_DEFAULT_PACKAGE
        private readonly TaskCompletionSource<bool> initializationTcs = new();
        public override void Awake()
        {
            Type = SDK_Manager.SDK_Type.AdPopcorn;
        }

        public override async UniTask Initialize()
        {
            #if USE_ADPOPCORN
            AdPopcornSSPPlugin.initWithListener(this);
            #else
            initializationTcs.TrySetResult(true);
            #endif
            await initializationTcs.Task;
        }
        
        public void OnInitializationFinished()
        {
            initializationTcs.TrySetResult(true);
        }

        public void OnRewardPlusUserSettingInfo(string connectedId, int dailyUserLimit, int dailyUserCount)
        {
            
        }

        public void SetUserID()
        {
            if (string.IsNullOrEmpty(Social.localUser.id) || string.IsNullOrWhiteSpace(Social.localUser.id)) return;
            #if USE_ADPOPCORN
            AdPopcornSSPPlugin.setUserId(Social.localUser.id);
            #endif
        }

        public void ActivateRewardPlus()
        {
            if (string.IsNullOrEmpty(Social.localUser.id) || string.IsNullOrWhiteSpace(Social.localUser.id)) return;
            #if USE_ADPOPCORN
            AdPopcornSSPPlugin.setUserId(Social.localUser.id);
            AdPopcornSSPPlugin.getRewardPlusUserSetting(this);
            #endif
        }
        #if USE_ADPOPCORN
        public void ShowPaySetting()
        {
            AdPopcornSSPPlugin.openRewardPlusSetting();
        }

        public void IntegrationAd()
        {
            
        }

        public void RegisterCallback()
        {
            
        }

        public void UnRegisterCallback()
        {
            
        }

        public void OnRewardVideoLoaded(object sender, EventArgs args)
        {
            
        }
        
        public void OnRewardVideoAdLoadFailed(object sender, ErrorResult errorResult)
        {
            
        }

        public void OnRewardVideoAdOpenFailed(object sender, EventArgs args)
        {
            
        }

        public void OnRewardVideoAdClosed(object sender, EventArgs args)
        {
            
        }

        public void OnRewardPlusCompleteResult(object sender, RewardPlusComplete e)
        {
            
        }

        public async UniTaskVoid AsyncPlusResult(RewardPlusComplete e)
        {
            
        }

        public void OnRewardVideoPlayCompleted(object sender, RewardInfo rewardInfo)
        {
            OnRewardCompleteCoroutine(sender,rewardInfo).Forget();
        }

        public async UniTaskVoid OnRewardCompleteCoroutine(object sender, RewardInfo rewardInfo)
        {
            await UniTask.SwitchToMainThread();
            
        }
        
        #endif
#endif
    }
}