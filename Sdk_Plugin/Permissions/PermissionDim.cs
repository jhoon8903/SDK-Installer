#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
#endif
#if UNITY_IOS
using Unity.Notifications.iOS;
#elif UNITY_ANDROID
using UnityEngine.Android;
#endif
using Debug = Actionfit_Plugin.Core.Debug;
using Game.Channels;
using UnityEngine;

namespace Actionfit_Plugin.Sdk_Plugin.Permissions
{
    public partial class PermissionDim : MonoBehaviour
    {
#if USE_DEFAULT_PACKAGE
        [Header("Permission Event")] 
        [SerializeField] private BoolEventChannelSO permissionCompleteChannel;

        private void Awake()
        {
            gameObject.SetActive(true);
        }

        private void OnEnable()
        {
            permissionCompleteChannel.Handler += InvokePermission;
        }
        
        private void OnDisable()
        {
            permissionCompleteChannel.Handler -= InvokePermission;
        }

        private async void InvokePermission(bool isActive)
        {
            await UniTask.SwitchToMainThread();
            await PushMessagePermission();
            gameObject.SetActive(isActive);
        }
#endif
    }
}