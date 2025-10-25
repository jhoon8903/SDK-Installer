namespace Actionfit_Plugin.Sdk_Plugin.Plugins._1.Applovin.Interface
{
    public interface IMaxInterstitial
    {
        void OnAdLoaded(string adUnitId, MaxSdkBase.AdInfo adInfo);
        void OnAdLoadFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo);
        void OnAdClick(string adUnitId, MaxSdkBase.AdInfo adInfo);
        void OnAdDisplay(string adUnitId, MaxSdkBase.AdInfo adInfo);
        void OnAdDisplayFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo);
        void OnAdHidden(string adUnitId, MaxSdkBase.AdInfo adInfo);
        void OnAdRevenuePaid(string adUnitId, MaxSdkBase.AdInfo adInfo);
        void OnAdReviewCreate(string adUnitId, string adReviewCreativeId, MaxSdkBase.AdInfo adInfo);
    }
}