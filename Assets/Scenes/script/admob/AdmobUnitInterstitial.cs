using UnityEngine;
using GoogleMobileAds.Api;
using System;

public class AdmobUnitInterstitial : AdmobUnitBase
{
    private InterstitialAd interstitialAd;

    public bool IsReady
    {
        get
        {
            if (AdmobManager.Instance.IsReady == false) return false;
            return interstitialAd != null && interstitialAd.CanShowAd();
        }
    }

    protected override void Initialize()
    {
        LoadInterstitialAd();
    }

    public void ShowInterstitial()
    {
        if (IsReady)
        {
            interstitialAd.Show();
        }
        else
        {
            Debug.Log("在庫なし：リトライと10秒待機を開始します。");
        }
    }

    private void LoadInterstitialAd()
    {
        // 1. ロード開始とIDの確認を画面に出す
        string idSummary = string.IsNullOrEmpty(UnitID) ? "EMPTY" : UnitID;
        DebugText.Instance.Log($"[Load開始] ID: {idSummary}");

        // Clean up the old ad before loading a new one.
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        var adRequest = new AdRequest();

        // 2. ロード処理
        InterstitialAd.Load(UnitID, adRequest,
            (InterstitialAd ad, LoadAdError error) =>
            {
                // ロード失敗時
                if (error != null || ad == null)
                {
                    string errorMsg = error != null ? error.GetMessage() : "Unknown Error";
                    Debug.LogError("interstitial ad failed to load an ad with error : " + error);

                    // 画面に失敗理由を出す
                    DebugText.Instance.Log($"[ロード失敗] 理由: {errorMsg}");
                    return;
                }

                // ロード成功時
                Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());

                // 画面に成功を出す
                DebugText.Instance.Log("[ロード成功] 表示準備完了");

                interstitialAd = ad;
                RegisterEventHandlers(interstitialAd);
            });
    }
    private void RegisterEventHandlers(InterstitialAd interstitialAd)
    {
        interstitialAd.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Interstitial ad full screen content opened.");
            // ★ここで予約を消す！広告が開いたなら、もうリトライは不要。
        };
        // Raised when the ad is estimated to have earned money. その広告の表示によって推定収益が発生したとき。　広告の表示が記録とほぼ同じタイミング
        interstitialAd.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(String.Format("Interstitial ad paid {0} {1}.",
                adValue.Value,
                adValue.CurrencyCode));
        };
        // Raised when an impression is recorded for an ad. 広告の表示が記録された直後 表示の次に来る可能性が高い
        interstitialAd.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Interstitial ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.　ユーザーが広告（または広告内のリンク）をタップしたとき。
        interstitialAd.OnAdClicked += () =>
        {
            Debug.Log("Interstitial ad was clicked.");
        };
        // Raised when the ad closed full screen content.　広告が閉じられ、ゲーム画面に戻った直後。
        interstitialAd.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial ad full screen content closed.");
            LoadInterstitialAd();
            //次の行動を読み込む
        };
        // Raised when the ad failed to open full screen content.　広告の表示中にエラーが発生し、フルスクリーンコンテンツの表示に失敗したとき。
        interstitialAd.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Interstitial ad failed to open full screen content " +
                           "with error : " + error);
            LoadInterstitialAd();
            //数秒間はリトライを試みる
        };
    }
}