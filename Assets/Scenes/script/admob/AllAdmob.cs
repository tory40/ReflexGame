using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllAdmob : MonoBehaviour
{
    [SerializeField] public AdmobUnitBanner admobUnitBanner;
    [SerializeField] public AdmobUnitInterstitial admobUnitInterstitial;
    [SerializeField] AdmobUnitReward admobUnitReward;
    [SerializeField] public GameObject LoadingPanel;

    // リワード広告（ボタンから呼ぶ）
    public void RewardShow()
    {
        LoadingPanel.SetActive(true);
        admobUnitReward.ShowRewardAd();
    }
}