using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TargetBase : TargetAll
{
    public float basepoint;
    public bool fast;

    public override void TargetTap()
    {
        tap = true;
        double odds = fast ? 1.0 - (nowtime / viewsecond) : nowtime / viewsecond;
        double score = basepoint * odds;
        Debug.Log(score);
        ScoreManager.Instance.AddNowscore((float)score);
        ScoreType type;
        if (odds>=0.9) type= ScoreType.EXCELLENT;
        else if (odds >= 0.8) type = ScoreType.GREAT;
        else if (odds >= 0.7) type = ScoreType.GOOD;
        else if (odds >= 0.5) type = ScoreType.COOL;
        else type= ScoreType.None;
        scoreView.Set(type, (int)score);
    }
    public override void TargetThrough()
    {
        scoreView.Set(ScoreType.FAILED, 0);
    }

    public override void TargetActive()
    {
        base.TargetActive();
    }
    public override float GetBasePoint()
    {
        return basepoint;
    }
    public override float GetPoint(float time)
    {
        double odds = fast ? 1.0 - (time / viewsecond) : time / viewsecond;
        return (float)(basepoint * odds);
    }
}
