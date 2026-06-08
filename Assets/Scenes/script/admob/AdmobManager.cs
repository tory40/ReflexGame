using UnityEngine;
using GoogleMobileAds.Api;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.RemoteConfig;
using System.Collections; // IEnumeratorのために追加
using System.Threading.Tasks; // Taskのために追加

public class AdmobManager : MonoBehaviour
{
    // シングルトン変数を一つに統合
    private static AdmobManager instance;
    public static AdmobManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<AdmobManager>();
            }
            return instance;
        }
    }

    private bool isReady = false;
    public bool IsReady => isReady;

    [SerializeField] private bool useRemoteConfig = false;
    public struct userAttributes { }
    public struct appAttributes { }

    // StartをIEnumeratorに変更し、Unityのライフサイクル内で確実に待機させる
    IEnumerator Start()
    {
        // シングルトンの確定
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            yield break;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        // Remote Config の初期化
        if (useRemoteConfig)
        {
            // 非同期メソッドをTaskとして実行
            Task initTask = InitializeRemoteConfigAsync();

            // Taskが完了するまで yield return で待機（エラーで止まってもここで追跡可能）
            while (!initTask.IsCompleted)
            {
                yield return null;
            }

            if (initTask.IsFaulted)
            {
                Debug.LogError($"Unity Services 初期化失敗: {initTask.Exception}");
            }
        }

        // AdMobの初期化
        MobileAds.RaiseAdEventsOnUnityMainThread = true;

        Debug.Log("AdMob: 初期化を開始します...");
        MobileAds.Initialize(initStatus =>
        {
            // ここでフラグを立てることで AdmobUnitBase 側のコルーチンが動き出す
            isReady = true;
            Debug.Log($"AdMob: 初期化完了! ステータス: {initStatus}");
        });
    }

    // RemoteConfig関連の非同期処理をメソッドとして分離
    private async Task InitializeRemoteConfigAsync()
    {
        try
        {
            if (Utilities.CheckForInternetConnection())
            {
                await UnityServices.InitializeAsync();

                if (!AuthenticationService.Instance.IsSignedIn)
                {
                    await AuthenticationService.Instance.SignInAnonymouslyAsync();
                }

                await RemoteConfigService.Instance.FetchConfigsAsync(new userAttributes(), new appAttributes());
                Debug.Log("Remote Config: 取得成功");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Remote Config Error: {e.Message}");
        }
    }
}