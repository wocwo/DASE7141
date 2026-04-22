using UnityEngine;

namespace WasteSort
{
    /// <summary>
    /// 挂在 Main Camera 上。调用 Shake(amplitude, duration) 即可触发抖屏。
    /// 使用 localPosition 的高频扰动 + 线性衰减，不影响父节点 / 路径动画。
    /// </summary>
    [DisallowMultipleComponent]
    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }

        [Header("默认强度（米）")]
        public float defaultAmplitude = 0.08f;

        [Header("默认时长（秒）")]
        public float defaultDuration = 0.12f;

        private Vector3 _originLocalPos;
        private float _elapsed;
        private float _duration;
        private float _amplitude;
        private bool _shaking;

        private void Awake()
        {
            Instance = this;
            _originLocalPos = transform.localPosition;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Shake() => Shake(defaultAmplitude, defaultDuration);

        public void Shake(float amplitude, float duration)
        {
            // 如果上一次还没抖完，取更猛的那个
            if (_shaking)
            {
                amplitude = Mathf.Max(_amplitude, amplitude);
                duration = Mathf.Max(_duration - _elapsed, duration);
            }
            _originLocalPos = _shaking ? _originLocalPos : transform.localPosition;
            _amplitude = amplitude;
            _duration = duration;
            _elapsed = 0f;
            _shaking = true;
        }

        private void LateUpdate()
        {
            if (!_shaking) return;

            _elapsed += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(_elapsed / _duration);
            float currentAmp = _amplitude * (1f - k);

            Vector3 offset = Random.insideUnitSphere * currentAmp;
            offset.z = 0f; // 保持 Z 不动，避免 3D 场景出戏
            transform.localPosition = _originLocalPos + offset;

            if (_elapsed >= _duration)
            {
                transform.localPosition = _originLocalPos;
                _shaking = false;
            }
        }
    }
}
