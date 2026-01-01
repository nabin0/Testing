using UnityEngine;

public class SimpleCarAudio : MonoBehaviour
{
    private CarController car;

    [Header("Audio Sources")]
    public AudioSource idleSource;
    public AudioSource lowSource;
    public AudioSource highSource;

    [Header("Pitch Settings")]
    public float minPitch = 0.8f;
    public float maxPitch = 1.8f;
    public float[] gearSpeeds = { 40f, 80f, 120f }; // 3 gears for simplicity

    void Start()
    {
        car = GetComponent<CarController>();
    }

    void Update()
    {
        float speed = car.currentSpeed;
        float speedRatio = speed / car.topSpeed;

        // 1. PITCH CALCULATION (Gear Logic)
        int currentGear = 0;
        for (int i = 0; i < gearSpeeds.Length; i++)
        {
            if (speed > gearSpeeds[i]) currentGear = i + 1;
        }
        currentGear = Mathf.Clamp(currentGear, 0, gearSpeeds.Length - 1);

        float gearMin = (currentGear == 0) ? 0 : gearSpeeds[currentGear - 1];
        float gearMax = gearSpeeds[currentGear];
        float gearProgress = (speed - gearMin) / (gearMax - gearMin);
        
        float targetPitch = Mathf.Lerp(minPitch, maxPitch, gearProgress);

        // 2. VOLUME CROSSFADE (Low vs High)
        // HighSource gets louder as speed increases, LowSource gets quieter
        float highVol = speedRatio; 
        float lowVol = 1f - speedRatio;
        float idleVol = (speed < 5f) ? 0.6f : 0f; // Only hear idle when very slow

        // 3. APPLY SETTINGS
        // If not accelerating, drop volume by half
        float inputModifier = car.accelerate ? 1.0f : 0.5f;

        UpdateSource(idleSource, idleVol * inputModifier, 1.0f);
        UpdateSource(lowSource, lowVol * inputModifier, targetPitch);
        UpdateSource(highSource, highVol * inputModifier, targetPitch);
    }

    void UpdateSource(AudioSource source, float vol, float pitch)
    {
        source.volume = Mathf.Lerp(source.volume, vol, Time.deltaTime * 5f);
        source.pitch = pitch;
    }
}
