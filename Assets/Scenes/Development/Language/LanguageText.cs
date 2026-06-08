using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
[Serializable]
public class LanguageText : MonoBehaviour
{
    Language lang=new Language();
    [Header("デフォルト言語を設定")] // インスペクターに見出しを付けて見やすくできます
    public Language defalutlanguage = new Language();
    [Header("追加言語を設定")] // インスペクターに見出しを付けて見やすくできます
    public List<Language> addlanguage=new List<Language>();
    [SerializeField] private Text viewtext;
    // インスペクターで変更があった時に自動同期したい場合は OnValidate を使う
    private void OnValidate()
    {
        StartValidate();
    }

    public void StartValidate()
    {
        if (viewtext == null) viewtext = GetComponent<Text>();

        var config = LanguageSetting.Instance;
        if (config == null) return;

        SyncLanguages(config.defalutLanguages, config.supportedLanguages);
    }

    private void SyncLanguages(Fonts defalut, List<Fonts> addList)
    {
        // デフォルトの同期
        if (defalutlanguage == null) defalutlanguage = new Language();
        defalutlanguage.language = defalut.language;
        defalutlanguage.languagefont = defalut.font;

        // --- ここが重要：既存の「翻訳テキスト」を退避させる ---
        // 言語(SystemLanguage)をキーにして、入力済みのテキストを一時保存
        Dictionary<SystemLanguage, string> textCache = new Dictionary<SystemLanguage, string>();
        foreach (var lang in addlanguage)
        {
            if (!textCache.ContainsKey(lang.language))
                textCache.Add(lang.language, lang.languagetext);
        }

        // --- リストを一度空にする（これで増殖を物理的に防ぐ） ---
        addlanguage.Clear();

        // --- マスター設定に従って再構築 ---
        foreach (var font in addList)
        {
            Language lang = new Language();
            lang.language = font.language;
            lang.languagefont = font.font;

            // 退避させていたテキストがあれば復元する
            if (textCache.ContainsKey(font.language))
            {
                lang.languagetext = textCache[font.language];
            }

            addlanguage.Add(lang);
        }
    }
    public void LanguageChange(SystemLanguage needlanguage)
    {
        // もし何らかの理由で空だったら、その場で取得（念のためのバックアップ）
        if (viewtext == null) viewtext = GetComponent<Text>();

        // それでも見つからなければ、エラーにならないよう中断する
        if (viewtext == null) return;

        Language language = SearchLanguage(needlanguage);

        viewtext.font = language.languagefont;
        viewtext.text = language.languagetext;
    }
    Language SearchLanguage(SystemLanguage needlanguage)
    {
        foreach(var language in addlanguage)
        {
            if(language.language==needlanguage)
            {
                return language;
            }
        }
        return defalutlanguage;
    }
}

