using UnityEngine;
using Cinemachine;
using UnityEngine.EventSystems;

public class MobileCameraControl : MonoBehaviour
{
    public CinemachineFreeLook freeLook;
    
    [Header("Sensitivity Settings")]
    public float sensitivityX = 10f;
    public float sensitivityY = 0.5f; // Y is 0 to 1, so sensitivity should be lower

    private int activeTouchId = -1;

    void Update()
    {
        bool isCameraRotating = false;

        foreach (var touch in Input.touches)
        {
            // 1. Filter UI touches
            if (touch.phase == TouchPhase.Began && activeTouchId == -1)
            {
                if (EventSystem.current != null && !EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                {
                    activeTouchId = touch.fingerId;
                }
            }

            if (touch.fingerId == activeTouchId)
            {
                isCameraRotating = true;

                if (touch.phase == TouchPhase.Moved)
                {
                    // Disable recenter while manually rotating
                    freeLook.m_RecenterToTargetHeading.m_enabled = false;
                    freeLook.m_YAxisRecentering.m_enabled = false; // Disable Y recentering too

                    // Horizontal Movement (X-Axis)
                    freeLook.m_XAxis.Value += touch.deltaPosition.x * sensitivityX * Time.deltaTime;

                    // Vertical Movement (Y-Axis)
                    // We subtract because swiping up usually means looking up
                    float yInput = touch.deltaPosition.y * sensitivityY * Time.deltaTime;
                    freeLook.m_YAxis.Value = Mathf.Clamp01(freeLook.m_YAxis.Value - yInput);
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    activeTouchId = -1;
                }
            }
        }

        // 2. Recenter both Axes when no rotation touch is active
        if (!isCameraRotating)
        {
            // Reset axis input values to prevent drifting
            freeLook.m_XAxis.m_InputAxisValue = 0;
            freeLook.m_YAxis.m_InputAxisValue = 0;

            // Recenter X (Horizontal)
            freeLook.m_RecenterToTargetHeading.m_enabled = true;
            freeLook.m_RecenterToTargetHeading.RecenterNow();

            // Recenter Y (Vertical - returns to the 'Middle Rig' usually 0.5)
            freeLook.m_YAxisRecentering.m_enabled = true;
            freeLook.m_YAxisRecentering.RecenterNow();
        }
    }
}
