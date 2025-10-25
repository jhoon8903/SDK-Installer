using System;
using System.Threading.Tasks;
using Actionfit_Plugin.Sdk_Plugin.Scripts;
#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
#endif
using Games.SDK;
using UnityEngine;
#if USE_MYCHIPS
using Assets.Scripts.MCOfferwallSDK.Service;
#endif
using Debug = Actionfit_Plugin.Core.Debug;

namespace Actionfit_Plugin.Sdk_Plugin.Plugins._5.MyChips
{
    public class MyChips 
#if USE_DEFAULT_PACKAGE
        : Abstract_SDK
#else
        : ActionBehaviour
#endif
#if USE_MYCHIPS
        , I_MyChips
#endif
    {
        [SerializeField] private string AdUnitIdAndroid;
        [SerializeField] private string AdUnitIdIos;
        
#if USE_DEFAULT_PACKAGE
        private readonly TaskCompletionSource<bool> initializationTcs = new();
#if USE_MYCHIPS
        private MCOfferwallController offerWallController;
        private BalanceService balanceService;
        private UserService userService;
#endif
        
        public override void Awake()
        {
            Type = SDK_Manager.SDK_Type.Mychips;
        }
        
        public override async UniTask Initialize()
        {
#if USE_MYCHIPS
            if (offerWallController == null)
            {
                offerWallController = GetComponentInChildren<MCOfferwallController>();
                offerWallController.OnOfferwallClosed += OnOfferWallClosed;
            }

            balanceService ??= new BalanceService();
            balanceService.OnBalanceErrorReceived += OnOfferWallError;
            balanceService.OnBalanceReceived += OnOfferWallReceived;
            
            userService ??= new UserService();
#endif
            initializationTcs.TrySetResult(true);
            
            await initializationTcs.Task;
        }

        public void OnStateChanged(bool state)
        {
            Debug.Log($"Running code on App Start or Resume {AdUnitIdAndroid}:{AdUnitIdIos}");
            string adUnitId = Application.platform == RuntimePlatform.Android ? AdUnitIdAndroid : AdUnitIdIos;
#if USE_MYCHIPS
            balanceService.GetBalance(userService.GetOrCreateId(), adUnitId, false);
#endif
        }

        public void ShowOfferWall()
        {
            string adUnitId = Application.platform == RuntimePlatform.Android ? AdUnitIdAndroid : AdUnitIdIos;
#if USE_MYCHIPS
            offerWallController.Show(adUnitId);
#endif
        }

        public void SetOfferWallID()
        {
#if USE_MYCHIPS
            userService.SetId(Social.localUser.id);
#endif
        }
#if USE_MYCHIPS
        public void OnOfferWallReceived(BalanceDTO balance)
        {
            double totalRevenue = balance.userLTV - balance.lastSyncUserLTV;
            double virtualCurrency = balance.userLTVInVirtualCurrency - balance.lastSyncUserLTVInVirtualCurrency;
            RewardDTO rewardDto = new RewardDTO(totalRevenue, virtualCurrency);
            HandleRewardReceived(rewardDto);
        }
#endif
#if USE_MYCHIPS
        public void HandleRewardReceived(RewardDTO balance)
        {
            double virtualCurrency = balance.GetRewardInVirtualCurrency();
            double revenue = balance.GetRevenue();
        }
#endif
        
        private void OnOfferWallClosed()
        {
            Debug.Log($"OfferWall Closed");
        }

        private void OnOfferWallError(Exception e)
        {
            Debug.LogError($"Offer Wall Exception : {e}");
        }
#endif
    }
}