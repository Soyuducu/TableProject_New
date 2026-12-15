using System;
using System.Collections;
using System.Threading.Tasks;
using Immersal;
using Immersal.XR;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Reveals content when XRSpace approaches the latest pose received before smoothing.
/// Add this processor immediately before PoseSmoother, which must be last in the chain.
/// Uses public session start/stop APIs without changing the Immersal SDK.
/// </summary>
[DisallowMultipleComponent]
public class ImmersalContentReadyGate : MonoBehaviour, IDataProcessor<SceneUpdateData>
{
    [Header("Объекты")]
    [SerializeField] private XRSpace xrSpace;
    [Tooltip("Сессия Immersal для остановки в меню и запуска после выбора языка.")]
    [SerializeField] private ImmersalSession session;
    [Tooltip("Дочерний объект XRSpace только с визуальным контентом.")]
    [SerializeField] private GameObject contentRoot;
    [Tooltip("Панель загрузки вне скрываемого контента. Можно оставить пустым.")]
    [SerializeField] private GameObject loadingUI;

    [Header("Допуски готовности")]
    [Tooltip("Допустимое расхождение позиции в мировых единицах. Для AR: 0.01 = 1 см.")]
    [Min(0.0001f)]
    [SerializeField] private float positionTolerance = 0.01f;
    [Tooltip("Допустимое расхождение поворота в градусах.")]
    [Min(0.001f)]
    [SerializeField] private float rotationTolerance = 0.1f;
    [Tooltip("Сколько кадров подряд положение должно оставаться в допусках.")]
    [Min(1)]
    [SerializeField] private int stableFrames = 3;

    [Header("Запуск")]
    [SerializeField] private bool waitOnStart = true;

    [Header("События")]
    [SerializeField] private UnityEvent onLocalizationStarted = new UnityEvent();
    [SerializeField] private UnityEvent onLocalizationCancelled = new UnityEvent();
    [SerializeField] private UnityEvent onContentReady = new UnityEvent();

    public UnityEvent OnLocalizationStarted => onLocalizationStarted;
    public UnityEvent OnLocalizationCancelled => onLocalizationCancelled;

    public bool IsStopping => _stopTask != null && !_stopTask.IsCompleted;
    public bool IsWaiting => _waiting || _starting;
    public bool HasTarget => _hasTarget;
    public UnityEvent OnContentReady => onContentReady;
    public float PositionErrorMeters { get; private set; } = float.PositiveInfinity;
    public float RotationErrorDegrees { get; private set; } = float.PositiveInfinity;

    private bool _waiting;
    private bool _starting;
    private bool _waitCancelled;
    private Coroutine _startRoutine;
    private Task _stopTask;
    private bool _hasTarget;
    private int _firstTargetFrame;
    private int _settledFrames;
    private Vector3 _targetPosition;
    private Quaternion _targetRotation;
    private Vector3 _settledAnchorPosition;
    private Quaternion _settledAnchorRotation;

    private void Reset()
    {
        xrSpace = GetComponent<XRSpace>();
    }

    private void Start()
    {
        if (_waitCancelled || _starting)
            return;

        if (!ValidateSetup())
            return;

        if (waitOnStart)
            BeginWait();
        else
            CancelWait();
    }

    // Only arm the gate for an already running session. Does not start the session.
    public void BeginWait()
    {
        StopPendingStart();
        if (!TryBeginWait())
            CancelWait();
    }

    private bool TryBeginWait()
    {
        if (!isActiveAndEnabled || !ValidateSetup())
            return false;

        _waitCancelled = false;
        _starting = false;
        _waiting = true;
        _hasTarget = false;
        _settledFrames = 0;
        PositionErrorMeters = float.PositiveInfinity;
        RotationErrorDegrees = float.PositiveInfinity;
        SetLoading(true);
        return true;
    }

    // UI language button: wait for a previous stop, then start/resume the session.
    public void StartLocalizationAndWait()
    {
        CancelWait();

        if (!isActiveAndEnabled || !ValidateSetup())
            return;

        if (session == null)
        {
            Debug.LogError("Назначьте Session на ImmersalContentReadyGate.", this);
            return;
        }
        onLocalizationStarted?.Invoke();

        _starting = true;
        SetLoading(true);
        _startRoutine = StartCoroutine(StartAfterStop());
    }

    private IEnumerator StartAfterStop()
    {
        // The initial yield also ensures the coroutine handle has been assigned.
        yield return null;

        while (IsStopping)
            yield return null;

        if (_stopTask != null && (_stopTask.IsFaulted || _stopTask.IsCanceled))
        {
            if (_stopTask.Exception != null)
                Debug.LogException(_stopTask.Exception, this);
            CancelWait();
            yield break;
        }

        // In standby the SDK hierarchy stays inactive until the first fresh camera frame.
        // Keep the normal instruction and localization timeout running while it wakes.
        while (session != null && !session.gameObject.activeInHierarchy)
            yield return null;

        ImmersalSDK sdk = null;
        try
        {
            sdk = ImmersalSDK.Instance;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception, this);
        }

        if (sdk == null || session == null)
        {
            CancelWait();
            yield break;
        }

        // SDK initialization is handled by the existing application flow.
        while (sdk != null && (!sdk.IsReady || !MapManager.HasRegisteredMaps))
            yield return null;

        if (sdk == null || session == null)
        {
            CancelWait();
            yield break;
        }

        session.enabled = true;
        // Allow MonoBehaviour.Start to run if this is the first enable.
        yield return null;

        _startRoutine = null;
        _starting = false;

        if (session == null || !session.isActiveAndEnabled || !TryBeginWait())
        {
            CancelWait();
            yield break;
        }

        try
        {
            session.StartSession();
        }
        catch (Exception exception)
        {
            CancelWait();
            Debug.LogException(exception, this);
        }
    }

    // Cancels only this gate's wait; both the content and the loader stay hidden.
    public void CancelWait()
    {
        StopPendingStart();
        _waitCancelled = true;
        _waiting = false;
        _hasTarget = false;
        _settledFrames = 0;
        PositionErrorMeters = float.PositiveInfinity;
        RotationErrorDegrees = float.PositiveInfinity;

        if (contentRoot != null)
            contentRoot.SetActive(false);
        if (loadingUI != null)
            loadingUI.SetActive(false);
    }

    // UI Back button: remove the loader immediately, then stop the SDK session.
    public async void CancelAndStopLocalization()
    {
        onLocalizationCancelled?.Invoke();

        CancelWait();

        if (session == null)
        {
            Debug.LogError("Назначьте Session: ожидание отменено, но сессия не остановлена.", this);
            return;
        }

        // Block the update loop even if an older initialization/reset starts it late.
        session.enabled = false;

        try
        {
            if (_stopTask == null || _stopTask.IsCompleted)
                _stopTask = session.StopSession(true);

            await _stopTask;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private void StopPendingStart()
    {
        if (_startRoutine != null)
        {
            StopCoroutine(_startRoutine);
            _startRoutine = null;
        }
        _starting = false;
    }

    // Called by the XRSpace processing chain. The input pose is copied, never modified.
    public Task<SceneUpdateData> ProcessData(SceneUpdateData data, DataProcessorTrigger trigger)
    {
        if (isActiveAndEnabled && _waiting &&
            trigger == DataProcessorTrigger.NewData &&
            data != null && !data.Ignore && data.Pose.ValidTRS())
        {
            if (!_hasTarget)
                _firstTargetFrame = Time.frameCount;

            Vector4 position = data.Pose.GetColumn(3);
            _targetPosition = new Vector3(position.x, position.y, position.z);
            _targetRotation = data.Pose.rotation;
            _hasTarget = true;
        }

        return Task.FromResult(data);
    }

    private void LateUpdate()
    {
        if (!_waiting || !_hasTarget)
            return;

        // Leave at least one frame for XRSpace to apply the received pose.
        if (Time.frameCount <= _firstTargetFrame ||
            xrSpace == null || !xrSpace.isActiveAndEnabled || !xrSpace.ProcessPoses)
        {
            _settledFrames = 0;
            return;
        }

        Transform spaceTransform = xrSpace.transform;
        Vector3 actualPosition = spaceTransform.position;
        Quaternion actualRotation = spaceTransform.rotation;

        PositionErrorMeters = Vector3.Distance(actualPosition, _targetPosition);
        RotationErrorDegrees = Quaternion.Angle(actualRotation, _targetRotation);

        float distanceLimit = Mathf.Max(0.0001f, positionTolerance);
        float angleLimit = Mathf.Max(0.001f, rotationTolerance);

        if (PositionErrorMeters > distanceLimit || RotationErrorDegrees > angleLimit ||
            float.IsNaN(PositionErrorMeters) || float.IsNaN(RotationErrorDegrees))
        {
            _settledFrames = 0;
            return;
        }

        // Also prevent readiness while the space moves significantly within the window.
        if (_settledFrames == 0 ||
            Vector3.Distance(actualPosition, _settledAnchorPosition) > distanceLimit ||
            Quaternion.Angle(actualRotation, _settledAnchorRotation) > angleLimit)
        {
            _settledAnchorPosition = actualPosition;
            _settledAnchorRotation = actualRotation;
            _settledFrames = 1;
        }
        else
        {
            _settledFrames++;
        }

        if (_settledFrames < Mathf.Max(1, stableFrames))
            return;

        _waiting = false;

        // Только сообщаем, что локализация готова.
        // UI здесь больше не переключаем.
        onContentReady?.Invoke();
    }

    // An SDK reset must never revive a wait that was cancelled in the menu.
    public Task ResetProcessor()
    {
        _hasTarget = false;
        _settledFrames = 0;

        if (isActiveAndEnabled && !_waitCancelled && !_starting)
            BeginWait();

        return Task.CompletedTask;
    }
    public void ShowLocalizedContent()
    {
        if (contentRoot != null)
            contentRoot.SetActive(true);

        if (loadingUI != null)
            loadingUI.SetActive(false);
    }
    private void SetLoading(bool isLoading)
    {
        if (contentRoot != null)
            contentRoot.SetActive(!isLoading);

        if (loadingUI != null)
            loadingUI.SetActive(isLoading);
    }

    private bool ValidateSetup()
    {
        if (xrSpace == null || contentRoot == null)
            return SetupError("Назначьте XR Space и Content Root.");

        if (!xrSpace.ProcessPoses)
            return SetupError("Включите Process Poses на XRSpace.");

        Transform contentTransform = contentRoot.transform;
        if (contentTransform == xrSpace.transform ||
            !contentTransform.IsChildOf(xrSpace.transform))
            return SetupError("Content Root должен быть отдельным дочерним объектом XRSpace.");

        if (transform.IsChildOf(contentTransform))
            return SetupError("Контроллер должен находиться вне Content Root.");

        if (session != null &&
            (session.transform.IsChildOf(contentTransform) ||
             (loadingUI != null && session.transform.IsChildOf(loadingUI.transform))))
            return SetupError("ImmersalSession должен находиться вне контента и панели загрузки.");

        if (contentRoot.GetComponentInChildren<XRMap>(true) != null)
            return SetupError("Перенесите XRMap за пределы Content Root: скрывать можно только визуальный контент.");

        if (loadingUI != null)
        {
            Transform loadingTransform = loadingUI.transform;
            if (transform.IsChildOf(loadingTransform) ||
                contentTransform.IsChildOf(loadingTransform) ||
                loadingTransform.IsChildOf(contentTransform))
                return SetupError("Loading UI должен находиться отдельно от Content Root и не содержать контроллер.");
        }

        IDataProcessor<SceneUpdateData>[] processors;
        try
        {
            processors = xrSpace.SceneDataProcessors;
        }
        catch (ArgumentNullException)
        {
            return SetupError("Заполните Data Processors на XRSpace.");
        }

        int index = Array.IndexOf<IDataProcessor<SceneUpdateData>>(processors, this);
        if (index < 0 || index != processors.Length - 2 ||
            !(processors[index + 1] is PoseSmoother))
            return SetupError("Последние два Data Processors на XRSpace: этот компонент, затем PoseSmoother.");

        foreach (IDataProcessor<SceneUpdateData> processor in processors)
        {
            if (processor is MonoBehaviour component &&
                (component.transform.IsChildOf(contentTransform) ||
                 (loadingUI != null && component.transform.IsChildOf(loadingUI.transform))))
                return SetupError("Обработчики XRSpace должны находиться вне скрываемого контента и панели загрузки.");
        }

        return true;
    }

    private bool SetupError(string message)
    {
        Debug.LogError("ImmersalContentReadyGate: " + message, this);
        return false;
    }

    private void OnDisable()
    {
        CancelWait();
    }
}
