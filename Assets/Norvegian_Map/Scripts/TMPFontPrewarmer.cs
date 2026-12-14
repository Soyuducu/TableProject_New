using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

public class TMPFontPrewarmer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NorwayMapLanguageManager mapManager;
    [SerializeField] private TMP_Text warmupText;

    [Header("Fonts")]
    [SerializeField] private TMP_FontAsset EU_font;
    [SerializeField] private TMP_FontAsset CHN_font;
    [SerializeField] private TMP_FontAsset JPN_font;

    [Header("Settings")]
    [SerializeField] private bool warmupOnStart = true;
    [SerializeField] private bool printMissingCharacters = true;
    [SerializeField] private bool printLanguageReport = true;

    [Header("Cleanup")]
    [Tooltip("После успешного прогрева WarmupText будет очищен и выключен.")]
    [SerializeField] private bool disableAfterSuccessfulWarmup = true;

    private bool isWarmingUp;


    private IEnumerator Start()
    {
        if (warmupOnStart)
        {
            yield return WarmupAllFonts();
        }
    }


    // ============================================================
    // Ручной запуск из Inspector во время Play Mode
    // ============================================================

    [ContextMenu("Warm Up Fonts")]
    public void StartWarmup()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning(
                "TMPFontPrewarmer работает только в Play Mode."
            );

            return;
        }

        if (!isWarmingUp)
        {
            StartCoroutine(WarmupAllFonts());
        }
    }


    // ============================================================
    // Основной прогрев
    // ============================================================

    private IEnumerator WarmupAllFonts()
    {
        if (isWarmingUp)
            yield break;

        isWarmingUp = true;


        // ========================================================
        // Проверка ссылок
        // ========================================================

        if (mapManager == null)
        {
            Debug.LogError(
                "TMPFontPrewarmer: NorwayMapManager не назначен."
            );

            isWarmingUp = false;
            yield break;
        }

        if (warmupText == null)
        {
            Debug.LogError(
                "TMPFontPrewarmer: WarmupText не назначен."
            );

            isWarmingUp = false;
            yield break;
        }

        if (EU_font == null ||
            CHN_font == null ||
            JPN_font == null)
        {
            Debug.LogError(
                "TMPFontPrewarmer: один или несколько Font Asset не назначены."
            );

            isWarmingUp = false;
            yield break;
        }


        // ========================================================
        // Проверка Atlas Population Mode
        // ========================================================

        bool fontSettingsOK = true;

        if (!CheckFontMode(EU_font))
            fontSettingsOK = false;

        if (!CheckFontMode(CHN_font))
            fontSettingsOK = false;

        if (!CheckFontMode(JPN_font))
            fontSettingsOK = false;

        if (!fontSettingsOK)
        {
            Debug.LogError(
                "TMPFontPrewarmer: прогрев остановлен. " +
                "Проверь Atlas Population Mode."
            );

            isWarmingUp = false;
            yield break;
        }


        // ========================================================
        // WarmupText должен быть активен
        // ========================================================

        if (!warmupText.gameObject.activeInHierarchy)
        {
            Debug.LogError(
                "TMPFontPrewarmer: WarmupText должен быть активен " +
                "до начала прогрева."
            );

            isWarmingUp = false;
            yield break;
        }


        // ========================================================
        // Сохраняем исходное состояние
        // На случай ошибки мы его восстановим.
        // ========================================================

        string oldText = warmupText.text;
        TMP_FontAsset oldFont = warmupText.font;
        Color oldColor = warmupText.color;
        TextOverflowModes oldOverflow =
            warmupText.overflowMode;


        // ========================================================
        // Делаем текст невидимым
        // ========================================================

        Color hiddenColor = oldColor;
        hiddenColor.a = 0f;

        warmupText.color = hiddenColor;

        warmupText.overflowMode =
            TextOverflowModes.Overflow;


        bool hasMissingCharacters = false;

        int totalAddedCharacters = 0;


        Debug.Log(
            "========== TMP FONT WARMUP START =========="
        );


        // ========================================================
        // Все 12 языков
        // ========================================================

        foreach (AppLanguage language in
                 Enum.GetValues(typeof(AppLanguage)))
        {
            TMP_FontAsset font =
                GetFont(language);


            if (font == null)
            {
                Debug.LogError(
                    $"[{language}] Font Asset не найден."
                );

                hasMissingCharacters = true;

                continue;
            }


            // ====================================================
            // Собираем:
            //
            // 36 Titles
            // 36 Descriptions
            // 4 Category Names
            // ====================================================

            string allText =
                BuildAllTextForLanguage(language);


            if (string.IsNullOrEmpty(allText))
            {
                Debug.LogWarning(
                    $"[{language}] нет текста для прогрева."
                );

                continue;
            }


            // ====================================================
            // Состояние Font Asset ДО
            // ====================================================

            int charactersBefore =
                font.characterTable.Count;


            // ====================================================
            // Добавляем символы в Dynamic Atlas
            // ====================================================

            bool success =
                font.TryAddCharacters(
                    allText,
                    out string missingCharacters
                );


            // ====================================================
            // Состояние Font Asset ПОСЛЕ
            // ====================================================

            int charactersAfter =
                font.characterTable.Count;

            int addedCount =
                charactersAfter - charactersBefore;

            totalAddedCharacters +=
                Mathf.Max(0, addedCount);


            // ====================================================
            // Проверка missing glyphs
            // ====================================================

            if (!success ||
                !string.IsNullOrEmpty(missingCharacters))
            {
                hasMissingCharacters = true;

                if (printMissingCharacters)
                {
                    Debug.LogError(
                        $"[{language}] FONT PROBLEM\n" +
                        $"Font: {font.name}\n" +
                        $"Missing characters: " +
                        $"{missingCharacters}\n" +
                        $"Characters before: " +
                        $"{charactersBefore}\n" +
                        $"Characters after: " +
                        $"{charactersAfter}\n" +
                        $"Added: {addedCount}"
                    );
                }
            }
            else
            {
                if (printLanguageReport)
                {
                    Debug.Log(
                        $"[{language}] OK | " +
                        $"Font: {font.name} | " +
                        $"Added: {addedCount} | " +
                        $"Total: {charactersAfter}"
                    );
                }
            }


            // ====================================================
            // Прогоняем через настоящий TMP_Text
            // ====================================================

            warmupText.font = font;
            warmupText.text = allText;


            // TMP прямо сейчас строит mesh
            // и обращается к нужным glyphs.
            warmupText.ForceMeshUpdate(
                true,
                true
            );


            // Один кадр Unity для обработки изменений
            // Dynamic Atlas.
            yield return null;
        }


        // ========================================================
        // Если есть ошибки
        // ========================================================

        if (hasMissingCharacters)
        {
            // В случае проблемы возвращаем WarmupText
            // в исходное состояние и оставляем объект активным.

            warmupText.text = oldText;
            warmupText.font = oldFont;
            warmupText.color = oldColor;
            warmupText.overflowMode = oldOverflow;

            warmupText.ForceMeshUpdate(
                true,
                true
            );


            Debug.LogError(
                "========== FONT WARMUP FINISHED " +
                "WITH MISSING CHARACTERS =========="
            );


            isWarmingUp = false;

            yield break;
        }


        // ========================================================
        // УСПЕХ
        // ========================================================

        Debug.Log(
            "========== ALL TMP FONTS " +
            "WARMED UP SUCCESSFULLY ==========\n" +
            $"New characters added: " +
            $"{totalAddedCharacters}"
        );


        isWarmingUp = false;


        // ========================================================
        // Cleanup
        // ========================================================

        if (disableAfterSuccessfulWarmup)
        {
            // Удаляем огромную строку,
            // которая больше не нужна WarmupText.
            warmupText.text = string.Empty;


            // Очищаем его mesh.
            warmupText.ForceMeshUpdate(
                true,
                true
            );


            // Сам TMP объект нам больше не нужен.
            warmupText.gameObject.SetActive(false);


            // Скрипт тоже больше ничего не делает.
            enabled = false;


            Debug.Log(
                "TMPFontPrewarmer disabled. " +
                "Dynamic Font Atlases remain loaded."
            );
        }
        else
        {
            // Если Cleanup выключен —
            // возвращаем WarmupText обратно.

            warmupText.text = oldText;
            warmupText.font = oldFont;
            warmupText.color = oldColor;
            warmupText.overflowMode = oldOverflow;

            warmupText.ForceMeshUpdate(
                true,
                true
            );
        }
    }


    // ============================================================
    // Собираем весь текст конкретного языка
    // ============================================================

    private string BuildAllTextForLanguage(
        AppLanguage language)
    {
        StringBuilder builder =
            new StringBuilder();


        // ========================================================
        // 36 объектов карты
        // ========================================================

        foreach (MapObjectId objectId in
                 Enum.GetValues(typeof(MapObjectId)))
        {
            LanguageText text =
                mapManager.GetLocalizedText(
                    objectId,
                    language
                );


            if (text == null)
                continue;


            if (!string.IsNullOrEmpty(text.Title))
            {
                builder.AppendLine(
                    text.Title
                );
            }


            if (!string.IsNullOrEmpty(
                    text.Description))
            {
                builder.AppendLine(
                    text.Description
                );
            }
        }


        // ========================================================
        // 4 названия разделов
        // ========================================================

        foreach (MapGroup group in
                 Enum.GetValues(typeof(MapGroup)))
        {
            string groupName =
                NorwayMapTranslations.GetGroupName(
                    group,
                    language
                );


            if (!string.IsNullOrEmpty(groupName))
            {
                builder.AppendLine(
                    groupName
                );
            }
        }


        return builder.ToString();
    }


    // ============================================================
    // Выбор шрифта
    // ============================================================

    private TMP_FontAsset GetFont(
        AppLanguage language)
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


    // ============================================================
    // Проверка режима Font Asset
    // ============================================================

    private bool CheckFontMode(
        TMP_FontAsset font)
    {
        if (font == null)
            return false;


        if (font.atlasPopulationMode ==
            AtlasPopulationMode.Static)
        {
            Debug.LogError(
                $"Font '{font.name}' имеет " +
                $"Atlas Population Mode = Static.\n" +
                $"Для этого прогрева установи Dynamic."
            );

            return false;
        }


        return true;
    }
}