using UnityEngine;
using UnityEngine.EventSystems;

public class MobileControlButton : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler
{
    public enum ControlType
    {
        Accelerate,
        Brake,
        Left,
        Right
    }

    public ControlType control;

    public static bool Accelerate;
    public static bool Brake;
    public static bool Left;
    public static bool Right;

    public void OnPointerDown(PointerEventData eventData)
    {
        SetState(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        SetState(false);
    }

    void SetState(bool value)
    {
        Debug.Log(control);
        switch (control)
        {
            case ControlType.Accelerate: Accelerate = value; break;
            case ControlType.Brake: Brake = value; break;
            case ControlType.Left: Left = value; break;
            case ControlType.Right: Right = value; break;
        }
    }
}
