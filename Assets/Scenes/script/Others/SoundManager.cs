using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    [SerializeField] SoundPlay bgm;
    [SerializeField] SoundPlay se;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            bgm.GetVolume();
            bgm.GetBGM();
            bgm.PlayBGM();
            se.GetVolume();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    /// <summary>
    /// 0-メニュー
    /// 1-決定
    /// 2-キャンセル
    /// 3-正解
    /// 4-不正解
    /// 5-パズル
    /// 6-戻る
    /// 7-変移
    /// 8-警告音
    /// 9-入店
    /// 10-購入完了
    /// </summary>
    public void PlaySE(int num)
    {
        se.PlaySE(num);
    }
    public void CloseSetting()
    {
        PlayerPrefs.SetInt("BGM", bgm.bgmnum);
        se.SetVolume();
        bgm.SetVolume();
        PlayerPrefs.Save();
    }
}
