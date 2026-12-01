using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonEvents : MonoBehaviour, 
    IPointerEnterHandler, IPointerExitHandler, 
    IPointerDownHandler, IPointerUpHandler, 
    ISelectHandler, IDeselectHandler
{
    public UnityEvent onHoverEnter;
    public UnityEvent onHoverExit;

    public UnityEvent onPressDown;
    public UnityEvent onPressUp;

    public UnityEvent onSelected;
    public UnityEvent onDeselected;

    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!_button.interactable) return;
        onHoverEnter?.Invoke();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!_button.interactable) return;
        onHoverExit?.Invoke();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!_button.interactable) return;
        onPressDown?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!_button.interactable) return;
        onPressUp?.Invoke();
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (!_button.interactable) return;
        Debug.Log("Selected " + name);
        onSelected?.Invoke();
    }

    public void OnDeselect(BaseEventData eventData)
    {
        if (!_button.interactable) return;
        onDeselected?.Invoke();
    }
}
