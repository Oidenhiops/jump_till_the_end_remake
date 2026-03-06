using UnityEngine;
using UnityEngine.EventSystems;

public class IdleButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Animator animator;

    public void OnPointerEnter(PointerEventData eventData)
    {
        animator.speed = 0;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        animator.speed = 1;
    }
}
