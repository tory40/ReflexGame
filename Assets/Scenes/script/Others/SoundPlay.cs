using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundPlay : MonoBehaviour
{
    [SerializeField] Slider slider;
    [SerializeField] Text valuetext;
    [SerializeField] AudioSource audiosource;
    [SerializeField] List<AudioClip> clips;
    [SerializeField] private string myname;
    [SerializeField] Text bgmnumtext;
    public int bgmnum;
    public void PlaySE(int num)
    {
        audiosource.PlayOneShot(clips[num]);
    }
    public void PlayBGM()
    {
        audiosource.Play();
    }
    public void MoveVolume()
    {
        valuetext.text = slider.value.ToString();
        audiosource.volume = slider.value / 100f;
    }
    public void SetVolume()
    {
        PlayerPrefs.SetInt(myname+"Data", (int)slider.value);
    }
    public void GetVolume()
    {
        int value= PlayerPrefs.GetInt(myname +"Data", 100);
        slider.value = value;
        valuetext.text = value.ToString();
        audiosource.volume = value / 100f;
    }
    public void ChangeBGM()
    {
        bgmnum++;
        if(bgmnum >= clips.Count)
        {
            bgmnum = 0;
        }
        audiosource.clip = clips[bgmnum];
        audiosource.Play();
        bgmnumtext.text = "BGM " + (bgmnum + 1).ToString();
    }
    public void GetBGM()
    {
        bgmnum = PlayerPrefs.GetInt("BGM", 0);
        audiosource.clip = clips[bgmnum];
        bgmnumtext.text = "BGM " + (bgmnum + 1).ToString();
    }
    public void PlayRandomSE()
    {
        int random = Random.Range(0, 7);
        PlaySE(random);
    }
}
