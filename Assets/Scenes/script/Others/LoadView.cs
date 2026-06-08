using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadView : MonoBehaviour
{
    // 1秒間に回転する度数（マイナスにすると時計回り）
    [SerializeField] private float rotationSpeed = -360f;
    [SerializeField] LoadText jptext;
    [SerializeField] LoadText engtext;
    [SerializeField] GameObject rimitpanel;
    private void OnEnable()
    {
        rimitpanel.SetActive(false);
        if (AllLanguage.uselanguage==SystemLanguage.Japanese)
        {
            jptext.gameObject.SetActive(true);
            engtext.gameObject.SetActive(false);
        }
        else
        {
            jptext.gameObject.SetActive(false);
            engtext.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        // 自信のZ軸を中心に回転させる
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }
}
