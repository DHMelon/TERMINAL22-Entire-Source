using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

public class saveDATA
{
    public string lastNetwork;
    public List<string> storyViewed;
    public List<string> nodesViewed;
    public bool deepSYSTEM;
    
    public int speed = 1;
    public int connection = 1;
    public int dash = 1;
    public int nextTrainingRun = 0;

    public bool counterTutorial;

    public int difficulty = 1; 
    /*
     * 0: Easy
     * 1: Medium
     * 2: Hard
     * 3: CR1MS3N_S08LS
     */
    
    public string progressMOST = "none";
    
    public string onHoldCache = ""; // So you cannot skip essential cutscenes/events like comms

    public List<string> preventEventDup;
    public List<string> actuallyCompleted;
    public bool ADAM_SPAWN = false;

    public bool midGameDream = false;
}

public class dataPASS : MonoBehaviour
{

    public static bool ADAM_SPAWN = false;
    
    public static int difficulty = 1; // Default is medium
    
    public static string bootTarget; //Only when data cracking is valid, if not the data pass resets this parameter
    public static string lastNetwork;
    public int _continueTutorial;

    public static bool deepSYSTEM = false;
    public static bool EVER_HINTED = false;
    public static GameObject activeMusicHandle;

    public static int securityLVL = 1;
    public static bool UNIT22battle = false; //TODO: EDIT THIS PLEASE
    
    public static int autoSaveCounter;

    public static List<string> storyViewed = new List<string>();
    public static List<string> nodesViewed = new List<string>();

    public static int speed = 1;
    public static int connection = 1;
    public static int dash = 1;
    public static int nextTrainingRun = 2;

    public static bool counterTutorial = false;

    public static bool midGameDream = false;

    public static string onHoldCache = "";

    public static List<string> gameSequence = new List<string> // The game sequence
        { 
            "none", "localhost", "network-24901", 
            "network-21129", "VOID-OFFICE", "melisafan", 
            "VOID-DEVELOPMENT334", "NETWORK-NEWS", "KOLACORP", 
            "CAFE-VIOLET", "RIPPLESOFTWARE", "MEDIVITA-MEDIWORKS", 
            "SSCO-PRIVATE", "VRPRESEARCH", "ABYSS-CENTERAL-4832",
        };
    public static string progressMOST = "none";
    private static readonly int Save = Animator.StringToHash("save");

    public static List<string> preventEventDup = new List<string>();
    public static List<string> actuallyCompleted = new List<string>();

    public static bool validProgressionCheck(string progressionPoint)
    {
        int current = gameSequence.IndexOf(progressMOST);
        int newIndex = gameSequence.IndexOf(progressionPoint);
        return current + 1 >= newIndex;
    }
    
    public static void updateSequenceProgress(string CSS)
    {
        int cealing = gameSequence.IndexOf(progressMOST);
        int rightNow = gameSequence.IndexOf(CSS);
        if (rightNow > cealing) //Do update
        {
            progressMOST = CSS;
            Debug.Log("Sequence Update: " + CSS);
        }
    }

    public static bool trainingRunCheck()
    {
        var lvl = speed + connection + dash;
        if (nextTrainingRun > 0)
        {
            nextTrainingRun -= securityLVL;
            return false;
        }
        else
        {
            if (speed == 4 && connection == 4 && dash == 4) return false; //If the level is max
            nextTrainingRun = (int)(lvl * 1.5f);
            return true;
        }
    }

    public static void autoSave(bool blockICON=false) // Eh this works well enough won't it hopefully it will.
    {
        if (autoSaveCounter < 0)
        {
            autoSaveCounter++;
        }
        else
        {
            autoSaveCounter = 0;
            GameObject.Find("dataPass").GetComponent<dataPASS>().save(blockICON);
        }
    }

    public static int continueTutorial(int setter = -99)
    {
        if(setter == -99)
        {
            try
            {
                return GameObject.Find("dataPass").GetComponent<dataPASS>()._continueTutorial;
            }
            catch (Exception)
            {
                return -1;
            }
        }
        else
        {
            GameObject.Find("dataPass").GetComponent<dataPASS>()._continueTutorial = setter;
            return -99;
        }
    }
    
    void Awake()
    {
        if (GameObject.FindGameObjectsWithTag("dataPass").Length == 1)
        {
            activeMusicHandle = GameObject.Find("mainMusic");
            bootTarget = null;
            DontDestroyOnLoad(this.gameObject);
            
            autoSaveCounter = 0;
            continueTutorial(-1);
        }
        else
        {
            GameObject.Find("TERMINAL22").transform.parent = GameObject.Find(lastNetwork).transform;

            var allMusic = GetComponentsInChildren<musicProgress>();
            foreach (var VARIABLE in allMusic)
            {
                VARIABLE.startOnStart = false;
                //Re-write cause destroy is not fast enough in execution order.
            }

            if (deepSYSTEM)
            {
                terminal.setDeepsystemVisual();
            }
            
            // This has to be run every time the scene is loaded or it breaks!!
            foreach (var x in storyViewed)
            {
                GameObject kickItsAss = GameObject.Find(x);
                if (kickItsAss != null)
                {
                    kickItsAss.SetActive(false); // Disable already viewed events
                }
            }
            
            Destroy(this.gameObject); 
            return;
        }

        load();
    }

    public void load()
    {
        string filePath = Path.Combine(Application.persistentDataPath, "data.json");
        if (File.Exists(filePath))
        {
            string dataRead = File.ReadAllText(filePath);
            dataRead = DecryptFromBase64(dataRead);
            Debug.Log(dataRead);
            saveDATA saveData = JsonUtility.FromJson<saveDATA>(dataRead);

            //Boot into correct network
            dataPASS.lastNetwork = saveData.lastNetwork;
            GameObject.Find("TERMINAL22").transform.SetParent(GameObject.Find(lastNetwork).transform);
            
            //Check if that is the deepsystem.
            dataPASS.deepSYSTEM = saveData.deepSYSTEM;
            if (deepSYSTEM)
            {
                GameObject.Find("TERMINAL22").GetComponent<terminal>().deepSYSTEM_BOOT(true);
                
                textCommands.switchMusic("deepSystem");
                terminal.bootMessage = "Booted into the deepsystem";
            }
            
            //Load the story objects the player already went through, delete them to disable automatic triggers.
            dataPASS.storyViewed = saveData.storyViewed;
            foreach (var x in storyViewed)
            {
                GameObject kickItsAss = GameObject.Find(x);
                if (kickItsAss != null)
                {
                    kickItsAss.SetActive(false); // Disable already viewed events
                }
            }
            
            dataPASS.ADAM_SPAWN = saveData.ADAM_SPAWN;
            if (dataPASS.ADAM_SPAWN)
            {
                var deepSystemTree = GameObject.Find("JEOI#RN@NJIODIAOSD").transform;
                specialEventCalls.NEURALENGINE();
                for (int x = 0; x < deepSystemTree.transform.childCount; x++)
                {
                    if(deepSystemTree.GetChild(x).name != "TERMINAL22" 
                       && deepSystemTree.GetChild(x).name != "NEURALENGINE_CENTERAL_ADAM")
                    {
                        Destroy(deepSystemTree.GetChild(x).gameObject);
                    }
                }
            }
            
            //Load the nodes viewed, specifically for the deep system event.
            dataPASS.nodesViewed = saveData.nodesViewed;
            dataPASS.speed = saveData.speed;
            dataPASS.connection = saveData.connection;
            dataPASS.dash = saveData.dash;
            dataPASS.nextTrainingRun = saveData.nextTrainingRun;
            dataPASS.counterTutorial = saveData.counterTutorial;
            dataPASS.difficulty = saveData.difficulty;
            dataPASS.progressMOST = saveData.progressMOST;
            dataPASS.onHoldCache = saveData.onHoldCache;
            //No further action needed for now.
            
            dataPASS.preventEventDup = saveData.preventEventDup;
            dataPASS.actuallyCompleted = saveData.actuallyCompleted;

            dataPASS.midGameDream = saveData.midGameDream;
            
            IEnumerator eventLoader()
            {
                yield return new WaitForEndOfFrame();
                yield return new WaitForEndOfFrame();
                foreach (var checkEventCompletion in dataPASS.preventEventDup)
                {
                    if (!dataPASS.actuallyCompleted.Contains(checkEventCompletion))
                    {
                        specialEventCalls.eventTree(checkEventCompletion, true);
                        break;
                    }
                }
                
                if(dataPASS.midGameDream) dataPASS.activeMusicHandle.GetComponent<musicProgress>().musicMute();
            }

            StartCoroutine(eventLoader());
        }
    }

    public void save(bool blockICON=false)
    {
        dataPASS.lastNetwork = GameObject.Find("TERMINAL22").transform.parent.name;
        if (lastNetwork == "localhost" || lastNetwork == "none") return;
        
        if (lastNetwork == "localhost" && !dataPASS.storyViewed.Contains("intro"))
        {
            lastNetwork = "none"; // Don't save network unless tutorial is over
        }

        saveDATA saveData = new saveDATA
        {
            lastNetwork = dataPASS.lastNetwork,
            storyViewed = dataPASS.storyViewed,
            deepSYSTEM = dataPASS.deepSYSTEM,
            nodesViewed = dataPASS.nodesViewed,
            
            ADAM_SPAWN = dataPASS.ADAM_SPAWN,

            speed = dataPASS.speed,
            connection = dataPASS.connection,
            dash = dataPASS.dash,
            nextTrainingRun = dataPASS.nextTrainingRun,

            counterTutorial = dataPASS.counterTutorial,

            difficulty = dataPASS.difficulty,

            progressMOST = dataPASS.progressMOST,
            
            onHoldCache = dataPASS.onHoldCache,
            
            preventEventDup = dataPASS.preventEventDup,
            actuallyCompleted =  dataPASS.actuallyCompleted,
            
            midGameDream = dataPASS.midGameDream,
        };

        string data = JsonUtility.ToJson(saveData);
        Debug.Log(data);
        if(isSaveFileChanged(data) && !blockICON)
        {
            data = EncryptToBase64(data);
            string filePath = Path.Combine(Application.persistentDataPath, "data.json");
            File.WriteAllText(filePath, data);
            Debug.Log("Written: " + filePath);

            var gb = GameObject.Find("saveicon");
            if (gb != null) gb.GetComponent<Animator>().SetTrigger(Save);
            else Debug.Log("Cannot find save icon, fix that dummy (if you are seeing this as the player" +
                           "dummy is referring to me, the developer of this game.)");
        }
        else
        {
            Debug.Log("NO ICON DISPLAY");
        }
    }

    private bool isSaveFileChanged(string dataToWrite)
    {
        string filePath = Path.Combine(Application.persistentDataPath, "data.json");
        if (File.Exists(filePath))
        {
            string dataRead = File.ReadAllText(filePath);
            dataRead = DecryptFromBase64(dataRead);
            if (dataRead == dataToWrite)
            {
                return false;
            }
        }

        return true;
    }

    private string EncryptToBase64(string data)
    {
        byte[] bytesToEncode = Encoding.UTF8.GetBytes(data);
        string base64String = Convert.ToBase64String(bytesToEncode);
        return base64String;
    }
    private string DecryptFromBase64(string base64Data)
    {
        byte[] bytesToDecode = Convert.FromBase64String(base64Data);
        string decryptedData = Encoding.UTF8.GetString(bytesToDecode);
        return decryptedData;
    }
}
