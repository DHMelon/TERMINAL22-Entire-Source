using Steamworks;
using UnityEngine;

public class steamInit : MonoBehaviour
{
    public bool eraseAchvDebug = false;
    
    // Start is called before the first frame update
    private void Awake()
    {
        if (eraseAchvDebug)
        {
            SteamUserStats.ResetAllStats(true);
        }
        
        try {
            if (SteamAPI.RestartAppIfNecessary((AppId_t)2704020)) {
                Application.Quit();
                return;
            }
        }
        catch (System.DllNotFoundException e) {
            Debug.LogError("[Steamworks.NET] Could not load [lib]steam_api.dll/so/dylib. It's likely not in the correct location.\n" + e, this);
            Application.Quit();
            return;
        }
    }
}
