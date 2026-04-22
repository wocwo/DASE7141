using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace WasteSort
{
    /// <summary>
    /// 蓄力条。玩家在屏幕上"向下拖"决定力度（0-1），松开后触发 OnForceDragEnd。
    /// 与旧版基本相同，加命名空间 + 轻度清理。
    /// </summary>
    public class DragForce : MonoBehaviour,
        IInitializePotentialDragHandler, IDragHandler, IEndDragHandler
    {
        public event System.Action<float> OnForceChange;
        public event System.Action OnForceDragEnd;

        public float Force => scrollbar != null ? scrollbar.size : 0f;

        public Scrollbar scrollbar;
        public TextMeshProUGUI textForce;
        public float factor = 0.005f;

        private float beginY;

        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            beginY = eventData.position.y;
        }

        public void OnDrag(PointerEventData eventData)
        {
            SetScrollSize((beginY - eventData.position.y) * factor);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            OnForceDragEnd?.Invoke();
        }

        private void SetScrollSize(float size)
        {
            size = Mathf.Clamp(size, 0, 1);
            if (scrollbar != null) scrollbar.size = size;
            if (textForce != null) textForce.text = $"power: {size.ToString("P1")}";
            OnForceChange?.Invoke(size);
        }

        public void SetNewForceState()
        {
            if (scrollbar != null) scrollbar.size = 0f;
            if (textForce != null) textForce.text = "power: 0.0%";
        }
    }
}
