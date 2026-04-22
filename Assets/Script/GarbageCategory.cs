namespace WasteSort
{
    /// <summary>
    /// 垃圾分类枚举。
    /// 给每个垃圾 Prefab 挂 GarbageItem 组件并指定一个类别；
    /// 给每个垃圾桶 GameObject 挂 GarbageBin 组件并指定对应的接收类别。
    /// 类别匹配 = 加分 + 连击；类别不匹配 = 扣时间 + 连击清零。
    /// </summary>
    public enum GarbageCategory
    {
        /// <summary>可回收物：纸杯、瓶罐、纸板</summary>
        Recyclable = 0,

        /// <summary>有害垃圾：小电池、灯泡、药品</summary>
        Hazardous = 1,

        /// <summary>厨余垃圾：果核、菜叶、剩饭</summary>
        FoodWaste = 2,

        /// <summary>其他垃圾（兜底，不作为标准桶）</summary>
        Other = 3,
    }
}
