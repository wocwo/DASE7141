using UnityEngine;

namespace WasteSort
{
    /// <summary>
    /// 挂在每个垃圾 Prefab（apple / battery / cup / ...）根节点上。
    /// 用来标识这个垃圾"应该投到哪一类桶"。
    /// </summary>
    [DisallowMultipleComponent]
    public class GarbageItem : MonoBehaviour
    {
        [Header("这个垃圾的正确分类")]
        public GarbageCategory category = GarbageCategory.Recyclable;

        [Header("显示名（用于飘字提示，如 \"果核\"）")]
        public string displayName = "垃圾";
    }
}
