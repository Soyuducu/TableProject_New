using System;
using Immersal;
using Immersal.XR;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

// Owned by DualInactivityManager, which also owns the dock and inactivity timers.
[Serializable]
public sealed class TabletPowerManager
{
    [Tooltip("Экономить заряд на стойке в Android-сборке карты.")]
    public bool enableStandby = true;

    [Range(0.05f, 1f)]
    [SerializeField] private float standbyBrightness = 0.25f;

    [Tooltip("При 30 обновлениях в секунду значение 6 даёт 5 кадров в секунду.")]
    [Range(1, 10)]
    [SerializeField] private int standbyRenderInterval = 6;

    [Tooltip("Отклонение от положения на стойке в g. Требуется два последовательных измерения.")]
    [Min(0.01f)]
    [SerializeField] private float wakeThreshold = 0.06f;

    // Bound on the Android build's scene copy, before any AR components can start.
    [SerializeField, HideInInspector] private ARSession arSession;
    [SerializeField, HideInInspector] private ARCameraManager arCamera;
    [SerializeField, HideInInspector] private GameObject origin;
    [SerializeField, HideInInspector] private ImmersalSDK sdk;
    [SerializeField, HideInInspector] private XRSpace space;
    [SerializeField, HideInInspector] private Image flags;

    private Color flagsColor;
    private int activeRenderInterval;
    private Vector3 dockAcceleration;
    private bool previousSampleMoved;
    private float activeBrightness;
    private float fadeTime;
    private bool restoringBrightness;

    public bool Configured => arSession != null;
    public bool IsSleeping { get; private set; }
    public bool ShowingFlags => flags != null && flags.gameObject.activeInHierarchy;

#if UNITY_EDITOR
    public void PrepareScene(ARSession session, ARCameraManager camera, GameObject xrOrigin,
        ImmersalSDK immersal, XRSpace xrSpace, Image languagePanel)
    {
        arSession = session;
        arCamera = camera;
        origin = xrOrigin;
        sdk = immersal;
        space = xrSpace;
        flags = languagePanel;

        // Immersal initializes in Awake. Defer that first activation until a real camera frame.
        sdk.gameObject.SetActive(false);
        space.gameObject.SetActive(false);
        origin.SetActive(false);
        arSession.enabled = false;
    }
#endif

    public void Start(bool onPower)
    {
        flagsColor = flags.color;
        activeRenderInterval = OnDemandRendering.renderFrameInterval;
        if (onPower && ShowingFlags && Input.touchCount == 0)
            Sleep();
        else
            StartCamera();
    }

    public void Sleep()
    {
        if (IsSleeping || !ShowingFlags)
            return;

        IsSleeping = true;
        restoringBrightness = false;
        dockAcceleration = Input.acceleration;
        previousSampleMoved = false;
        arCamera.frameReceived -= OnFirstFrame;
        sdk.gameObject.SetActive(false);
        space.gameObject.SetActive(false);
        origin.SetActive(false);
        arSession.enabled = false;

        // The original panel is transparent over the live camera. Clear the background
        // with the existing full-screen Image so the last camera frame cannot show through.
        flags.color = Color.black;
        Application.targetFrameRate = 30;
        OnDemandRendering.renderFrameInterval = standbyRenderInterval;
        activeBrightness = Screen.brightness;
        Screen.brightness = activeBrightness > 0f
            ? Mathf.Min(activeBrightness, standbyBrightness) : standbyBrightness;
        Debug.Log("Tablet standby: AR paused.");
    }

    public bool MovedFromDock()
    {
        Vector3 sample = Input.acceleration;
        if (dockAcceleration == Vector3.zero)
            dockAcceleration = sample;

        bool moved = sample != Vector3.zero &&
                     (sample - dockAcceleration).sqrMagnitude > wakeThreshold * wakeThreshold;
        bool confirmed = moved && previousSampleMoved;
        previousSampleMoved = moved;
        return confirmed;
    }

    public void Wake()
    {
        if (!IsSleeping)
            return;

        IsSleeping = false;
        OnDemandRendering.renderFrameInterval = activeRenderInterval;
        fadeTime = 0f;
        restoringBrightness = activeBrightness > standbyBrightness;
        if (!restoringBrightness)
            Screen.brightness = -1f;

        StartCamera();
        Debug.Log("Tablet awake: starting AR camera.");
    }

    private void StartCamera()
    {
        Application.targetFrameRate = sdk.targetFrameRate;
        space.gameObject.SetActive(true);
        arCamera.frameReceived += OnFirstFrame;
        arSession.enabled = true;
        origin.SetActive(true);
    }

    private void OnFirstFrame(ARCameraFrameEventArgs frame)
    {
        arCamera.frameReceived -= OnFirstFrame;
        if (IsSleeping)
            return;

        flags.color = flagsColor;
        sdk.gameObject.SetActive(true);
    }

    public void UpdateBrightness()
    {
        if (!restoringBrightness)
            return;

        fadeTime += Time.unscaledDeltaTime;
        const float duration = 0.25f;
        if (fadeTime < duration)
        {
            Screen.brightness = Mathf.Lerp(standbyBrightness, activeBrightness, fadeTime / duration);
            return;
        }

        restoringBrightness = false;
        Screen.brightness = -1f;
    }

    public void Dispose()
    {
        if (arCamera != null)
            arCamera.frameReceived -= OnFirstFrame;

        if (IsSleeping)
        {
            OnDemandRendering.renderFrameInterval = activeRenderInterval;
            Application.targetFrameRate = -1;
        }
        if (IsSleeping || restoringBrightness)
            Screen.brightness = -1f;
    }
}
