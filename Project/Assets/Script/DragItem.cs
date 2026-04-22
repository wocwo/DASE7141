using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public event System.Action<string> OnDrop;
    [Header("跟随的图标")]
    public Image dragIcon;

    [Header("目标投放区域 (拖拽时显示的物体)")]
    public GameObject dropItemArea;

    private Canvas canvas;
    private Sprite sp_icon;
    void Awake()
    {
        sp_icon = GetComponent<Image>().sprite;
        canvas = GetComponentInParent<Canvas>();
        // 初始状态：隐藏图标和目标区域
        dragIcon.gameObject.SetActive(false);
        if (dropItemArea != null) dropItemArea.SetActive(false);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // 1. 显示跟随图标和目标落点
        dragIcon.gameObject.SetActive(true);
        dragIcon.sprite = sp_icon;
        if (dropItemArea != null)
            dropItemArea.SetActive(true);

        // 防止图标遮挡射线，导致 OnDrop 无法触发
        dragIcon.raycastTarget = false;

        UpdateIconPosition(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        // 2. 图标跟随鼠标位置
        UpdateIconPosition(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // 3. 隐藏图标和目标区域
        dragIcon.gameObject.SetActive(false);
        if (dropItemArea != null)
            dropItemArea.SetActive(false);

        // 恢复射线检测
        dragIcon.raycastTarget = true;

        // 这里可以根据 eventData.pointerEnter 判断是否落在了目标上
        if (eventData.pointerEnter != null && eventData.pointerEnter.name == dropItemArea.name)
        {
            OnDrop?.Invoke(this.gameObject.name);
        }
    }

    private void UpdateIconPosition(PointerEventData eventData)
    {
        // 将屏幕坐标转换为 UI 局部坐标
        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            eventData.position,
            canvas.worldCamera,
            out localPos
        );
        dragIcon.rectTransform.anchoredPosition = localPos;
    }
}