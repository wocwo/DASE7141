using UnityEngine;

namespace WasteSort
{
    /// <summary>
    /// 游戏主控。相比旧版的改动：
    /// 1. 分类判定：读取 GarbageItem.category 和 GarbageBin.acceptCategory 做匹配。
    /// 2. 正确：加分（含连击倍率）、连击+1、绿色飘字、绿色桶闪、相机轻微抖屏、正确音效。
    /// 3. 错误：扣 5 秒、连击清零、红色飘字、红色桶闪、相机大力抖屏、错误音效。
    /// 4. 地板（Miss）：连击清零、黄字 Miss、无惩罚（保留 PRD 里"没中不扣分"的设计）。
    /// 5. 结算：根据 score 判定 Success/Failure，并触发不同 BGM。
    /// </summary>
    public class PlayingManager : MonoBehaviour
    {
        const string Tag_garbagebucket = "garbagebucket";
        const string Tag_ground = "ground";

        [Header("力强度缩放")]
        public float forcefactor = 1f;

        [Header("力方向")]
        public Vector3 forceDir = new Vector3(0f, 0.5f, 1f);

        [Header("UI")]
        public UIManager UIMgr;

        [Header("目标分数")]
        public int TargetScore = 15;

        [Header("分类错误时扣除秒数")]
        public int wrongPenaltySeconds = 5;

        [Header("连击倍率：每 N 连击 +1 倍（最高封顶）")]
        public int comboStep = 3;
        public int maxMultiplier = 4;

        [Header("打击感 - 正确")]
        public float shakeAmpCorrect = 0.06f;
        public float shakeDurCorrect = 0.1f;
        [Header("打击感 - 错误")]
        public float shakeAmpWrong = 0.18f;
        public float shakeDurWrong = 0.25f;

        [Header("拖拽力控制")]
        public DragForce dragForce;

        [Header("底部选择的垃圾图标（点哪个就扔哪种）")]
        public DragItem[] dragItems;

        [Header("所有可被实例化的垃圾 Prefab（必须带 GarbageItem 组件）")]
        public GameObject[] prefabGos;

        [Header("打击飘字生成器（可选）")]
        public ScorePopupSpawner popupSpawner;

        [Header("Miss 掉地板后的自动销毁延迟（秒）")]
        public float missAutoDestroyDelay = 2.0f;

        private Vector3 baseGoPos;
        private Rigidbody currentGoRb;
        private GarbageItem currentGarbage;
        private int comboCount;
        private int maxCombo;

        private void Awake()
        {
            if (dragItems != null)
            {
                foreach (var item in dragItems)
                    if (item != null) item.OnDrop += OnDropItem;
            }
            if (dragForce != null)
            {
                dragForce.OnForceChange += OnForceChange;
                dragForce.OnForceDragEnd += OnForceDragEnd;
            }
            if (UIMgr != null) UIMgr.OnTimerEnd += OnTimerEnd;
        }

        private void Start()
        {
            // 开局切换 BGM
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayBgm(AudioManager.Instance.bgmGameplay);

            if (UIMgr != null)
            {
                UIMgr.StartCountDown();
                UIMgr.UpdateCombo(0);
            }
        }

        private void OnDestroy()
        {
            if (dragItems != null)
            {
                foreach (var item in dragItems)
                    if (item != null) item.OnDrop -= OnDropItem;
            }
            if (dragForce != null)
            {
                dragForce.OnForceChange -= OnForceChange;
                dragForce.OnForceDragEnd -= OnForceDragEnd;
            }
            if (UIMgr != null) UIMgr.OnTimerEnd -= OnTimerEnd;
        }

        /// <summary>当玩家从底栏选了一种垃圾：生成 3D 垃圾到场景</summary>
        private void OnDropItem(string itemName)
        {
            if (currentGoRb != null)
                Destroy(currentGoRb.gameObject);

            if (prefabGos == null) return;
            foreach (GameObject go in prefabGos)
            {
                if (go == null || go.name != itemName) continue;

                GameObject inst = Instantiate(go);
                currentGoRb = inst.GetComponent<Rigidbody>();
                if (currentGoRb == null)
                {
                    Debug.LogError($"[WasteSort] Prefab {go.name} 缺少 Rigidbody 组件", inst);
                    Destroy(inst);
                    return;
                }
                currentGoRb.isKinematic = true;
                currentGarbage = inst.GetComponent<GarbageItem>();

                var listener = inst.GetComponent<GarbageTriggerListener>();
                if (listener != null)
                    listener.OnTriggerEnterEvent += OnGarbageTriggerEnter;
                else
                    Debug.LogWarning($"[WasteSort] Prefab {go.name} 缺少 GarbageTriggerListener，命中将不会被监听", inst);

                if (dragForce != null)
                {
                    dragForce.gameObject.SetActive(true);
                    dragForce.SetNewForceState();
                }
                baseGoPos = currentGoRb.transform.position;
                break;
            }
        }

        /// <summary>蓄力条改变时，让垃圾的位置根据力度上下拉伸（视觉预告）</summary>
        private void OnForceChange(float size)
        {
            if (currentGoRb != null)
            {
                currentGoRb.transform.position = baseGoPos + (-currentGoRb.transform.up * size);
            }
        }

        /// <summary>松开蓄力条：按 dragForce.Force 投射垃圾</summary>
        private void OnForceDragEnd()
        {
            if (currentGoRb == null) return;
            // 给 0 力一个兜底最小值，否则解冻后物体悬空永远不触发 Miss
            float force = Mathf.Max(0.1f, dragForce.Force);
            currentGoRb.isKinematic = false;
            currentGoRb.AddForce(forceDir * force * forcefactor, ForceMode.Impulse);
            currentGoRb = null;
            if (dragForce != null) dragForce.gameObject.SetActive(false);
        }

        /// <summary>垃圾撞到某个东西：判定结果</summary>
        private void OnGarbageTriggerEnter(GameObject garbage, GameObject triggerGo)
        {
            GarbageItem item = garbage.GetComponent<GarbageItem>();

            // 撞到垃圾桶
            if (triggerGo.CompareTag(Tag_garbagebucket))
            {
                GarbageBin bin = triggerGo.GetComponent<GarbageBin>();

                // 没挂 GarbageBin 或没挂 GarbageItem → 兼容旧行为：视为正确
                bool matched = (item == null || bin == null) || (item.category == bin.acceptCategory);

                if (matched)
                    OnCorrectSort(garbage, bin);
                else
                    OnWrongSort(garbage, bin, item);
            }
            // 撞到地板 → Miss
            else if (triggerGo.CompareTag(Tag_ground))
            {
                OnMiss(garbage);
            }
        }

        // ========================== 反馈分支 ==========================

        private void OnCorrectSort(GameObject garbage, GarbageBin bin)
        {
            comboCount++;
            if (comboCount > maxCombo) maxCombo = comboCount;

            int multiplier = Mathf.Clamp(1 + (comboCount - 1) / Mathf.Max(1, comboStep), 1, maxMultiplier);
            int gained = multiplier;

            if (UIMgr != null)
            {
                UIMgr.AddScore(gained);
                UIMgr.UpdateCombo(comboCount);
            }

            // 视觉
            if (bin != null) bin.PlayCorrectFlash();
            if (CameraShake.Instance != null)
                CameraShake.Instance.Shake(shakeAmpCorrect, shakeDurCorrect);
            if (popupSpawner != null)
                popupSpawner.SpawnCorrect(gained, comboCount);

            // 音效
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayHitCorrect(comboCount);

            Destroy(garbage);
        }

        private void OnWrongSort(GameObject garbage, GarbageBin bin, GarbageItem item)
        {
            comboCount = 0;
            if (UIMgr != null)
            {
                UIMgr.UpdateCombo(0);
                UIMgr.SubtractTime(wrongPenaltySeconds);
                UIMgr.FlashScreenDamage();
            }

            if (bin != null) bin.PlayWrongFlash();
            if (CameraShake.Instance != null)
                CameraShake.Instance.Shake(shakeAmpWrong, shakeDurWrong);
            if (popupSpawner != null)
                popupSpawner.SpawnWrong(wrongPenaltySeconds);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayHitWrong();

            Destroy(garbage);
        }

        private void OnMiss(GameObject garbage)
        {
            if (comboCount > 0 && UIMgr != null)
                UIMgr.UpdateCombo(0);
            comboCount = 0;

            if (popupSpawner != null)
                popupSpawner.SpawnMiss();
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayMiss();

            // 让砸地板的垃圾短暂停留后自毁，避免场景中无主物体堆积
            if (garbage != null)
                Destroy(garbage, missAutoDestroyDelay);
        }

        // ========================== 结算 ==========================

        private void OnTimerEnd()
        {
            if (dragForce != null) dragForce.gameObject.SetActive(false);
            if (currentGoRb != null)
                Destroy(currentGoRb.gameObject);

            bool won = (UIMgr != null) && (UIMgr.Score >= TargetScore);
            if (UIMgr != null) UIMgr.ShowResult(won, maxCombo);

            if (AudioManager.Instance != null)
            {
                if (won)
                {
                    AudioManager.Instance.PlayBgm(AudioManager.Instance.bgmVictory);
                    AudioManager.Instance.PlayWin();
                }
                else
                {
                    AudioManager.Instance.PlayBgm(AudioManager.Instance.bgmDefeat);
                    AudioManager.Instance.PlayLose();
                }
            }
        }
    }
}
