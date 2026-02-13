using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class settingCarry : MonoBehaviour
{
    public static bool CRTsetting = true;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var gb = Camera.main;
        if (gb == null) return;
        CRTPostEffecter effect = gb.GetComponent<CRTPostEffecter>();
        if (effect == null) return;
        Debug.Log(CRTsetting);
        effect.enabled = CRTsetting;
    }
    
    private void Start()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    public static bool CRTstatus()
    {
        return GameObject.Find("Main Camera").GetComponent<CRTPostEffecter>().enabled;
    }
    
    public static void CRTset(bool setter)
    {
        Debug.Log("CALL_: " + setter);
        GameObject.Find("Main Camera").GetComponent<CRTPostEffecter>().enabled = setter;
        CRTsetting = setter;
    }

    public static void CC()
    {
        if (!CRTsetting)
        {
            CRTset(false);
        }
    }
}
