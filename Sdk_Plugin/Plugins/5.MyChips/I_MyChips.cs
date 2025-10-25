

namespace Actionfit_Plugin.Sdk_Plugin.Plugins._5.MyChips
{
#if USE_MYCHIPS
    public interface I_MyChips
    {
        void ShowOfferWall();
        void SetOfferWallID();
        void HandleRewardReceived(RewardDTO reward);
    }
#endif
}