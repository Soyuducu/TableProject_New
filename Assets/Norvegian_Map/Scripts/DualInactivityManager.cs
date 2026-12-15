using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DualInactivityManager : MonoBehaviour
{

    [SerializeField] private TabletPowerManager tabletPower = new TabletPowerManager();
    public TabletPowerManager Power => tabletPower;

    [Header("References")]
    [SerializeField]
    private ImmersalContentReadyGate localizationGate;

    private bool localizationCompleted;

    [Header("Inactivity Restart")]
    [Tooltip("15 минут без касаний = 900 секунд")]
    [SerializeField]
    private float inactivityTimeout = 900f;


    [Header("Localization")]
    [Tooltip("Через сколько секунд без успешной локализации перезапустить сцену")]
    [SerializeField]
    private float localizationTimeout = 30f;

    [Tooltip("Минимальное время показа инструкции")]
    [SerializeField]
    private float minimumInstructionTime = 10f;


    private float inactivityTimer;

    private float localizationTimer;
    private bool localizationAttemptActive;
    private bool localizationSucceeded;

    private bool isRestarting;

    [Header("Dock / Charging Detection")]
    [Tooltip("Сколько планшет должен быть на зарядке и неподвижен перед рестартом")]
    [SerializeField] private float dockTimeout = 30f;

    [Tooltip("Порог изменения акселерометра. Меньше = устройство считается неподвижным")]
    [SerializeField] private float accelerationThreshold = 0.03f;

    [Tooltip("Сколько времени устройство должно быть неподвижным, прежде чем считать это стойкой")]
    [SerializeField] private float stillnessConfirmTime = 2f;

    private float dockTimer;
    private float stillnessTimer;

    private Vector3 lastAcceleration;
    private bool hasAccelerationSample;
    private float nextPowerCheck;
    private bool onPower;


    private void OnEnable()
    {
        if (localizationGate == null)
            return;

        localizationGate.OnLocalizationStarted.AddListener(
            BeginLocalizationAttempt
        );

        localizationGate.OnLocalizationCancelled.AddListener(
            CancelLocalizationAttempt
        );

        localizationGate.OnContentReady.AddListener(
            OnLocalizationSucceeded
        );
    }


    private void OnDisable()
    {
        if (localizationGate == null)
            return;

        localizationGate.OnLocalizationStarted.RemoveListener(
            BeginLocalizationAttempt
        );

        localizationGate.OnLocalizationCancelled.RemoveListener(
            CancelLocalizationAttempt
        );

        localizationGate.OnContentReady.RemoveListener(
            OnLocalizationSucceeded
        );
    }


    private void Start()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        inactivityTimer = 0f;
        if (tabletPower.Configured)
        {
            onPower = IsConnectedToPower();
            tabletPower.Start(onPower);
        }

        lastAcceleration = Input.acceleration;
        hasAccelerationSample = true;
    }


    private void Update()
    {
        if (isRestarting)
            return;

        bool interacting = HasUserInteraction();
        if (tabletPower.Configured)
        {
            if (Time.unscaledTime >= nextPowerCheck)
            {
                onPower = IsConnectedToPower();
                nextPowerCheck = Time.unscaledTime + 0.2f;
            }

            if (tabletPower.IsSleeping)
            {
                if (!interacting && onPower && !tabletPower.MovedFromDock())
                    return;

                WakeTablet();
            }
            tabletPower.UpdateBrightness();
        }

        UpdateInactivityTimer(interacting);
        UpdateLocalizationTimer();
        UpdateDockTimer(interacting);
    }

    private void WakeTablet()
    {
        if (!tabletPower.IsSleeping)
            return;

        inactivityTimer = 0f;
        dockTimer = 0f;
        stillnessTimer = 0f;
        tabletPower.Wake();
    }

    private void OnDestroy()
    {
        tabletPower.Dispose();
    }


    // =====================================================
    // 15 МИНУТ БЕЗ КАСАНИЙ
    // =====================================================

    private void UpdateInactivityTimer(bool interacting)
    {
        if (interacting)
        {
            inactivityTimer = 0f;
            return;
        }

        inactivityTimer += Time.unscaledDeltaTime;

        if (inactivityTimer >= inactivityTimeout)
        {
            RestartScene(
                "15 минут без взаимодействия"
            );
        }
    }

    private bool IsConnectedToPower()
    {
        BatteryStatus status = SystemInfo.batteryStatus;

        return status == BatteryStatus.Charging ||
               status == BatteryStatus.Full ||
               status == BatteryStatus.NotCharging;
    }

    private bool IsDeviceStill()
    {
        Vector3 currentAcceleration = Input.acceleration;

        if (!hasAccelerationSample)
        {
            lastAcceleration = currentAcceleration;
            hasAccelerationSample = true;

            return false;
        }

        float currentAccelerationChange = Vector3.Distance(
            currentAcceleration,
            lastAcceleration
        );

        lastAcceleration = currentAcceleration;

        return currentAccelerationChange <= accelerationThreshold;
    }

    private void UpdateDockTimer(bool interacting)
    {
        bool onFlags = tabletPower.Configured && tabletPower.ShowingFlags && !localizationAttemptActive;
        if (isRestarting || (!localizationCompleted && !onFlags) ||
            (tabletPower.Configured && interacting))
        {
            dockTimer = 0f;
            stillnessTimer = 0f;
            return;
        }

        bool connected = tabletPower.Configured ? onPower : IsConnectedToPower();
        if (!connected)
        {
            dockTimer = 0f;
            stillnessTimer = 0f;
            return;
        }

        // Планшет подключён к питанию.
        if (IsDeviceStill())
        {
            stillnessTimer += Time.unscaledDeltaTime;
        }
        else
        {
            // Любое заметное движение сразу отменяет определение стойки.
            stillnessTimer = 0f;
            dockTimer = 0f;
            return;
        }

        // Сначала убеждаемся, что устройство действительно перестало двигаться.
        if (stillnessTimer < stillnessConfirmTime)
            return;

        // Зарядка + подтверждённая неподвижность.
        dockTimer += Time.unscaledDeltaTime;

        if (dockTimer >= dockTimeout)
        {
            if (onFlags)
            {
                // A menu return may still be finishing the last localization task.
                if (localizationGate == null || !localizationGate.IsStopping)
                    tabletPower.Sleep();
                return;
            }

            RestartScene(
                $"Планшет находится на зарядной стойке {dockTimeout} секунд"
            );
        }
    }
    private bool HasUserInteraction()
    {
        // Реальный планшет
        if (Input.touchCount > 0)
            return true;

#if UNITY_EDITOR || UNITY_STANDALONE
        // Для тестирования мышью в Editor
        if (Input.GetMouseButtonDown(0) ||
            Input.GetMouseButtonDown(1) ||
            Input.GetMouseButtonDown(2))
        {
            return true;
        }

        if (Input.anyKeyDown)
            return true;
#endif

        return false;
    }


    // =====================================================
    // 30 СЕКУНД НА ЛОКАЛИЗАЦИЮ
    // =====================================================

    private void BeginLocalizationAttempt()
    {
        // A button event can run before Update on the first touch.
        WakeTablet();
        localizationTimer = 0f;

        localizationSucceeded = false;
        localizationAttemptActive = true;
        localizationCompleted = false;

        dockTimer = 0f;
        stillnessTimer = 0f;

        lastAcceleration = Input.acceleration;
        hasAccelerationSample = true;

        Debug.Log("Localization attempt started.");
    }


    private void OnLocalizationSucceeded()
    {
        if (!localizationAttemptActive)
            return;

        localizationSucceeded = true;

        Debug.Log(
            $"Localization successful after " +
            $"{localizationTimer:F1} seconds."
        );

        // Если обязательные 10 секунд уже прошли,
        // инструкцию можно убрать сразу.
        if (localizationTimer >= minimumInstructionTime)
        {
            FinishSuccessfulLocalization();
        }
    }


    private void UpdateLocalizationTimer()
    {
        if (!localizationAttemptActive)
            return;

        localizationTimer += Time.unscaledDeltaTime;


        // Локализация уже была успешной.
        if (localizationSucceeded)
        {
            // Но инструкция должна провисеть минимум 10 секунд.
            if (localizationTimer >= minimumInstructionTime)
            {
                FinishSuccessfulLocalization();
            }

            return;
        }


        // Успеха всё ещё нет.
        if (localizationTimer >= localizationTimeout)
        {
            RestartScene(
                $"Локализация не найдена за " +
                $"{localizationTimeout} секунд"
            );
        }
    }


    private void FinishSuccessfulLocalization()
    {
        localizationAttemptActive = false;
        localizationCompleted = true;

        if (localizationGate != null)
            localizationGate.ShowLocalizedContent();

        dockTimer = 0f;
        stillnessTimer = 0f;

        Debug.Log(
            $"Localization ready. Instruction time: " +
            $"{localizationTimer:F1} sec."
        );
    }


    private void CancelLocalizationAttempt()
    {
        localizationAttemptActive = false;
        localizationSucceeded = false;
        localizationCompleted = false;

        localizationTimer = 0f;
        dockTimer = 0f;
        stillnessTimer = 0f;

        Debug.Log("Localization attempt cancelled.");
    }


    // =====================================================
    // RESTART
    // =====================================================

    private void RestartScene(string reason)
    {
        if (isRestarting)
            return;

        isRestarting = true;

        Debug.Log(
            $"Scene restart: {reason}"
        );

        StartCoroutine(RestartRoutine());
    }


    private IEnumerator RestartRoutine()
    {
        if (tabletPower.Configured && localizationGate != null && !tabletPower.IsSleeping)
        {
            // Do not start another localization while the old scene is being torn down.
            localizationGate.enabled = false;
            localizationGate.CancelAndStopLocalization();

            // A stalled native task must not block the kiosk's recovery path indefinitely.
            float deadline = Time.realtimeSinceStartup + 2f;
            while (localizationGate.IsStopping && Time.realtimeSinceStartup < deadline)
                yield return null;
        }

        yield return Resources.UnloadUnusedAssets();

        System.GC.Collect();

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
  


    // Можно вызвать вручную из другого скрипта/UI
    public void ResetInactivityTimer()
    {
        inactivityTimer = 0f;
    }


    public void ForceRestart()
    {
        RestartScene("Manual restart");
    }
}