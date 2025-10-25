using System.Threading.Tasks;
using Actionfit_Plugin.Sdk_Plugin.Scripts;
#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
#endif
using Games.SDK;
using UnityEngine;
using Debug = Actionfit_Plugin.Core.Debug;
namespace Actionfit_Plugin.Sdk_Plugin.Plugins._12.Bright
{
    public class Bright
#if USE_DEFAULT_PACKAGE
        : Abstract_SDK
#else
        : ActionBehaviour
#endif
    {
        private readonly TaskCompletionSource<bool> initializationTcs = new();
        private Bright_AOS _aos;
        private Bright_IOS _ios;
#if USE_DEFAULT_PACKAGE
        public override void Awake()
        {
            Type = SDK_Manager.SDK_Type.Bright;
        }
        
        public override async UniTask Initialize()
        {
#if USE_BRIHGHT

#else
            initializationTcs.TrySetResult(true);
#endif
            await initializationTcs.Task;
        }
#endif
    }
}