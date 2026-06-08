using UnityEngine;
using UnityEngine.UI;

// これを追加（標準のエディタをバイパスして、すべての変数を表示させるための空の定義）
#if UNITY_EDITOR
using UnityEditor;
[CustomEditor(typeof(UpdateSlider))]
[CanEditMultipleObjects]
public class UpdateSliderEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // 1. 最新の値を読み込む
        serializedObject.Update();

        // 2. 自作の変数「以外」をすべて表示する
        // これにより、base.OnInspectorGUI() を呼ばなくても Slider の標準設定だけが出ます
        DrawPropertiesExcluding(serializedObject, new string[] {
            "m_EnableColorChange",
            "m_Threshold",
            "m_NormalColor",
            "m_ClearColor",
            "HighGage"
        });

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Custom Settings", EditorStyles.boldLabel);

        // 3. 自作の変数を、Range(0,1)などの設定を維持したまま描画する
        EditorGUILayout.PropertyField(serializedObject.FindProperty("m_EnableColorChange"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Threshold"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("m_NormalColor"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("m_ClearColor"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("HighGage"));

        // 4. 変更を適用
        serializedObject.ApplyModifiedProperties();
    }
}
public static class UpdateSliderSelectionFixer
{
    static UpdateSliderSelectionFixer()
    {
        // ヒエラルキーの変更を監視するイベントに登録
        ObjectFactory.componentWasAdded += OnComponentAdded;
    }

    private static void OnComponentAdded(Component component)
    {
        // 追加されたコンポーネントが UpdateSlider だった場合
        if (component is UpdateSlider)
        {
            // 0.1秒後に選択を解除する（生成直後はUnityの内部処理が走るため少し遅らせる）
            EditorApplication.delayCall += () => {
                if (Selection.activeGameObject == component.gameObject)
                {
                    Selection.activeGameObject = null;
                    // ついでにシーンビューのフォーカスも外すとよりスッキリします
                    Debug.Log("EqualizerSliderの選択を自動解除しました（青枠防止）");
                }
            };
        }
    }
}
#endif
// 標準のSliderを継承して、中身を「のっとる」
public class UpdateSlider : Slider
{
    [Header("Custom Visual Settings")]
    [SerializeField] private bool m_EnableColorChange = true;
    [Range(0, 1)][SerializeField] public float m_Threshold = 0.7f; // クリア境界線(0.0〜1.0)
    [SerializeField] private Color m_NormalColor = Color.red;    // 未達成時（赤）
    [SerializeField] private Color m_ClearColor = Color.yellow; // 達成時（黄色）

    [SerializeField] private RectTransform HighGage;

    // 内部で使用するImageのキャッシュ
    private Image m_CachedFillImage;
    private Image m_CachedFillImageHigh;

    // Sliderクラスが内部で見た目を更新する時に呼ぶ「UpdateVisuals」を上書き
    protected override void Set(float input, bool sendCallback = true)
    {
        // 1. 本家のSet処理（数値のクランプや、内部の見た目更新）を実行
        base.Set(input, sendCallback);

        if (m_EnableColorChange)
        {
            UpdateFillColor();
        }
    }

    private void UpdateFillColor()
    {
        // fillRect(塗りつぶしエリア)がない場合は何もしない
        if (fillRect == null||HighGage==null) return;

        // 毎回GetComponentするのは重いのでキャッシュする
        if (m_CachedFillImage == null)
        {
            m_CachedFillImage = fillRect.GetComponent<Image>();
            if (m_CachedFillImage != null)
            {
                m_CachedFillImage.color = m_NormalColor;
            }
        }
        if(m_CachedFillImageHigh==null)
        {
            m_CachedFillImageHigh = HighGage.GetComponent<Image>();
            if (m_CachedFillImageHigh != null)
            {
                m_CachedFillImageHigh.color = m_ClearColor;
            }
        }

        if (m_CachedFillImage != null&& m_CachedFillImageHigh != null)
        {
            // normalizedValueはSliderクラスが持っている「0.0〜1.0」の値
            if (normalizedValue > m_Threshold)
            {
                // ノルマを超えている時だけ表示
                HighGage.gameObject.SetActive(true);

                // アンカー（伸縮の基準点）を操作して「ノルマ位置 〜 現在値」までを埋める
                // Xの最小値をノルマ(0.7)、最大値を現在値(0.9)に設定
                HighGage.anchorMin = new Vector2(m_Threshold, 0);
                HighGage.anchorMax = new Vector2(normalizedValue, 1);

                // 余計な余白（ピクセル指定）をゼロにする
                HighGage.offsetMin = Vector2.zero;
                HighGage.offsetMax = Vector2.zero;
            }
            else
            {
                // ノルマ以下の時は非表示
                HighGage.gameObject.SetActive(false);
            }
        }
    }

    // インスペクターで値をいじった時にも即座に反映させるための処理
#if UNITY_EDITOR
    protected override void OnValidate()
    {
        base.OnValidate();

        m_CachedFillImage = null;
        m_CachedFillImageHigh = null;

        if (IsActive())
        {
            // 直接 Set を呼ぶと SendMessage の警告が出るため、1フレーム遅らせて実行する
            UnityEditor.EditorApplication.delayCall += () =>
            {
                // delayCall が実行される時にオブジェクトが削除されていないかチェック
                if (this == null) return;

                // 警告を回避しつつ、最新の値を反映
                UpdateFillColor();
            };
        }
    }
#endif
}