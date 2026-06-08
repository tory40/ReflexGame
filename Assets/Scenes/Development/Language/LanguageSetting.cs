using UnityEngine;
using System.Collections.Generic;
using System;

[CreateAssetMenu(fileName = "LocalizationConfig", menuName = "Localization/Config")]

public class LanguageSetting : ScriptableObject
{
    [Header("基本言語")]
    public Fonts defalutLanguages;
    [Header("サポートする追加言語リスト")]
    public List<Fonts> supportedLanguages;

    // どこからでも参照できるように Resources.Load 等で取得する仕組み
    private static LanguageSetting _instance;
    public static LanguageSetting Instance
{
    get
    {
        if (_instance == null)
        {
            _instance = Resources.Load<LanguageSetting>("LocalizationConfig");

            // エディタ実行中かつファイルが見つからない場合、自動生成する（任意）
            #if UNITY_EDITOR
            if (_instance == null)
            {
                // ここで自動生成するロジックを書くことも可能
                Debug.LogWarning("LocalizationConfig が Resources フォルダに見つかりません。");
            }
            #endif
        }
        return _instance;
    }
}
}
[Serializable]
public class Fonts
{
    public SystemLanguage language;
    public Font font;
}
[Serializable]
public class Language
{
    [Header("言語を選択")]
    [SerializeField] public SystemLanguage language;
    [TextArea(3, 10)] // 最小3行、最大10行の入力エリアを表示
    [SerializeField] public string languagetext;
    [SerializeField] public Font languagefont;
}