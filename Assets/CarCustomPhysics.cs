using UnityEngine;

// Ensures a Rigidbody is present on the same GameObject
[RequireComponent(typeof(Rigidbody))]
public class CarCustomPhysics : MonoBehaviour
{
    // --- REQUIRED UNITY VARIABLES (Assign these in the Inspector) ---
    [Header("Component References")]
    public Transform carTransform;
    public Rigidbody carRigidBody;
    public Transform[] tireTransforms; // Array of transforms for each wheel

    [Header("Acceleration Settings")]
    public float topSpeed = 100f;
    public float availableTorque = 500f;
    public AnimationCurve powerCurve;

    [Header("Suspension Settings")]
    public float suspensionRestDist = 0.6f; // Target distance when resting
    public float springStrength = 1000f;   // How stiff the spring is
    public float springDamper = 100f;      // How much the spring resists velocity changes
    
    [Header("Steering Settings")]
    public float tireGripFactor = 0.5f;
    public float tireMass = 30.0f; 

    // Internal variables
    private float accelInput; // Example: Input.GetAxis("Vertical")
    private RaycastHit tireRay; // Stores information about the ground hit

    void Start()
    {
        // Ensure Rigidbody is assigned if not set in Inspector
        if (carRigidBody == null)
        {
            carRigidBody = GetComponent<Rigidbody>();
        }
        accelInput = 1.0f; 
    }

    void FixedUpdate()
    {
        // Physics calculations for each wheel should run here
        foreach (Transform tire in tireTransforms)
        {
            // First, check if the tire is on the ground using a Raycast
            // You will need to complete this Raycast logic
            bool rayDidHit = Physics.Raycast(tire.position, -tire.up, out tireRay, suspensionRestDist * 2);

            // Apply forces if grounded
            if (rayDidHit)
            {
                ApplySuspensionForce(tire);
                ApplyAccelerationForce(tire);
                ApplySteeringForce(tire);
            }
        }
    }

    // --- YOUR SUSPENSION LOGIC FROM THE LATEST IMAGE ---
    private void ApplySuspensionForce(Transform tireTransform)
    {
        // world-space direction of the spring force.
        Vector3 springDir = tireTransform.up;
        // world-space velocity of this tire
        Vector3 tireWorldVel = carRigidBody.GetPointVelocity (tireTransform.position);
        // calculate offset from the raycast
        float offset = suspensionRestDist - tireRay.distance;
        // calculate velocity along the spring direction
        float vel = Vector3.Dot(springDir, tireWorldVel);
        // calculate the magnitude of the dampened spring force!
        float force = (offset * springStrength) - (vel * springDamper);
        // apply the force at the location of this tire, in the direction of the suspension
        carRigidBody.AddForceAtPosition(springDir * force, tireTransform.position);
    }
    // End of latest provided code

    // --- ACCELERATION LOGIC (from previous request) ---
    private void ApplyAccelerationForce(Transform tireTransform)
    {
        if (accelInput > 0.0f)
        {
            Vector3 accelDir = tireTransform.forward;
            float carSpeed = Vector3.Dot (carTransform.forward, carRigidBody.velocity);
            float normalizedSpeed = Mathf.Clamp01 (Mathf.Abs (carSpeed) / topSpeed);
            float currentAvailableTorque = powerCurve.Evaluate(normalizedSpeed) * availableTorque * accelInput;
            carRigidBody.AddForceAtPosition(accelDir * currentAvailableTorque, tireTransform.position);
        }
    }
    // --- STEERING LOGIC (from previous request) ---
    private void ApplySteeringForce(Transform tireTransform)
    {
        Vector3 steeringDir = tireTransform.right;
        Vector3 tireWorldVel = carRigidBody.GetPointVelocity(tireTransform.position);
        float steeringVel = Vector3.Dot(steeringDir, tireWorldVel);
        float desiredVelChange = -steeringVel * tireGripFactor;
        float desiredAccel = desiredVelChange / Time.fixedDeltaTime;
        carRigidBody.AddForceAtPosition(steeringDir * tireMass * desiredAccel, tireTransform.position);
    }
}
