using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class TargetRule : MonoBehaviour
{
    [SerializeField] GameObject scoreobj;
    [SerializeField] Slider slider;
    [SerializeField] Text nowtimetext;
    [SerializeField] Text scoretext;

    [SerializeField] Transform targetplace;
    [SerializeField] Ruleobj ruleobj;
    [SerializeField] TargetInstance targetInstance;
    TargetAll targetall;
    public TargetColorType? nowrule=null;

    bool changescore=false;

    bool filter=false;

    public void Display()
    {
        if(nowrule==null)
        {
            ruleobj.targetRule.gameObject.SetActive(false);
            Debug.Log("return");
            return;
        }
        ruleobj.targetRule.gameObject.SetActive(true);
        TargetInstance instance = Instantiate(targetInstance, targetplace, false);
        targetall = instance.TarInstance(nowrule.Value, targetplace);
        instance.gameObject.SetActive(true);
        instance.gameObject.GetComponent<Image>().raycastTarget = false;
        filter = true;
        slider.value = 0;
        filter = false;
        nowtimetext.text = "0sec";

        switch (nowrule)
        {
            case TargetColorType.Red:
            case TargetColorType.Blue:
            case TargetColorType.Orange:
            case TargetColorType.Indigo:
            case TargetColorType.Yellow:
            case TargetColorType.Purple:
            case TargetColorType.White:
                changescore = true;
                scoreobj.SetActive(true);
                ChangeScore();
                break;
            case TargetColorType.Black:
            case TargetColorType.Green:
                changescore = false;
                scoreobj.SetActive(true);
                GetBasePoint();
                break;
            case TargetColorType.Rainbow:
                changescore = false;
                scoreobj.SetActive(false);
                break;
            default:
                Debug.LogError("‚±‚±‚Íâ‘Î‚É’Ê‚ç‚È‚¢");
                break;
        }
    }
    public void GetBasePoint()
    {
        int basescore = (int)targetall.GetBasePoint();
        ViewScore((int)basescore);
    }
    public void ChangeScore()
    {
        float score = targetall.GetPoint(slider.value);
        ViewScore((int)score);
    }
    public void ViewScore(int score)
    {
        string scorestr;
        if (score > 0)
        {
            scorestr = "+";
            scoretext.color = Color.red;
        }
        else
        {
            scorestr = "";
            scoretext.color = Color.blue;
        }
        scorestr += score.ToString("0");
        scoretext.text = scorestr;
    }
    public void ChangeTime()
    {
        if (filter) return;
        nowtimetext.text = $"{slider.value.ToString("0.00")}sec";
        if (nowrule == null) return;
        if(slider.value> targetall.viewsecond)
        {
            targetall.gameObject.SetActive(false);
            scoretext.text = "--";
            scoretext.color = Color.black;
            return;
        }
        targetall.gameObject.SetActive(true);
        targetall.timeimage.fillAmount = (float)(1.0 - (slider.value / targetall.viewsecond));
        if (changescore) ChangeScore();
        else if(nowrule!= TargetColorType.Rainbow) GetBasePoint();
    }
    public void ResetTarget()
    {
        nowrule = null;
        foreach(Transform target in targetplace)
        {
            Destroy(target.gameObject);
        }
    }
}
