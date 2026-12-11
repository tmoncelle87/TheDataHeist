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
        originalScale = transform.localScale;
    }

    void Update()
    {
        //Scales the button up and down very slowly if hovering over a button
        //Otherwise the button will shrink down slowly to its original size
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

    //Checks if the mouse is hovering over the button
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    //Checks if the mouse stops hovering over the button
    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }

    //Oscillates between -1 and 1, speed depends on pulse speed.
    //Pulse amount determines how much the button shrinks and grows
    public void PulsateObject() 
    {
        float scale = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount;
        transform.localScale = originalScale * scale;
    }

}