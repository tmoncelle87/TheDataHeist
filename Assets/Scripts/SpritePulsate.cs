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
        //Saves the sprites original size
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
                Time.deltaTime * 8f
            );
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }

    void OnDisable()
    {
        isHovered = false;
        transform.localScale = originalScale;
    }

    public void PulsateObject()
    {
        float scale =
            1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;

        transform.localScale = originalScale * scale;
    }
}