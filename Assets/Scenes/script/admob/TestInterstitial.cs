using UnityEngine;
using UnityEngine.UI;

public class TestInterstitial : MonoBehaviour
{
    public AdmobUnitInterstitial admobUnitInterstitial;

    public void Show()
    {
        admobUnitInterstitial.ShowInterstitial();
    }
}