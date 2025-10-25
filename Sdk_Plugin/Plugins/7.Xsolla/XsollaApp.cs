using System.Threading.Tasks;
using Actionfit_Plugin.Sdk_Plugin.Scripts;
#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
#endif
using Games.SDK;
#if USE_XSOLLA
#endif
using Debug = Actionfit_Plugin.Core.Debug;
namespace Actionfit_Plugin.Sdk_Plugin.Plugins._7.Xsolla
{
    public class XsollaApp 
#if USE_DEFAULT_PACKAGE
        : Abstract_SDK
#else
        :ActionBehaviour
#endif
    {
        private readonly TaskCompletionSource<bool> initializationTcs = new();
#if USE_DEFAULT_PACKAGE
        public override void Awake()
        {
            Type = SDK_Manager.SDK_Type.Xsolla;
        }
        
        public override async UniTask Initialize()
        {
            initializationTcs.TrySetResult(true);
            await initializationTcs.Task;
        }
#endif
    }
}