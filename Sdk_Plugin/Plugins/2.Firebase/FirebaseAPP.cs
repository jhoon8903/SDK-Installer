using System;
using System.Threading.Tasks;
using Actionfit_Plugin.Sdk_Plugin.Scripts;
using Debug = Actionfit_Plugin.Core.Debug;
#if USE_DEFAULT_PACKAGE
using Games.SDK;
using UnityEditor;
using UnityEngine;
using Cysharp.Threading.Tasks;
    #if USE_FIREBASE
    using Firebase;
    using Firebase.Extensions;
    #endif
#endif

namespace Actionfit_Plugin.Sdk_Plugin.Plugins._2.Firebase
{
    public class FirebaseAPP 
        #if USE_DEFAULT_PACKAGE
        : Abstract_SDK
        #else
        : ActionBehaviour
        #endif
    {
        #region Field

        [SerializeField] private TextAsset googleService;
        [SerializeField] private DefaultAsset googlePlist;
        
        #endregion

        #region Firebase Apps (Message, RDB, Remote)

        public CloudMessage CloudMessage { get; private set; }
        public RealTime RealTime { get; private set; }
        public RemoteConfig RemoteConfig { get; private set; }

        #endregion
        
#if USE_DEFAULT_PACKAGE
        #region Initalize
        
        public override void Awake()
        {
            Type = SDK_Manager.SDK_Type.Firebase;
            HasDocumentation();
        }

        public override async UniTask Initialize()
        {
            TaskCompletionSource<bool> initializationTcs = new TaskCompletionSource<bool>();
            #if USE_FIREBASE
            await FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
                {
                    if (task.Result == DependencyStatus.Available)
                    {
                        FirebaseApp app = FirebaseApp.DefaultInstance;
                        CloudMessage = new CloudMessage(app);
                        RealTime = new RealTime(app);
                        RemoteConfig = new RemoteConfig(app);
                        initializationTcs.TrySetResult(true);
                        return;
                    }
                    initializationTcs.TrySetResult(false);
                });
            #else
            initializationTcs.TrySetResult(true);
            #endif
            await initializationTcs.Task;
        }

        private void HasDocumentation()
        {
            #if UNITY_ANDROID
            if (googleService == null) Debug.LogWarning("Not Exist Google Services File");
            #elif UNITY_IOS
            if (googlePlist == null) Debug.LogWarning("Not Exist Google Services Plist File");
            #endif
        }
        
        #endregion
#endif
    }
}