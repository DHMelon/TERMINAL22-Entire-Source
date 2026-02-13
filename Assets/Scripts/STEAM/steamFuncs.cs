using Steamworks;
using UnityEngine;

public class steamFuncs : MonoBehaviour
{
    private static int clearCounter = 0;
    private static int invalidCounter = 0;
    
    public static void giveACHV(string API_NAME)
    {
        Debug.Log("Awarded: " + API_NAME);
        if(GameObject.Find("steamobj") == null) { return; }
        SteamUserStats.SetAchievement(API_NAME);
        SteamUserStats.StoreStats();
    }

    public static void incrementStats(string name)
    {
        switch (name)
        {
            case "CLEAN":
                clearCounter++;
                
                if (clearCounter == 50)
                {
                    giveACHV("OBSESSED");
                }

                break;
            
            case "INVALID":
                invalidCounter++;
                
                if (invalidCounter == 100)
                {
                    giveACHV("INVALID");
                }
                
                break;
        }
    }
}
