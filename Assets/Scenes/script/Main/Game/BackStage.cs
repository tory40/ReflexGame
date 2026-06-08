using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackStage : MonoBehaviour
{
    [SerializeField] GameObject gamepanel;
    [SerializeField] GameObject stagepanel;
    [SerializeField] TimeStamp timeStamp;
    public void Back()
    {
        ScoreManager.Instance.ScoreReset();
        gamepanel.SetActive(false);
        stagepanel.SetActive(true);
        timeStamp.ResetGame();
    }
}
