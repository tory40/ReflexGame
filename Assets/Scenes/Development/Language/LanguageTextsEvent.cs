using System;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class LanguageTextsEvent : MonoBehaviour
{
    [Header("イベントを追加")] // インスペクターに見出しを付けて見やすくできます
    public List<EventTexts> events = new List<EventTexts>();
    LanguageText languageText;
    private void OnValidate()
    {
        StartValidate();
    }

    public void StartValidate()
    {
        if (languageText == null) languageText = GetComponent<LanguageText>();
    }

    public void EventTextView(string eventname)
    {
        foreach(var eve in events)
        {
            if(eve.eventname==eventname)
            {
                TextView(eve);
                return;
            }
        }
        Debug.LogError("そのイベント名は存在してない");
    }
    public void EventTextViewAt(int eventnum)
    {
        if (eventnum < events.Count) TextView(events[eventnum]);
        else Debug.LogError("その番号は存在してない");
    }
    public void TextView(EventTexts eventTexts)
    {
        // 1. デフォルト言語の書き換え（元のインスタンスを直接渡す）
        Merge(eventTexts.defalutTexts, languageText.defalutlanguage);

        // 2. サポート言語の書き換え
        for (int i = 0; i < languageText.addlanguage.Count; i++)
        {
            foreach (EventText eventText in eventTexts.eventTexts)
            {
                if (eventText.language == languageText.addlanguage[i].language)
                {
                    // ⭕ リストの「i番目の実体」を直接関数に渡して中身を書き換えさせる
                    Merge(eventText, languageText.addlanguage[i]);
                    break;
                }
            }
        }

        languageText.LanguageChange(AllLanguage.uselanguage);
    }

    // ⭕ 戻り値を void (なし) にし、受け取ったクラスの中身を直接書き換える
    public void Merge(EventText fromEventText, Language toLanguage)
    {
        // 引数で渡された Language クラスの実体のテキストを直接上書きする
        toLanguage.languagetext = fromEventText.languagetext;
    }
}
[Serializable]
public class EventTexts : ISerializationCallbackReceiver
{
    [HideInInspector] public LanguageSetting config; // インスペクターをスッキリさせるため非表示を推奨
    public string eventname;

    [Header("デフォルト言語を設定")]
    public EventText defalutTexts = new EventText();

    [Header("サポート言語を設定")]
    public List<EventText> eventTexts = new List<EventText>();

    public void OnBeforeSerialize()
    {
        // 1. すでに初期化済みなら、2回目以降は何もしない（超重要）
        if (config != null) return;

        config = LanguageSetting.Instance;
        if (config == null) return;

        // デフォルト言語を設定
        defalutTexts.language = config.defalutLanguages.language;

        // 2. --- 無限増殖・文字消滅の対策：既存の入力済みテキストをDictionaryに一時退避 ---
        Dictionary<SystemLanguage, string> textCache = new Dictionary<SystemLanguage, string>();
        foreach (var text in eventTexts)
        {
            if (!textCache.ContainsKey(text.language))
            {
                textCache.Add(text.language, text.languagetext);
            }
        }

        // 3. リストを一度クリアして、マスター設定（LanguageSetting）通りに並び替える
        eventTexts.Clear();

        // 4. 再構築しつつ、退避していたテキストを復元
        foreach (var support in config.supportedLanguages)
        {
            EventText text = new EventText();
            text.language = support.language;

            // もし過去に入力したテキストがあれば、それをそのまま戻す
            if (textCache.ContainsKey(support.language))
            {
                text.languagetext = textCache[support.language];
            }

            eventTexts.Add(text);
        }
    }

    public void OnAfterDeserialize()
    {
        // 空でOK
    }
}
[Serializable]
public class  EventText
{
    [Header("言語を設定")] // インスペクターに見出しを付けて見やすくできます
    public SystemLanguage language = new SystemLanguage();
    [TextArea(3, 10)] // 最小3行、最大10行の入力エリアを表示
    [SerializeField] public string languagetext;
}
