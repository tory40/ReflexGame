#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class UpdateSliderMenuExtensions : MonoBehaviour
{
    [MenuItem("GameObject/UI/OriginalObject/UpdateSlider", false, 2130)]
    public static void AddUpdateSlider(MenuCommand menuCommand)
    {
        // 1. プロジェクト内の「Assets」からプレハブの名前で検索してパスを取得
        // ※"UpdateSlider" という名前のプレハブを事前に作っておいてください
        string[] guids = AssetDatabase.FindAssets("UpdateSlider t:Prefab");

        if (guids.Length == 0)
        {
            Debug.LogError("プレハブ 'UpdateSlider' が見つかりません！名前を確認してください。");
            return;
        }

        string path = AssetDatabase.GUIDToAssetPath(guids[0]);
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

        // 2. プレハブをシーンに生成
        GameObject sliderGo = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        sliderGo.name = "UpdateSlider";

        // 3. 親子関係の設定やUndoの登録（前回のコードと同じ）
        GameObject parent = menuCommand.context as GameObject;
        GameObjectUtility.SetParentAndAlign(sliderGo, parent);
        Undo.RegisterCreatedObjectUndo(sliderGo, "Create UpdateSlider");
        // 4. 【ここが解決策】プレハブとのリンクを完全に切る（Unpack）
        // これでヒエラルキー上の名前が「青色」から「黒色」になり、普通のオブジェクト扱いになります
        if (PrefabUtility.IsPartOfPrefabInstance(sliderGo))
        {
            PrefabUtility.UnpackPrefabInstance(sliderGo, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        }

        // 5. (任意) 選択自体も解除したい場合は前回の delayCall を残す
        EditorApplication.delayCall += () => {
            Selection.activeGameObject = null;
        };
    }
}
#endif