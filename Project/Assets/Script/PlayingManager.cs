using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class PlayingManager : MonoBehaviour
{
    const string Tag_garbagebucket = "garbagebucket";
    const string Tag_ground = "ground";


    [Header("力强度缩放")]
    public float forcefactor;
    [Header("力方向")]
    public Vector3 forceDir;
    [Header("UI")]
    public UIManager UIMgr;
    [Header("目标分数")]
    public int TargetScore = 15;


    public DragForce dragForce;
    public DragItem[] dragItems;
    public GameObject[] prefabGos;


    private Vector3 baseGoPos;
    private Rigidbody currentGoRb;
    private int hitCount;
    private int maxHitCount;
    private void Awake()
    {
        // 监听每个物体的 Drop 事件
        foreach (var item in dragItems)
            item.OnDrop += OnDropItem;
        dragForce.OnForceChange += OnForceChange;
        dragForce.OnForceDragEnd += OnForceDragEnd;
        UIMgr.OnTimerEnd += OnTimerEnd;
    }
    private void Start()
    {
        UIMgr.StartCountDown();
    }
    private void OnDestroy()
    {
        foreach (var item in dragItems)
            item.OnDrop -= OnDropItem;
        dragForce.OnForceChange -= OnForceChange;
        dragForce.OnForceDragEnd -= OnForceDragEnd;
        UIMgr.OnTimerEnd -= OnTimerEnd;
    }

    /// <summary>
    /// 当垃圾拖到屏幕中间
    /// </summary>
    /// <param name="itemName"></param>
    private void OnDropItem(string itemName)
    {
        if (currentGoRb != null)
            Destroy(currentGoRb.gameObject);
        foreach (GameObject go in prefabGos)
        {
            if (go.name == itemName)
            {
                // 实例化
                currentGoRb = Instantiate(go).GetComponent<Rigidbody>();
                currentGoRb.isKinematic = true;
                currentGoRb.GetComponent<GarbageTriggerListener>().OnTriggerEnterEvent += OnGarbageTriggerEnter;
                dragForce.gameObject.SetActive(true);
                dragForce.SetNewForceState();
                baseGoPos = currentGoRb.transform.position;
                break;
            }
        }
    }
    /// <summary>
    /// 当力大小改变
    /// </summary>
    /// <param name="size"></param>
    private void OnForceChange(float size)
    {
        if (currentGoRb != null)
        {
            currentGoRb.transform.position = baseGoPos + (-currentGoRb.transform.up * size);
        }
    }
    /// <summary>
    /// 力拖拽结束
    /// </summary>
    private void OnForceDragEnd()
    {
        currentGoRb.isKinematic = false;
        currentGoRb.AddForce(forceDir * dragForce.Force * forcefactor, ForceMode.Impulse);
        currentGoRb = null;
        dragForce.gameObject.SetActive(false);
    }
    /// <summary>
    /// 当垃圾触发监听
    /// </summary>
    private void OnGarbageTriggerEnter(GameObject garbage, GameObject triggerGo)
    {
        //如果触发的是垃圾桶标签
        if (triggerGo.CompareTag(Tag_garbagebucket))
        {
            UIMgr.AddScore();
            Destroy(garbage);
            hitCount++;
            if (hitCount >= maxHitCount)
            {
                maxHitCount = hitCount;
                UIMgr.UpdateHits(hitCount);
            }
        }
        //如果触发的是地板标签
        else if (triggerGo.CompareTag(Tag_ground))
        {
            hitCount = 0;
        }
    }

    /// <summary>
    /// 倒计时结束
    /// </summary>
    private void OnTimerEnd()
    {
        dragForce.gameObject.SetActive(false);
        if (currentGoRb != null)
            Destroy(currentGoRb.gameObject);
        if (UIMgr.Score >= TargetScore)
        {
            UIMgr.ShowResult("Game Success");
        }
        else
            UIMgr.ShowResult("Game Over");
    }
}
