using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class DescriptionSizeAnalyzer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NorwayMapLanguageManager manager;
    [SerializeField] private TMP_Text descriptionText;

    [Header("Fonts")]
    [SerializeField] private TMP_FontAsset EU_font;
    [SerializeField] private TMP_FontAsset CHN_font;
    [SerializeField] private TMP_FontAsset JPN_font;

    [Header("Settings")]
    [SerializeField] private int topCount = 10;

    [ContextMenu("Analyze Description Heights")]
    public void Analyze()
    {
        if (manager == null || descriptionText == null)
        {
            Debug.LogError("Manager или Description Text не назначен.");
            return;
        }

        float availableWidth = descriptionText.rectTransform.rect.width;

        TMP_FontAsset originalFont = descriptionText.font;
        float originalFontSize = descriptionText.fontSize;

        List<Result> results = new List<Result>();

        foreach (MapObjectId objectId in Enum.GetValues(typeof(MapObjectId)))
        {
            foreach (AppLanguage language in Enum.GetValues(typeof(AppLanguage)))
            {
                LanguageText data =
                    manager.GetLocalizedText(objectId, language);

                if (data == null ||
                    string.IsNullOrWhiteSpace(data.Description))
                    continue;

                // Выбираем тот же шрифт, который используется в приложении
                descriptionText.font = GetFont(language);

                /*
                 * Если размер DESCRIPTION у тебя одинаковый
                 * для всех языков, здесь ничего менять не надо.
                 *
                 * Если для Chinese/Japanese у description свой fontSize,
                 * его можно задать здесь отдельно.
                 */

                Vector2 preferredSize =
                    descriptionText.GetPreferredValues(
                        data.Description,
                        availableWidth,
                        Mathf.Infinity
                    );

                results.Add(new Result
                {
                    ObjectId = objectId,
                    Language = language,
                    Title = data.Title,
                    Description = data.Description,
                    Height = preferredSize.y,
                    Width = preferredSize.x,
                    Characters = data.Description.Length
                });
            }
        }

        // Возвращаем TMP в исходное состояние
        descriptionText.font = originalFont;
        descriptionText.fontSize = originalFontSize;

        List<Result> top =
            results
                .OrderByDescending(x => x.Height)
                .ThenByDescending(x => x.Characters)
                .Take(topCount)
                .ToList();

        Debug.Log(
            $"===== TOP {top.Count} DESCRIPTION HEIGHTS =====\n" +
            $"Text box width: {availableWidth}\n"
        );

        for (int i = 0; i < top.Count; i++)
        {
            Result r = top[i];

            Debug.Log(
                $"{i + 1}. {r.ObjectId} | {r.Language}\n" +
                $"Title: {r.Title}\n" +
                $"Height: {r.Height:F2}\n" +
                $"Characters: {r.Characters}\n" +
                $"Description:\n{r.Description}\n"
            );
        }

        Debug.Log("===== ANALYSIS FINISHED =====");
    }

    private TMP_FontAsset GetFont(AppLanguage language)
    {
        switch (language)
        {
            case AppLanguage.Chinese:
                return CHN_font;

            case AppLanguage.Japanese:
                return JPN_font;

            default:
                return EU_font;
        }
    }

    private class Result
    {
        public MapObjectId ObjectId;
        public AppLanguage Language;
        public string Title;
        public string Description;

        public float Height;
        public float Width;
        public int Characters;
    }
}