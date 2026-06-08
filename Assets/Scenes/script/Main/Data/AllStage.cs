using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AllStage : MonoBehaviour
{
    public StageButton serectstage;
    [SerializeField] StageButton stagebutton;
    [SerializeField] Transform stagepanel;
    List<StageButton> stageButtons = new List<StageButton>();

    string[] colorstr = new string[]{ "A","B", "C", "D", "F", "G", "H", "I", "J", "K" };
    string[] diffstr = new string[] { "1","2", "3", "4", "5", "6", "7", "8", "9", "10" };
    private void Start()
    {
        View();
    }

    public void View()
    {
        foreach(var stage in stageButtons)
        {
            Destroy(stage.gameObject);
        }
        stageButtons.Clear();
        AllStageData clearstates = Memory.Instance.clearcheker;
        //êFÇÃéÌóﬁÇ‘ÇÒâÒÇ∑
        for(int i=0;i<10;++i)
        {
            //ìÔà’ìxÇÃÇ‘ÇÒâÒÇ∑
            for (int j = 0; j < 10; ++j)
            {
                StageButton obj = Instantiate(stagebutton,stagepanel,false);
                obj.color = i;
                obj.difficalut = j;
                obj.allStage = this;
                obj.state = clearstates.stageclears[i].clearDatas[j];
                obj.stagename = "";
                obj.stagename += colorstr[i];
                obj.stagename += diffstr[j];
                obj.View();
                stageButtons.Add(obj);
            }
        }
    }
    [SerializeField] Text stagename;
    public void SendStage(StageButton send)
    {
        serectstage = send;
        ScoreManager.Instance.difficalut = send.difficalut;
        ScoreManager.Instance.color = send.color;
        ScoreManager.Instance.stagename = send.stagename;
        stagename.text = send.stagename;
    }
    [SerializeField] TimeStamp gameobj;
    public void PlayStart()
    {
        if (serectstage == null) return;
        ScoreManager.Instance.ScoreReset();
        gameobj.CreateTimeStamp(serectstage.difficalut, serectstage.color);
    }
}
