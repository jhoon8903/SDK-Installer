using System.Threading.Tasks;
using Actionfit_Plugin.Sdk_Plugin.Scripts;
using Debug = Actionfit_Plugin.Core.Debug;
#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
#endif
using Games.SDK;
using UnityEngine;
#if USE_ODEEO
using Odeeo;
#endif

namespace Actionfit_Plugin.Sdk_Plugin.Plugins._6.Odeeo
{
    public partial class Odeeo 
#if USE_DEFAULT_PACKAGE
        : Abstract_SDK
#else
        : ActionBehavior
#endif
#if USE_ODEEO
        , IOdeeo
#endif
    {
#if USE_ODEEO
        [Header("Set Placement")]
        [SerializeField] private string placementKey;
        [SerializeField] private string iconKey;
        [SerializeField] private string rewardKey;
        [SerializeField] private string bannerKey;
        [SerializeField] private string rewardBannerKey;
        
        [Header("Set Icon")]
        [SerializeField] private OdeeoSdk.IconPosition positionType;
        [SerializeField] private Vector2Int offset;
        [SerializeField] private int iconPixel;
        public bool IsInitialiseOdeeo => OdeeoSdk.IsInitialized();
        private SerializedDictionary<OdeeoSdk.PlacementType, Action> adUnits;
#endif
#if USE_DEFAULT_PACKAGE
        private readonly TaskCompletionSource<bool> initializationTcs = new();
        
        public override void Awake()
        {
            Type = SDK_Manager.SDK_Type.Odeeo;
        }
        
        public override async UniTask Initialize()
        {
#if USE_ODEEO
            OdeeoSdk.OnInitializationFinished += OnInitializationFinished;
            OdeeoSdk.OnInitializationFailed += OnInitializationFailed;
            OdeeoSdk.Initialize(placementKey);
#else
            initializationTcs.TrySetResult(true);
#endif
            await initializationTcs.Task;
        }
        
#if USE_ODEEO
        public void OnInitializationFinished()
        {
            OdeeoSdk.OnInitializationFinished -= OnInitializationFinished;
            OdeeoSdk.OnInitializationFailed -= OnInitializationFailed;

            adUnits = new SerializedDictionary<OdeeoSdk.PlacementType, Action>()
            {
                [OdeeoSdk.PlacementType.RewardedAudioBannerAd] = () => OdeeoAdManager.CreateRewardedAudioBannerAd(rewardBannerKey),
                [OdeeoSdk.PlacementType.AudioBannerAd] = () => OdeeoAdManager.CreateAudioBannerAd(bannerKey),
                [OdeeoSdk.PlacementType.AudioIconAd] = () =>  OdeeoAdManager.CreateAudioIconAd(iconKey),
                [OdeeoSdk.PlacementType.RewardedAudioIconAd] = () => OdeeoAdManager.CreateRewardedAudioIconAd(rewardKey)
            };
            
            RegisterEvent();
            initializationTcs.TrySetResult(true);
        }

        public void CreateOdeeoADUnit(OdeeoSdk.PlacementType type)
        {
            if (!adUnits.TryGetValue(type, out var action)) throw new NotImplementedException($"Not Exist Unit Type : {type.ToString()}");
            action.Invoke();
            SetIconPosition();
        }

        public void OnInitializationFailed(int errorParam, string error)
        {
            Debug.LogError($"Odeeo Initialize Failed\nParam : {errorParam}\nMessage : {error}");
            initializationTcs.TrySetResult(true);
        }

        public void PlayOdeeo()
        {
            if (IsInitialiseOdeeo)
            {
                OdeeoAdManager.ShowAd(placementKey);
            }
        }

        public void OdeeoRemove()
        {
            OdeeoAdManager.RemoveAd(placementKey);
        }

        public void SetIconPosition()
        {
            OdeeoAdManager.SetIconPosition(iconKey, positionType, offset.x, offset.y);
            OdeeoAdManager.SetIconSize(iconKey, iconPixel);
        }

        private void OnDisable()
        {
            UnRegisterEvent();
        }
#endif
#endif
    }
}