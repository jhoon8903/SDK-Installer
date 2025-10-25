using Actionfit_Plugin.Log_Plugin;
using Actionfit_Plugin.Sdk_Plugin.Plugins._1.Applovin.Interface;
using Cysharp.Threading.Tasks;
using Games.SDK;
using Games.SDK.Advertisement.Interface;

namespace Actionfit_Plugin.Sdk_Plugin.Plugins._1.Applovin.Callbacks
{
    public class MaxBannerCallbacks : IMaxBanner
    {
        private readonly IAdvertisement _listener;
        private const short AttemptLimit = 3;
        private short _loadAttempt;
        private readonly object _lock;
        private bool _isProcess;
        
        public MaxBannerCallbacks(IAdvertisement listener)
        {
            _listener = listener;
            _listener.InitializeComplete();
        }

        public void OnAdLoaded(string s, MaxSdkBase.AdInfo adInfo)
        {
            if (_loadAttempt > 0) _loadAttempt = 0;
            MaxSdk.ShowBanner(_listener.GetKey());
        }

        public async void OnLoadFailed(string s, MaxSdkBase.ErrorInfo errorInfo)
        {
            if (_loadAttempt >= AttemptLimit) return;
            #if USE_DEFAULT_PACKAGE
            await UniTask.Delay(300);
            #else
            await Task.Delay(300);
            #endif
            _loadAttempt++;
            MaxSdk.LoadBanner(_listener.GetKey());
        }
        public void OnAdClick(string s, MaxSdkBase.AdInfo adInfo) { }
        public void OnExpanded(string s, MaxSdkBase.AdInfo adInfo) { }
        public void OnCollapsed(string s, MaxSdkBase.AdInfo adInfo) { }
        public void OnAdReviewCreate(string s, string s1, MaxSdkBase.AdInfo arg3) { }
        public async void OnAdRevenuePaid(string s, MaxSdkBase.AdInfo adInfo)
        {
            if (_isProcess) return;
            _isProcess = true;
            await UniTask.WaitUntil(() => SDK_Manager.IsFocus);
            await UniTask.SwitchToMainThread();
            await UniTask.Delay(300);
            lock (_lock)
            {
                EventLogger.LoadEventRevenue(LogEventType.appLovin_Banner, adInfo);
                MaxSdk.LoadBanner(_listener.GetKey());
                _isProcess = false;
            }
        }
    }
}