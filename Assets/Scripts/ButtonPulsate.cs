using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonPulsate : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float pulseSpeed = 4f;
    public float pulseAmount = 0.05f;
    public bool alwaysPulsate = false;
    private Vector3 originalScale;
    private bool isHovered;

    void Awake()
    {
        //Saves the buttons original size
        originalScale = transform.localScale;
    }

    void Update()
    {
        //Scales the button up and down very slowly if hovering over a button if not the button will shrink down slowly to its original size if needed
        if (alwaysPulsate || isHovered)
        {
            PulsateObject();
        }
        else
        {
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                originalScale,
                Time.unscaledDeltaTime * 8f
            );
        }

   
    }
    void OnDisable()
    {
        isHovered = false;
        transform.localScale = originalScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }

    public void PulsateObject() 
    {
        float scale = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount;
        transform.localScale = originalScale * scale;
    }

}