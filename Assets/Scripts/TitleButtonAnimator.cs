using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class TitleButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public Image buttonBackground;
    public TMP_Text buttonText;
    public Color normalBgColor = new Color(0.10f, 0.12f, 0.16f, 0.85f);
    public Color hoverBgColor = new Color(0.95f, 0.48f, 0.15f, 0.95f);
    public Color normalTextColor = new Color(0.95f, 0.95f, 0.95f, 1f);
    public Color hoverTextColor = new Color(1f, 1f, 1f, 1f);

    public float hoverScale = 1.07f;
    public float pressScale = 0.96f;
    public float animSpeed = 12f;

    Vector3 targetScale = Vector3.one;
    Color targetBgColor;
    Color targetTextColor;

    void Awake()
    {
        if (buttonBackground == null) buttonBackground = GetComponent<Image>();
        if (buttonText == null) buttonText = GetComponentInChildren<TMP_Text>();
        targetBgColor = normalBgColor;
        targetTextColor = normalTextColor;

        if (buttonBackground != null) buttonBackground.color = normalBgColor;
        if (buttonText != null) buttonText.color = normalTextColor;
    }

    void OnEnable()
    {
        transform.localScale = Vector3.one;
        targetScale = Vector3.one;
        targetBgColor = normalBgColor;
        targetTextColor = normalTextColor;

        if (buttonBackground != null) buttonBackground.color = normalBgColor;
        if (buttonText != null) buttonText.color = normalTextColor;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * animSpeed);

        if (buttonBackground != null)
        {
            buttonBackground.color = Color.Lerp(buttonBackground.color, targetBgColor, Time.unscaledDeltaTime * animSpeed);
        }

        if (buttonText != null)
        {
            buttonText.color = Color.Lerp(buttonText.color, targetTextColor, Time.unscaledDeltaTime * animSpeed);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = Vector3.one * hoverScale;
        targetBgColor = hoverBgColor;
        targetTextColor = hoverTextColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = Vector3.one;
        targetBgColor = normalBgColor;
        targetTextColor = normalTextColor;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = Vector3.one * pressScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = Vector3.one * hoverScale;
    }
}