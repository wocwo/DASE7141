using UnityEngine;

namespace WasteSort
{
    /// <summary>
    /// 挂在每个垃圾桶 GameObject 上。Tag 仍保留为 "garbagebucket" 以兼容旧逻辑。
    /// acceptCategory 决定这个桶只接收哪一类垃圾。
    /// </summary>
    [DisallowMultipleComponent]
    public class GarbageBin : MonoBehaviour
    {
        [Header("此桶接收的分类")]
        public GarbageCategory acceptCategory = GarbageCategory.Recyclable;

        [Header("桶本体的 Renderer（用于命中时闪光反馈）可选")]
        public Renderer bodyRenderer;

        [Header("命中反馈闪烁颜色")]
        public Color flashColor = new Color(0.4f, 1f, 0.4f, 1f);

        [Header("闪烁时长")]
        public float flashDuration = 0.15f;

        private Color _originalColor;
        private Material _runtimeMat;
        private float _flashEndTime;
        private bool _flashing;

        private void Awake()
        {
            if (bodyRenderer != null)
            {
                // 用 material（不是 sharedMaterial）确保实例化，不污染资源
                _runtimeMat = bodyRenderer.material;
                if (_runtimeMat.HasProperty("_BaseColor"))
                    _originalColor = _runtimeMat.GetColor("_BaseColor");
                else if (_runtimeMat.HasProperty("_Color"))
                    _originalColor = _runtimeMat.color;
            }
        }

        /// <summary>外部命中时调一下，桶短暂闪一下指定颜色。</summary>
        public void PlayFlash(Color color)
        {
            if (_runtimeMat == null) return;
            SetRuntimeColor(color);
            _flashEndTime = Time.time + flashDuration;
            _flashing = true;
        }

        /// <summary>便捷方法：正确=绿、错误=红</summary>
        public void PlayCorrectFlash() => PlayFlash(flashColor);
        public void PlayWrongFlash() => PlayFlash(new Color(1f, 0.3f, 0.3f, 1f));

        private void Update()
        {
            if (_flashing && Time.time >= _flashEndTime)
            {
                SetRuntimeColor(_originalColor);
                _flashing = false;
            }
        }

        private void SetRuntimeColor(Color c)
        {
            if (_runtimeMat.HasProperty("_BaseColor"))
                _runtimeMat.SetColor("_BaseColor", c);
            else if (_runtimeMat.HasProperty("_Color"))
                _runtimeMat.color = c;
        }
    }
}
