using UnityEngine;
using UnityEngine.UI;

public class ScoreView : MonoBehaviour
{
    bool countstart=false;
    public float moveSpeed = 2.0f;  // 上昇スピード
    public float lifeTime = 0.4f;   // 消えるまでの時間（余韻の長さ）
    [Range(0, 1)] public float fadetime=0f; //0なら一気に消える　0.5なら半分の時間が経過した後から消え始める

    private float timer = 0f;
    [SerializeField] GameObject Images;
    [SerializeField] Text scoretypetext;
    [SerializeField] Text scoretext;
    public TargetAll targetAll;
    void Update()
    {
        if(countstart)
        {
            timer += Time.deltaTime;

            // 1. 真上に向かって等速で移動させる
            transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);

            // 2. 消滅に向けて、だんだん透明（フェードアウト）にするロジック
            float progress;
            if (lifeTime * (1 - fadetime) > timer) progress = 1f;
            else if (lifeTime < timer) progress = 0f;
            else progress = 1 - ((timer - lifeTime * (1 - fadetime)) / (lifeTime * fadetime));
            Color newColor = scoretypetext.color;
            newColor.a = Mathf.Lerp(1.0f, 0.0f, progress); // アルファ値を1から0へ
            if (lifeTime < timer)
            {
                countstart = false;
                targetAll.DeSpawn();
            }
        }
        
    }
    public void Set(ScoreType scoreType,int score)
    {
        Images.SetActive(false);
        scoretypetext.gameObject.SetActive(true);
        scoretext.gameObject.SetActive(true);
        switch (scoreType){
            case ScoreType.None:
                scoretypetext.gameObject.SetActive(false);
                break;
            case ScoreType.EXCELLENT:
                scoretypetext.color = Color.red;
                scoretypetext.text = "EXCELLENT!";
                break;
            case ScoreType.GREAT:
                scoretypetext.color = new Color32(255,128,0,255);
                scoretypetext.text = "GREAT";
                break;
            case ScoreType.GOOD:
                scoretypetext.color = Color.green;
                scoretypetext.text = "GOOD";
                break;
            case ScoreType.COOL:
                scoretypetext.color = new Color32(0, 255, 255, 255);
                scoretypetext.text = "COOL";
                break;
            case ScoreType.MISS:
                scoretypetext.color = Color.black;
                scoretypetext.text = "MISS...";
                break;
            case ScoreType.FAILED:
                scoretypetext.color = Color.blue;
                scoretypetext.text = "FAILED..";
                break;
            case ScoreType.THROUGH:
                scoretypetext.color = new Color32(255, 128, 0, 255);
                scoretypetext.text = "THROUGH";
                break;
            default:
                Debug.LogError("ここは通らない");
                break;
        }
        string scorestr = "";
        if (score == 0) scoretext.gameObject.SetActive(false);
        else if (score > 0) scorestr += "+";
        scorestr += score.ToString("0");
        scoretext.text = scorestr;
        countstart = true;
    }
}