#if USE_ODEEO
using Odeeo;
#endif

namespace Actionfit_Plugin.Sdk_Plugin.Plugins._6.Odeeo
{
#if USE_ODEEO
    public interface IOdeeo
    {
        void OnInitializationFinished();
        void OnInitializationFailed(int errorParam, string error);
        void CreateOdeeoADUnit(OdeeoSdk.PlacementType type);
        void PlayOdeeo();
        void OdeeoRemove();
        void SetIconPosition();
    }
#endif
}