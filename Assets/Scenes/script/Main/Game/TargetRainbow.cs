using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetRainbow : TargetAll
{
    public List<TargetAll> targetlist=new List<TargetAll>();
    public TimeStamp timeStamp;
    public override void TargetTap()
    {
        tap = true;
        timeStamp.SpawnForce(targetlist);
        DeSpawn();
    }

    public override void TargetActive()
    {
        base.TargetActive();
    }
    public override void TargetThrough()
    {
        DeSpawn();
    }
    public override void RainbowTarget(List<TargetAll> sendlist, TimeStamp timestamp)
    {
        targetlist = sendlist;
        timeStamp = timestamp;
    }
    public override void DeSpawn()
    {
        if (!tap)
        {
            foreach(var elsetarget in targetlist)
            {
                elsetarget.DeSpawn();
            }
        }
        base.DeSpawn();
    }
}
