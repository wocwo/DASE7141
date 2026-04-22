using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace WasteSort
{
    /// <summary>
    /// UI 与计时器。新增：
    /// - SubtractTime(int) 扣时间（分类错误调用）
    /// - UpdateCombo(int) 连击显示
    /// - FlashScreenDamage() 整屏红闪
    /// - ShowResult(won, maxCombo) 胜利/失败分别启用 VictoryUI / DefeatUI
    /// - 倒计时 ≤10s 数字变红 + 每秒 tick 音
    /// - 加分时 Score 数字 pop 一下放大
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public event System.Action OnTimerEnd;

        [Header("HUD 文本")]
        public TextMeshProUGUI textTimer;
        public TextMeshProUGUI textScore;
        public TextMeshProUGUI textHits;     // 旧字段保留（可不挂）
        public TextMeshProUGUI textCombo;    // 新增：连击数
        public TextMeshProUGUI textTarget;   // 新增：目标分数提示（可选）

        [Header("计时器最大时间")]
        public int TimerCount = 60;

        [Header("时间告急阈值（秒）")]
        public int timerWarningThreshold = 10;

        [Header("时间告急时颜色")]
        public Color timerWarningColor = new Color(1f, 0.25f, 0.25f);
        public Color timerNormalColor = Color.white;

        [Header("结算面板根（两套 UI 共用一个 Canvas 子物体即可）")]
        public GameObject endUI;

        [Header("胜利专用面板（endUI 下的一个子物体，内含 'Victory' 标题 / 烟花特效 / 金色背景）")]
        public GameObject victoryPanel;

        [Header("失败专用面板（endUI 下的另一个子物体，灰暗背景 / 'Try Again' 标题）")]
        public GameObject defeatPanel;

        [Header("结算：最终分数文本")]
        public TextMeshProUGUI textFinalScore;

        [Header("结算：最大连击文本")]
        public TextMeshProUGUI textFinalCombo;

        [Header("结算：评价文本（S/A/B/C 等级）")]
        public TextMeshProUGUI textGrade;

        [Header("结算：标题文本（\"Game Success\" / \"Game Over\"）——旧字段保留兼容")]
        public TextMeshProUGUI textResult;

        [Header("按钮")]
        public Button btnAgain;
        public Button btnQuit;

        [Header("整屏红闪 Image（全屏覆盖、初始 alpha=0）")]
        public Image screenDamageFlash;
        public float screenDamageFlashDuration = 0.35f;

        [Header("加分时 Score 数字 pop 缩放动画")]
        public float scorePopScale = 1.3f;
        public float scorePopDuration = 0.18f;

        public int Score => score;

        private int score = 0;
        private int timer = 0;
        private Coroutine _countdownCoroutine;
        private Coroutine _scorePopCo;
        private Coroutine _comboPopCo;
        private Coroutine _flashCo;
        private Vector3 _scoreBaseScale = Vector3.one;
        private Vector3 _comboBaseScale = Vector3.one;

        private void Awake()
        {
            ResetUI();

            if (btnQuit != null) btnQuit.onClick.AddListener(OnClickQuit);
            if (btnAgain != null) btnAgain.onClick.AddListener(OnClickAgain);

            if (endUI != null) endUI.SetActive(false);
            if (victoryPanel != null) victoryPanel.SetActive(false);
            if (defeatPanel != null) defeatPanel.SetActive(false);

            if (textScore != null) _scoreBaseScale = textScore.transform.localScale;

            if (screenDamageFlash != null)
            {
                var c = screenDamageFlash.color; c.a = 0f;
                screenDamageFlash.color = c;
                screenDamageFlash.raycastTarget = false;
            }
        }

        private void OnClickQuit()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            Application.Quit();
        }

        private void OnClickAgain()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void StartCountDown()
        {
            if (_countdownCoroutine != null) StopCoroutine(_countdownCoroutine);
            _countdownCoroutine = StartCoroutine(IECountDown());
        }

        // ===== 分数 / 连击 =====

        public void AddScore(int delta = 1)
        {
            score += delta;
            if (textScore != null)
            {
                textScore.text = "Score:" + score;
                // 停掉上一次的 pop，避免 scale 被叠加后留在错误位
                if (_scorePopCo != null) StopCoroutine(_scorePopCo);
                _scorePopCo = StartCoroutine(ScorePopRoutine());
            }
        }

        /// <summary>连击数更新（0 时可隐藏显示）</summary>
        public void UpdateCombo(int combo)
        {
            if (textCombo != null)
            {
                if (combo <= 1)
                {
                    textCombo.text = "";
                }
                else
                {
                    textCombo.text = $"x{combo} COMBO";
                    if (_comboPopCo != null) StopCoroutine(_comboPopCo);
                    _comboPopCo = StartCoroutine(ScorePopRoutine(textCombo.transform));
                }
            }
            // 旧字段 textHits 兼容
            if (textHits != null) textHits.text = "Hits:" + combo;
        }

        public void ResetUI()
        {
            score = 0;
            timer = TimerCount;
            if (textTimer != null)
            {
                textTimer.text = "Time:" + timer;
                textTimer.color = timerNormalColor;
            }
            if (textScore != null) textScore.text = "Score:" + score;
            if (textHits != null) textHits.text = "Hits:0";
            if (textCombo != null) textCombo.text = "";
        }

        // ===== 时间 =====

        /// <summary>分类错误时扣时间（不会扣到 0 以下触发结束）</summary>
        public void SubtractTime(int seconds)
        {
            // 倒计时已结束后调用应视为无效，避免把结束后的"0"拉回"1"
            if (_countdownCoroutine == null || timer <= 0) return;
            timer = Mathf.Max(1, timer - seconds);
            if (textTimer != null) textTimer.text = "Time:" + timer;
        }

        // ===== 视觉反馈 =====

        public void FlashScreenDamage()
        {
            if (screenDamageFlash == null) return;
            // 用缓存句柄停旧协程；字符串 StopCoroutine 对方法引用启动的协程无效
            if (_flashCo != null) StopCoroutine(_flashCo);
            _flashCo = StartCoroutine(IEScreenDamage());
        }

        private IEnumerator IEScreenDamage()
        {
            float t = 0f;
            Color baseC = screenDamageFlash.color;
            baseC.a = 0.55f;
            screenDamageFlash.color = baseC;
            while (t < screenDamageFlashDuration)
            {
                t += Time.unscaledDeltaTime;
                float k = 1f - Mathf.Clamp01(t / screenDamageFlashDuration);
                baseC.a = 0.55f * k;
                screenDamageFlash.color = baseC;
                yield return null;
            }
            baseC.a = 0f;
            screenDamageFlash.color = baseC;
        }

        private IEnumerator ScorePopRoutine(Transform target = null)
        {
            Transform t = target != null ? target : (textScore != null ? textScore.transform : null);
            if (t == null) yield break;

            Vector3 baseScale = (t == textScore?.transform) ? _scoreBaseScale : t.localScale;
            Vector3 peakScale = baseScale * scorePopScale;

            float el = 0f;
            float half = scorePopDuration * 0.5f;
            while (el < half)
            {
                el += Time.unscaledDeltaTime;
                t.localScale = Vector3.Lerp(baseScale, peakScale, el / half);
                yield return null;
            }
            el = 0f;
            while (el < half)
            {
                el += Time.unscaledDeltaTime;
                t.localScale = Vector3.Lerp(peakScale, baseScale, el / half);
                yield return null;
            }
            t.localScale = baseScale;
        }

        // ===== 结算 =====

        /// <summary>旧 API 保留（字符串结果），内部转调新 API</summary>
        public void ShowResult(string result)
        {
            ShowResult(result.Contains("Success"), 0);
        }

        public void ShowResult(bool won, int maxCombo)
        {
            if (endUI != null) endUI.SetActive(true);
            if (victoryPanel != null) victoryPanel.SetActive(won);
            if (defeatPanel != null) defeatPanel.SetActive(!won);

            if (textResult != null)
                textResult.text = won ? "环保小卫士！" : "垃圾没分好...";

            if (textFinalScore != null) textFinalScore.text = $"Score: {score}";
            if (textFinalCombo != null) textFinalCombo.text = $"Max Combo: {maxCombo}";
            if (textGrade != null) textGrade.text = CalcGrade(won, score, maxCombo);
        }

        private string CalcGrade(bool won, int s, int combo)
        {
            if (!won) return "Grade: C";
            if (s >= 40 || combo >= 15) return "Grade: S";
            if (s >= 30 || combo >= 10) return "Grade: A";
            return "Grade: B";
        }

        // ===== 倒计时协程 =====

        private IEnumerator IECountDown()
        {
            timer = TimerCount;
            while (timer > 0)
            {
                if (textTimer != null)
                {
                    textTimer.text = "Time:" + timer;
                    textTimer.color = (timer <= timerWarningThreshold) ? timerWarningColor : timerNormalColor;
                }

                // 最后 10 秒每秒 tick
                if (timer <= timerWarningThreshold && AudioManager.Instance != null)
                    AudioManager.Instance.PlayTick();

                yield return new WaitForSeconds(1f);
                timer--;
            }

            if (textTimer != null) textTimer.text = "Time:0";
            OnTimerEnd?.Invoke();
        }
    }
}
