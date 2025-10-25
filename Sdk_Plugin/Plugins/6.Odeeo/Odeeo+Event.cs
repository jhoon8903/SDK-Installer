#if USE_ODEEO
using Odeeo;
using Odeeo.Data;
#endif
using Debug = Actionfit_Plugin.Core.Debug;
namespace Actionfit_Plugin.Sdk_Plugin.Plugins._6.Odeeo
{
    public partial class Odeeo
#if USE_ODEEO
        : IOddeoCommonCallback, IOddeoRewardCallback
#endif
    {
#if USE_ODEEO

        public void RegisterEvent()
        {
            if (!OdeeoAdManager.IsPlacementExist(placementKey)) return;
            
            // Common Call Back
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnAvailabilityChanged += AdOnAvailabilityChanged;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnShow += AdOnShow;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnShowFailed += AdOnShowFailed;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnClose += AdOnClose;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnClick += AdOnClick;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnPause += AdOnPause;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnResume += AdOnResume;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnMute += AdOnMute;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnReward += AdOnReward;
            
            // Reward
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnRewardedPopupAppear += AdOnRewardedPopupAppear;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnRewardedPopupClosed += AdOnRewardedPopupClosed;
            
            // Impression
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnImpression += AdImpression;
        }

        public void UnRegisterEvent()
        {
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnAvailabilityChanged -= AdOnAvailabilityChanged;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnShow -= AdOnShow;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnShowFailed -= AdOnShowFailed;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnClose -= AdOnClose;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnClick -= AdOnClick;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnPause -= AdOnPause;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnResume -= AdOnResume;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnMute -= AdOnMute;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnReward -= AdOnReward;
            
            // Reward
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnRewardedPopupAppear -= AdOnRewardedPopupAppear;
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnRewardedPopupClosed -= AdOnRewardedPopupClosed;
            
            // Impression
            OdeeoAdManager.AdUnitCallbacks(placementKey).OnImpression -= AdImpression;
        }
        
        #region Common

        public void AdOnMute(bool obj)
        {
            throw new System.NotImplementedException();
        }

        public void AdOnResume(OdeeoAdUnit.StateChangeReason obj)
        {
            throw new System.NotImplementedException();
        }

        public void AdOnPause(OdeeoAdUnit.StateChangeReason obj)
        {
            throw new System.NotImplementedException();
        }

        public void AdOnClick()
        {
            throw new System.NotImplementedException();
        }

        public void AdOnClose(OdeeoAdUnit.CloseReason obj)
        {
            throw new System.NotImplementedException();
        }

        public void AdOnShowFailed(string arg1, OdeeoAdUnit.ErrorShowReason arg2, string arg3)
        {
            throw new System.NotImplementedException();
        }

        public void AdOnShow()
        {
            throw new System.NotImplementedException();
        }

        public void AdOnAvailabilityChanged(bool arg1, OdeeoAdData arg2)
        {
            throw new System.NotImplementedException();
        }

        public void AdImpression(OdeeoImpressionData data)
        {
            Debug.Log("AdOnImpression callback ->\n"
                      + " SessionID: " + data.GetSessionID() + "\n"
                      + " PlacementType: " + data.GetPlacementType() + "\n"
                      + " PlacementID: " + data.GetPlacementID() + "\n"
                      + " Country: " + data.GetCountry() + "\n"
                      + " PayableAmount: " + data.GetPayableAmount() + "\n"
                      + " TransactionID: " + data.GetTransactionID() + "\n"
                      + " CustomTag: " + data.GetCustomTag()
            );
        }

        #endregion

        #region Reward

        public void AdOnRewardedPopupClosed(OdeeoAdUnit.CloseReason obj)
        {
            throw new System.NotImplementedException();
        }

        public void AdOnRewardedPopupAppear()
        {
            throw new System.NotImplementedException();
        }

        public void AdOnReward(float obj)
        {
            throw new System.NotImplementedException();
        }

        #endregion
#endif
    }
}