using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events; // これが必要
using UnityEngine.EventSystems;

public class HoldButton : MonoBehaviour
{
    [SerializeField] private Text text;
    [SerializeField] private Slider slider;
    [SerializeField] private Image normalimage;
    [SerializeField] private Image progressimage;
    [SerializeField] private double holdTime = 1;
    [Header("指定時間長押しされなかった場合に発動します")]
    public UnityEvent onLongPressCancel;
    [Header("指定時間長押しされてなおかつ離したタイミングで発動します")]
    public UnityEvent onLongPress;
    [Header("指定時間長押しされた瞬間に発動します")]
    public UnityEvent onLongPressComplete;
    [SerializeField] private Color normalcolor = Color.white;    // 未達成時（赤）
    [SerializeField] private Color progresscolor = Color.gray; // 達成時（黄色）
    [Header("通常テキスト")] // インスペクターに見出しを付けて見やすくできます
    [TextArea(3, 10)][SerializeField] string normaltext;
    [Header("進行中テキスト")] // インスペクターに見出しを付けて見やすくできます
    [TextArea(3, 10)][SerializeField] string progresstext;

    private bool isPressed = false;
    private double nowtime;

    private bool isThresholdExceeded = false;

    private void Awake()
    {
        normalimage.color = normalcolor;
        progressimage.color = progresscolor;
        text.text = normaltext;
    }
    // UIのEvent Triggerなどで呼び出す
    public void OnPointerDown() 
    {
        isPressed = true;
        nowtime = 0;
        text.text = progresstext;
    }
    public void OnPointerUp()
    {
        if(isThresholdExceeded)
        {
            onLongPressComplete.Invoke();
        }
        else
        {
            onLongPressCancel.Invoke();
        }
            ResetStatus();
    }

    void Update()
    {
        if (isPressed&&!isThresholdExceeded)
        {
            nowtime += Time.deltaTime;
            slider.value =(float)(nowtime/holdTime);
            if (nowtime >= holdTime)
            {
                isThresholdExceeded = true;
                // 登録された関数を実行
                onLongPress.Invoke();
            }
        }
    }
    public void ResetStatus()
    {
        isPressed = false;
        isThresholdExceeded = false;
        nowtime = 0f;
        slider.value = 0f;
        text.text = normaltext;
    }
}
