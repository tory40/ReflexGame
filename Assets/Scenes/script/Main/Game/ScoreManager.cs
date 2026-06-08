using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public int color=0;
    public int difficalut=0;
    public string stagename="";
    public float resulttarget=70f;//何％以上でクリア判定か

    public static ScoreManager Instance;
    public float nowscore=0;
    public int maxscore = 0;
    [SerializeField] Text scoretext;
    [SerializeField] Text resulttext;
    [SerializeField] Text stagetext;
    [SerializeField] GameObject gamepanel;
    [SerializeField] GameObject resultpanel;

    [SerializeField] UpdateSlider slider;
    [SerializeField] Text nowscoretext;
    private void Awake()
    {
        // シングルトン化の処理
        if (Instance == null)
        {
            Instance = this;
            // シーン遷移時にこのオブジェクトを破棄しないようにする
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // 既にインスタンスが存在する場合、新しいインスタンスを破棄
            Destroy(gameObject);
            return;
        }
    }
    public void ScoreReset()
    {
        nowscore = 0;
        maxscore = 0;
        nowscoretext.text = nowscore.ToString("0");
    }
    public void AddNowscore(float score)
    {
        nowscore += score;
        nowscoretext.text = nowscore.ToString("0");
    }
    public void AddMaxscore(int score)
    {
        maxscore += score;
    }

    public void Result()
    {
        float result = nowscore / maxscore * 100;
        gamepanel.SetActive(false);
        resultpanel.SetActive(true);
        scoretext.text = $"{(int)nowscore}/{maxscore}";
        resulttext.text = $"{result.ToString("0.0")}%";
        stagetext.text = stagename;
        slider.m_Threshold = resulttarget / 100f;
        slider.value = nowscore / maxscore;

        if (result>resulttarget)
        {
            for(int i=0;i<=difficalut;++i)
            {
                Memory.Instance.clearcheker.stageclears[color].clearDatas[i] = StageState.Clear;
                if(color != 9&& Memory.Instance.clearcheker.stageclears[color+1].clearDatas[i] == StageState.Lock)
                {
                    Memory.Instance.clearcheker.stageclears[color+1].clearDatas[i] = StageState.UnLock;
                }
            }
            Memory.Instance.ClearSave();
        }
    }
}
