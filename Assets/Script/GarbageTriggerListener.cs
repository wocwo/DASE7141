using UnityEngine;

namespace WasteSort
{
    /// <summary>
    /// 挂在垃圾 Prefab 上，让 Trigger 事件能被外部（PlayingManager）订阅。
    /// 没变化，仅加命名空间。
    /// </summary>
    public class GarbageTriggerListener : MonoBehaviour
    {
        public event System.Action<GameObject, GameObject> OnTriggerEnterEvent;

        private void OnTriggerEnter(Collider other)
        {
            OnTriggerEnterEvent?.Invoke(this.gameObject, other.gameObject);
        }
    }
}
