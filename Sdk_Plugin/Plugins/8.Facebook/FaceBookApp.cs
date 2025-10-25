using System.Threading.Tasks;
using Actionfit_Plugin.Sdk_Plugin.Scripts;
#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
#endif
using Games.SDK;
using UnityEngine;
#if USE_FACEBOOK
using Facebook.Unity;
#endif
using Debug = Actionfit_Plugin.Core.Debug;
namespace Actionfit_Plugin.Sdk_Plugin.Plugins._8.Facebook
{
    public class FaceBookApp 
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
            Type = SDK_Manager.SDK_Type.Facebook;
        }
        public override async UniTask Initialize()
        {
            #if USE_FACEBOOK
            if (!FB.IsInitialized) FB.Init(InitCallback, OnHideUnity);
            else FB.ActivateApp();
            #else
            initializationTcs.TrySetResult(true);
            #endif
            await initializationTcs.Task;
        }
        
        #if USE_FACEBOOK
        private void InitCallback ()
        {
            if (FB.IsInitialized)
            {
                FB.ActivateApp();
                //TODO : Integration FB SDK
                initializationTcs.TrySetResult(true);
            }
            else
            {
                Debug.Log("Failed to Initialize the Facebook SDK");
            }
        }
        #endif
        
        private void OnHideUnity (bool isGameShown)
        {
            if (isGameShown)
            {
                //TODO : Resume Game
            }
            else
            {
                //TODO : Pause Game
            }
        }
#endif
    }
}
