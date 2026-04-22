using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace WasteSort
{
    /// <summary>
    /// 底部可拖拽的垃圾图标。拖到中央投放区后触发 OnDrop(gameObject.name)
    /// 让 PlayingManager 实例化对应 prefab。
    /// 几乎与旧版一致，仅加命名空间 + 微调容错。
    /// </summary>
    public class DragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public event System.Action<string> OnDrop;

        [Header("跟随的图标")]
        public Image dragIcon;

        [Header("目标投放区域 (拖拽时显示的物体)")]
        public GameObject dropItemArea;

        private Canvas canvas;
        private Sprite sp_icon;

        private void Awake()
        {
            var selfImg = GetComponent<Image>();
            if (selfImg != null) sp_icon = selfImg.sprite;
            canvas = GetComponentInParent<Canvas>();

            if (dragIcon != null) dragIcon.gameObject.SetActive(false);
            if (dropItemArea != null) dropItemArea.SetActive(false);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (dragIcon != null)
            {
                dragIcon.gameObject.SetActive(true);
                dragIcon.sprite = sp_icon;
                dragIcon.raycastTarget = false;
            }
            if (dropItemArea != null) dropItemArea.SetActive(true);

            UpdateIconPosition(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            UpdateIconPosition(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (dragIcon != null)
            {
                dragIcon.gameObject.SetActive(false);
                dragIcon.raycastTarget = true;
            }
            if (dropItemArea != null) dropItemArea.SetActive(false);

            if (eventData.pointerEnter != null
                && dropItemArea != null
                && eventData.pointerEnter.name == dropItemArea.name)
            {
                OnDrop?.Invoke(this.gameObject.name);
            }
        }

        private void UpdateIconPosition(PointerEventData eventData)
        {
            if (dragIcon == null || canvas == null) return;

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
}
