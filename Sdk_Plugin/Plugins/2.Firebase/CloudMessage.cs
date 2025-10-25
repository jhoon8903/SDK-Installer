#if USE_FIREBASE
using Firebase;
#endif
using Debug = Actionfit_Plugin.Core.Debug;
namespace Actionfit_Plugin.Sdk_Plugin.Plugins._2.Firebase
{
    public class CloudMessage
    {
#if USE_FIREBASE
        public CloudMessage(FirebaseApp app)
        {
            
        }
#endif
    }
}