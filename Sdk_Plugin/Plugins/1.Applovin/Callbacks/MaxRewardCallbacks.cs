using Actionfit_Plugin.Log_Plugin;
using Actionfit_Plugin.Sdk_Plugin.Plugins._1.Applovin.Interface;
using Cysharp.Threading.Tasks;
using Games.SDK;
using Games.SDK.Advertisement.Interface;

namespace Actionfit_Plugin.Sdk_Plugin.Plugins._1.Applovin.Callbacks
{
    public class MaxRewardCallbacks : IMaxReward
    {
        private readonly IAdvertisement _listener;
        private const short AttemptLimit = 3;
        private short _loadAttempt;
        private readonly object _lock;
        private bool _isProcess;

        public MaxRewardCallbacks(IAdvertisement listener)
        {
            _listener = listener;
            _listener.InitializeComplete();
        }
        public void OnAdLoaded(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (_loadAttempt > 0) _loadAttempt = 0;
        }
        public async void OnAdLoadFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            if (_loadAttempt < AttemptLimit)
            {
                #if USE_DEFAULT_PACKAGE
                await UniTask.Delay(300);
                #else
                await Task.Delay(300);
                #endif
                _loadAttempt++;
                _listener.OnFail(true, errorInfo);
                return;
            }
            _listener.OnFail(false, errorInfo);
        }
        public void OnAdClick(string adUnitId, MaxSdkBase.AdInfo adInfo) { }
        public void OnAdDisplay(string adUnitId, MaxSdkBase.AdInfo adInfo) { }
        public void OnAdDisplayFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo) => _listener.OnFail(true, errorInfo);
        public void OnAdHidden(string adUnitId, MaxSdkBase.AdInfo adInfo) { }
        public void OnAdReviewCreate(string adUnitId, string adReviewCreativeId, MaxSdkBase.AdInfo adInfo) { }
        public void OnAdReceivedReward(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo) { }
        public async void OnAdRevenuePaid(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (_isProcess) return;
            _isProcess = true;
            await UniTask.WaitUntil(() => SDK_Manager.IsFocus);
            await UniTask.SwitchToMainThread();
            await UniTask.Delay(300);
            lock (_lock)
            {
                EventLogger.LoadEventRevenue(LogEventType.appLovin_Reward, adInfo);
                _listener.OnComplete();
                _isProcess = false;
            }
        }
    }
}