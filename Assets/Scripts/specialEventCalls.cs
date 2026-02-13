using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FMODUnity;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using static MelonFunctions;

// ReSharper disable All

public class specialEventCalls : MonoBehaviour
{
    public GameObject[] ppp;

    private static GameObject npcPC;
    private static GameObject mysteryMachineOffice;
    private static GameObject videoMachine;
    private static GameObject NEURAL_CENTERAL_ENGINE_ADAM;

    public void Awake()
    {
        npcPC = ppp[0];
        mysteryMachineOffice = ppp[1];
        videoMachine = ppp[2];
        NEURAL_CENTERAL_ENGINE_ADAM = ppp[3];
    }

    public static void e22ProgressionTree(string name)
    {
        switch (name)
        {
            case "VOID-OFFICE":
                if(!dataPASS.actuallyCompleted.Contains("neruphone"))dataPASS.actuallyCompleted.Add("neruphone");
                setUpwards<int>(ref terminal.e22progress, 4);
                break;
            case "VOID-DEVELOPMENT":
                setUpwards<int>(ref terminal.e22progress, 12);
                break;
            case "NETWORK-NEWS":
                setUpwards<int>(ref terminal.e22progress, 24);
                break;
            case "CAFE-VIOLET":
                setUpwards<int>(ref terminal.e22progress, 32);
                break;
            case "RIPPLESOFTWARE":
                setUpwards<int>(ref terminal.e22progress, 46);
                break;
            case "SSCO-PRIVATE":
                setUpwards<int>(ref terminal.e22progress, 68);
                break;
            case "VRPRESEARCH":
                setUpwards<int>(ref terminal.e22progress, 79);
                break;
            case "ABYSS-CENTERAL-4832":
                setUpwards<int>(ref terminal.e22progress, 91);
                break;
        }
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public static void eventTree(string name, bool saveCall=false)
    {
        switch (name) // TODO: Re-Edit all of this as computernames
        {
            case "VM324":
                if(!dataPASS.preventEventDup.Contains("introLast") || saveCall)
                {
                    if(!saveCall)dataPASS.preventEventDup.Add("introLast");
                    introLastPart();
                }
                break;
            case "neruphone":
                if (!dataPASS.preventEventDup.Contains("neruphone") || saveCall)
                {
                    if(!saveCall)dataPASS.preventEventDup.Add("neruphone");
                    spawnMysteryMachine();
                }
                break;
            case "iamhere":
                if (!dataPASS.preventEventDup.Contains("iamhere") || saveCall)
                {
                    if(!saveCall)dataPASS.preventEventDup.Add("iamhere");
                    isthatyou();
                }
                break;
            case "sandralaptop":
                if (!dataPASS.preventEventDup.Contains("sandralaptop") || saveCall)
                {
                    if(!saveCall)dataPASS.preventEventDup.Add("sandralaptop");
                    spawnEVELOG();
                }

                break;
            case "yvonne":
                if (!dataPASS.preventEventDup.Contains("yvonne") || saveCall)
                {
                    if(!saveCall)dataPASS.preventEventDup.Add("yvonne");
                    videoDevice();
                }

                break;
            case "trishawork":
                if (!dataPASS.preventEventDup.Contains("trishawork") || saveCall)
                {
                    if(!saveCall)dataPASS.preventEventDup.Add("trishawork");
                    coreBreaking();
                }

                break;
        }
    }

    static IEnumerator UNIT22Sequence(MonoBehaviour t)
    {
        GameObject.Find("DEITYmusic").GetComponent<musicProgress>().stopNow();
        GameObject.Find("mainMusic").GetComponent<musicProgress>().stopNow();
        textCommands.switchMusic("unit22");
        t.StartCoroutine(STC.bigTextGlitch(0.0f, 3.0f, "I DON'T GET IT", true));
        yield return new WaitForSeconds(4.0f);
        t.StartCoroutine(STC.bigTextGlitch(0.0f, 3.0f, "WHY?", true));
        yield return new WaitForSeconds(4.0f);
        t.StartCoroutine(STC.bigTextGlitch(0.0f, 3.0f, "YOU ARE THE REASON SHE IS DEAD", true));
        t.StartCoroutine(STC.glitchChange(2.5f, 0.05f, "WE ARE THE REASON SHE IS DEAD", 
            "YOU ARE THE REASON SHE IS DEAD"));
        yield return new WaitForSeconds(3.0f);
        t.StartCoroutine(STC.bigTextGlitch(0.0f, 4.0f, "I WON'T LET YOU TAKE AWAY THE ONLY THING I HAVE LEFT", true));
        t.StartCoroutine(STC.glitchChange(2.32f, 0.05f, "I WON'T LET YOU TAKE AWAY THE ONLY THING WE HAVE LEFT", 
            "I WON'T LET YOU TAKE AWAY THE ONLY THING I HAVE LEFT"));
        t.StartCoroutine(STC.glitchChange(3.34f, 0.05f, "I WON'T LET YOU TAKE AWAY THE ONLY THING WE HAVE LEFT", 
            "I WON'T LET YOU TAKE AWAY THE ONLY THING I HAVE LEFT"));
        yield return new WaitForSeconds(7.0f);
        dataPASS.UNIT22battle = true;
        SceneManager.LoadScene("INSANE_IDEA");
    }
    
    public static void UNIT22()
    {
        terminal t = GameObject.Find("TERMINAL22").GetComponent<terminal>();
        MonoBehaviour instance = t;
        t.StartCoroutine(UNIT22Sequence(t));
    }

    public static void NEURALENGINE()
    {
        if (NEURAL_CENTERAL_ENGINE_ADAM == null)
        {
            GameObject.Find("TERMINAL22").GetComponent<specialEventCalls>().Awake();
        }
        
        var x = Instantiate(NEURAL_CENTERAL_ENGINE_ADAM, GameObject.Find("JEOI#RN@NJIODIAOSD").transform);
        x.name = NEURAL_CENTERAL_ENGINE_ADAM.name;
        dataPASS.ADAM_SPAWN = true;
    }

    private static void introLastPart()
    {
        if(GameObject.Find("intro3") != null)
        {
            GameObject.Find("intro3").GetComponent<scriptPlay>().manualStart();
        }
    }

    private static void videoDevice()
    {
        var x = Instantiate(videoMachine, GameObject.Find("VOID-OFFICE").transform); // CREATE THIS!!!
        x.name = videoMachine.name;
        if(!dataPASS.actuallyCompleted.Contains("yvonne"))dataPASS.actuallyCompleted.Add("yvonne");
    }

    private static void isthatyou()
    {
        dataPASS.activeMusicHandle.GetComponent<musicProgress>().stopNow();
        terminal t = GameObject.Find("TERMINAL22").GetComponent<terminal>();
        MonoBehaviour instance = t;
        instance.StartCoroutine(STC.bigTextGlitch(3.0f, 0.5f, "IT'S YOU..."));
        if(!dataPASS.actuallyCompleted.Contains("iamhere"))dataPASS.actuallyCompleted.Add("iamhere");

        IEnumerator bootMusicCondition()
        {
            yield return new WaitUntil(() => t.connectedTo == null);
            dataPASS.activeMusicHandle.GetComponent<musicProgress>().stepOn = 0;
            dataPASS.activeMusicHandle.GetComponent<musicProgress>().startMusic();
        }

        instance.StartCoroutine(bootMusicCondition());
    }

    private static void spawnMysteryMachine() // This is for the beginning of the game to guide you towards the VOID-OFFICE network.
    {
        GameObject gb = Instantiate(npcPC, GameObject.Find("TERMINAL22").transform.parent); //Wherever you are for easier reload data
        gb.name = npcPC.name;
        npcPC pcComp = gb.GetComponent<npcPC>();
        MonoBehaviour instance = pcComp;
        instance.StartCoroutine(newdeviceConnected());
    }

    private static IEnumerator newdeviceConnected()
    {
        yield return new WaitUntil(() =>
            GameObject.Find("TERMINAL22").GetComponent<terminal>().connectedTo == null);
        GameObject.Find("textManager").GetComponent<textEngine>().addText("A new device detected on the network.");
    }

    private static void spawnEVELOG()
    {
        var x = Instantiate(mysteryMachineOffice, GameObject.Find("VOID-OFFICE").transform);
        x.name = mysteryMachineOffice.name;
        if(!dataPASS.actuallyCompleted.Contains("iamhere"))dataPASS.actuallyCompleted.Add("sandralaptop");
    }
    
    private static void coreBreaking()
    {
        terminal t = GameObject.Find("TERMINAL22").GetComponent<terminal>();
        MonoBehaviour instance = t;
        instance.StartCoroutine(breakSeq(instance));
    }

    static IEnumerator breakSeq(MonoBehaviour instance)
    {
        
        var mg = dataPASS.activeMusicHandle.GetComponent<musicProgress>();
        mg.stopMusic();
        
        yield return new WaitUntil(() =>
            GameObject.Find("TERMINAL22").GetComponent<terminal>().connectedTo == null);

        var engine = GameObject.Find("textManager").GetComponent<textEngine>();
        engine.addText("System was disconnected from 'MEDIVITA-MEDIWORKS' and connected to 'UNKNOWN-ISOLATED' " +
                       "due to an unexpected error.");
        
        textCommands.switchMusic("deepSystem");
        terminal.LOCKED_EVENT_TRISHA = true;
        GameObject.Find("TERMINAL22").transform.SetParent(GameObject.Find("UNKNOWN_ISOLATED").transform);
        
        instance.StartCoroutine(STC.bigTextGlitch(0.0f, 4.0f, "I JUST WANTED US TO GET AWAY"));
    }
}
