using UnityEngine;

namespace Actionfit_Plugin.Sdk_Plugin.Scripts
{
    public class MaxTestKeySO : ScriptableObject
    {
        [SerializeField] public string[] keyList;
        public string[] GetKeyList() => keyList;
    }
}