using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InactivityRestarter : MonoBehaviour
{
    public enum TimeoutMode
    {
        Short_30Sec = 30,
        Long_1200Sec = 1200
    }

    [Header("Режим таймаута")]
    [Tooltip("Выберите нужный интервал бездействия")]
    public TimeoutMode currentMode = TimeoutMode.Short_30Sec;

    [Header("Отладка в реальном времени")]
    [SerializeField] private float currentTimer = 0f;

    private bool _isRestarting = false;

    private void Start()
    {
        // Отключаем засыпание экрана на уровне Unity
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    private void Update()
    {
        if (_isRestarting) return;

        // При любом прикосновении сбрасываем счетчик
        if (HasUserInteraction())
        {
            ResetTimer();
        }
        else
        {
            currentTimer += Time.deltaTime;

            if (currentTimer >= (float)currentMode)
            {
                StartCoroutine(CleanMemoryAndRestart());
            }
        }
    }

    /// <summary>
    /// Фиксация любого касания, клика или нажатия
    /// </summary>
    private bool HasUserInteraction()
    {
        if (Input.touchCount > 0) return true;
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) return true;
        if (Mathf.Abs(Input.GetAxis("Mouse X")) > 0.01f || Mathf.Abs(Input.GetAxis("Mouse Y")) > 0.01f) return true;
        if (Input.anyKeyDown) return true;

        return false;
    }

    public void ResetTimer()
    {
        currentTimer = 0f;
    }

    // --- Публичные методы для смены режима из других скриптов или UI ---

    public void SetMode30Seconds()
    {
        currentMode = TimeoutMode.Short_30Sec;
        ResetTimer();
    }

    public void SetMode1200Seconds()
    {
        currentMode = TimeoutMode.Long_1200Sec;
        ResetTimer();
    }

    private IEnumerator CleanMemoryAndRestart()
    {
        _isRestarting = true;

        // Очищаем VRAM и RAM от неиспользуемых ассетов
        AsyncOperation unloadOp = Resources.UnloadUnusedAssets();
        yield return unloadOp;

        // Принудительная сборка мусора C#
        System.GC.Collect();

        // Перезагрузка сцены
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}