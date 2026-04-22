using UnityEngine;
/// <summary>
/// 垃圾触发监听器
/// </summary>
public class GarbageTriggerListener : MonoBehaviour
{
    public event System.Action<GameObject, GameObject> OnTriggerEnterEvent;
    private void OnTriggerEnter(Collider other)
    {
        OnTriggerEnterEvent?.Invoke(this.gameObject, other.gameObject);
    }
}
