using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeStamp : MonoBehaviour
{
    float[] difficultyRates = { 0.7f, 0.6f, 0.55f, 0.5f, 0.45f, 0.4f, 0.35f, 0.31f, 0.28f, 0.25f };
    float[] rushTimeList = { 0f, 0f, 2f, 2f, 4f, 4f, 5f, 6f, 7f, 8f};
    public double basetime=30;
    public double timestamp;
    public int objcount; 
    public List<TimeStampPiece> pieces = new List<TimeStampPiece>();
    TargetColorType[] colortypes = {TargetColorType .Green, TargetColorType.Red , TargetColorType.Black, TargetColorType.Blue , TargetColorType.Orange ,
        TargetColorType.Indigo , TargetColorType.Yellow , TargetColorType.Purple , TargetColorType.White , TargetColorType.Rainbow };
    [SerializeField] TargetInstance instance;
    [SerializeField] Transform hideplace;
    [SerializeField] Transform trashplace;
    [SerializeField] GameObject gamepanel;
    [SerializeField] GameObject stagepanel;
    //colortypeは１色なら0、１０色なら9
    public void CreateTimeStamp(int diff,int colortype)
    {
        objcount = 0;
        pieces.Clear() ;
        timestamp = 0;
        float rushTime = rushTimeList[Random.Range(0, rushTimeList.Length)];
        // 1. ラッシュが終わるタイミングを決定 (15～25秒)
        float rushEnd = Random.Range(15f, 25f);

        // 2. 開始時間を逆算
        float rushStart = rushEnd - rushTime;

        float CalmEnd = rushEnd + (rushTime / 2);

        NowMode nowMode = NowMode.Normal;
        while (timestamp<basetime)
        {
            float addtime;
            float minrandom = 2f;
            float maxrandom = 3f;

            switch (nowMode)
            {
                case NowMode.Normal:
                    addtime= Random.Range(minrandom, maxrandom) * difficultyRates[diff];
                    timestamp += addtime;
                    if (timestamp > rushStart && timestamp < rushEnd) nowMode = NowMode.Rush;
                    break;
                case NowMode.Rush:
                    addtime = Random.Range(minrandom, maxrandom) * difficultyRates[diff]/2;
                    timestamp += addtime;
                    if (timestamp > rushEnd) nowMode = NowMode.Calm;
                    break;
                case NowMode.Calm:
                    addtime = Random.Range(minrandom, maxrandom) * difficultyRates[diff]*2;
                    timestamp += addtime;
                    if (timestamp > CalmEnd) nowMode = NowMode.Normal;
                    break;
                default:
                    Debug.LogError("ここは通らないはず");
                    break;
            }
            if (timestamp > basetime) break;
            TimeStampPiece stampPiece = new TimeStampPiece();
            stampPiece.time = timestamp;
            stampPiece.type = colortypes[Random.Range(0,colortype+1)];
            TargetInstance targetInstance= Instantiate(instance,hideplace,false);
            stampPiece.target = targetInstance.TarInstance(stampPiece.type,trashplace);
            if (stampPiece.type== TargetColorType.Rainbow)
            {
                for(int i=0;i<3;++i)
                {
                    TargetColorType holdcolor= colortypes[Random.Range(0, 9)];
                    stampPiece.holdcolors.Add(holdcolor);//虹を含まない
                    TargetInstance holdtargetInstance = Instantiate(instance, hideplace, false);
                    stampPiece.holdtargets.Add(holdtargetInstance.TarInstance(holdcolor, trashplace));
                }
                stampPiece.target.RainbowTarget(stampPiece.holdtargets,this);
            }
            pieces.Add(stampPiece);
        }
        time = 0;
        timestart = false;
        stagepanel.SetActive(false);
        gamepanel.SetActive(true);
        objcount = hideplace.transform.childCount;
        StartTime();
    }
    float time = 0;
    bool timestart = false;
    [ContextMenu("TimerStart")]
    public void StartTime()
    {
        time = 0;
        timestart = true;
    }
    private void Update()
    {
        if(timestart)
        {
            time += Time.deltaTime;
            for (int i = pieces.Count - 1; i >= 0; --i)
            {
                if(time< pieces[0].time)
                {
                    break;
                }
                bool isSuccess= TrySpawn(pieces[0].target.gameObject);
                if(isSuccess) pieces[0].target.TargetActive();
                pieces.RemoveAt(0);
            }
            if(objcount<= trashplace.transform.childCount)
            {
                EndGame();
            }
        }
    }
    public void EndGame()
    {
        timestart = false;
        objcount = 0;
        Debug.Log("ゲーム終了");
        ScoreManager.Instance.Result();
        foreach (Transform target in trashplace)
        {
            Destroy(target.gameObject);
        }
    }
    public void SpawnForce(List<TargetAll> sendlist)
    {
        foreach(var target in sendlist)
        {
            bool isSuccess = TrySpawn(target.gameObject);
            if (isSuccess) target.TargetActive();
        }
    }
    [SerializeField] List<Transform> spawntrans;
    List<Transform> remaintrans = new List<Transform>();
    bool TrySpawn(GameObject obj)
    {
        bool success;
        remaintrans.Clear();
        foreach(var trans in spawntrans)
        {
            if(trans.childCount==0)
            {
                remaintrans.Add(trans);
            }
        }
        if (remaintrans.Count > 0)
        {
            obj.transform.SetParent(remaintrans[Random.Range(0, remaintrans.Count)]);
            //obj.transform.localScale = Vector3.one; //サイズが変わった場合ここを実行する
            success = true; 
        }
        else
        {
            obj.SetActive(false);
            success = false;
        }
        return success;
    }
    public void ResetGame()
    {
        timestart = false;
        objcount = 0;
        Debug.Log("ゲーム終了");
        foreach (var target in pieces)
        {
            foreach(var holdtarget in target.holdtargets)
            {
                Destroy(holdtarget.gameObject);
            }
            Destroy(target.target.gameObject);
        }
        foreach (var trans in spawntrans)
        {
            foreach(Transform t in trans)
            {
                Destroy(t.gameObject);
            }
        }
        foreach (Transform target in trashplace)
        {
            Destroy(target.gameObject);
        }
    }

}
public class TimeStampPiece
{
    public double time;
    public TargetColorType type;
    public List<TargetColorType> holdcolors=new List<TargetColorType>();
    public TargetAll target;
    public List<TargetAll> holdtargets=new List<TargetAll>();
}
public enum NowMode
{ 
    Normal,
    Rush,
    Calm
}
