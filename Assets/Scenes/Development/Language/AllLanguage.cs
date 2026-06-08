using UnityEngine;

public class AllLanguage : MonoBehaviour
{
    LanguageText[] languages => FindObjectsByType<LanguageText>(
        FindObjectsInactive.Include, // これで「閉じているUI」も見つけられます
        FindObjectsSortMode.None
    );
    public static SystemLanguage uselanguage => Application.systemLanguage;
    //英語のデバッグ用
    //public static SystemLanguage uselanguage => SystemLanguage.Korean;
    public static AllLanguage Instance { get; private set; }

    Font font;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SetLanguageAll();

            var config = LanguageSetting.Instance;
            if (config == null) font= null;
            foreach (var language in config.supportedLanguages)
            {
                if (language.language == uselanguage)
                {
                    font= language.font;
                    return;
                }
            }
            font= config.defalutLanguages.font;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void SetLanguageAll()
    {
        foreach(var text in languages)
        {
            text.LanguageChange(uselanguage);
        }
    }
    public Font GetFont => font;
}
