using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TargetInstance : MonoBehaviour
{
    private TargetFixed _fixed;
    private TargetBase _base;
    private TargetWhite _white;
    private TargetRainbow _rainbow;

    [SerializeField] Image obj0;
    [SerializeField] Image obj1;
    [SerializeField] Image obj2;
    [SerializeField] Image obj3;
    [SerializeField] Image obj4;
    public TargetColorType target;
    TargetAll returnthis;
    [SerializeField] Image timeobj;
    public TargetAll TarInstance(TargetColorType type,Transform trash)
    {
        _fixed = GetComponent<TargetFixed>();
        _base = GetComponent<TargetBase>();
        _white = GetComponent<TargetWhite>();
        _rainbow = GetComponent<TargetRainbow>();
        _fixed.enabled = _base.enabled = _white.enabled = _rainbow.enabled = false;
        switch (type)
        {
            case TargetColorType.Black:
                obj0.color = Color.black;
                obj2.color = Color.black;
                obj4.color = Color.black;
                obj1.color = new Color(0.4f, 0.4f, 0.4f, 1f);
                obj3.color = new Color(0.4f, 0.4f, 0.4f, 1f);
                _fixed.enabled = true;
                returnthis = _fixed;
                _fixed.basepoint = -2000;
                _fixed.viewsecond = 3;
                _fixed.timeimage = timeobj;
                _fixed.timeimage.color = Color.red;
                _fixed.trashplace = trash;
                break;
            case TargetColorType.Red:
                obj0.color = Color.red;
                obj2.color = Color.red;
                obj4.color = Color.red;
                obj1.color = new Color(1f, 0.3f, 0.3f, 1f);
                obj3.color = new Color(1f, 0.3f, 0.3f, 1f);
                _base.enabled = true;
                returnthis = _base;
                _base.basepoint = 1000;
                _base.fast = true;
                _base.viewsecond = 3;
                _base.timeimage = timeobj;
                _base.trashplace = trash;
                ScoreManager.Instance.AddMaxscore(1000);
                break;
            case TargetColorType.Orange:
                obj0.color = new Color(1f, 0.4f, 0f, 1f);
                obj2.color = new Color(1f, 0.4f, 0f, 1f);
                obj4.color = new Color(1f, 0.4f, 0f, 1f);
                obj1.color = new Color(1f, 0.6f, 0.2f, 1f);
                obj3.color = new Color(1f, 0.6f, 0.2f, 1f);
                _base.enabled = true;
                returnthis = _base;
                _base.basepoint = 2000;
                _base.fast = true;
                _base.viewsecond = 2;
                _base.timeimage = timeobj;
                _base.trashplace = trash;
                ScoreManager.Instance.AddMaxscore(2000);
                break;
            case TargetColorType.Yellow:
                obj0.color = Color.yellow;
                obj2.color = Color.yellow;
                obj4.color = Color.yellow;
                obj1.color = new Color(1f, 1f, 0.4f, 1f);
                obj3.color = new Color(1f, 1f, 0.4f, 1f);
                _base.enabled = true;
                returnthis = _base;
                _base.basepoint = 3000;
                _base.fast = true;
                _base.viewsecond = 1;
                _base.timeimage = timeobj;
                _base.trashplace = trash;
                ScoreManager.Instance.AddMaxscore(3000);
                break;
            case TargetColorType.Green:
                obj0.color = Color.green;
                obj2.color = Color.green;
                obj4.color = Color.green;
                obj1.color = new Color(0.3f, 1f, 0.3f, 1f);
                obj3.color = new Color(0.3f, 1f, 0.3f, 1f);
                _fixed.enabled = true;
                returnthis = _fixed;
                _fixed.basepoint = 500;
                _fixed.viewsecond = 3;
                _fixed.timeimage = timeobj;
                _fixed.trashplace = trash;
                ScoreManager.Instance.AddMaxscore(500);
                break;
            case TargetColorType.Blue:
                obj0.color = Color.blue;
                obj2.color = Color.blue;
                obj4.color = Color.blue;
                obj1.color = new Color(0.3f, 0.3f, 1f, 1f);
                obj3.color = new Color(0.3f, 0.3f, 1f, 1f);
                _base.enabled = true;
                returnthis = _base;
                _base.basepoint = 1000;
                _base.fast = false;
                _base.viewsecond = 3;
                _base.timeimage = timeobj;
                _base.trashplace = trash;
                ScoreManager.Instance.AddMaxscore(1000);
                break;
            case TargetColorType.Indigo:
                obj0.color = new Color(0.1f, 0.0f, 0.6f,1f);
                obj2.color = new Color(0.1f, 0.0f, 0.6f, 1f);
                obj4.color = new Color(0.1f, 0.0f, 0.6f, 1f);
                obj1.color = new Color(0.3f, 0.3f, 0.8f, 1f);
                obj3.color = new Color(0.3f, 0.3f, 0.8f, 1f);
                _base.enabled = true;
                returnthis = _base;
                _base.basepoint = 2000;
                _base.fast = false;
                _base.viewsecond = 2;
                _base.timeimage = timeobj;
                _base.trashplace = trash;
                ScoreManager.Instance.AddMaxscore(2000);
                break;
            case TargetColorType.Purple:
                obj0.color = new Color(0.7f, 0f, 1f, 1f);
                obj2.color = new Color(0.7f, 0f, 1f, 1f);
                obj4.color = new Color(0.7f, 0f, 1f, 1f);
                obj1.color = new Color(0.8f, 0.3f, 1f, 1f);
                obj3.color = new Color(0.8f, 0.3f, 1f, 1f);
                _base.enabled = true;
                returnthis = _base;
                _base.basepoint = 3000;
                _base.fast = false;
                _base.viewsecond = 1;
                _base.timeimage = timeobj;
                _base.trashplace = trash;
                ScoreManager.Instance.AddMaxscore(3000);
                break;
            case TargetColorType.White:
                obj0.color = new Color(0.8f, 0.8f, 0.8f, 1f);
                obj2.color = new Color(0.8f, 0.8f, 0.8f, 1f);
                obj4.color = new Color(0.8f, 0.8f, 0.8f, 1f);
                obj1.color = Color.white;
                obj3.color = Color.white;
                _white.enabled = true;
                returnthis = _white;
                _white.basepoint = 3000;
                _white.viewsecond = 2;
                _white.timeimage = timeobj;
                _white.trashplace = trash;
                ScoreManager.Instance.AddMaxscore(3000);
                break;
            case TargetColorType.Rainbow:
                obj0.color = Color.blue;
                obj1.color = Color.green;
                obj2.color = Color.yellow;
                obj3.color = new Color(1f, 0.4f, 0f, 1f);
                obj4.color = Color.red;
                _rainbow.enabled = true;
                returnthis = _rainbow;
                _rainbow.viewsecond = 5;
                _rainbow.timeimage = timeobj;
                _rainbow.trashplace = trash;
                break;
            default:
                Debug.LogError("Ç±Ç±ÇÕí ÇÁÇ»Ç¢ÇÕÇ∏");
                break;
        }
        return (returnthis);
    }
    public void Click()
    {
        returnthis.TargetTap();
    }
}
public enum TargetColorType
{
    Black,
    Red,
    Orange,
    Yellow,
    Green,
    Blue,
    Indigo,
    Purple,
    White,
    Rainbow
}
public enum ScoreType
{
    None,       //ìæì_Ç™è≠Ç»Ç¢ìIÇÕñ≥ìæì_éDÇÃÉ^ÉbÉv
    EXCELLENT,  //ìæì_ó¶Ç™ÇXÇOÅìà»è„
    GREAT,      //ìæì_ó¶Ç™ÇWÇOÅìà»è„
    GOOD,       //ìæì_ó¶Ç™ÇVÇOÅìà»è„
    COOL,       //ìæì_ó¶Ç™ÇTÇOÅìà»è„
    MISS,       //å∏ì_
    FAILED,     //ìæì_éDÇñ≥éã
    THROUGH,    //å∏ì_éDÇñ≥éã
}
