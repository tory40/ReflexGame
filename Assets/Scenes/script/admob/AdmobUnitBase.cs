using System.Collections;
using UnityEngine;
using GoogleMobileAds.Common;

public abstract class AdmobUnitBase : MonoBehaviour
{
    [Header("Production IDs")]
    [SerializeField] private string unitIDAndroid;
    [SerializeField] private string unitIDIOS;

    [Header("Test Settings")]
    [SerializeField] private bool isTest = true; // デフォルトはテストモード
    [SerializeField] private string testUnitIDAndroid;
    [SerializeField] private string testUnitIDIOS;

    // isTestフラグの状態を見て、適切なIDを返す
    protected string UnitID
    {
        get
        {
            if (isTest)
            {
#if UNITY_ANDROID
                return testUnitIDAndroid;
#elif UNITY_IOS
                return testUnitIDIOS;
#else
                return "";
#endif
            }
            else
            {
#if UNITY_ANDROID
                return unitIDAndroid;
#elif UNITY_IOS
                return unitIDIOS;
#else
                return "";
#endif
            }
        }
    }

    private IEnumerator Start()
    {
        // 1. AdMobの準備を待つ
        while (AdmobManager.Instance == null || AdmobManager.Instance.IsReady == false)
        {
            yield return null;
        }

        // 2. IDの確定（ログ出力）
        // テストモードかどうかも一目でわかるようにログを強化しました
        Debug.Log($"[{this.GetType().Name}] Mode: {(isTest ? "TEST" : "PRODUCTION")}, ID: {UnitID}");

        // 3. 各ユニットの初期化（ロード開始）へ
        Initialize();
    }

    protected virtual void Initialize() { }
    protected virtual void OnAppStateChanged(AppState state) { }
}