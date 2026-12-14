using UnityEngine;
using UnityEngine.EventSystems; // Обязательно для фиксации кликов

// Реализуем интерфейс IPointerClickHandler
public class ObjectClickOpener : MonoBehaviour, IPointerClickHandler
{
    [Header("Настройки UI")]
    [SerializeField] private GameObject windowToOpen; // Ссылка на окно UI, которое нужно открыть

    [Header("Norway Map Manager")]
    [SerializeField] private NorwayMapLanguageManager norwayMapManager;
    private void Awake()
    {
        // Если забыли указать Manager в Inspector,
        // попробуем найти его автоматически.
        if (norwayMapManager == null)
        {
            norwayMapManager = FindFirstObjectByType<NorwayMapLanguageManager>();
        }

        if (norwayMapManager == null)
        {
            Debug.LogError("NorwayMapManager was not found!");
        }
    }

    // Этот метод вызывается автоматически при клике на коллайдер объекта
    public void OnPointerClick(PointerEventData eventData)
    {
        if (norwayMapManager == null)
            return;

        GameObject clickedObject = eventData.pointerCurrentRaycast.gameObject;

        if (clickedObject == null)
            return;

        Debug.Log("Clicked object: " + clickedObject.name);

        // Проверяем сам кликнутый объект.
        // Если Raycast попал во вложенный дочерний объект,
        // также проверяем его родителей.
        Transform currentTransform = clickedObject.transform;

        while (currentTransform != null)
        {
            if (CheckObjectName(currentTransform.name))
            {
                if (windowToOpen != null)
                {
                    windowToOpen.SetActive(true); // Включаем UI окно
                }
                else
                {
                    Debug.LogWarning("Окно для открытия не назначено в инспекторе!", gameObject);
                }
                return;
            }

            currentTransform = currentTransform.parent;
        }

        Debug.LogWarning(
            "No Norway map object found for: " + clickedObject.name
        );


       
    }
    private bool CheckObjectName(string objectName)
    {
        switch (objectName)
        {
            // ====================================================
            // CITIES
            // ====================================================

            case "Bergen_Name_FX":
                norwayMapManager.ShowBergen();
                return true;

            case "Stavanger_Name_FX":
                norwayMapManager.ShowStavanger();
                return true;

            case "Kristiansand_Name_FX":
                norwayMapManager.ShowKristiansand();
                return true;

            case "Oslo_Name_FX":
                norwayMapManager.ShowOslo();
                return true;

            case "Trondheim_Name_FX":
                norwayMapManager.ShowTrondheim();
                return true;

            case "Aalesund_Name_FX":
                norwayMapManager.ShowAlesund();
                return true;

            case "Narvik_Name_FX":
                norwayMapManager.ShowNarvik();
                return true;

            case "Svolvaer_Name_FX":
                norwayMapManager.ShowSvolvaer();
                return true;

            case "Tromso_Name_FX":
                norwayMapManager.ShowTromso();
                return true;

            case "Alta_Name_FX":
                norwayMapManager.ShowAlta();
                return true;


            // ====================================================
            // ARCHITECTURE AND HERITAGE
            // ====================================================

            case "OSLO OPERA HOUSE_Name_FX":
                norwayMapManager.ShowOsloOperaHouse();
                return true;

            case "NIDAROS CATHEDRAL_Name_FX":
                norwayMapManager.ShowNidarosCathedral();
                return true;

            case "SwordsRock_Name_FX":
                norwayMapManager.ShowSwordsInRock();
                return true;

            case "BORGUND STAVE CHURCH_Name_FX":
                norwayMapManager.ShowBorgundStaveChurch();
                return true;

            case "ArcticCathedral_Name_FX":
                norwayMapManager.ShowArcticCathedral();
                return true;

            case "NORTHERN LIGHTS CATHEDRAL_FX":
                norwayMapManager.ShowNorthernLightsCathedral();
                return true;

            case "RockArtAlta_Name_FX":
                norwayMapManager.ShowRockArtInAlta();
                return true;

            case "Bryggen_Name_FX":
                norwayMapManager.ShowBryggen();
                return true;


            // ====================================================
            // COAST AND SCENIC ROADS
            // ====================================================

            case "Trollstigen_Name_FX":
                norwayMapManager.ShowTrollstigen();
                return true;

            case "AtlanticOceanRoad_Name_FX":
                norwayMapManager.ShowAtlanticOceanRoad();
                return true;

            case "Lighthouse_Kjeungskjar_Name_FX":
                norwayMapManager.ShowKjeungskjaerLighthouse();
                return true;

            case "Gloppen_Lighthouse_Name_FX":
                norwayMapManager.ShowGlapenLighthouse();
                return true;

            case "Lighthouse_Slettnes_Name_FX":
                norwayMapManager.ShowSlettnesLighthouse();
                return true;

            case "Nordcapp_Name_FX":
                norwayMapManager.ShowNorthCape();
                return true;

            case "Lindesnes_lighthouse_Name_FX":
                norwayMapManager.ShowLindesnesLighthouse();
                return true;


            // ====================================================
            // NATURE AND LEGENDS
            // ====================================================

            case "Jutlamannen_Name_FX":
                norwayMapManager.ShowJutlamannen();
                return true;

            case "Folgefonna_Name_FX":
                norwayMapManager.ShowFolgefonna();
                return true;

            case "PULPIT ROCK_FX":
                norwayMapManager.ShowPulpitRock();
                return true;

            case "Trolltunga_Name_FX":
                norwayMapManager.ShowTrolltunga();
                return true;

            case "Jotunheimen_Name_FX":
                norwayMapManager.ShowJotunheimen();
                return true;

            case "Svartisen_Name_FX":
                norwayMapManager.ShowSvartisen();
                return true;

            case "Beisfjordgubben_Name_FX":
                norwayMapManager.ShowBeisfjordgubben();
                return true;

            case "TrollHolsmund_Name_FX":
                norwayMapManager.ShowTrollholmsund();
                return true;

            case "SevenSisters_Name_FX":
                norwayMapManager.ShowSevenSisters();
                return true;

            case "Kjeragbolten_Name_FX":
                norwayMapManager.ShowKjeragbolten();
                return true;

            case "Torghatten_Name_FX":
                norwayMapManager.ShowTorghatten();
                return true;
        }

        return false;
    }
}
