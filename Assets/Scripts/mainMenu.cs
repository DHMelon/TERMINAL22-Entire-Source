using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;
using Vector2 = UnityEngine.Vector2;

public class mainMenu : MonoBehaviour
{
    public GameObject selectObj;
    public List<GameObject> potatos;
    public List<GameObject> actualOptions;
    public List<GameObject> difficulties;
    
    public GameObject Selector;
    public float selectorWait = 7;

    public int onSelect = 2;

    public bool saveFileDetected = false;

    private bool inSettingsMenu = false;
    private bool selectDif = false;
    public GameObject main;
    public GameObject settings;
    public GameObject difOptions;

    private string[] listOfRes;
    private int currentResOn = 0;
    private int[] listOfFrame = new []{30, 60, 120, 144, 165, 240, 300, 999};
    private int currentFrameOn = 1;
    private FullScreenMode[] modes = new[] { FullScreenMode.FullScreenWindow, FullScreenMode.Windowed, FullScreenMode.ExclusiveFullScreen};
    private string[] namesOf = new[] { "BORDERLESS", "WINDOWED", "FULLSCREEN" };
    private int modeOn = 0;

    private int x = 0;
    private int y = 0;
    private bool _lock = true;
    private static readonly int Select = Animator.StringToHash("select");

    private bool mouseLock;

    public AudioSource[] audio;

    IEnumerator enableSelector()
    {
        yield return new WaitForSeconds(selectorWait);
        Selector.SetActive(true);
        _lock = false;
        StartCoroutine(GameObject.Find("cursor").GetComponent<justFlash>().flash());
    }

    void perform(bool reverse=false)
    {
        if(!inSettingsMenu)
        {
            if(!selectDif)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    if (!mouseCheck(potatos[onSelect].GetComponent<BoxCollider2D>()))
                    {
                        return;
                    }
                }
                
                switch (potatos[onSelect].name)
                {
                    case "NEW GAME":
                        //_lock = true;
                        //StartCoroutine(selectMAIN());
                        onSelect = difficulties.Count - 2; // Default being medium
                        selectDif = true;
                        main.SetActive(false);
                        settings.SetActive(false);
                        difOptions.SetActive(true);
                        updateLocation();
                        break;
                    case "CONTINUE":
                        _lock = true;
                        StartCoroutine(selectMAIN("mainGame"));
                        break;
                    case "OPTIONS":
                        onSelect = actualOptions.Count - 1;
                        inSettingsMenu = true;
                        main.SetActive(false);
                        settings.SetActive(true);
                        difOptions.SetActive(false);
                        updateLocation();
                        break;
                    case "QUIT":
                        Application.Quit();
                        break;
                }
            }
            else
            {
                if (Input.GetMouseButtonDown(0))
                {
                    if (!mouseCheck(difficulties[onSelect].GetComponent<BoxCollider2D>()))
                    {
                        return;
                    }
                }
                
                switch (difficulties[onSelect].name)
                {
                    case "EASY":
                        dataPASS.difficulty = 0;
                        break;
                    case "MEDIUM":
                        dataPASS.difficulty = 1;
                        break;
                    case "HARD":
                        dataPASS.difficulty = 2;
                        break;
                    case "CR1MS3N_S08LS":
                        dataPASS.difficulty = 3;
                        break;

                }
                
                _lock = true;
                Debug.Log(dataPASS.difficulty);
                StartCoroutine(selectMAIN());
            }
        }
        else
        {
            if(Input.GetMouseButtonDown(0))
            {
                if (!mouseCheck(actualOptions[onSelect].GetComponent<BoxCollider2D>()))
                {
                    return;
                }
            }
            
            switch (actualOptions[onSelect].name)
            {
                case "BACK":
                    Screen.SetResolution(x, y, modes[modeOn]);
                    onSelect = potatos.Count - 1;
                    inSettingsMenu = false;
                    main.SetActive(true);
                    settings.SetActive(false);
                    
                    saveSettings();
                    updateLocation();
                    break;
                case "filter":
                    if (settingCarry.CRTstatus())
                    {
                        settingCarry.CRTset(false);
                        actualOptions[onSelect].GetComponent<Text>().text = "CRT FILTER: OFF [HIGHLY RECOMMENDED]";
                    }
                    else
                    {
                        settingCarry.CRTset(true);
                        actualOptions[onSelect].GetComponent<Text>().text = "CRT FILTER: ON [HIGHLY RECOMMENDED]";
                    }
                    break;
                case "maxFrame":
                    if(!reverse) currentFrameOn++;
                    else currentFrameOn--;
                    try
                    {
                        Application.targetFrameRate = listOfFrame[currentFrameOn];
                    }
                    catch (IndexOutOfRangeException)
                    {
                        if(!reverse) currentFrameOn = 0;
                        else currentFrameOn = listOfFrame.Length - 1;
                        Application.targetFrameRate = listOfFrame[currentFrameOn];
                    }
                    actualOptions[onSelect].GetComponent<Text>().text = "FRAMERATE LIMIT: " + listOfFrame[currentFrameOn].ToString();
                    break;
                case "res":
                    if(!reverse) currentResOn++;
                    else currentResOn--;
                    try
                    {
                        x = Int32.Parse(listOfRes[currentResOn].Split('x')[0]);
                        y = Int32.Parse(listOfRes[currentResOn].Split('x')[1]);
                    }
                    catch (IndexOutOfRangeException)
                    {
                        if(!reverse) currentResOn = 0;
                        else currentResOn = listOfRes.Length - 1;
                        x = Int32.Parse(listOfRes[currentResOn].Split('x')[0]);
                        y = Int32.Parse(listOfRes[currentResOn].Split('x')[1]);
                    }
                    
                    actualOptions[onSelect].GetComponent<Text>().text = "RESOLUTION: " + listOfRes[currentResOn];
                    break;
                case "windowType":
                    if(!reverse) modeOn++;
                    else modeOn--;
                    try
                    {
                        x = Int32.Parse(listOfRes[currentResOn].Split('x')[0]);
                        y = Int32.Parse(listOfRes[currentResOn].Split('x')[1]);
                        Screen.SetResolution(x, y, modes[modeOn]);
                    }
                    catch (IndexOutOfRangeException)
                    {
                        if(!reverse) modeOn = 0;
                        else modeOn = modes.Length - 1;
                        x = Int32.Parse(listOfRes[currentResOn].Split('x')[0]);
                        y = Int32.Parse(listOfRes[currentResOn].Split('x')[1]);
                        Screen.SetResolution(x, y, modes[modeOn]);
                    }
                    actualOptions[onSelect].GetComponent<Text>().text = "WINDOW MODE: " + namesOf[modeOn];
                    break;
            }
        }
    }

    private void Awake()
    {
        //audio = GameObject.Find("audio").GetComponents<AudioSource>();
        var steamCheck = GameObject.Find("steamobj");
        if (steamCheck != null)
        {
            DontDestroyOnLoad(steamCheck);
        }
        
        string filePath = Path.Combine(Application.persistentDataPath, "data.json");
        if (File.Exists(filePath))
        {
            saveFileDetected = true;
        }
        
        int refreshRate = (int)Screen.currentResolution.refreshRateRatio.value;
        if(!listOfFrame.Contains(refreshRate))
        {
            int insertIndex = 0;
            while (insertIndex < listOfFrame.Length && listOfFrame[insertIndex] < refreshRate)
            {
                insertIndex++;
            }

            int[] updatedList = new int[listOfFrame.Length + 1];
            for (int i = 0; i < insertIndex; i++)
            {
                updatedList[i] = listOfFrame[i];
            }

            updatedList[insertIndex] = refreshRate;
            for (int i = insertIndex + 1; i < updatedList.Length; i++)
            {
                updatedList[i] = listOfFrame[i - 1];
            }

            listOfFrame = updatedList;
            currentFrameOn = insertIndex;
        }
        else
        {
            currentFrameOn = Array.IndexOf(listOfFrame, refreshRate);
        }
        Application.targetFrameRate = refreshRate;
        actualOptions[1].GetComponent<Text>().text = "FRAMERATE LIMIT: " + listOfFrame[currentFrameOn];
        
        
        Resolution[] resolutions = Screen.resolutions;
        List<Resolution> resFixed = new List<Resolution>();
        foreach (var VAR in resolutions)
        {
            bool contains = false;
            foreach (var inlist in resFixed)
            {
                if (inlist.height == VAR.height && inlist.width == VAR.width) contains = true;
            }

            if (!contains)
            {
                resFixed.Add(VAR);
            }
        }

        resolutions = resFixed.ToArray();
        listOfRes = new string[resolutions.Length];
        int counter_ = 0;
        foreach (var res in resolutions)
        {
            listOfRes[counter_] = (res.width + "x" + res.height);
            counter_++;
        }

        currentResOn = listOfRes.Length - 1;
        x = Int32.Parse(listOfRes[currentResOn].Split('x')[0]);
        y = Int32.Parse(listOfRes[currentResOn].Split('x')[1]);
        Screen.SetResolution(x, y, modes[modeOn]);
        actualOptions[3].GetComponent<Text>().text = "RESOLUTION: " + listOfRes[currentResOn];
        
        settings.SetActive(false);
        if (!saveFileDetected)
        {
            potatos.Remove(GameObject.Find("CONTINUE"));
        }
        else
        {
            GameObject.Find("CONTINUE").GetComponent<Text>().color = GameObject.Find("QUIT").GetComponent<Text>().color;
        }

        loadSettings();
        StartCoroutine(enableSelector());
    }

    void updateLocation()
    {
        if(!selectDif)
        {
            selectObj.transform.position = !inSettingsMenu ? potatos[onSelect].transform.position : actualOptions[onSelect].transform.position;
            
            if(inSettingsMenu)
            {
                selectObj.transform.GetComponent<RectTransform>().sizeDelta =
                    new Vector2(actualOptions[onSelect].GetComponent<RectTransform>().sizeDelta.x,
                        actualOptions[onSelect].GetComponent<RectTransform>().sizeDelta.y);
            }
            else
            {
                selectObj.transform.GetComponent<RectTransform>().sizeDelta =
                    new Vector2(potatos[onSelect].GetComponent<RectTransform>().sizeDelta.x,
                        potatos[onSelect].GetComponent<RectTransform>().sizeDelta.y);
            }
        }
        else
        {
            selectObj.transform.position = difficulties[onSelect].transform.position;
            
            selectObj.transform.GetComponent<RectTransform>().sizeDelta =
                new Vector2(difficulties[onSelect].GetComponent<RectTransform>().sizeDelta.x,
                    difficulties[onSelect].GetComponent<RectTransform>().sizeDelta.y);

            Text txt = GameObject.Find("desc").GetComponent<Text>(); 
            switch (onSelect)
            {
                case 3: // easy
                    txt.text = "Recommended for those who are not confident in bullet hell games.";
                    break;
                case 2: //medium
                    txt.text = "The intended experience, right amount of difficulty for most.";
                    break;
                case 1: //hard
                    txt.text = "A challenging experience for players that trust their experience.";
                    break;
                case 0: //nightmare
                    txt.text = "NOT RECOMMENDED, not clear if it is possible but certainly NOT fun.";
                    break;
            }
        }
    }

    void Update()
    {
        if(!_lock)
        {
            if (!mouseLock)
            {
                mouseUpdate();
            }
            else
            {
                if (mouseMoveDetection())
                {
                    Cursor.visible = true;
                    mouseLock = false;
                }
            }

            if ((Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) && onSelect > 0)
            {
                mouseLock = true;
                Cursor.visible = false;
                onSelect--;
                updateLocation();
            }
            else if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)))
            {
                try
                {
                    mouseLock = true;
                    Cursor.visible = false;
                    onSelect++;
                    updateLocation();
                }
                catch (ArgumentOutOfRangeException)
                {
                    onSelect--;
                }
            }

            if (Input.GetKeyDown(KeyCode.Return) 
                 || Input.GetKeyDown(KeyCode.KeypadEnter) 
                 || Input.GetKeyDown(KeyCode.Space) 
                 || Input.GetMouseButtonDown(0)
                 || (inSettingsMenu && (Input.GetKeyDown(KeyCode.RightArrow)
                     || Input.GetKeyDown(KeyCode.LeftArrow))))
            {
                mouseLock = true;
                if(!Input.GetMouseButtonDown(0)) Cursor.visible = false;
                
                if(!Input.GetKeyDown(KeyCode.LeftArrow)) perform();
                else perform(true);
            }
            
        }
    }

    void mouseUpdate()
    {
        if (inSettingsMenu)
        {
            foreach (var x in actualOptions)
            {
                if (mouseCheck(x.GetComponent<BoxCollider2D>()))
                {
                    onSelect = actualOptions.IndexOf(x);
                    updateLocation();
                    break;
                }
            }
        }
        else
        {
            if(!selectDif)
            {
                foreach (var x in potatos)
                {
                    if (mouseCheck(x.GetComponent<BoxCollider2D>()))
                    {
                        onSelect = potatos.IndexOf(x);
                        updateLocation();
                        break;
                    }
                }
            }
            else
            {
                foreach (var x in difficulties)
                {
                    if (mouseCheck(x.GetComponent<BoxCollider2D>()))
                    {
                        onSelect = difficulties.IndexOf(x);
                        updateLocation();
                        break;
                    }
                }
            }
        }
    }

    IEnumerator selectMAIN(string loadScene = "introMovie")
    {
        Cursor.visible = false;
        
        GameObject.Find("mng").GetComponent<simplePlay>().stopMusic();
        
        Selector.GetComponent<Image>().color = new Color(0.8980392f, 0.3255162f, 0.8117647f);
        if(!selectDif)
        {
            potatos[onSelect].GetComponent<Text>().color = Color.white;
        }
        else
        {
            difficulties[onSelect].GetComponent<Text>().color = Color.white;
        }
        yield return new WaitForSeconds(0.15f);
        StartCoroutine(STC.brokeIn(loadScene));
    }
    
    private bool mouseCheck(BoxCollider2D check)
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);
        return hit.collider != null && hit.collider == check;
    }

    private bool mouseMoveDetection()
    {
        return (Input.GetAxis("Mouse X") != 0) || (Input.GetAxis("Mouse Y") != 0);
    }

    private void saveSettings()
    {
        string toSave = settingCarry.CRTstatus().ToString() + "," + currentResOn + "," + currentFrameOn + "," + modeOn;
        string filePath = Path.Combine(Application.persistentDataPath, "settings.set");
        File.WriteAllText(filePath, toSave);
        
        //Very shitty way to save settings but I could not give more of a fuck about this
    }

    private void loadSettings()
    {
        string filePath = Path.Combine(Application.persistentDataPath, "settings.set");
        if(File.Exists(filePath))
        {
            var s = File.ReadAllLines(filePath)[0];
            var all = s.Split(",");

            if (Int16.Parse(all[1]) < listOfRes.Length)
            {
                currentResOn = Int16.Parse(all[1]);
                x = Int32.Parse(listOfRes[currentResOn].Split('x')[0]);
                y = Int32.Parse(listOfRes[currentResOn].Split('x')[1]);
                Screen.SetResolution(x, y, modes[modeOn]);
                actualOptions[3].GetComponent<Text>().text = "RESOLUTION: " + listOfRes[currentResOn];
            }
            
            if (Int16.Parse(all[2]) < listOfFrame.Length)
            {
                currentFrameOn = Int16.Parse(all[2]);
                Application.targetFrameRate = listOfFrame[currentFrameOn];
                actualOptions[1].GetComponent<Text>().text = "FRAMERATE LIMIT: " + listOfFrame[currentFrameOn].ToString();
            }
            
            if (Int16.Parse(all[3]) < modes.Length)
            {
                modeOn = Int16.Parse(all[3]);
                actualOptions[2].GetComponent<Text>().text = "WINDOW MODE: " + namesOf[modeOn];
                x = Int32.Parse(listOfRes[currentResOn].Split('x')[0]);
                y = Int32.Parse(listOfRes[currentResOn].Split('x')[1]);
                Screen.SetResolution(x, y, modes[modeOn]);
            }
            
            IEnumerator enumerator()
            {
                yield return new WaitForEndOfFrame();
                yield return new WaitForEndOfFrame();
                if (all[0] == "True")
                {
                    settingCarry.CRTset(true);
                    actualOptions[4].GetComponent<Text>().text = "CRT FILTER: ON [HIGHLY RECOMMENDED]";
                }
                else
                {
                    settingCarry.CRTset(false);
                    actualOptions[4].GetComponent<Text>().text = "CRT FILTER: OFF [HIGHLY RECOMMENDED]";
                }
            }

            StartCoroutine(enumerator());
        }
    }
}
