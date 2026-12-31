using UnityEngine;
using UnityEngine.EventSystems;

// GF starts updating on drag; also sample a stationary press and reset on dialog hide.
public sealed class JoystickInputBridge : MonoBehaviour, IPointerDownHandler
{
    static GF.Joystick active;
    GF.Joystick stick;
    public static Vector2 Direction => active && active.isActiveAndEnabled ? active.Direction : Vector2.zero;
    void OnEnable() => active = stick;
    void Awake() => stick = GetComponent<GF.Joystick>();
    public void OnPointerDown(PointerEventData data) => stick.OnDrag(data);
    void OnDisable()
    {
        if (active == stick) active = null;
        if (stick) stick.OnPointerUp(null);
    }
}
