using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class NorwayMapLanguageManager : MonoBehaviour
{
    // ============================================================
    // UI
    // ============================================================

    [Header("UI")]
    [SerializeField] private Image objectImage;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] public GameObject LanguagePanel, NorwayMap;
    [SerializeField] public List<GameObject> objectsOn;
    [SerializeField] public TMP_FontAsset JPN_font, CHN_font, EU_font;


    [Header("Instruction Text")]
    [SerializeField] private TMP_Text instructionText;

    [SerializeField] private TMP_Text citiesButtonText;
    [SerializeField] private TMP_Text architectureButtonText;
    [SerializeField] private TMP_Text coastButtonText;
    [SerializeField] private TMP_Text natureButtonText;

    [Header("Language Button Image")]
    [SerializeField] private Image languageButtonImage;

    [SerializeField] private Sprite norskSprite;
    [SerializeField] private Sprite englishSprite;
    [SerializeField] private Sprite deutschSprite;
    [SerializeField] private Sprite frenchSprite;
    [SerializeField] private Sprite spanishSprite;
    [SerializeField] private Sprite italianSprite;
    [SerializeField] private Sprite dutchSprite;
    [SerializeField] private Sprite russianSprite;
    [SerializeField] private Sprite polishSprite;
    [SerializeField] private Sprite portugueseSprite;
    [SerializeField] private Sprite chineseSprite;
    [SerializeField] private Sprite japaneseSprite;

    [Header("Instruction Fonts")]
    [SerializeField] private TMP_FontAsset EU_instruction_font;
    [SerializeField] private TMP_FontAsset CHN_instruction_font;
    [SerializeField] private TMP_FontAsset JPN_instruction_font;


    [Header("Map Object Texts")]
    [SerializeField] private TMP_Text[] mapObjectTexts;
    //[SerializeField] private TMP_Text groupText;

    // ============================================================
    // CITIES IMAGES
    // ============================================================

    [Header("Cities")]
    [SerializeField] private Sprite bergenImage;
    [SerializeField] private Sprite stavangerImage;
    [SerializeField] private Sprite alesundImage;
    [SerializeField] private Sprite kristiansandImage;
    [SerializeField] private Sprite osloImage;
    [SerializeField] private Sprite trondheimImage;
    [SerializeField] private Sprite narvikImage;
    [SerializeField] private Sprite svolvaerImage;
    [SerializeField] private Sprite tromsoImage;
    [SerializeField] private Sprite altaImage;

    // ============================================================
    // ARCHITECTURE AND HERITAGE IMAGES
    // ============================================================

    [Header("Architecture and Heritage")]
    [SerializeField] private Sprite bryggenImage;
    [SerializeField] private Sprite swordsInRockImage;
    [SerializeField] private Sprite osloOperaHouseImage;
    [SerializeField] private Sprite borgundStaveChurchImage;
    [SerializeField] private Sprite nidarosCathedralImage;
    [SerializeField] private Sprite arcticCathedralImage;
    [SerializeField] private Sprite rockArtInAltaImage;
    [SerializeField] private Sprite northernLightsCathedralImage;

    // ============================================================
    // COAST AND SCENIC ROADS IMAGES
    // ============================================================

    [Header("Coast and Scenic Roads")]
    [SerializeField] private Sprite northCapeImage;
    [SerializeField] private Sprite lindesnesLighthouseImage;
    [SerializeField] private Sprite kjeungskjaerLighthouseImage;
    [SerializeField] private Sprite glapenLighthouseImage;
    [SerializeField] private Sprite slettnesLighthouseImage;
    [SerializeField] private Sprite trollstigenImage;
    [SerializeField] private Sprite atlanticOceanRoadImage;

    // ============================================================
    // NATURE AND LEGENDS IMAGES
    // ============================================================

    [Header("Nature and Legends")]
    [SerializeField] private Sprite pulpitRockImage;
    [SerializeField] private Sprite trolltungaImage;
    [SerializeField] private Sprite kjeragboltenImage;
    [SerializeField] private Sprite jutlamannenImage;
    [SerializeField] private Sprite jotunheimenImage;
    [SerializeField] private Sprite folgefonnaImage;
    [SerializeField] private Sprite torghattenImage;
    [SerializeField] private Sprite sevenSistersImage;
    [SerializeField] private Sprite svartisenImage;
    [SerializeField] private Sprite beisfjordgubbenImage;
    [SerializeField] private Sprite trollholmsundImage;

    // ============================================================
    // LANGUAGE
    // ============================================================

    private const string LanguageKey = "SelectedLanguage";

    [SerializeField]
    private AppLanguage defaultLanguage = AppLanguage.English;

    private AppLanguage currentLanguage;

    // ============================================================
    // DATABASE
    // ============================================================

    private readonly Dictionary<MapObjectId, MapObjectData> objects =
        new Dictionary<MapObjectId, MapObjectData>();

    private readonly Dictionary<MapGroup, List<MapObjectId>> groups =
        new Dictionary<MapGroup, List<MapObjectId>>();

    private void Awake()
    {
        LoadLanguage();
        BuildDatabase();

        UpdateCategoryButtonTexts();
        UpdateMapObjectTexts();
        UpdateInstructionText();
    }

    // ============================================================
    // LANGUAGE
    // ============================================================

    private void LoadLanguage()
    {
        int savedLanguage = PlayerPrefs.GetInt(
            LanguageKey,
            (int)defaultLanguage
        );

        if (Enum.IsDefined(typeof(AppLanguage), savedLanguage))
            currentLanguage = (AppLanguage)savedLanguage;
        else
            currentLanguage = defaultLanguage;
    }

    private void SetLanguage(AppLanguage language)
    {
        currentLanguage = language;


        TMP_FontAsset selectedFont;
        TMP_FontAsset selectedInstructionFont;

        float selectedFontSize;
        float selectedInstructionFontSize;

        switch (language)
        {
            case AppLanguage.Chinese:
                selectedFont = CHN_font;
                selectedInstructionFont = CHN_instruction_font;
                selectedFontSize = 75f;
                selectedInstructionFontSize = 95f;
                break;

            case AppLanguage.Japanese:
                selectedFont = JPN_font;
                selectedInstructionFont = JPN_instruction_font;
                selectedFontSize = 64f;
                selectedInstructionFontSize = 95f;
                break;

            default:
                selectedFont = EU_font;
                selectedInstructionFont = EU_instruction_font;
                selectedFontSize = 70f;
                selectedInstructionFontSize = 95f;
                break;
        }

        titleText.font = selectedFont;
        titleText.fontSize = selectedFontSize;
        descriptionText.font = selectedFont;
        foreach (var a in mapObjectTexts) 
        {
            a.font = selectedFont;
        }
        citiesButtonText.font = selectedFont;
        architectureButtonText.font = selectedFont;
        coastButtonText.font = selectedFont;
        natureButtonText.font = selectedFont;
        if (instructionText != null)
        {
            instructionText.font = selectedInstructionFont;
            instructionText.fontSize = selectedInstructionFontSize;
        }

            UpdateCategoryButtonTexts();
        UpdateMapObjectTexts();
        UpdateLanguageButtonImage();
        UpdateInstructionText();

        PlayerPrefs.SetInt(LanguageKey, (int)language);
        PlayerPrefs.Save();
    }
    private void UpdateCategoryButtonTexts()
    {
        SetCategoryText(
            citiesButtonText,
            NorwayMapTranslations.GetGroupName(
                MapGroup.Cities,
                currentLanguage
            )
        );

        SetCategoryText(
            architectureButtonText,
            NorwayMapTranslations.GetGroupName(
                MapGroup.ArchitectureAndHeritage,
                currentLanguage
            )
        );

        SetCategoryText(
            coastButtonText,
            NorwayMapTranslations.GetGroupName(
                MapGroup.CoastAndScenicRoads,
                currentLanguage
            )
        );

        SetCategoryText(
            natureButtonText,
            NorwayMapTranslations.GetGroupName(
                MapGroup.NatureAndLegends,
                currentLanguage
            )
        );

    }
    private void UpdateMapObjectTexts()
    {
        if (mapObjectTexts == null)
            return;

        foreach (TMP_Text textObject in mapObjectTexts)
        {
            if (textObject == null)
                continue;

            string objectName = textObject.gameObject.name;

            // Убираем "_Text"
            if (objectName.EndsWith("_Text"))
            {
                objectName = objectName.Substring(
                    0,
                    objectName.Length - "_Text".Length
                );
            }

            // Например:
            // STAVANGER_Text -> STAVANGER
            // PULPIT ROCK_Text -> PULPIT ROCK

            foreach (KeyValuePair<MapObjectId, MapObjectData> pair in objects)
            {
                MapObjectData data = pair.Value;

                string englishTitle =
                    data.GetText(AppLanguage.English).Title;

                if (englishTitle.ToUpperInvariant() ==
                    objectName.ToUpperInvariant())
                {
                    LanguageText translatedText =
                        data.GetText(currentLanguage);

                    textObject.text = translatedText.Title;

                    textObject.GetComponentInParent<TextPlateAutoSize>()
                        ?.Refresh();

                    break;
                }
            }
        }
    }
    private void UpdateInstructionText()
    {
        if (instructionText == null)
            return;

        switch (currentLanguage)
        {
            case AppLanguage.Norsk:
                instructionText.text =
                    "Utforsk Norge i 3D!\n\n" +
                    "1. Løft opp nettbrettet og rett det mot kartet.\n" +
                    "2. Beveg det sakte fra venstre mot høyre til 3D-kartet vises.\n" +
                    "3. Trykk på 3D-objektene for å lære mer.";
                break;

            case AppLanguage.English:
                instructionText.text =
                    "Explore Norway in 3D!\n\n" +
                    "1. Pick up the tablet and point it at the map.\n" +
                    "2. Slowly move it from left to right until the 3D map appears.\n" +
                    "3. Tap the 3D objects to learn more.";
                break;

            case AppLanguage.Deutsch:
                instructionText.text =
                    "Entdecke Norwegen in 3D!\n\n" +
                    "1. Nimm das Tablet in die Hand und richte es auf die Karte.\n" +
                    "2. Bewege es langsam von links nach rechts, bis die 3D-Karte erscheint.\n" +
                    "3. Tippe auf die 3D-Objekte, um mehr zu erfahren.";
                break;

            case AppLanguage.French:
                instructionText.text =
                    "Explorez la Norvège en 3D!\n\n" +
                    "1. Prenez la tablette et dirigez-la vers la carte.\n" +
                    "2. Déplacez-la lentement de gauche à droite jusqu’à ce que la carte en 3D apparaisse.\n" +
                    "3. Touchez les objets en 3D pour en savoir plus.";
                break;

            case AppLanguage.Spanish:
                instructionText.text =
                    "¡Explora Noruega en 3D!\n\n" +
                    "1. Coge la tableta y apunta hacia el mapa.\n" +
                    "2. Muévela lentamente de izquierda a derecha hasta que aparezca el mapa en 3D.\n" +
                    "3. Toca los objetos en 3D para saber más.";
                break;

            case AppLanguage.Italian:
                instructionText.text =
                    "Esplora la Norvegia in 3D!\n\n" +
                    "1. Prendi il tablet e puntalo verso la mappa.\n" +
                    "2. Muovilo lentamente da sinistra a destra finché non appare la mappa in 3D.\n" +
                    "3. Tocca gli oggetti in 3D per saperne di più.";
                break;

            case AppLanguage.Dutch:
                instructionText.text =
                    "Ontdek Noorwegen in 3D!\n\n" +
                    "1. Pak de tablet op en richt deze op de kaart.\n" +
                    "2. Beweeg de tablet langzaam van links naar rechts totdat de 3D-kaart verschijnt.\n" +
                    "3. Tik op de 3D-objecten voor meer informatie.";
                break;

            case AppLanguage.Russian:
                instructionText.text =
                    "Исследуй Норвегию в 3D!\n\n" +
                    "1. Возьми планшет в руки и наведи его на карту.\n" +
                    "2. Медленно перемещай его слева направо, пока не появится 3D-карта.\n" +
                    "3. Нажимай на 3D-объекты, чтобы узнать больше.";
                break;

            case AppLanguage.Polish:
                instructionText.text =
                    "Odkryj Norwegię w 3D!\n\n" +
                    "1. Weź tablet do ręki i skieruj go na mapę.\n" +
                    "2. Powoli przesuwaj go od lewej do prawej, aż pojawi się mapa 3D.\n" +
                    "3. Dotknij obiektów 3D, aby dowiedzieć się więcej.";
                break;

            case AppLanguage.Chinese:
                instructionText.text =
                    "探索 3D 挪威！\n\n" +
                    "1. 拿起平板电脑，将镜头对准地图。\n" +
                    "2. 缓慢地从左向右移动平板电脑，直到 3D 地图出现。\n" +
                    "3. 点击 3D 物体，了解更多信息。";
                break;

            case AppLanguage.Japanese:
                instructionText.text =
                    "3D でノルウェーを探検しよう！\n\n" +
                    "1. タブレットを手に持ち、カメラを地図に向けてください。\n" +
                    "2. 3D マップが表示されるまで、ゆっくり左から右へ動かしてください。\n" +
                    "3. 3D オブジェクトをタップすると、詳しい情報が見られます。";
                break;

            case AppLanguage.Portuguese:
                // В предоставленном документе португальской инструкции нет.
                // Пока используем английскую.
                instructionText.text =
                    "Explore a Noruega em 3D!\n\n" +
                    "1. Pegue no tablet e aponte-o para o mapa.\n" +
                    "2. Mova-o lentamente da esquerda para a direita até aparecer o mapa em 3D.\n" +
                    "3. Toque nos objetos em 3D para saber mais.";
                break;
        }
    }
  

    private void SetCategoryText(
    TMP_Text textObject,
    string value)
    {
        if (textObject == null)
            return;

        textObject.text = value;

        textObject
            .GetComponentInParent<CategoryButtonAutoSize>()
            ?.Refresh();
    }
    public LanguageText GetLocalizedText(
        MapObjectId objectId,
        AppLanguage language)
    {
        if (objects.TryGetValue(
                objectId,
                out MapObjectData data))
        {
            return data.GetText(language);
        }

        return null;
    }
    public void sceneRefresh() 
    {
        NorwayMap.SetActive(false);
        LanguagePanel.SetActive(true);
        foreach (var a in objectsOn)
        {
            a.SetActive(false);
        }
    }
    private void UpdateLanguageButtonImage()
    {
        if (languageButtonImage == null)
            return;

        switch (currentLanguage)
        {
            case AppLanguage.Norsk:
                languageButtonImage.sprite = norskSprite;
                break;

            case AppLanguage.English:
                languageButtonImage.sprite = englishSprite;
                break;

            case AppLanguage.Deutsch:
                languageButtonImage.sprite = deutschSprite;
                break;

            case AppLanguage.French:
                languageButtonImage.sprite = frenchSprite;
                break;

            case AppLanguage.Spanish:
                languageButtonImage.sprite = spanishSprite;
                break;

            case AppLanguage.Italian:
                languageButtonImage.sprite = italianSprite;
                break;

            case AppLanguage.Dutch:
                languageButtonImage.sprite = dutchSprite;
                break;

            case AppLanguage.Russian:
                languageButtonImage.sprite = russianSprite;
                break;

            case AppLanguage.Polish:
                languageButtonImage.sprite = polishSprite;
                break;

            case AppLanguage.Portuguese:
                languageButtonImage.sprite = portugueseSprite;
                break;

            case AppLanguage.Chinese:
                languageButtonImage.sprite = chineseSprite;
                break;

            case AppLanguage.Japanese:
                languageButtonImage.sprite = japaneseSprite;
                break;
        }

        languageButtonImage.SetNativeSize(); // только если картинки должны иметь свой размер
    }
    public void SetNorsk() => SetLanguage(AppLanguage.Norsk);
    public void SetEnglish() => SetLanguage(AppLanguage.English);
    public void SetDeutsch() => SetLanguage(AppLanguage.Deutsch);
    public void SetFrench() => SetLanguage(AppLanguage.French);
    public void SetSpanish() => SetLanguage(AppLanguage.Spanish);
    public void SetItalian() => SetLanguage(AppLanguage.Italian);
    public void SetDutch() => SetLanguage(AppLanguage.Dutch);
    public void SetRussian() => SetLanguage(AppLanguage.Russian);
    public void SetPolish() => SetLanguage(AppLanguage.Polish);
    public void SetPortuguese() => SetLanguage(AppLanguage.Portuguese);
    public void SetChinese() => SetLanguage(AppLanguage.Chinese);
    public void SetJapanese() => SetLanguage(AppLanguage.Japanese);

    // ============================================================
    // SHOW OBJECT
    // ============================================================

    public void ShowObject(MapObjectId objectId)
    {
        if (!objects.TryGetValue(objectId, out MapObjectData data))
        {
            Debug.LogError($"Map object {objectId} was not found.");
            return;
        }

        LanguageText localizedText = data.GetText(currentLanguage);

        if (objectImage != null)
            objectImage.sprite = data.Image;

        if (titleText != null)
            titleText.text = localizedText.Title;

        if (descriptionText != null)
            descriptionText.text = localizedText.Description;

        //if (groupText != null)
        //    groupText.text = NorwayMapTranslations.GetGroupName(data.Group, currentLanguage);
    }

    public string GetGroupName(MapGroup group)
    {
        return NorwayMapTranslations.GetGroupName(group, currentLanguage);
    }

    // ============================================================
    // GROUP ACCESS
    // ============================================================

    public IReadOnlyList<MapObjectId> GetObjectsInGroup(MapGroup group)
    {
        if (groups.TryGetValue(group, out List<MapObjectId> list))
            return list;

        return Array.Empty<MapObjectId>();
    }

    public void LanguagePanelOff()
    {
        LanguagePanel.SetActive(false);
        foreach (var a in objectsOn)
        {
            a.SetActive(true);
        }

        //EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
    }


    // ============================================================
    // CITIES
    // ============================================================

    public void ShowBergen() => ShowObject(MapObjectId.Bergen);
    public void ShowStavanger() => ShowObject(MapObjectId.Stavanger);
    public void ShowAlesund() => ShowObject(MapObjectId.Alesund);
    public void ShowKristiansand() => ShowObject(MapObjectId.Kristiansand);
    public void ShowOslo() => ShowObject(MapObjectId.Oslo);
    public void ShowTrondheim() => ShowObject(MapObjectId.Trondheim);
    public void ShowNarvik() => ShowObject(MapObjectId.Narvik);
    public void ShowSvolvaer() => ShowObject(MapObjectId.Svolvaer);
    public void ShowTromso() => ShowObject(MapObjectId.Tromso);
    public void ShowAlta() => ShowObject(MapObjectId.Alta);

    // ============================================================
    // ARCHITECTURE AND HERITAGE
    // ============================================================

    public void ShowBryggen() => ShowObject(MapObjectId.Bryggen);
    public void ShowSwordsInRock() => ShowObject(MapObjectId.SwordsInRock);
    public void ShowOsloOperaHouse() => ShowObject(MapObjectId.OsloOperaHouse);
    public void ShowBorgundStaveChurch() => ShowObject(MapObjectId.BorgundStaveChurch);
    public void ShowNidarosCathedral() => ShowObject(MapObjectId.NidarosCathedral);
    public void ShowArcticCathedral() => ShowObject(MapObjectId.ArcticCathedral);
    public void ShowRockArtInAlta() => ShowObject(MapObjectId.RockArtInAlta);
    public void ShowNorthernLightsCathedral() => ShowObject(MapObjectId.NorthernLightsCathedral);

    // ============================================================
    // COAST AND SCENIC ROADS
    // ============================================================

    public void ShowNorthCape() => ShowObject(MapObjectId.NorthCape);
    public void ShowLindesnesLighthouse() => ShowObject(MapObjectId.LindesnesLighthouse);
    public void ShowKjeungskjaerLighthouse() => ShowObject(MapObjectId.KjeungskjaerLighthouse);
    public void ShowGlapenLighthouse() => ShowObject(MapObjectId.GlapenLighthouse);
    public void ShowSlettnesLighthouse() => ShowObject(MapObjectId.SlettnesLighthouse);
    public void ShowTrollstigen() => ShowObject(MapObjectId.Trollstigen);
    public void ShowAtlanticOceanRoad() => ShowObject(MapObjectId.AtlanticOceanRoad);

    // ============================================================
    // NATURE AND LEGENDS
    // ============================================================

    public void ShowPulpitRock() => ShowObject(MapObjectId.PulpitRock);
    public void ShowTrolltunga() => ShowObject(MapObjectId.Trolltunga);
    public void ShowKjeragbolten() => ShowObject(MapObjectId.Kjeragbolten);
    public void ShowJutlamannen() => ShowObject(MapObjectId.Jutlamannen);
    public void ShowJotunheimen() => ShowObject(MapObjectId.Jotunheimen);
    public void ShowFolgefonna() => ShowObject(MapObjectId.Folgefonna);
    public void ShowTorghatten() => ShowObject(MapObjectId.Torghatten);
    public void ShowSevenSisters() => ShowObject(MapObjectId.SevenSisters);
    public void ShowSvartisen() => ShowObject(MapObjectId.Svartisen);
    public void ShowBeisfjordgubben() => ShowObject(MapObjectId.Beisfjordgubben);
    public void ShowTrollholmsund() => ShowObject(MapObjectId.Trollholmsund);

    // ============================================================
    // DATABASE
    // ============================================================

    private void BuildDatabase()
    {
        objects.Clear();
        groups.Clear();

        // Cities
        AddObject(MapObjectId.Bergen, MapGroup.Cities, bergenImage);
        AddObject(MapObjectId.Stavanger, MapGroup.Cities, stavangerImage);
        AddObject(MapObjectId.Alesund, MapGroup.Cities, alesundImage);
        AddObject(MapObjectId.Kristiansand, MapGroup.Cities, kristiansandImage);
        AddObject(MapObjectId.Oslo, MapGroup.Cities, osloImage);
        AddObject(MapObjectId.Trondheim, MapGroup.Cities, trondheimImage);
        AddObject(MapObjectId.Narvik, MapGroup.Cities, narvikImage);
        AddObject(MapObjectId.Svolvaer, MapGroup.Cities, svolvaerImage);
        AddObject(MapObjectId.Tromso, MapGroup.Cities, tromsoImage);
        AddObject(MapObjectId.Alta, MapGroup.Cities, altaImage);

        // Architecture and Heritage
        AddObject(MapObjectId.Bryggen, MapGroup.ArchitectureAndHeritage, bryggenImage);
        AddObject(MapObjectId.SwordsInRock, MapGroup.ArchitectureAndHeritage, swordsInRockImage);
        AddObject(MapObjectId.OsloOperaHouse, MapGroup.ArchitectureAndHeritage, osloOperaHouseImage);
        AddObject(MapObjectId.BorgundStaveChurch, MapGroup.ArchitectureAndHeritage, borgundStaveChurchImage);
        AddObject(MapObjectId.NidarosCathedral, MapGroup.ArchitectureAndHeritage, nidarosCathedralImage);
        AddObject(MapObjectId.ArcticCathedral, MapGroup.ArchitectureAndHeritage, arcticCathedralImage);
        AddObject(MapObjectId.RockArtInAlta, MapGroup.ArchitectureAndHeritage, rockArtInAltaImage);
        AddObject(MapObjectId.NorthernLightsCathedral, MapGroup.ArchitectureAndHeritage, northernLightsCathedralImage);

        // Coast and Scenic Roads
        AddObject(MapObjectId.NorthCape, MapGroup.CoastAndScenicRoads, northCapeImage);
        AddObject(MapObjectId.LindesnesLighthouse, MapGroup.CoastAndScenicRoads, lindesnesLighthouseImage);
        AddObject(MapObjectId.KjeungskjaerLighthouse, MapGroup.CoastAndScenicRoads, kjeungskjaerLighthouseImage);
        AddObject(MapObjectId.GlapenLighthouse, MapGroup.CoastAndScenicRoads, glapenLighthouseImage);
        AddObject(MapObjectId.SlettnesLighthouse, MapGroup.CoastAndScenicRoads, slettnesLighthouseImage);
        AddObject(MapObjectId.Trollstigen, MapGroup.CoastAndScenicRoads, trollstigenImage);
        AddObject(MapObjectId.AtlanticOceanRoad, MapGroup.CoastAndScenicRoads, atlanticOceanRoadImage);

        // Nature and Legends
        AddObject(MapObjectId.PulpitRock, MapGroup.NatureAndLegends, pulpitRockImage);
        AddObject(MapObjectId.Trolltunga, MapGroup.NatureAndLegends, trolltungaImage);
        AddObject(MapObjectId.Kjeragbolten, MapGroup.NatureAndLegends, kjeragboltenImage);
        AddObject(MapObjectId.Jutlamannen, MapGroup.NatureAndLegends, jutlamannenImage);
        AddObject(MapObjectId.Jotunheimen, MapGroup.NatureAndLegends, jotunheimenImage);
        AddObject(MapObjectId.Folgefonna, MapGroup.NatureAndLegends, folgefonnaImage);
        AddObject(MapObjectId.Torghatten, MapGroup.NatureAndLegends, torghattenImage);
        AddObject(MapObjectId.SevenSisters, MapGroup.NatureAndLegends, sevenSistersImage);
        AddObject(MapObjectId.Svartisen, MapGroup.NatureAndLegends, svartisenImage);
        AddObject(MapObjectId.Beisfjordgubben, MapGroup.NatureAndLegends, beisfjordgubbenImage);
        AddObject(MapObjectId.Trollholmsund, MapGroup.NatureAndLegends, trollholmsundImage);

        // Add all 12 language packs.
        NorwayMapTranslations.Apply(objects);
    }

    private void AddObject(
        MapObjectId id,
        MapGroup group,
        Sprite image)
    {
        MapObjectData data = new MapObjectData(id, group, image);

        objects[id] = data;

        if (!groups.ContainsKey(group))
            groups[group] = new List<MapObjectId>();

        groups[group].Add(id);
    }
}

// ================================================================
// LANGUAGE ENUM
// ================================================================

public enum AppLanguage
{
    Norsk = 0,
    English = 1,
    Deutsch = 2,
    French = 3,
    Spanish = 4,
    Italian = 5,
    Dutch = 6,
    Russian = 7,
    Polish = 8,
    Portuguese = 9,
    Chinese = 10,
    Japanese = 11
}

// ================================================================
// GROUP ENUM
// ================================================================

public enum MapGroup
{
    Cities,
    ArchitectureAndHeritage,
    CoastAndScenicRoads,
    NatureAndLegends
}

// ================================================================
// OBJECT ID ENUM
// ================================================================

public enum MapObjectId
{
    Bergen,
    Stavanger,
    Alesund,
    Kristiansand,
    Oslo,
    Trondheim,
    Narvik,
    Svolvaer,
    Tromso,
    Alta,

    Bryggen,
    SwordsInRock,
    OsloOperaHouse,
    BorgundStaveChurch,
    NidarosCathedral,
    ArcticCathedral,
    RockArtInAlta,
    NorthernLightsCathedral,

    NorthCape,
    LindesnesLighthouse,
    KjeungskjaerLighthouse,
    GlapenLighthouse,
    SlettnesLighthouse,
    Trollstigen,
    AtlanticOceanRoad,

    PulpitRock,
    Trolltunga,
    Kjeragbolten,
    Jutlamannen,
    Jotunheimen,
    Folgefonna,
    Torghatten,
    SevenSisters,
    Svartisen,
    Beisfjordgubben,
    Trollholmsund
}

// ================================================================
// OBJECT DATA
// ================================================================

public class MapObjectData
{
    public MapObjectId Id { get; private set; }
    public MapGroup Group { get; private set; }
    public Sprite Image { get; private set; }

    private readonly Dictionary<AppLanguage, LanguageText> texts =
        new Dictionary<AppLanguage, LanguageText>();

    public MapObjectData(
        MapObjectId id,
        MapGroup group,
        Sprite image)
    {
        Id = id;
        Group = group;
        Image = image;
    }

    public void SetTranslation(
        AppLanguage language,
        string title,
        string description)
    {
        texts[language] = new LanguageText(title, description);
    }

    public LanguageText GetText(AppLanguage language)
    {
        if (texts.TryGetValue(language, out LanguageText localizedText))
            return localizedText;

        if (texts.TryGetValue(AppLanguage.English, out LanguageText englishText))
            return englishText;

        return new LanguageText("", "");
    }
}

// ================================================================
// LANGUAGE TEXT
// ================================================================

public class LanguageText
{
    public string Title { get; private set; }
    public string Description { get; private set; }

    public LanguageText(string title, string description)
    {
        Title = title;
        Description = description;
    }
}
