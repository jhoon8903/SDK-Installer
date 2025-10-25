using System.Threading.Tasks;
using Actionfit_Plugin.Sdk_Plugin.Scripts;
#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
#endif
using Games.SDK;
using UnityEngine;
#if USE_SINGULAR
using Singular;
#endif
using Debug = Actionfit_Plugin.Core.Debug;
namespace Actionfit_Plugin.Sdk_Plugin.Plugins._11.Singular
{
    public class SingularApp 
#if USE_DEFAULT_PACKAGE
        : Abstract_SDK
#else
        : ActionBehaviour
#endif
    {
        [SerializeField] private string SecretKey = "Test";
        private const string SDKKey = "actionfit_adc62229";
        private readonly TaskCompletionSource<bool> _initializationTcs = new();
#if USE_DEFAULT_PACKAGE
        public override void Awake()
        {
            Type = SDK_Manager.SDK_Type.Singular;
        }
        
        public override async UniTask Initialize()
        {
#if USE_SINGULAR
            SingularSDK sdk = gameObject.AddComponent<SingularSDK>();
            sdk.InitializeOnAwake = false;
            sdk.SingularAPIKey = SDKKey;
            sdk.SingularAPISecret = SecretKey;
            await UniTask.Yield();
            if (!SecretKey.Equals("Test")) SingularSDK.InitializeSingularSDK();
#endif
            _initializationTcs.TrySetResult(true);
            await _initializationTcs.Task;
        }

#endif
    }
}