using System.Threading.Tasks;
using Actionfit_Plugin.Sdk_Plugin.Scripts;
#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
#endif
using Games.SDK;
using UnityEngine;
using Debug = Actionfit_Plugin.Core.Debug;
namespace Actionfit_Plugin.Sdk_Plugin.Plugins._9.TapJoy
{
    public class TapJoy 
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
            Type = SDK_Manager.SDK_Type.TapJoy;
        }
        public override async UniTask Initialize()
        {
            initializationTcs.TrySetResult(true);
            await initializationTcs.Task;
        }
#endif
    }
}
