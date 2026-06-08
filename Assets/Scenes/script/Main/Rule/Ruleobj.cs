using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ruleobj : MonoBehaviour
{
    public bool gameStart=false;
    [SerializeField] public GameObject ruleserect;
    [SerializeField] public TargetRule targetRule;

    public void View(bool isStart)
    {
        gameStart = isStart;
        ruleserect.SetActive(!gameStart);
    }
}
