using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class TargetAll : MonoBehaviour
{
    //‚±‚±‚Å’²®‚ðs‚¤
    double setwarmuptime = 0.5;

    bool isStart=false;
    bool isWarmup = true;
    protected double warmuptime;
    public double viewsecond;
    protected double nowtime;
    public Image timeimage;
    public Transform trashplace;
    protected ScoreView scoreView;
    protected bool tap = false;
    private void Update()
    {
        if(isStart&&!tap)
        {
            if(isWarmup)
            {
                warmuptime += Time.deltaTime;
                if(warmuptime>setwarmuptime)
                {
                    isWarmup = false;
                    nowtime = warmuptime - setwarmuptime;
                }
            }
            else
            {
                nowtime += Time.deltaTime;
                timeimage.fillAmount = (float)(1.0 - (nowtime / viewsecond));
                if (nowtime > viewsecond)
                {
                    TargetThrough();
                }
            }
        }
    }
    public void TargetAllSet()
    {
        scoreView = gameObject.transform.Find("Texts").GetComponent<ScoreView>();
        scoreView.targetAll = this;
    }
    public virtual void TargetTap()
    {
        
    }
    public virtual void DeSpawn()
    {
        gameObject.SetActive(false);
        gameObject.transform.SetParent(trashplace);

    }
    public virtual void TargetActive()
    {
        TargetAllSet();
        gameObject.SetActive(true);
        isStart = true;
        warmuptime = 0;
        nowtime =0;
    }
    public virtual void TargetThrough()
    {

    }
    public virtual void RainbowTarget(List<TargetAll> sendlist,TimeStamp timestamp)
    {
        Debug.LogError("‚±‚±‚Í’Ê‚ç‚È‚¢‚Í‚¸");
    }
    public virtual float GetBasePoint()
    {
        Debug.LogError("‚±‚±‚Í’Ê‚ç‚È‚¢‚Í‚¸");
        return 0f;
    }
    public virtual float GetPoint(float time)
    {
        Debug.LogError("‚±‚±‚Í’Ê‚ç‚È‚¢‚Í‚¸");
        return 0f;
    }
}
