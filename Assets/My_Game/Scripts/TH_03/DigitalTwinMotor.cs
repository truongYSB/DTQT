using UnityEngine;
using System.Collections;

public class DigitalTwinMotor : MonoBehaviour
{
    public static DigitalTwinMotor Instance;

    [Header("--- CẤU HÌNH VẬT LÝ ---")]
    public Transform motorTransform;
    public Vector3 rotationAxis = Vector3.forward; // Đổi thành Vector3.up nếu model xoay quanh trục Y
    public int pulsesPerRevolution = 1600;

    [Header("--- ÂM THANH MOTOR ---")]
    public AudioSource motorAudioSource;
    public AudioClip motorSpinClip;

    [Header("--- DỮ LIỆU TỪ GATEWAY ---")]
    public bool isMotorBusy = false;
    public int targetPulses = 3200; // D100
    public int frequency = 1600;    // D102
    
    public int cumulativePulses = 0; 
    private float currentAngle = 0f;
    private Coroutine spinCoroutine;

    void Awake()
    {
        if (Instance == null) Instance = this;

        if (motorAudioSource != null)
        {
            motorAudioSource.loop = true;
            motorAudioSource.playOnAwake = false;
            if (motorSpinClip != null)
                motorAudioSource.clip = motorSpinClip;
        }
    }

    void Start()
    {
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.currentMode = "MODE_MOTOR";
            StartCoroutine(PLCManager.Instance.ColdStartRoutine());
            PLCManager.Instance.OnRawMessageReceived += ParsePLCData;
        }
    }

    void OnDisable()
    {
        StopMotorSound();

        if (PLCManager.Instance != null)
            PLCManager.Instance.OnRawMessageReceived -= ParsePLCData;
    }

    private void PlayMotorSound()
    {
        if (motorAudioSource == null) return;
        if (motorSpinClip != null && motorAudioSource.clip != motorSpinClip)
            motorAudioSource.clip = motorSpinClip;

        if (motorAudioSource.clip != null && !motorAudioSource.isPlaying)
        {
            motorAudioSource.loop = true;
            motorAudioSource.Play();
        }
    }

    private void StopMotorSound()
    {
        if (motorAudioSource != null && motorAudioSource.isPlaying)
        {
            motorAudioSource.Stop();
        }
    }

    private void ParsePLCData(string msg)
    {
        string cleanMsg = msg.Trim();

        if (cleanMsg.StartsWith("D100:"))
        {
            if (int.TryParse(cleanMsg.Replace("D100:", ""), out int readPulse)) targetPulses = readPulse;
            return;
        }

        if (cleanMsg.StartsWith("D102:"))
        {
            if (int.TryParse(cleanMsg.Replace("D102:", ""), out int readFreq)) frequency = readFreq;
            return;
        }

        if (cleanMsg == "M100_ON")
        {
            if (spinCoroutine != null) StopCoroutine(spinCoroutine);
            spinCoroutine = StartCoroutine(AutoSpinRoutine());
        }
        else if (cleanMsg == "M100_OFF")
        {
            if (isMotorBusy && spinCoroutine != null)
            {
                StopCoroutine(spinCoroutine);
                StopMotorSound();
                isMotorBusy = false;
                cumulativePulses += targetPulses;
                targetPulses = 0;
            }
        }
    }

    private IEnumerator AutoSpinRoutine()
    {
        isMotorBusy = true;

        float timeToSpin = 0f;
        if (frequency > 0)
        {
            timeToSpin = (float)Mathf.Abs(targetPulses) / frequency;
        }

        if (timeToSpin > 0)
        {
            PlayMotorSound();

            float angleDelta = ((float)targetPulses / pulsesPerRevolution) * 360f;
            float speed = angleDelta / timeToSpin;
            float elapsed = 0f;

            float targetAngle = currentAngle + angleDelta;

            while (elapsed < timeToSpin)
            {
                elapsed += Time.deltaTime;
                currentAngle += speed * Time.deltaTime;
                
                if (motorTransform != null)
                    motorTransform.localRotation = Quaternion.Euler(rotationAxis * currentAngle);
                
                yield return null;
            }

            currentAngle = targetAngle;
            if (motorTransform != null)
                motorTransform.localRotation = Quaternion.Euler(rotationAxis * currentAngle);

            StopMotorSound();
        }

        isMotorBusy = false;
        cumulativePulses += targetPulses;
        targetPulses = 0;
        
        if (PLCManager.Instance != null)
        {
            PLCManager.Instance.SendCommand("SYNC_Y");
        }
    }
}