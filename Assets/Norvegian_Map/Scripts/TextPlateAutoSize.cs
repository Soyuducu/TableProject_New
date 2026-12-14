using TMPro;
using UnityEngine;

public class TextPlateAutoSize : MonoBehaviour
{
    private SpriteRenderer background;
    private TMP_Text text;

    [SerializeField] private float horizontalPadding = 0.15f;
    [SerializeField] private float minWidth = 1f;

    private void Awake()
    {
        background = GetComponent<SpriteRenderer>();
        text = GetComponentInChildren<TMP_Text>(true);

        Refresh();
    }

    public void Refresh()
    {
        if (background == null || text == null)
            return;

        text.ForceMeshUpdate();

        float textWidth = text.preferredWidth;

        float relativeScale =
            Mathf.Abs(
                text.transform.lossyScale.x /
                background.transform.lossyScale.x
            );

        float width =
            textWidth * relativeScale +
            horizontalPadding * 2f;

        width = Mathf.Max(width, minWidth);

        background.size = new Vector2(
            width,
            background.size.y
        );
    }
}