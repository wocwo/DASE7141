using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;
/// <summary>
/// 拖拽力
/// </summary>
public class DragForce : MonoBehaviour, IInitializePotentialDragHandler, IDragHandler, IEndDragHandler
{

    public event System.Action<float> OnForceChange;
    public event System.Action OnForceDragEnd;
    public float Force
    {
        get
        {
            return scrollbar.size;
        }
    }

    public Scrollbar scrollbar;
    public TextMeshProUGUI textForce;
    public float factor; //力系数
    float beginY;

    //public void OnBeginDrag(PointerEventData eventData)
    //{
    //    beginY = eventData.position.y;
    //}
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
        scrollbar.size = size;
        textForce.text = $"power: {size.ToString("P1")}";
        OnForceChange?.Invoke(size);
    }

    public void SetNewForceState()
    {
        float size = 0;
        scrollbar.size = size;
        textForce.text = $"power: {size.ToString("P1")}";
    }
}
