using TMPro;
using UnityEngine;

namespace WasteSort
{
    /// <summary>
    /// 打击飘字。做法：把一个带 TMP_Text 的 UI Prefab 挂到 ScorePopupSpawner，
    /// 调用 Spawn(text, color) 就能从一个锚点向上飘并渐隐。
    /// 不用 DOTween，零依赖。
    /// </summary>
    [DisallowMultipleComponent]
    public class ScorePopup : MonoBehaviour
    {
        [Header("总生命（秒）")]
        public float lifetime = 0.9f;

        [Header("向上飘移距离（像素，UI 坐标）")]
        public float floatDistance = 80f;

        [Header("起始放大 → 1.0 → 稍缩")]
        public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0f, 0.6f, 1f, 1.1f);

        [Header("Alpha 衰减曲线")]
        public AnimationCurve alphaCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

        private TMP_Text _tmp;
        private RectTransform _rt;
        private Vector2 _startAnchoredPos;
        private float _elapsed;

        private void Awake()
        {
            _tmp = GetComponentInChildren<TMP_Text>();
            _rt = transform as RectTransform;
        }

        public void Play(string text, Color color)
        {
            if (_tmp != null)
            {
                _tmp.text = text;
                _tmp.color = color;
            }
            if (_rt != null)
                _startAnchoredPos = _rt.anchoredPosition;
            _elapsed = 0f;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(_elapsed / lifetime);

            if (_rt != null)
                _rt.anchoredPosition = _startAnchoredPos + Vector2.up * (floatDistance * k);

            if (_tmp != null)
            {
                Color c = _tmp.color;
                c.a = alphaCurve.Evaluate(k);
                _tmp.color = c;
            }

            float s = scaleCurve.Evaluate(k);
            transform.localScale = new Vector3(s, s, s);

            if (_elapsed >= lifetime) Destroy(gameObject);
        }
    }

    /// <summary>
    /// 把这个组件挂到一个 UI 节点（最好是屏幕顶部中央或物件上方）。
    /// 调用 Spawn(text, color)，它会实例化 popupPrefab 并播放动画。
    /// </summary>
    [DisallowMultipleComponent]
    public class ScorePopupSpawner : MonoBehaviour
    {
        [Header("飘字 Prefab（需带 ScorePopup + TMP_Text）")]
        public GameObject popupPrefab;

        [Header("水平随机偏移范围")]
        public float randomX = 40f;

        public void Spawn(string text, Color color)
        {
            if (popupPrefab == null) return;
            GameObject go = Instantiate(popupPrefab, transform);
            var rt = go.transform as RectTransform;
            if (rt != null)
                rt.anchoredPosition = new Vector2(Random.Range(-randomX, randomX), 0f);
            var popup = go.GetComponent<ScorePopup>();
            if (popup != null) popup.Play(text, color);
        }

        // 便捷入口
        public void SpawnCorrect(int score, int combo)
        {
            string t = combo > 1 ? $"+{score}  x{combo} COMBO!" : $"+{score}";
            Spawn(t, new Color(0.35f, 1f, 0.45f));
        }

        public void SpawnWrong(int timePenalty)
        {
            Spawn($"-{timePenalty}s  分类错误!", new Color(1f, 0.35f, 0.35f));
        }

        public void SpawnMiss()
        {
            Spawn("Miss", new Color(1f, 1f, 0.3f));
        }
    }
}
