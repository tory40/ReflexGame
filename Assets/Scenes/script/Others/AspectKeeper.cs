using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class AspectKeeper : MonoBehaviour
{
    void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = GetComponent<Camera>();
        }
    }
    [SerializeField]
    private Camera targetCamera; //対象とするカメラ

    [SerializeField]
    private Vector2 aspectVec; //目的解像度

    void Update()
    {
        var screenAspect = Screen.width / (float)Screen.height;
        var targetAspect = aspectVec.x / aspectVec.y;

        var magRate = targetAspect / screenAspect;

        var viewportRect = new Rect(0, 0, 1, 1);

        // 画面がターゲットより「横に広い」ときだけ横幅を絞る
        if (screenAspect > targetAspect)
        {
            viewportRect.width = magRate;
            viewportRect.x = 0.5f - viewportRect.width * 0.5f;
        }
        // 画面がターゲットより「縦に長い」ときは、横幅は1（全開）のままにする
        else
        {
            viewportRect.width = 1.0f;
            viewportRect.x = 0.0f;
            // 縦（height）を1に固定することで、縦が勝手に縮むのを防ぐ
            viewportRect.height = 1.0f;
            viewportRect.y = 0.0f;
        }

        targetCamera.rect = viewportRect;
    }
}