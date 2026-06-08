using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ColorButton : MonoBehaviour
{
    [SerializeField] Text colortext;
    [SerializeField] TargetColorType colorType;
    [SerializeField] Ruleobj ruleobj;

    private void Awake()
    {
        colortext.text = colorType.ToString();
    }
    public void Click()
    {
        ruleobj.gameStart = false;
        ruleobj.targetRule.ResetTarget();
        ruleobj.targetRule.nowrule = colorType;
        ruleobj.targetRule.Display();
    }
}
