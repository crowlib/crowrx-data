using UnityEngine;

namespace CrowRx.Data
{
    public static class UnityLifeCycleManagement
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Initialize()
        {
            Broker.UnsubscribeAll();
        }
    }
}