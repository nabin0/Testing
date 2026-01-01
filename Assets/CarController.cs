using Cinemachine;
using UnityEngine;

public class CarController : MonoBehaviour
{
    public float currentSpeed = 10f;
    public float turnSpeed = 70f;

    public float topSpeed = 120f;
    public float acceleration = 15f;
    public float deceleration = 20f;

    public bool accelerate;
    private int turnDir; // -1 left, 0 none, 1 right


    void Update()
    {
        // READ INPUT STATE (FROM UI)
        accelerate = MobileControlButton.Accelerate;

        if (MobileControlButton.Left)
            turnDir = -1;
        else if (MobileControlButton.Right)
            turnDir = 1;
        else
            turnDir = 0;

        // ACCELERATION
        if (accelerate)
            currentSpeed += acceleration * Time.deltaTime;
        else
            currentSpeed -= deceleration * Time.deltaTime;

        currentSpeed = Mathf.Clamp(currentSpeed, 0f, topSpeed);

        // MOVE FORWARD
        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);

        // STEERING
        if (currentSpeed > 0.5f && turnDir != 0)
        {
            float speedFactor = currentSpeed / topSpeed;
            transform.Rotate(Vector3.up * turnDir * turnSpeed * speedFactor * Time.deltaTime);
        }


    }
}
