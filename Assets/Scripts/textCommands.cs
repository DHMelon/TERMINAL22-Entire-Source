using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class textCommands : MonoBehaviour
{
    private static List<string> cmdSplit;
    public static bool pauseSeq = false;
    public static string targetLock = "any";

    static Dictionary<string, int> pointToStory = new Dictionary<string, int>();

    public static bool scanCommand(string scan)
    {
        if (scan.Length <= 2 || scan[0] != '[' || scan[^1] != ']') return false;
        scan = scan.Substring(1, scan.Length - 2);
        cmdSplit = scan.Split(":").ToList(); // THIS IS THE FILE COMMAND READER.
        if (cmdSplit.Count > 1)
        {
            cmdSplit[1] = cmdSplit[1].Replace(";", " ").Replace("{", "[").Replace("}", "]");
        }

        commandTree();
        return true;
    }

    private static void commandTree()
    {
        switch (cmdSplit[0])
        {
            case "lock-text":
            {
                switchText(cmdSplit[1] == "true");
                break;
            }
            case "wait-input":
            {
                holdGameTillInput(cmdSplit[1]);
                break;
            }
            case "story":
            {
                storyHold(cmdSplit[1]);
                break;
            }
            case "tutorial":
            {
                tutorialSet(Int16.Parse(cmdSplit[1]));
                break;
            }
            case "clear":
            {
                textEngine t = GameObject.Find("textManager").GetComponent<textEngine>();
                t.clearText();
                break;
            }
            case "savepass":
            {
                savePasswordCall(cmdSplit[1]);
                break;
            }
        }
    }

    private static void savePasswordCall(string target)
    {
        string[] split_info = target.Split(' ');
        terminal.savePassword(split_info[0], split_info[1]);
    }

    private static void tutorialSet(int code)
    {
        dataPASS.continueTutorial(code);
    }

    private static void storyHold(string target)
    {
        dataPASS.onHoldCache = target;
        dataPASS.autoSave(true);
        
        terminal t = GameObject.Find("TERMINAL22").GetComponent<terminal>();
        MonoBehaviour instance = t;
        instance.StartCoroutine(holder(t, target));
    }

    public static IEnumerator holder(terminal t, string keyID, bool instantSkip=false)
    {
        if(!instantSkip) //Only triggered as true when called as cache
        {
            yield return new WaitForSeconds(0.5f);
            yield return new WaitUntil(() => t.connectedTo == null && !terminal.inFile);
            
        }

        yield return new WaitForSeconds(0.75f);

        if (pointToStory.Count == 0)
        {
            fillOut();
        }

        //var gbParent = GameObject.Find("storyGroup");
        var gb = GameObject.Find(keyID);
        if(gb != null)
        {
            switchMusic(keyID);
            gb.GetComponent<scriptPlay>().manualStart();
        }
    }

    public static void switchMusic(string keyID)
    {
        var x = GameObject.FindGameObjectsWithTag("music");
        foreach (var y in x)
        {
            y.GetComponent<musicProgress>().startOnStart = false;
            y.GetComponent<musicProgress>().stopMusic();
            if (keyID == y.transform.name)
            {
                dataPASS.activeMusicHandle = y;
                
                try
                {
                    runSong(y);
                }
                catch (Exception)
                {
                    runSong(y);
                }
            }
        }
    }

    public static void stopMUSIC()
    {
        var x = GameObject.FindGameObjectsWithTag("music");
        foreach (var y in x)
        {
            y.GetComponent<musicProgress>().stopMusic();
        }
    }

    private static void runSong(GameObject y)
    {
        //yield return new WaitForSeconds(1.0f);
        y.GetComponent<musicProgress>().setMusicProperty();
        y.GetComponent<musicProgress>().startMusic();
    }
 
    private static void switchText(bool status)
    {
        playerEngine.lockInput = status;
    }

    private static void holdGameTillInput(string holdTill)
    {
        pauseSeq = true;
        targetLock = holdTill;
    }

    private static void fillOut()
    {
        pointToStory.Add("dugtoodeep", 0);
        pointToStory.Add("sandra1", 1);
        pointToStory.Add("liamUnderstanding", 2);
        pointToStory.Add("liamEVE", 3);
    }
}
