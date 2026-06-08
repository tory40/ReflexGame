using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetWhite : TargetAll
{
    public float basepoint;

    public override void TargetTap()
    {
        tap = true;
        double diff = System.Math.Abs(nowtime / viewsecond - 0.5);
        double odds = 1- diff*4;
        double score = basepoint * odds;
        Debug.Log(score);
        ScoreManager.Instance.AddNowscore((float)score);
        ScoreType type;
        if (odds >= 0.9) type = ScoreType.EXCELLENT;
        else if (odds >= 0.8) type = ScoreType.GREAT;
        else if (odds >= 0.7) type = ScoreType.GOOD;
        else if (odds >= 0.5) type = ScoreType.COOL;
        else if (odds < 0) type = ScoreType.MISS;
        else type = ScoreType.None;
        scoreView.Set(type, (int)score);
        base.TargetTap(); // eƒNƒ‰ƒX‚Ì SetActive(false) ‚ðŒÄ‚Ô

    }
    public override void TargetThrough()
    {
        scoreView.Set(ScoreType.THROUGH, 0);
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
        double diff = System.Math.Abs(time / viewsecond - 0.5);
        double odds = 1 - diff * 4;
        return (float)(basepoint * odds);
    }
}
