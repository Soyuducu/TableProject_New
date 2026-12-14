using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class ARSceneScheduler : MonoBehaviour
{
    void Update()
    {
        DateTime now = DateTime.Now;
        TimeSpan currentTime = now.TimeOfDay;

        // ¬рем€ начала ночной сцены Ч 19:10
        TimeSpan nightStart = new TimeSpan(19, 10, 0);
        // ¬рем€ конца ночной сцены Ч 08:30
        TimeSpan nightEnd = new TimeSpan(8, 30, 0);

        bool isNightTime = currentTime >= nightStart || currentTime < nightEnd;

        if (isNightTime && SceneManager.GetActiveScene().name != "NightScene")
        {
            GetComponent<SceneRestarter>().RestartScene1();
            SceneManager.LoadScene("NightScene");
        }
        else if (!isNightTime && SceneManager.GetActiveScene().name != "Table_Immersal_SceneWork")
        {
            GetComponent<SceneRestarter>().RestartScene1();
            SceneManager.LoadScene("Table_Immersal_SceneWork");
        }
    }
}
