#if UNITY_EDITOR
using UnityEngine;

public class ResetMemory : MonoBehaviour
{
    [ContextMenu("PlayerPrefas‚ðˆêŠ‡ƒŠƒZƒbƒg‚·‚é")]
    public void ResetPlayerPrefas()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
#endif