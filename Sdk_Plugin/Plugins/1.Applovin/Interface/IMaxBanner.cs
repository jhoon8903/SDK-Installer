namespace Actionfit_Plugin.Sdk_Plugin.Plugins._1.Applovin.Interface
{
    public interface IMaxBanner
    {
        void OnAdLoaded(string s, MaxSdkBase.AdInfo adInfo);
        void OnLoadFailed(string s, MaxSdkBase.ErrorInfo errorInfo);
        void OnAdClick(string s, MaxSdkBase.AdInfo adInfo);
        void OnExpanded(string s, MaxSdkBase.AdInfo adInfo);
        void OnCollapsed(string s, MaxSdkBase.AdInfo adInfo);
        void OnAdReviewCreate(string s, string s1, MaxSdkBase.AdInfo arg3);
        void OnAdRevenuePaid(string s, MaxSdkBase.AdInfo adInfo);
    }
}