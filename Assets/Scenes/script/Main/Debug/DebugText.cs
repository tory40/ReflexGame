using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DebugText : MonoBehaviour
{
    [SerializeField] Text debug;
    public static DebugText Instance;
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
    public void Log(string message)
    {
        if (debug != null)
        {
            debug.text = message;
            // —š—ğ‚ğc‚µ‚½‚¢ê‡‚Í debug.text += "\n" + message;
        }
    }
}
