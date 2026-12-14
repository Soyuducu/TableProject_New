using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ObjectToggler : MonoBehaviour
{
    [Header("Список объектов (ровно 4 шт.)")]
    [SerializeField] private GameObject[] objects;

    [Header("Кнопки")]
    [SerializeField] private Button citiesButton;
    [SerializeField] private Button architectureButton;
    [SerializeField] private Button coastButton;
    [SerializeField] private Button natureButton;

    [Header("Основной цвет")]
    [SerializeField] private Color normalColor = Color.white;

    [Header("Цвет выбора каждой кнопки")]
    [SerializeField] private Color citiesSelectedColor;
    [SerializeField] private Color architectureSelectedColor;
    [SerializeField] private Color coastSelectedColor;
    [SerializeField] private Color natureSelectedColor;


    private void Start()
    {
        // При старте показываем Cities
        ShowObject(0);

        // Все кнопки в Normal
        SetAllButtonsNormal();

        // Cities выбрана по умолчанию
        SetButtonColor(
            citiesButton,
            citiesSelectedColor
        );
    }
    public void CityButton() 
    {
        // При старте показываем Cities
        ShowObject(0);

        // Все кнопки в Normal
        SetAllButtonsNormal();

        // Cities выбрана по умолчанию
        SetButtonColor(
            citiesButton,
            citiesSelectedColor
        );
    }

    public void ShowObject(int targetIndex)
    {
        if (objects == null || objects.Length == 0)
            return;

        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] != null)
            {
                objects[i].SetActive(i == targetIndex);
            }
        }
    }


    public void SelectButton()
    {
        if (EventSystem.current == null)
            return;

        GameObject clickedObject =
            EventSystem.current.currentSelectedGameObject;

        if (clickedObject == null)
            return;


        // Сначала все кнопки возвращаем в обычный цвет
        SetAllButtonsNormal();


        // Затем нужную кнопку красим в её собственный цвет
        switch (clickedObject.name)
        {
            case "Cities_Button":

                SetButtonColor(
                    citiesButton,
                    citiesSelectedColor
                );

                break;


            case "Architecture_Button":

                SetButtonColor(
                    architectureButton,
                    architectureSelectedColor
                );

                break;


            case "Coast_Button":

                SetButtonColor(
                    coastButton,
                    coastSelectedColor
                );

                break;


            case "Nature_Button":

                SetButtonColor(
                    natureButton,
                    natureSelectedColor
                );

                break;
        }
    }


    private void SetAllButtonsNormal()
    {
        SetButtonColor(citiesButton, normalColor);
        SetButtonColor(architectureButton, normalColor);
        SetButtonColor(coastButton, normalColor);
        SetButtonColor(natureButton, normalColor);
    }


    private void SetButtonColor(
        Button button,
        Color color)
    {
        if (button == null)
            return;

        Image image = button.GetComponent<Image>();

        if (image != null)
        {
            image.color = color;
        }
    }
}