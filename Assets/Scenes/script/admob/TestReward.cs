using UnityEngine;
using UnityEngine.UI;

public class TestReward : MonoBehaviour
{
    public Button showRewardButton;

    public AdmobUnitReward admobUnitReward;

    private void Start()
    {

    }

    private void Update()
    {
        showRewardButton.interactable = admobUnitReward.IsReady;
    }
}