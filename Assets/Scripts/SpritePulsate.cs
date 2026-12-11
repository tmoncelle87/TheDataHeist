using UnityEngine;
using UnityEngine.EventSystems;

public class SpritePulsate : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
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

    //Checks if the mouse is hovering over the sprite
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    //Checks if the mouse stops hovering over the sprite
    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }

    //Resets the hover status and returns the sprite to it's original size
    void OnDisable()
    {
        isHovered = false;
        transform.localScale = originalScale;
    }

    //Oscillates between -1 and 1, speed depends on pulse speed. Pulse amount determines how much the object shrinks and grows
    public void PulsateObject()
    {
        float scale =
            1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount;

        transform.localScale = originalScale * scale;
    }
}