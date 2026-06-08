using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StageButton : MonoBehaviour
{
    public int color;
    public int difficalut;

    public string stagename;

    public AllStage allStage;
    public StageState state;

    [SerializeField] Text stagetext;
    [SerializeField] Image panelimage;

    public void Click()
    {
        if (state == StageState.Lock) return;
        allStage.SendStage(this);
    }
    public void View()
    {
        stagetext.text = stagename;
        switch(state)
        {
            case StageState.Lock:
                panelimage.color = new Color32(150, 150, 150, 255);
                break;
            case StageState.UnLock:
                panelimage.color = new Color32(255,255,255,255);
                break;
            case StageState.Clear:
                panelimage.color = new Color32(255, 255, 100, 255);
                break;
            default:
                Debug.LogError("Ç±Ç±ÇÕê‚ëŒÇ…í ÇÁÇ»Ç¢");
                break;
        }
    }
}
