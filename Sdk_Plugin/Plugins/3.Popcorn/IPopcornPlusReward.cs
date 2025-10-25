#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
    #if USE_ADPOPCORN
    using AdPopcornSSP.Common;
    #endif
#endif
namespace Actionfit_Plugin.Sdk_Plugin.Plugins._3.Popcorn
{
    #if USE_ADPOPCORN
    public interface IPopcornPlusReward
    {
        void SetUserID();
        void ActivateRewardPlus();
        void ShowPaySetting();
        void IntegrationAd();
        void RegisterCallback();
        void UnRegisterCallback();
        void OnRewardVideoLoaded(object sender, EventArgs args);
        void OnRewardVideoAdLoadFailed(object sender, ErrorResult errorResult);
        void OnRewardVideoAdOpenFailed(object sender, EventArgs args);
        void OnRewardVideoAdClosed(object sender, EventArgs args);
        void OnRewardPlusCompleteResult(object sender, RewardPlusComplete e);
        UniTaskVoid AsyncPlusResult(RewardPlusComplete e);
        void OnRewardVideoPlayCompleted(object sender, RewardInfo rewardInfo);
        UniTaskVoid OnRewardCompleteCoroutine(object sender, RewardInfo rewardInfo);
    }
    #endif
}