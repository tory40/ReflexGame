#if UNITY_EDITOR
using UnityEngine;

public class AllClear : MonoBehaviour
{
    [SerializeField] private StageState state;
    [ContextMenu("全てのステージを強制的にクリアさせる(状態を変える)")]
    public void AllClearForce()
    {
       Memory.Instance.clearcheker.stageclears = new Stageclear[] { new Stageclear(state), new Stageclear(state), new Stageclear(state), new Stageclear(state),
            new Stageclear(state), new Stageclear(state), new Stageclear(state),
            new Stageclear(state), new Stageclear(state), new Stageclear(state) };
        Memory.Instance.ClearSave();
    }
}
#endif