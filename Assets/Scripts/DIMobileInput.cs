using UnityEngine;

public class DIMobileInput : MonoBehaviour
{
    public static Vector2 Move, Look;
    public static bool AttackPressed, PowerPressed, SpecialPressed, DodgePressed, PotionPressed, InteractPressed, ShieldHeld, ShieldToggle;

    int moveFinger = -1, lookFinger = -1;
    Vector2 origin, lastLookPosition, lastMouseLookPosition;
    bool mouseMove;

    public static void ResetAll()
    {
        Move = Vector2.zero;
        Look = Vector2.zero;
        AttackPressed = PowerPressed = SpecialPressed = DodgePressed = PotionPressed = InteractPressed = false;
        ShieldHeld = false;
        ShieldToggle = false;
        var inputs = FindObjectsOfType<DIMobileInput>();
        foreach (var input in inputs)
        {
            input.moveFinger = -1;
            input.lookFinger = -1;
            input.origin = Vector2.zero;
            input.lastLookPosition = Vector2.zero;
            input.lastMouseLookPosition = Vector2.zero;
            input.mouseMove = false;
        }
    }

    void OnApplicationPause(bool paused) { if (paused) ResetAll(); }
    void OnApplicationFocus(bool focused) { if (!focused) ResetAll(); }

    void Update()
    {
        Move = Vector2.zero;
        Look = Vector2.zero;
        AttackPressed = PowerPressed = SpecialPressed = DodgePressed = PotionPressed = InteractPressed = false;
        ShieldHeld = ShieldToggle;
        mouseMove = false;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);

            // Left half: movement stick. Right-center: camera orbit.
            if (t.phase == TouchPhase.Began)
            {
                // Ignore the lower-left HUD buttons so tapping them never moves Castiel.
                bool lowerLeftHudTouch = t.position.x <= Mathf.Min(165f, Screen.width * .28f + 12f) && t.position.y <= 210f;
                if (!lowerLeftHudTouch && t.position.x < Screen.width * .48f && moveFinger == -1)
                {
                    moveFinger = t.fingerId;
                    origin = t.position;
                }
                else if (t.position.x >= Screen.width * .50f &&
                         t.position.x < Screen.width * .70f &&
                         t.position.y > Screen.height * (Screen.width < 600 ? .32f : .18f) &&
                         t.position.y < Screen.height * .82f &&
                         lookFinger == -1)
                {
                    lookFinger = t.fingerId;
                    lastLookPosition = t.position;
                }
            }

            if (t.fingerId == moveFinger)
            {
                Move = Vector2.ClampMagnitude((t.position - origin) / 85f, 1f);
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    moveFinger = -1;
                    Move = Vector2.zero;
                }
            }

            if (t.fingerId == lookFinger)
            {
                if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                {
                    Look += t.position - lastLookPosition;
                    lastLookPosition = t.position;
                }
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                    lookFinger = -1;
            }
        }

        if (Input.touchCount == 0)
        {
            if (moveFinger != -1) moveFinger = -1;
            if (lookFinger != -1) lookFinger = -1;
        }

        if (Input.GetMouseButtonDown(1)) lastMouseLookPosition = Input.mousePosition;
        if (Input.GetMouseButton(1))
        {
            Look = (Vector2)Input.mousePosition - lastMouseLookPosition;
            lastMouseLookPosition = Input.mousePosition;
        }

        if (Input.GetMouseButton(0) && Input.mousePosition.x < Screen.width * .48f)
        {
            mouseMove = true;
            if (origin == Vector2.zero)
                origin = Input.mousePosition;
            Move = Vector2.ClampMagnitude(((Vector2)Input.mousePosition - origin) / 85f, 1f);
        }
        else if (Input.touchCount == 0)
        {
            origin = Vector2.zero;
        }
    }

    void OnGUI()
    {
        // A simple visible touch-stick guide; it does not allocate textures every frame.
        if (moveFinger == -1 && !mouseMove)
            return;

        float radius = 48f;
        float x = origin.x - radius;
        float y = Screen.height - origin.y - radius;
        Color previous = GUI.color;
        GUI.color = new Color(.8f, .85f, .95f, .28f);
        GUI.Box(new Rect(x, y, radius * 2f, radius * 2f), "");
        Vector2 knob = origin + Move * 34f;
        GUI.color = new Color(.9f, .92f, 1f, .65f);
        GUI.Box(new Rect(knob.x - 17f, Screen.height - knob.y - 17f, 34f, 34f), "");
        GUI.color = previous;
    }
}
