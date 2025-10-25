using Debug = Actionfit_Plugin.Core.Debug;
#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
using Unity.Notifications.iOS;
#endif
using UnityEngine.Android;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

namespace Actionfit_Plugin.Sdk_Plugin.Permissions
{
    public partial class PermissionDim
    {
        #if USE_DEFAULT_PACKAGE
        private TaskCompletionSource<bool> _permissionTcs;
#if UNITY_ANDROID
        private PermissionCallbacks _callbacks;
#endif

        private async UniTask PushMessagePermission()
        {
#if UNITY_ANDROID
            _callbacks = new PermissionCallbacks();
            await Android_PushPermission();
#elif UNITY_IOS
            await IOS_PushPermission();
#endif
            await UniTask.CompletedTask;
        }

        private async UniTask Android_PushPermission()
        {
            _permissionTcs = new TaskCompletionSource<bool>();
#if UNITY_ANDROID
            _callbacks.PermissionDenied += PermissionCallbacks_PermissionDenied;
            _callbacks.PermissionGranted += PermissionCallbacks_PermissionGranted;
            _callbacks.PermissionDeniedAndDontAskAgain += PermissionCallbacks_PermissionDeniedAndDontAskAgain;

            if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS") && !PlayerPrefs.HasKey("DontAskNotificationPermission"))
            {
                Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS", _callbacks);
                await _permissionTcs.Task;
            }
#endif
        }

        private void PermissionCallbacks_PermissionDeniedAndDontAskAgain(string obj)
        {
            PlayerPrefs.SetInt("DontAskNotificationPermission", 1);
            PlayerPrefs.Save();
            _permissionTcs?.TrySetResult(false);
        }

        private void PermissionCallbacks_PermissionGranted(string obj)
        {
            _permissionTcs?.TrySetResult(true);
        }

        private void PermissionCallbacks_PermissionDenied(string obj)
        {
            PlayerPrefs.SetInt("DontAskNotificationPermission", 1);
            PlayerPrefs.Save();
            _permissionTcs?.TrySetResult(false);
        }

        private async UniTask IOS_PushPermission()
        {
            if (!PlayerPrefs.HasKey("DontAskNotificationPermission"))
            {
                TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
                
                AuthorizationOption authorizationOption = AuthorizationOption.Alert | AuthorizationOption.Badge | AuthorizationOption.Sound;
                using (AuthorizationRequest req = new AuthorizationRequest(authorizationOption, true))
                {
                    StartCoroutine(WaitForIOSPermission(req, tcs));
                    await tcs.Task;
                }
                PlayerPrefs.SetInt("DontAskNotificationPermission", 1);
                PlayerPrefs.Save();
            }
        }

        private IEnumerator WaitForIOSPermission(AuthorizationRequest req, TaskCompletionSource<bool> tcs)
        {
            while (!req.IsFinished) yield return null;
            tcs.TrySetResult(req.Granted);
        }
#endif
    }
}