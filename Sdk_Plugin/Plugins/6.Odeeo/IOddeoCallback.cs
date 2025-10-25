#if USE_ODEEO
using Odeeo;
using Odeeo.Data;
#endif

namespace Actionfit_Plugin.Sdk_Plugin.Plugins._6.Odeeo
{
#if USE_ODEEO
    public interface IOddeoCommonCallback
    {
        void RegisterEvent();
        void UnRegisterEvent();
        void AdOnMute(bool obj);
        void AdOnResume(OdeeoAdUnit.StateChangeReason obj);
        void AdOnPause(OdeeoAdUnit.StateChangeReason obj);
        void AdOnClick();
        void AdOnClose(OdeeoAdUnit.CloseReason obj);
        void AdOnShowFailed(string arg1, OdeeoAdUnit.ErrorShowReason arg2, string arg3);
        void AdOnShow();
        void AdOnAvailabilityChanged(bool arg1, OdeeoAdData arg2);
        void AdImpression(OdeeoImpressionData data);
    }

    public interface IOddeoRewardCallback
    {
        void RegisterEvent();
        void UnRegisterEvent();
        void AdOnRewardedPopupClosed(OdeeoAdUnit.CloseReason obj);
        void AdOnRewardedPopupAppear();
        void AdOnReward(float obj);
        void AdImpression(OdeeoImpressionData data);
    }
#endif
}