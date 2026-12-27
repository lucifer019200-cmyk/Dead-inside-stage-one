using UnityEngine;
using UnityEngine.EventSystems;

public class PowerChargeButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    DeadInsideGame game;
    float pressedAt;
    bool pressed;

    public void Init(DeadInsideGame owner) { game = owner; }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (game && game.LayoutEditMode) return;
        pressedAt = Time.unscaledTime;
        pressed = true;
    }

    public void OnPointerUp(PointerEventData eventData) { Release(); }
    public void OnPointerExit(PointerEventData eventData) { Release(); }

    void Release()
    {
        if (!pressed || !game || game.LayoutEditMode) return;
        pressed = false;
        game.PowerAttackCharged(Time.unscaledTime - pressedAt);
    }
}
