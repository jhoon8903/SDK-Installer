namespace Actionfit_Plugin.Sdk_Plugin.Plugins._1.Applovin.Interface
{
    public interface IMaxReward : IMaxInterstitial
    {
        void OnAdReceivedReward(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo);
    }
}