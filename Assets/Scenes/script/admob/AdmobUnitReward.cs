using UnityEngine;
using GoogleMobileAds.Api;
using System;

public class AdmobUnitReward : AdmobUnitBase
{
    private bool isEarned = false; // 報酬を得たかどうかのフラグ
    private RewardedAd rewardedAd;

    public bool IsReady
    {
        get
        {
            if (AdmobManager.Instance.IsReady == false)
            {
                return false;
            }
            return rewardedAd != null && rewardedAd.CanShowAd();
        }
    }
    protected override void Initialize()
    {
        LoadRewardAd(true);
    }

    public void LoadRewardAd(bool isAuto)
    {
        if (IsReady)
        {
            return;
        }

        // Clean up the old ad before loading a new one.
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        var adRequest = new AdRequest();

        RewardedAd.Load(UnitID, adRequest,
            (RewardedAd ad, LoadAdError error) =>
            {
                if (error != null || ad == null)
                {
                    // 失敗理由を画面に表示
                    string errorMsg = error != null ? error.GetMessage() : "Unknown Error";
                    Debug.LogError("rewarded ad failed to load: " + errorMsg);
                    if (!isAuto)
                    {
                        allAdmob.LoadingPanel.SetActive(false);
                    }
                    return;
                }

                // 成功を画面に表示
                rewardedAd = ad;
                RegisterEventHandlers(rewardedAd);
                if(!isAuto)
                {
                    ShowRewardAd();
                }
            });
    }

    public void ShowRewardAd()
    {
        isEarned = false; // ★ここで確実に初期化
        if (IsReady)
        {
            rewardedAd.Show((Reward reward) =>
            {
                // ここで報酬を付与する
                isEarned = true; // ここで「成功」を記録
            });
        }
        else
        {
            Debug.Log("リワード在庫なし：再ロードと粘り込みを開始します。");

            // ① その場で再ロードを命令（これがないと一生在庫が来ない）
            LoadRewardAd(false);
        }
    }
    [SerializeField] AllAdmob allAdmob;
    private void RegisterEventHandlers(RewardedAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(String.Format("Rewarded ad paid {0} {1}.",
                adValue.Value,
                adValue.CurrencyCode));
        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Rewarded ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Rewarded ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Rewarded ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Rewarded ad full screen content closed.");
            LoadRewardAd(true);
            // 報酬をちゃんと得られた場合のみ購入画面に戻す
            if (isEarned)
            {
                allAdmob.LoadingPanel.SetActive(false);
            }
            else
            {
                // 途中で閉じた場合は、パネルを閉じるか不足アラートに戻す
                allAdmob.LoadingPanel.SetActive(false);
            }
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Rewarded ad failed to open full screen content " +
                           "with error : " + error);
            LoadRewardAd(true);
            allAdmob.LoadingPanel.SetActive(false);
        };
    }
}