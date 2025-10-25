#if USE_DEFAULT_PACKAGE
using Cysharp.Threading.Tasks;
#endif
using Actionfit_Plugin.Core;
using Games.SDK;
using Debug = Actionfit_Plugin.Core.Debug;

namespace Actionfit_Plugin.Sdk_Plugin.Scripts
{
    public abstract class Abstract_SDK : ActionBehaviour
    {
#if USE_DEFAULT_PACKAGE
        protected SDK_Manager.SDK_Type Type;
        public abstract void Awake();
        public abstract UniTask Initialize();
        public T GetInstance<T>() where T : Abstract_SDK
        {
            if (this is T instance) return instance;
            Debug.LogError($"Failed to find SDK instance of type {typeof(T).Name}");
            return null;
        }
        public SDK_Manager.SDK_Type GetSDKType() => Type;
#endif
    }
}