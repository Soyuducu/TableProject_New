using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneRestarter : MonoBehaviour
{
    public void RestartScene()
    {
        StartCoroutine(CleanMemoryAndRestart());
    }
    public void RestartScene1()
    {
        StartCoroutine(CleanMemoryAndRestart1());
    }

    private IEnumerator CleanMemoryAndRestart()
    {
        // 1. Отгружаем все Unused Assets из оперативной и видеопамяти
        AsyncOperation unloadOp = Resources.UnloadUnusedAssets();
        yield return unloadOp;

        // 2. Вызываем принудительную сборку мусора GC
        System.GC.Collect();

        // 3. Перезагружаем текущую сцену
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }
    private IEnumerator CleanMemoryAndRestart1()
    {
        // 1. Отгружаем все Unused Assets из оперативной и видеопамяти
        AsyncOperation unloadOp = Resources.UnloadUnusedAssets();
        yield return unloadOp;

        // 2. Вызываем принудительную сборку мусора GC
        System.GC.Collect();
    }
}