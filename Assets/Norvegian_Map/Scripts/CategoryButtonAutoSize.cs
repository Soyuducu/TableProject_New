using TMPro;
using UnityEngine;

public class CategoryButtonAutoSize : MonoBehaviour
{
    private RectTransform buttonRect;
    private TMP_Text text;

    [Header("Size")]
    [SerializeField] private float horizontalPadding = 40f;
    [SerializeField] private float minWidth = 150f;

    private void Awake()
    {
        buttonRect = GetComponent<RectTransform>();
        text = GetComponentInChildren<TMP_Text>(true);

        Refresh();
    }

    public void Refresh()
    {
        if (buttonRect == null || text == null)
            return;

        text.ForceMeshUpdate();

        float width =
            text.preferredWidth +
            horizontalPadding * 2f;

        width = Mathf.Max(width, minWidth);

        buttonRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            width
        );
    }
}