#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class LanguageMenuExtensions : MonoBehaviour
{
    [MenuItem("GameObject/UI/OriginalObject/LanguageText", false, 2129)]
    public static void AddLanguageText(MenuCommand menuCommand)
    {
        // 1. プロジェクト内の「Assets」からプレハブの名前で検索してパスを取得
        // ※"LanguageText" という名前のプレハブを事前に作っておいてください
        string[] guids = AssetDatabase.FindAssets("LanguageText t:Prefab");

        if (guids.Length == 0)
        {
            Debug.LogError("プレハブ 'LanguageText' が見つかりません！名前を確認してください。");
            return;
        }

        string path = AssetDatabase.GUIDToAssetPath(guids[0]);
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

        // 2. プレハブをシーンに生成
        GameObject language = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        language.name = "LanguageText";

        language.GetComponent<LanguageText>().StartValidate();

        // 3. 親子関係の設定やUndoの登録（前回のコードと同じ）
        GameObject parent = menuCommand.context as GameObject;
        GameObjectUtility.SetParentAndAlign(language, parent);
        Undo.RegisterCreatedObjectUndo(language, "Create LanguageText");
        // 4. 【ここが解決策】プレハブとのリンクを完全に切る（Unpack）
        // これでヒエラルキー上の名前が「青色」から「黒色」になり、普通のオブジェクト扱いになります
        if (PrefabUtility.IsPartOfPrefabInstance(language))
        {
            PrefabUtility.UnpackPrefabInstance(language, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        }

        // 5. (任意) 選択自体も解除したい場合は前回の delayCall を残す
        EditorApplication.delayCall += () => {
            Selection.activeGameObject = null;
        };
    }
}
#endif