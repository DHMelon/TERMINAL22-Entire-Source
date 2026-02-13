using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class terminal : MonoBehaviour
{
    public static List<string> commandHistory = new List<string>();
    public static int onHistoryIndex = -1;
    private readonly int commandHistoryLimit = 20;
    private List<npcPC> allPCs = new List<npcPC>();
    public npcPC connectedTo = null;
    public npcPC connectedToOLD = null;

    public static string bootMessage = "Logged into UNIT22 successfully.";
    public GameObject tEngine;
    private textEngine engine;

    public static int e22progress = 0;
    public static string currentDirectorySubset = "";

    public GameObject LOADBAR;
    public bool fingerprintDEL = false;

    public Color defaultColor;

    public TextAsset helpFile; // I hate myself so much
    
    public int onUnlockDeepSystem = 0;
    
    [HideInInspector]
    public static bool inFile = false;
    public bool isConnected = false;
    public bool attemptingConnection = false;
    private int failedConnectionCounter = 0;
    private bool shouldbeHeld = false;

    public static bool LOCKED_EVENT_TRISHA = false;
    private static int hintEVENTcounter = 0;
    private bool[] viewedVideo = new[] { false, false, false };

    private float untouchedTimer;
    private musicProgress mpg;
    
    private bool EVENT_CHECK(ref string returned, string tryingToRun)
    {
        if (LOCKED_EVENT_TRISHA)
        {
            var xCheck = tryingToRun.Split(' ')[0];
            if (tryingToRun.Split(' ')[0] == "view")
            {
                tryingToRun = tryingToRun.Replace("view", "play");
            }
            
            if (new string[3]{"device", "network", "crack"}.Contains(xCheck))
            {
                returned = "An unexpected error occured";
                StartCoroutine(STC.bigTextGlitch(0.0f, 1.0f, "STAY"));
                hintEVENTcounter++;
                if (hintEVENTcounter >= 3)
                {
                    StartCoroutine(STC.bigTextGlitch(1.0f, 1.0f, "filescan"));
                }
                return false;
            }
            else if (tryingToRun.Split(' ')[0] == "play")
            {
                switch (tryingToRun.Split(' ')[1])
                {
                    case "24_07_2020":
                        viewedVideo[0] = true;
                        break;
                    case "01_08_2020":
                        viewedVideo[1] = true;
                        break;
                    case "07_04_2021":
                        viewedVideo[2] = true;
                        break;
                }

                if (!viewedVideo.Contains(false)) //EXIT OUT OF IT
                {
                    StartCoroutine(QUIT_EVENT_TRISHA());
                }
            }
            else if (xCheck == "filescan")
            {
                returned = "24_07_2020{AUDIO}, 01_08_2020{AUDIO}, 07_04_2021{AUDIO}";
                return false;
            }
        }

        return true;
    }

    private IEnumerator QUIT_EVENT_TRISHA()
    {
        var y_ = GameObject.Find("ap").GetComponent<AudioSource>();
        yield return new WaitUntil(() => GameObject.Find("loadbar(Clone)") != null);
        yield return new WaitUntil(() => GameObject.Find("loadbar(Clone)") == null);
        yield return new WaitForSeconds(0.2f);
        yield return new WaitUntil(() => !y_.isPlaying && !shouldbeHeld);
        //TODO: Replace this with actual code flags for audio player
        LOCKED_EVENT_TRISHA = false;
        gameObject.transform.SetParent(GameObject.Find("MEDIVITA-MEDIWORKS").transform);

        playerEngine.lockInput = true;
        dataPASS.activeMusicHandle.GetComponent<musicProgress>().frameMute();
        
        savePassword("sandrapc", "ETHER1999");
        
        engine.addText("System was disconnected from 'UNKNOWN-ISOLATED' and connected to 'MEDIVITA-MEDIWORKS' " +
                       "due to an unexpected error.");
        textCommands.switchMusic("mainMusic");
        StartCoroutine(STC.bigTextGlitch(0.0f, 2.0f, "I WILL NOT BE HIS VESSEL"));
        StartCoroutine(STC.bigTextGlitch(2.0f, 4.0f, "ETHER1999"));
        StartCoroutine(STC.bigTextGlitch(6.0f, 2.0f, "SANDRA."));
        StartCoroutine(STC.bigTextGlitch(8.0f, 4.0f, "THE COMPUTER HOLDS WHAT YOU SEEK"));
        
        StartCoroutine(STC.glitchChange(9.0f, 0.05f, "THE COMPUTER HOLDS WHAT WE SEEK", 
            "THE COMPUTER HOLDS WHAT YOU SEEK"));
        StartCoroutine(STC.glitchChange(9.5f, 0.05f, "THE COMPUTER HOLDS WHAT WE SEEK", 
            "THE COMPUTER HOLDS WHAT YOU SEEK"));
        StartCoroutine(STC.glitchChange(10.5f, 0.05f, "THE COMPUTER HOLDS WHAT WE SEEK", 
            "THE COMPUTER HOLDS WHAT YOU SEEK"));

        yield return new WaitForSeconds(12.1f);
        dataPASS.activeMusicHandle.GetComponent<musicProgress>().startMusic();
        dataPASS.activeMusicHandle.GetComponent<musicProgress>().unmuteFrame();
        playerEngine.lockInput = false;
        if(!dataPASS.actuallyCompleted.Contains("trishawork"))dataPASS.actuallyCompleted.Add("trishawork");
    }


    public void deepSYSTEM_BOOT(bool disableSave=false)
    {
        setDeepsystemVisual();
        if(engine != null) engine.clearText(""); // This check is just for save loading.
        dataPASS.deepSYSTEM = true;
        GameObject.Find("TERMINAL22").transform.SetParent(GameObject.Find("JEOI#RN@NJIODIAOSD").transform);
        
        if(!disableSave) dataPASS.autoSave();
        
        steamFuncs.giveACHV("DEEPSYSTEM");
    }
    
    public void processCommand(string command)
    {
        string commandHistory__ = command.ToString();
        if (commandHistory__[0] != '>')
        {
            commandHistory__ = ">" + commandHistory__;
        }
        
        if(commandHistory__ != ">") commandHistory.Insert(0, commandHistory__);
        onHistoryIndex = -1;
        cleanCommandHistory();
        command = command.Substring(1, command.Length - 1);
        string commandINIT = command.Split(" ")[0];

        if (command.Contains(":") && !command.Contains(" "))
        {
            commandINIT = command.Split(":")[0];
        }
        
        string returned = "Invalid command";
        
        if (scriptPlay.isScriptHappening)
        {
            returned = ""; //INVALID would fill up the entire screen and I don't want that thanks.
        }

        if (command == "quit-game")
        {
            textCommands.stopMUSIC();
            Destroy(GameObject.Find("dataPass"));
            Application.Quit(); // If I try direct menu return the game fucks up
            // So just quit and take the easy way out
        }

        try
        {
            if (!inFile)
            {
                if (!attemptingConnection)
                {
                    if (!dataPASS.deepSYSTEM)
                    {
                        if (EVENT_CHECK(ref returned, command))
                        {
                            switch (commandINIT)
                            {
                                case "deepsystem":
                                    if (connectedTo == null && !dataPASS.deepSYSTEM)
                                    {
                                        switch (command)
                                        {
                                            case "deepsystem:isolation:end":
                                                if (onUnlockDeepSystem == 0)
                                                {
                                                    textCommands.switchMusic("DEITYmusic");
                                                    StartCoroutine(STC.bigTextGlitch(0.0f, 2.0f, "STOP"));
                                                    returned = "Isolation of the deepsystem gate was ended.";
                                                    STC.suggestionONE[^1] = "deepsystem:firewall:3219:exitprotocol";
                                                    onUnlockDeepSystem++;
                                                }

                                                break;
                                            case "deepsystem:firewall:3219:exitprotocol":
                                                if (onUnlockDeepSystem == 1)
                                                {
                                                    StartCoroutine(STC.bigTextGlitch(0.0f, 2.0f, "DO YOU WANT AN ANSWER THAT BAD?"));
                                                    returned = "Firewall was disable with protocol 3219";
                                                    STC.suggestionONE[^1] = "deepsystem:key:true:35921";
                                                    onUnlockDeepSystem++;
                                                }

                                                break;
                                            case "deepsystem:key:true:35921":
                                                if (onUnlockDeepSystem == 2)
                                                {
                                                    StartCoroutine(STC.bigTextGlitch(0.0f, 3.1f, "THEN I'LL GIVE YOU THE TRUTH"));
                                                    returned = "Deepsystem gate is open. Use the command 'deepsystem' to enter the deepsystem.";
                                                    onUnlockDeepSystem++;
                                                }

                                                break;
                                            case "deepsystem":
                                                if (onUnlockDeepSystem == 3)
                                                {
                                                    GameObject.Find("DEITYmusic").GetComponent<musicProgress>().stopNow();
                                                    StartCoroutine(STC.bigTextGlitch(0.0f, 3.1f, "IT WAS ALL YOUR FAULT."));
                                                    deepSYSTEM_BOOT();
                                                    returned = "Booted into the deepsystem";
                                                }

                                                break;
                                        }
                                    }

                                    break;
                                case "printx":
                                    if (!fingerprintDEL && connectedTo == null && command == "printx delete auth22subsys unitcode284927")
                                    {
                                        StartCoroutine(STC.bigTextGlitch(0.0f, 1.0f, "I CAN SEE YOU"));
                                        fingerprintDEL = true;
                                        returned = "Fingerprints deleted.";
                                    }

                                    break;
                                case "crack":
                                    returned = crack(command);
                                    break;
                                case "echo":
                                    if (command != "echo")
                                    {
                                        returned = command.Replace("echo ", "");
                                    }
                                    else
                                    {
                                        returned = "";
                                    }

                                    break;
                                case "device":
                                    returned = device(command);
                                    break;
                                case "network":
                                    returned = networkTree(command);
                                    break;
                                case "e22-compile-progress":
                                    if (connectedTo == null)
                                    {
                                        returned = e22progress + "% has been rebuilt.";
                                    }

                                    break;
                                case "savedpasswords":
                                    if (connectedTo == null)
                                    {
                                        returned = returnSavedPass();
                                    }

                                    break;
                                case "connect":
                                    if (command.Split(" ").Length < 2)
                                    {
                                        returned = "Connect needs to state which computer to connect to.";
                                        break;
                                    }

                                    returned = device("device " + command); //shortcutForConnections
                                    break;
                                case "disconnect":
                                    returned = disconnect();
                                    break;
                                case "clear":
                                    steamFuncs.incrementStats("CLEAN");
                                    engine.clearText(currentDirectorySubset);
                                    returned = "Cleared output";
                                    break;
                                case "view":
                                    returned = view(command);
                                    break;
                                case "play":
                                    returned = play(command);
                                    break;
                                case "exit":
                                    returned = "You have to be viewing a file in order to use exit.";
                                    break;
                                case "filescan":
                                    returned = connectedTo == null ? "You don't have permission to perform a filescan." : filescan();
                                    break;

                                case "help":
                                    returned = view("view help");
                                    break;

                                case "save":
                                    if (connectedTo == null) // Cannot save from another computer
                                    {
                                        GameObject.Find("dataPass").GetComponent<dataPASS>().save(); //TODO: test
                                        returned = "Save data written to disk.";
                                    }
                                    else
                                    {
                                        returned = "You cannot save progess while connected to another device.";
                                    }

                                    break;

                                case "hint":
                                    returned = "[HINT-ENGINE]: " + hint();
                                    break;
                                
                                // Silly Commands:
                                case "ls":
                                    returned = "[FILESYSTEM OSTYPE_ERROR]: This command is depricated, try using filescan instead.";
                                    break;
                                case "sudo":
                                    returned = "[SECPASS ERROR]: Cannot provide root access.";
                                    break;
                                case "top":
                                    returned = "Failed to fetch process headers.";
                                    break;
                            }

                            //For contextual speaking with the machine itself
                            switch (command.ToLower())
                            {
                                case "who are you?":
                                    returned = "Unable to process command.";
                                    break;
                                case "why did you go out that night?":
                                    returned = "Unable to_ get process_ away command.";
                                    break;
                            }
                            
                            var secretCheck = command.ToLower().Split(" ");
                            if (secretCheck[0] == "who" && secretCheck[1] == "is")
                            {
                                var newArray = secretCheck.Skip(2);
                                string newText = String.Join(' ', newArray);
                                newText = newText.Replace("?", "");
                                newText = newText.Replace(".", "");
                                newText = newText.Replace("!", "");
                                newText = newText.Replace(",", "");

                                var secretRETURN = SECRET_BRANCH.SECRET_PROCESS(newText);
                                if (secretRETURN != "NO_SECRET") returned = secretRETURN;
                            }
                        }
                    }
                    else
                    {
                        switch (commandINIT)
                        {
                            case "neuralnode":
                                returned = device(command.Replace("neuralnode", "device"));
                                break;
                            case "connect":
                                if (command == "connect NEURALENGINE_CENTERAL_ADAM") specialEventCalls.UNIT22();
                                returned = crack(command.Replace("connect", "crack"));
                                break;
                            case "neuralscan":
                                returned = device("device scan");
                                break;
                            case "disconnect":
                                returned = disconnect();
                                break;
                            case "memoryscan":
                                returned = connectedTo == null ? "You don't have permission to perform a memoryscan." : filescan();
                                break;
                            case "help":
                                returned = view("view helpCODE45793");
                                break;
                            case "play":
                                returned = play(command);
                                break;
                            case "view":
                                returned = view(command);
                                break;
                            case "clear":
                                steamFuncs.incrementStats("CLEAN");
                                engine.clearText(currentDirectorySubset);
                                returned = "Cleared output";
                                break;
                            case "save":
                                if (connectedTo == null) // Cannot save from another computer
                                {
                                    GameObject.Find("dataPass").GetComponent<dataPASS>().save(); //TODO: test
                                    returned = "Save data written to disk.";
                                }
                                else
                                {
                                    returned = "You cannot save progess while connected to a neuralnode";
                                }

                                break;
                        }

                        returned = returned.Replace("device", "node");
                        returned = returned.Replace(", TERMINAL22", "");
                    }
                }
                else
                {
                    if (connectedTo.password != command)
                    {
                        returned = "Incorrect password.";
                        failedConnectionCounter++;
                        if (failedConnectionCounter == 3)
                        {
                            connectedTo = (npcPC)connectedToOLD;
                            engine.clearText(currentDirectorySubset);
                            returned = "Connection attempt failed: too many password attempts";
                            this.GetComponents<AudioSource>()[0].Play();
                            attemptingConnection = false;
                        }
                    }
                    else
                    {
                        savePassword(connectedTo.name, connectedTo.password);
                        engine.clearText(currentDirectorySubset);
                        engine.setColor(connectedTo.color);
                        this.GetComponents<AudioSource>()[0].Play();
                        returned = "Sucessfully created a temporary import for T22 network-run functionalities.\n\n>Welcome back " + connectedTo.ownerName;
                        attemptingConnection = false;
                        isConnected = true;
                        specialEventCalls.eventTree(connectedTo.name);
                        mpg.stepOn = 2;
                    }
                }
            }
            else
            {
                switch (commandINIT)
                {
                    case "exit": //TT
                        mpg.stepOn -= 1;
                        returned = "File closed.";
                        engine.clearText(currentDirectorySubset);
                        inFile = false;
                        break;
                    default:
                        returned = "";
                        break;
                }
            }
        }
        catch (Exception exception)
        {
            Debug.Log(exception);
            returned = "Unexpected command error has occured.";
        }
        if(returned != "")
        {
            if(returned=="Invalid command") steamFuncs.incrementStats("INVALID");
            engine.addText(returned);
        }
    }

    private string  filescan()
    {
        npcPC pcx = connectedTo.GetComponent<npcPC>();
        string returner = "";
        foreach (var VARIABLE in pcx.textFiles)
        {
            if (!VARIABLE.name.Contains("[HIDDEN]"))
            {
                returner += VARIABLE.name + " ";
            }
        }

        foreach (var VARIABLE in pcx.audioFiles)
        {
            if (!VARIABLE.name.Contains("[HIDDEN]"))
            {
                returner += VARIABLE.name + "{AUDIO} ";
            }
        }

        foreach (var VARIABLE in pcx.videoFiles)
        {
            if (!VARIABLE.name.Contains("[HIDDEN]"))
            {
                returner += VARIABLE.name + "{VIDEO} ";
            }
        }
        
        return "[FOUND]: " + returner;
    }

    private string crack(string command)
    {
        List<string> commandSplit = command.Split(' ').ToList();
        if (commandSplit.Count < 2)
        {
            return "Not a valid chain of crack commands.";
        }
        
        List<GameObject> allDevices = networkGetDevices();
        List<string> _names = new List<string>();
        foreach (var c in allDevices)
        {
            _names.Add(c.name);
        }

        if (_names.Contains(commandSplit[1]))
        {
            var cd = allDevices[_names.IndexOf(commandSplit[1])];
            npcPC pc = cd.GetComponent<npcPC>();
            if (pc.securityLVL == 99)
            {
                return "Device firewall is too strong. No viable attack options found.";
            }
            
            dataPASS.bootTarget = pc.gameObject.name;

            string targetScene;
            switch (pc.securityLVL)
            {
                default:
                    targetScene = "INSANE_IDEA";
                    bootMessage = engine.mainText.text[1..];
                    bootMessage += "\n\n>Device cracking sequence is about to begin...";
                    bootMessage += "\n\n>Cracking process exit with FAILCODE: 845";
                    break;
            }

            dataPASS.securityLVL = pc.securityLVL;
            StartCoroutine(crackTransition(targetScene));
            return "Device cracking sequence is about to begin...";
        }
        else
        {
            return "This device is not a member of this network group.";
        }
        
        return "Invalid crack command.";
    }

    private IEnumerator crackTransition(string targetScene)
    {
        var gb = Instantiate(LOADBAR, new Vector2(0, 0), Quaternion.identity);
        gb.transform.SetParent(GameObject.Find("Canvas").transform, false);
        yield return new WaitUntil(() => gb == null);
        
        dataPASS.lastNetwork = transform.parent.name;
        LARGE_TEXT_INIT("ATTACK");
        
        textCommands.stopMUSIC();
        yield return new WaitForSeconds(2.0f);
        textCommands.switchMusic("networkSprint");
        yield return new WaitForSeconds(0.950f);
        SceneManager.LoadScene(targetScene);
    }

    private string device(string command)
    {
        List<string> commandSplit = command.Split(' ').ToList();
        if (commandSplit.Count < 2)
        {
            return "Not a valid chain of device commands.";
        }
        
        List<GameObject> allDevices = networkGetDevices();
        List<string> _names = new List<string>();
        foreach (var c in allDevices)
        {
            _names.Add(c.name);
        }

        switch (commandSplit[1])
        {
            case "scan":
                return "[FOUND]: " + String.Join(", ", _names);
            case "info":
            {
                if (commandSplit.Count < 2)
                {
                    return "The info command has to point to a computer on the network group";
                }
                if (_names.Contains(commandSplit[2]))
                {
                    var cd = allDevices[_names.IndexOf(commandSplit[2])];
                    npcPC pc = cd.GetComponent<npcPC>();
                    if(pc.passwordExposed)
                    {
                        mpg.stepOn++;
                        savePassword(cd.name, pc.password); //Save after info is viewed
                        return "DEVICE NAME: " + cd.name + "\n" +
                               "    IP: " + pc.ip + "\n" +
                               "    BOOT STATUS: " + pc.power.ToString() + "\n" +
                               "    SECURITY LEVEL: " + pc.securityLVL + "\n" +
                               "    PASSWORD EXPOSED: " + pc.password;
                    }
                    else
                    {
                        return "DEVICE NAME: " + cd.name + "\n" +
                               "    IP: " + pc.ip + "\n" +
                               "    BOOT STATUS: " + pc.power.ToString() + "\n" +
                               "    SECURITY LEVEL: " + pc.securityLVL + "\n" +
                               "    PASSWORD EXPOSED: " + "False";
                    }
                }
                else
                {
                    return "This device is not a member of this network group.";
                }
                break;
            }
            case "connect":
                if (commandSplit.Count < 2)
                {
                    return "The info command has to point to a computer on the network group";
                }
                if (_names.Contains(commandSplit[2]))
                {
                    var cd = allDevices[_names.IndexOf(commandSplit[2])];
                    npcPC pc = cd.GetComponent<npcPC>();
                    
                    attemptingConnection = true;
                    connectedToOLD = (npcPC)connectedTo;
                    connectedTo = pc;
                    failedConnectionCounter = 0;
                    engine.clearText(currentDirectorySubset);
                    return "Please type in the password for " + commandSplit[2];
                }
                else
                {
                    return "This device is not a member of this network group."; 
                }
                break;
        }

        return "Invalid device command.";
    }

    private string networkTree(string command)
    {
        List<string> commandSplit = command.Split(' ').ToList();
        if (commandSplit.Count == 1)
        {
            return "Network requires a secondary command to work.";
        }

        if (commandSplit[1] == "current")
        {
            return gameObject.transform.parent.name;
        }

        if (commandSplit[1] == "scan") // This should search for parallel 
        {
            if (connectedTo == null)
            {
                return "You need to be connected to another device to scan for parallel networks";
            }
            else if(string.IsNullOrEmpty(connectedTo.parallelNetwork))
            {
                return "This device does not have any parallel network connections.";
            }
            else
            {
                return "Parallel network detected: " + connectedTo.parallelNetwork;
            }
        }

        if (commandSplit[1] == "switch")
        {
            if (commandSplit.Count == 2)
            {
                return "You need to name the network you want to switch to.";
            }

            try
            {
                if (GameObject.Find(commandSplit[2]).CompareTag("network"))
                {
                    if (connectedTo == null) mpg.stepOn = 2;
                    if (connectedTo != null)
                    {
                        disconnect();
                        mpg.stepOn = 4;
                    }
                    
                    if(dataPASS.validProgressionCheck(GameObject.Find(commandSplit[2]).transform.name))
                    {
                        this.GetComponents<AudioSource>()[0].Play();
                        
                        this.transform.parent = GameObject.Find(commandSplit[2]).transform;
                        specialEventCalls.e22ProgressionTree(this.transform.parent.name.ToString());
                        dataPASS.updateSequenceProgress(this.transform.parent.name.ToString());
                        dataPASS.autoSave();
                        return "Switch successful: TERMINAL22 is now connected to " +
                               this.transform.parent.name.ToString();
                    }
                    else
                    {
                        StartCoroutine(STC.bigTextGlitch(0.0f, 0.5f, "NOT YET"));
                        steamFuncs.giveACHV("OUTOFLINE");
                        return "An unexpected error has occured, could not connect to network.";
                    }
                }
                else
                {
                    return "This is not an existing network.";
                }
            }
            catch (Exception e)
            {
                Debug.Log(e);
                return "Network switching error.";
            }
        }

        return "Not a valid chain of network commands.";
    }

    private string play(string command)
    {
        string filename = "";
        try
        {
            filename = command.Split(" ")[1];
        }
        catch (IndexOutOfRangeException i)
        {
            return "You need to spesify which file should be viewed: 'play [filepath]'";
        }
        
        VideoClip file = null;
        bool possibleHidden = false;
        if(connectedTo == null)
        {
            file = Resources.Load<VideoClip>(filename);
        }
        else
        {
            foreach (var videoFile in connectedTo.videoFiles)
            {
                if (videoFile.name == (filename))
                {
                    file = videoFile;
                }
                else if (videoFile.name.Replace("[HIDDEN]", "") == filename)
                {
                    possibleHidden = true;
                }
            }
        }
        
        if(file == null && possibleHidden) return ("Possible hidden file detected. Try adding [HIDDEN] to the end of the filename.");

        if (file == null) // No video, check audio now
        {
            
            AudioClip fileSecond = null;
            if(connectedTo == null)
            {
                fileSecond = Resources.Load<AudioClip>(filename);
            }
            else
            {
                foreach (var audioFile in connectedTo.audioFiles)
                {
                    if (audioFile.name.Contains(filename))
                    {
                        fileSecond = audioFile;
                    }
                    else if (audioFile.name.Replace("[HIDDEN]", "") == filename)
                    {
                        possibleHidden = true;
                    }
                }
            }

            if (fileSecond == null)
            {
                return possibleHidden ? "Possible hidden file detected. Try adding [HIDDEN] to the end of the filename." : "No audio or video file found by that name.";
            }
            else
            {
                var gb_ = GameObject.Find("ap");
                gb_.GetComponent<AudioSource>().clip = fileSecond;
                dataPASS.activeMusicHandle.GetComponent<musicProgress>().musicMute();
                StartCoroutine(launchAudio(gb_));
                return "Starting audio file...";
            }
        }
        else // There is a video
        {
            var gb_ = GameObject.Find("vp");
            gb_.GetComponent<VideoPlayer>().clip = file;
            if(filename == "media_034") { savePassword("trishawork", "428LLK99"); }
            dataPASS.activeMusicHandle.GetComponent<musicProgress>().musicMute();
            StartCoroutine(launchVideo(gb_));
            return "Starting video file...";
        }
    }

    private void setCONTROLS(bool show)
    {
        GameObject.Find("CONTROL").GetComponent<Text>().enabled = show;
        GameObject.Find("CONTROL_OVERLAY").GetComponent<Image>().enabled = show;
    }

    IEnumerator playEngine(AudioSource ass, VideoPlayer vpp) // TODO: Change this around to make eit more user friendly.
    {
        Debug.Log("Called Engine");
        var timer = GameObject.Find("audiobar").GetComponent<Text>();
        while(true)
        {
            if (Input.GetKeyDown(KeyCode.X))
            {
                shouldbeHeld = false;
                if(ass!=null) ass.Stop();
                if(vpp!=null) vpp.Pause();
                break;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (ass != null)
                {
                    Debug.Log(ass.isPlaying);
                    switch (ass.isPlaying)
                    {
                        case true:
                            ass.Pause();
                            shouldbeHeld = true;
                            break;
                        case false:
                            ass.UnPause();
                            shouldbeHeld = true;
                            break;
                    }
                }

                if (vpp != null)
                {
                    switch (vpp.isPlaying)
                    {
                        case true:
                            vpp.Pause();
                            shouldbeHeld = true;
                            break;
                        case false:
                            vpp.Play();
                            shouldbeHeld = true;
                            break;
                    }
                }
            }
            
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                try
                {
                    if (ass != null && ass.time + 5.0f < ass.clip.length)
                    {
                        ass.time += 5.0f;
                    }

                    if (vpp != null)
                    {
                        vpp.time += 5.0f;
                    }
                }
                catch (Exception)
                {
                    // ignored
                }
            }
            
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                if (ass != null)
                {
                    ass.time -= 5.0f;
                }

                if (vpp != null)
                {
                    vpp.time -= 5.0f;
                }
            }

            if (ass != null)
            {
                timer.text = STC.formatTime(ass.time) + "/" + STC.formatTime(ass.clip.length);
                if (STC.formatTime(ass.time) == STC.formatTime(ass.clip.length))
                {
                    ass.Pause();
                    ass.time = 0.0f;
                }
            }

            yield return null;
        }
    }

    IEnumerator launchAudio(GameObject gb_)
    {
        var gb = Instantiate(LOADBAR, new Vector2(0, 0), Quaternion.identity);
        gb.transform.SetParent(GameObject.Find("Canvas").transform, false);
        yield return new WaitUntil(() => gb == null);
        var audioSource = gb_.GetComponent<AudioSource>();
        audioSource.Play();
        
        playerEngine.lockInput = true;

        GameObject.Find("OVERLAY").GetComponent<Image>().enabled = true;
        GameObject.Find("audiobar").GetComponent<Text>().enabled = true;
        float timeOf = audioSource.clip.length;

        setCONTROLS(true);
        StartCoroutine(playEngine(audioSource, null));
        shouldbeHeld = true;
        yield return new WaitUntil(() => !audioSource.isPlaying && !shouldbeHeld);
        setCONTROLS(false);
        
        GameObject.Find("OVERLAY").GetComponent<Image>().enabled = false;
        GameObject.Find("audiobar").GetComponent<Text>().enabled = false;
        playerEngine.lockInput = false;
        dataPASS.activeMusicHandle.GetComponent<musicProgress>().musicComeBack();
    }

    IEnumerator launchVideo(GameObject gb_)
    {
        var gb = Instantiate(LOADBAR, new Vector2(0, 0), Quaternion.identity);
        gb.transform.SetParent(GameObject.Find("Canvas").transform, false);
        yield return new WaitUntil(() => gb == null);
        VideoPlayer vp = gb_.GetComponent<VideoPlayer>();
        
        GameObject.Find("text").GetComponent<Text>().enabled = false;
        GameObject.Find("textPlayer").GetComponent<Text>().enabled = false;
        GameObject.Find("cursorPlayer").transform.localScale = new Vector2(0, 0);

        vp.enabled = true;
        vp.Play();
        playerEngine.lockInput = true;

        setCONTROLS(true);
        StartCoroutine(playEngine(null, vp));
        shouldbeHeld = true;
        yield return new WaitUntil(() => vp.isPaused && !shouldbeHeld);
        
        GameObject.Find("cursorPlayer").transform.localScale = new Vector2(1, 1);
        GameObject.Find("text").GetComponent<Text>().enabled = true;
        GameObject.Find("textPlayer").GetComponent<Text>().enabled = true;
        
        setCONTROLS(false);
        
        vp.enabled = false;
        playerEngine.lockInput = false;
        dataPASS.activeMusicHandle.GetComponent<musicProgress>().musicComeBack();
    }

    private string view(string command)
    {
        string filename = "";
        try
        {
            filename = command.Split(" ")[1];
        }
        catch (IndexOutOfRangeException i)
        {
            return "You need to spesify which file should be viewed: 'view [filepath]'";
        }

        TextAsset file = null;
        bool possibleHidden = false;
        if(connectedTo == null || filename == "help" || filename == "helpCODE45793")
        {
             file = Resources.Load<TextAsset>(filename);
        }
        else
        {
            foreach (var textFile in connectedTo.textFiles)
            {
                if (textFile.name == (filename))
                {
                    file = textFile;
                }
                else if (textFile.name.Replace("[HIDDEN]", "") == filename)
                {
                    possibleHidden = true;
                }
            }
        }

        if (file == null)
        {
            if (possibleHidden) return ("Possible hidden file detected. Try adding [HIDDEN] to the end of the filename.");
            return (filename + " does not exist.");
        }
        else
        {
            mpg.stepOn = 3;
            engine.clearText(currentDirectorySubset);
            string totalText = "";
            for (int x = 0; x < file.text.Split('\n').Length; x++)
            {
                var ct = file.text.Split('\n');
                if (!textCommands.scanCommand(ct[x]))
                {
                    totalText += ct[x] + "\n";
                }
            }
            engine.setText(totalText);
            inFile = true;

            if (filename == "DM_LILA_KYLE_343")
            {
                steamFuncs.giveACHV("READ_ALL");
            }
            
            return "";
        }
    }

    private string connectTo(string command)
    {
        try
        {
            List<GameObject> allDevices = networkGetDevices();
            List<npcPC> _dev = new List<npcPC>();
            foreach (var c in allDevices)
            {
                _dev.Add(c.GetComponent<npcPC>());
            }
            
            string targetIP = command.Split(" ")[1];
            foreach (var currentPC in _dev)
            {
                if(currentPC != null)
                {
                    if (targetIP == currentPC.ip && currentPC.passwordExposed)
                    {
                        savePassword(connectedTo.name, currentPC.password);
                        connectedTo = currentPC;
                        isConnected = true;
                        engine.clearText(currentDirectorySubset);
                        engine.setColor(connectedTo.color);
                        specialEventCalls.eventTree(connectedTo.name);
                        this.GetComponents<AudioSource>()[0].Play();
                        mpg.stepOn += 1;
                        return ">Sucessfully created a temporary import for T22 network-run functionalities.\nWelcome back " + connectedTo.ownerName;
                    }
                    else if(targetIP == currentPC.ip && !currentPC.passwordExposed)
                    {
                        return "An exposed password is necessary in order to make a direct IP connection.";
                    }
                }
            }
        }
        catch (IndexOutOfRangeException e)
        {
            return "Connection code needs to be provided in order to attempt a direct connect";
        }
        

        return "Target connection code does not exist or it is hidden";
    }

    private string disconnect()
    {
        if (connectedTo == null)
        {
            return "TERMINAL22 is not connected to any external device.";
        }
        else
        {
            if (dataPASS.deepSYSTEM)
            {
                defaultColor = Color.white;
                
                bool valid = true;
                var deepSystemTree = gameObject.transform.parent;
                for (int x = 0; x < deepSystemTree.transform.childCount; x++)
                {   
                    if (!dataPASS.nodesViewed.Contains(deepSystemTree.GetChild(x).name) && deepSystemTree.GetChild(x).name != "TERMINAL22")
                    {
                        valid = false;
                    }
                }

                if (valid)
                {
                    specialEventCalls.NEURALENGINE();
                    dataPASS.autoSave();
                    for (int x = 0; x < deepSystemTree.transform.childCount; x++)
                    {
                        if(deepSystemTree.GetChild(x).name != "TERMINAL22" 
                           && deepSystemTree.GetChild(x).name != "NEURALENGINE_CENTERAL_ADAM")
                        {
                            Destroy(deepSystemTree.GetChild(x).gameObject);
                        }
                    }
                }
            }
            
            var ipKeep = connectedTo.ip;
            connectedTo = null;
            isConnected = false;
            engine.setColor(defaultColor);
            engine.clearText(currentDirectorySubset);
            mpg.stepOn = 1;
            
            dataPASS.autoSave();
            this.GetComponents<AudioSource>()[1].Play();
            return "TERMINAL22 disconnected from " + ipKeep;
        }
    }

    private void cleanCommandHistory()
    {
        if (commandHistory.Count > commandHistoryLimit)
        {
            commandHistory.RemoveAt(commandHistory.Count - 1);
        }
    }

    public static void savePassword(string passwordTo, string password)
    {
        string path = Path.Combine(Application.persistentDataPath, "savedPasswords.json");
        if (!File.Exists(path))
        {
            using (File.Create(path)) { }
        }
        string content = File.ReadAllText(path);
        
        if (!content.Contains(passwordTo))
        {
            File.AppendAllText(path, passwordTo + ":" + password + " ");
        }
    }

    private static string returnSavedPass()
    {
        try
        {
            string path = Path.Combine(Application.persistentDataPath, "savedPasswords.json");
            string content = File.ReadAllText(path);
            return content;
        }
        catch (Exception e)
        {
            return "No saved passwords found.";
        }
    }
    
    private void Start()
    {
        if (dataPASS.storyViewed.Contains("michael"))
        {
            Array.Resize(ref STC.suggestionONE, STC.suggestionONE.Length + 1);
            STC.suggestionONE[^1] = "deepsystem:isolation:end";
        }
        
        mpg = dataPASS.activeMusicHandle.GetComponent<musicProgress>();
        untouchedTimer = Time.time;
        
        engine = tEngine.GetComponent<textEngine>();
        if(dataPASS.bootTarget == null)
        {
            engine.addText(bootMessage);
        }
        else
        {
            connectedTo = GameObject.Find(dataPASS.bootTarget).GetComponent<npcPC>();
            if (dataPASS.deepSYSTEM && !dataPASS.nodesViewed.Contains(connectedTo.name))
            {
                dataPASS.nodesViewed.Add(connectedTo.name);
                //TODO: Effects
            }
            savePassword(connectedTo.name, connectedTo.password);
            engine.clearText(currentDirectorySubset);
            engine.setColor(connectedTo.color);
            this.GetComponents<AudioSource>()[0].Play();
            engine.addText("Successfully created a temporary import for T22 network-run functionalities.\n\n>Welcome back " + connectedTo.ownerName);
            mpg.stepOn = 2;
            specialEventCalls.eventTree(connectedTo.name);
            attemptingConnection = false;
            isConnected = true;
        }

        if (dataPASS.onHoldCache != "")
        {
            StartCoroutine(textCommands.holder(this.GetComponent<terminal>(), 
                dataPASS.onHoldCache,
                true));
        }

        if (dataPASS.continueTutorial() != -1)
        {
            GameObject.Find("intro").SetActive(false); //So it does not auto play the first part of the intro.
            
            IEnumerator countDELAY()
            {
                yield return new WaitForSeconds(1.0f);
                switch (dataPASS.continueTutorial())
                {
                    case 1:
                        GameObject.Find("intro2").GetComponent<scriptPlay>().manualStart();
                        break;
                    case 2:
                        GameObject.Find("intro3").GetComponent<scriptPlay>().manualStart();
                        break;
                }

                dataPASS.continueTutorial(-1);
            }

            StartCoroutine(countDELAY());
        }
    }

    public List<GameObject> networkGetDevices()
    {
        List<GameObject> gbs = new List<GameObject>();
        var targetNetwork =  transform.parent;
        for (int x = 0; x < targetNetwork.transform.childCount; x++)
        {
            if(targetNetwork.transform.GetChild(x).name != "TERMINAL22")
            {
                gbs.Add(targetNetwork.transform.GetChild(x).gameObject);
            }
        }

        return gbs;
    }

    public void LARGE_TEXT_INIT(string message) // No quit function, should only be used for transitions.
    {
        var overlay = GameObject.Find("OVERLAY");
        var textOf = GameObject.Find("TEXT_LARGE");

        overlay.GetComponent<Image>().enabled = true;
        StartCoroutine(LargeTextWrite(message, textOf.GetComponent<Text>()));
    }

    IEnumerator LargeTextWrite(string msg, Text comp)
    {
        yield return new WaitForSeconds(1.0f);
        comp.enabled = true;
        foreach (var c in msg)
        {
            comp.text += c;
            yield return new WaitForSeconds(0.15f);
        }
    }

    public static void setDeepsystemVisual()
    {
        GameObject.Find("text").GetComponent<Text>().color = Color.white;
        GameObject.Find("TEXT_LARGE").GetComponent<Text>().color = Color.white;
        GameObject.Find("suggestion").GetComponent<Text>().color = new Color(0.30f, 0.30f, 0.30f);
        GameObject.Find("textPlayer").GetComponent<Text>().color = Color.white;
        GameObject.Find("cursorPlayer").GetComponent<Image>().color = Color.white;
    }


    private void Update()
    {
        if (mpg.stepOn == 1
            && Time.time - untouchedTimer > 10.5f
            && dataPASS.storyViewed.Contains("intro"))
        {
           mpg.stepOn = 0;
        }
            
        if (!Input.anyKeyDown) return;
        untouchedTimer = Time.time; //Reset timer
        if(mpg.stepOn == 0 && connectedTo == null && !playerEngine.lockInput) mpg.stepOn = 1;
    }

    private string hint()
    {
        switch (dataPASS.progressMOST)
        {
            case "network-24901":
                return "Checking for parallel networks is good practice.";
            
            case "network-21129":
                return "Unexpected guests may be connected to parallel networks too.";
            
            case "VOID-OFFICE":
                return "A simple joke, turned into crucial information.";
            
            case "melisafan":
                return "Checking for parallel networks is good practice.";
            
            case "VOID-DEVELOPMENT334":
                return "A conversation about a hidden file in someone's home device.";
            
            case "NETWORK-NEWS":
                return "A story about an important development in network technologies.";
            
            case "KOLACORP":
                return "Cafes usually have public networks named after themselves. Spaces are always replaced with a \"-\" character, though.";
            
            case "CAFE-VIOLET":
                return "Checking for parallel networks is good practice.";
            
            case "RIPPLESOFTWARE":
                return "Audio logs may contain important information.";
            
            case "MEDIVITA-MEDIWORKS":
                return "...";
            
            case "SSCO-PRIVATE":
                return "Checking for parallel networks is good practice.";
            
            case "VRPRESEARCH":
                return "Submission notes may contain important information.";
            
            case "ABYSS-CENTERAL-4832":
                return "The same user often uses the same password for all of their devices. (Centeral PC's may be registered on the company owner)";
            
            default:
                return "No hint found.";
        }
    }
}