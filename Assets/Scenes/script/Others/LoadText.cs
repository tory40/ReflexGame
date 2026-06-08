using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadText : MonoBehaviour
{
    [SerializeField] Text dottext;
    float changeSpeed = 0.5f;
    int maxdot=3;
    int nowdot=1;
    float nowtime=0;
    void Update()
    {
        nowtime += Time.deltaTime;
        if(nowtime>= changeSpeed)
        {
            nowdot++;
            nowtime = 0f;
            if (nowdot>maxdot)
            {
                nowdot = 1;
            }
            SetView();
        }
    }
    void ResetView()
    {
        nowtime = 0;
        nowdot = 1;
        SetView();
    }
    void SetView()
    {
        string textview = new string('ÅE', nowdot);
        dottext.text = textview;
    }
    private void OnEnable()
    {
        ResetView();
    }
}
