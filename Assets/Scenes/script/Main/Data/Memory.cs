using UnityEngine;
[System.Serializable]
public class Memory : MonoBehaviour
{
    public static Memory Instance { get; private set; }
    public int mobcount;

    public AllStageData clearcheker;
    private void Awake()
    {
        // シングルトン化の処理
        if (Instance == null)
        {
            Instance = this;
            // シーン遷移時にこのオブジェクトを破棄しないようにする
            DontDestroyOnLoad(gameObject);
            Load();
        }
        else
        {
            // 既にインスタンスが存在する場合、新しいインスタンスを破棄
            Destroy(gameObject);
            return;
        }
    }
    public void SaveAll()
    {
        string jsonString = JsonUtility.ToJson(clearcheker);
        PlayerPrefs.SetString("ClearCheker", jsonString);
        PlayerPrefs.SetInt("MobCount", mobcount);
        PlayerPrefs.Save();
    }
    public void ClearSave()
    {
        string jsonString = JsonUtility.ToJson(clearcheker);
        PlayerPrefs.SetString("ClearCheker", jsonString);
        PlayerPrefs.Save();
    }
    public void AddMobCount(int add)
    {
        mobcount += add;
        PlayerPrefs.SetInt("MobCount", mobcount);
        PlayerPrefs.Save();
    }
    public void Load()
    {
        if (PlayerPrefs.HasKey("ClearCheker"))
        {
            //読み込み
            string jsonString = PlayerPrefs.GetString("ClearCheker");
            clearcheker = JsonUtility.FromJson<AllStageData>(jsonString);
        }
        else
        {
            //初期設定
            Stageclear firststage = new Stageclear();
            firststage.clearDatas = new StageState[] { StageState.UnLock, StageState.UnLock, StageState.UnLock, StageState.UnLock, StageState.UnLock, StageState.UnLock, StageState.UnLock, StageState.UnLock, StageState.UnLock, StageState.UnLock };
            clearcheker = new AllStageData();
            clearcheker.stageclears = new Stageclear[] { firststage, new Stageclear(), new Stageclear(), new Stageclear(),
            new Stageclear(), new Stageclear(), new Stageclear(),
            new Stageclear(), new Stageclear(), new Stageclear() };
        }
        mobcount= PlayerPrefs.GetInt("MobCount",0);
    }
}
[System.Serializable]
public class AllStageData
{
    public Stageclear[] stageclears;
}
[System.Serializable]
public class Stageclear
{
    public StageState[] clearDatas;
    public Stageclear()
    {
        clearDatas = new StageState[] { StageState.Lock, StageState.Lock, StageState.Lock, StageState.Lock, StageState.Lock, StageState.Lock, StageState.Lock, StageState.Lock, StageState.Lock, StageState.Lock };
    }
    public Stageclear(StageState state)
    {
        clearDatas = new StageState[] { state, state, state, state, state, state, state, state, state, state };
    }
}
public enum StageState
{
    Lock,
    UnLock,
    Clear
}
