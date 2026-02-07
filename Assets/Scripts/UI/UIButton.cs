using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIButton : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler
{
    Vector3 normalScale;
    Image image;
    bool disabled;

    void Awake()
    {
        normalScale = transform.localScale;
        image = GetComponent<Image>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (disabled) return;
        transform.localScale = normalScale * 1.1f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (disabled) return;
        transform.localScale = normalScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (disabled) return;
        transform.localScale = normalScale * 0.95f;
    }

    public void SetDisabled(bool value)
    {
        disabled = value;
        image.color = value ? new Color(1,1,1,0.4f) : Color.white;
    }
}
