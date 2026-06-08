using UnityEngine;
public class URLOpener : MonoBehaviour
{
    public static URLOpener Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void OnClickURL(string url)
    {
        // ここでダイアログを出してもいいし、そのまま飛ばしてもOK
        Application.OpenURL(url);
    }
}
