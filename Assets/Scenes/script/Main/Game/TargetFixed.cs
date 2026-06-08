using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class TargetFixed : TargetAll
{
    public float basepoint;

    public override void TargetTap()
    {
        tap = true;
        double score = basepoint;
        Debug.Log(score);
        ScoreManager.Instance.AddNowscore((float)score);
        ScoreType type;
        if (basepoint > 0) type = ScoreType.EXCELLENT;
        else type = ScoreType.MISS;
        scoreView.Set(type, (int)score);
    }
    public override void TargetThrough()
    {
        ScoreType type;
        if (basepoint > 0) type = ScoreType.FAILED;
        else type = ScoreType.THROUGH;
        scoreView.Set(type, 0);
    }

    public override void TargetActive()
    {
        base.TargetActive();
    }
    public override float GetBasePoint()
    {
        return basepoint;
    }
}