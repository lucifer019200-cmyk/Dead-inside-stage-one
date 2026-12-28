using UnityEngine;

namespace DeadInside
{
    /// <summary>Bridge between UI joystick/buttons and the gameplay controller.</summary>
    public class MobileInput : MonoBehaviour
    {
        public static MobileInput Instance { get; private set; }

        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void SetMove(Vector2 value) => Move = Vector2.ClampMagnitude(value, 1f);
        public void SetLook(Vector2 value) => Look = Vector2.ClampMagnitude(value, 1f);
        public void ClearMove() => Move = Vector2.zero;
        public void ClearLook() => Look = Vector2.zero;
    }
}
