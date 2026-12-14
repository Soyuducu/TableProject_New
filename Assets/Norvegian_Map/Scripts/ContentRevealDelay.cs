using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class ContentRevealDelay : MonoBehaviour
{
    [Tooltip("Только визуальный контент. Не назначайте XRSpace, XRMap или объект SDK.")]
    [SerializeField] private GameObject contentRoot;

    [Tooltip("Панель загрузки на Canvas. Должна находиться вне Content Root.")]
    [SerializeField] private GameObject loadingUI;

    [Tooltip("Через сколько секунд снова показать контент.")]
    [Min(0f)]
    [SerializeField] private float delaySeconds = 2f;

    private Coroutine _showRoutine;

    private void Awake()
    {
        if (loadingUI != null && IsLoadingUIPlacementValid())
            loadingUI.SetActive(false);
    }

    // Вызывайте с кнопки выбора языка перед запуском локализации.
    public void HideTemporarily()
    {
        if (contentRoot == null)
        {
            Debug.LogError("Назначьте Content Root в Inspector.", this);
            return;
        }

        if (!isActiveAndEnabled)
        {
            Debug.LogWarning("ContentRevealDelay должен находиться на активном объекте.", this);
            return;
        }

        // Нельзя выключать объект, который выполняет корутину.
        if (transform.IsChildOf(contentRoot.transform))
        {
            Debug.LogError(
                "Разместите ContentRevealDelay вне Content Root и его дочерних объектов.",
                this);
            return;
        }

        if (!IsLoadingUIPlacementValid())
            return;

        if (_showRoutine != null)
            StopCoroutine(_showRoutine);

        SetLoading(true);
        _showRoutine = StartCoroutine(ShowAfterDelay());
    }

    private IEnumerator ShowAfterDelay()
    {
        // Задержка не зависит от Time.timeScale.
        yield return new WaitForSecondsRealtime(Mathf.Max(0f, delaySeconds));

        _showRoutine = null;

        SetLoading(false);
    }

    private void SetLoading(bool isLoading)
    {
        if (contentRoot != null)
            contentRoot.SetActive(!isLoading);

        if (loadingUI != null)
            loadingUI.SetActive(isLoading);
    }

    private bool IsLoadingUIPlacementValid()
    {
        if (loadingUI == null)
            return true;

        bool containsController = transform.IsChildOf(loadingUI.transform);
        bool overlapsContent = contentRoot != null &&
            (loadingUI.transform.IsChildOf(contentRoot.transform) ||
             contentRoot.transform.IsChildOf(loadingUI.transform));

        if (containsController || overlapsContent)
        {
            Debug.LogError(
                "Loading UI должен находиться отдельно от Content Root и не содержать контроллер.",
                this);
            return false;
        }

        return true;
    }

    private void OnDisable()
    {
        if (_showRoutine == null)
            return;

        StopCoroutine(_showRoutine);
        _showRoutine = null;

        // Если контроллер выключили, не оставляем контент скрытым навсегда.
        SetLoading(false);
    }
}
