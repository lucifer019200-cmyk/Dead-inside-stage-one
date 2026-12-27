using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    DeadInsideGame game;
    RectTransform rect;

    public void Init(DeadInsideGame g){game=g;}
    void Awake(){rect=GetComponent<RectTransform>();}

    public void OnPointerDown(PointerEventData eventData){OnDrag(eventData);}
    public void OnDrag(PointerEventData eventData)
    {
        if(game&&game.LayoutEditMode)return;
        Vector2 local;
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,eventData.position,eventData.pressEventCamera,out local))
        {
            local/=rect.sizeDelta*.5f;
            if(local.magnitude>1)local.Normalize();
            game?.SetJoystick(local);
        }
    }
    public void OnPointerUp(PointerEventData eventData){game?.SetJoystick(Vector2.zero);}
}
