using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableHudControl : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    DeadInsideGame game;
    RectTransform rect;
    RectTransform parentRect;
    string key;

    public void Init(DeadInsideGame owner)
    {
        game=owner;
        rect=GetComponent<RectTransform>();
        parentRect=rect.parent as RectTransform;
        key="DI_HUD_"+gameObject.name;
        string savedX=key+"_X",savedY=key+"_Y";
        if(PlayerPrefs.HasKey(savedX)&&PlayerPrefs.HasKey(savedY))
            rect.anchoredPosition=new Vector2(PlayerPrefs.GetFloat(savedX),PlayerPrefs.GetFloat(savedY));
    }

    public void OnBeginDrag(PointerEventData eventData) { }

    public void OnDrag(PointerEventData eventData)
    {
        if(!game||!game.LayoutEditMode)return;
        Vector2 local;
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect,eventData.position,eventData.pressEventCamera,out local))
        {
            Vector2 anchor=(rect.anchorMin+rect.anchorMax)*.5f;
            Vector2 anchorOffset=Vector2.Scale(parentRect.rect.size,anchor-parentRect.pivot);
            rect.anchoredPosition=local-anchorOffset;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if(!game||!game.LayoutEditMode)return;
        PlayerPrefs.SetFloat(key+"_X",rect.anchoredPosition.x);
        PlayerPrefs.SetFloat(key+"_Y",rect.anchoredPosition.y);
        PlayerPrefs.Save();
    }
}
