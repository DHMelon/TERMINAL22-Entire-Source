using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class playerEngine : MonoBehaviour
{
    public GameObject textOBJmain;
    public GameObject cursorObject;
    private Image im;
    private Text mainText;
    private bool isDeleting = false;
    public bool lockStart = true;
    public static bool lockInput = false;
    public float deleteTimer = 0.5f;

    public GameObject TERMINAL_OBJ;
    private terminal terminal;
    private int offSet = 0;
    
    private Text suggestionText = null;
    private bool disableSuggestion = false;

    private int onDREAMline = 0;
    public List<string> dreamString = new List<string>();
    
    [HideInInspector] 
    private string targetText;
    public static string clipboard = "";

    private Vector2 startingPos = new Vector2();
    private TextGenerator TGTX;

    private void Update()
    {
        updateCursorPosition();
        
        if (!Input.anyKeyDown || lockInput) return;
        
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            try
            {
                terminal.onHistoryIndex++;
                targetText = terminal.commandHistory[terminal.onHistoryIndex];
                mainText.text = targetText;
                offSet = 0;
            }
            catch (ArgumentOutOfRangeException e)
            {
                terminal.onHistoryIndex--;
                Debug.Log("End of history reached");
            }
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            try
            {
                terminal.onHistoryIndex--;
                targetText = terminal.commandHistory[terminal.onHistoryIndex];
                mainText.text = targetText;
                offSet = 0;
            }
            catch (ArgumentOutOfRangeException e)
            {
                terminal.onHistoryIndex = -1;
                targetText = ">";
            }
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow)) // Why did I add a check for inFile here initially?
        // UPDATE: OHHH I UNDERSTAND WHY LMAO
        {
            if (terminal.inFile) return;
            if(offSet > 0) offSet -= 1;
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (terminal.inFile) return;
            if(mainText.text.Length - 1 > offSet) offSet += 1;
        }
        
        else
        {
            if (dataPASS.midGameDream)
            {
                if(onDREAMline < dreamString.Count)
                {
                    foreach (char c in Input.inputString)
                    {
                        switch (c)
                        {
                            case '\n' or '\r':
                                if (targetText.Length - 1 == dreamString[onDREAMline].Length)
                                {
                                    soundTrigger(0);
                                    clearText();
                                    mainText.text = targetText;
                                    commandTree();
                                    onDREAMline += 1;
                                }

                                break;
                            default:
                                if (targetText.Length - 1 < dreamString[onDREAMline].Length)
                                {
                                    targetText = targetText.Insert(targetText.Length, dreamString[onDREAMline][targetText.Length - 1].ToString());
                                    mainText.text = targetText;
                                }

                                break;
                        }
                    }
                }
                else
                {
                    STC.glitchBegin();
                    dataPASS.autoSave();
                    loadDream();
                }
                return;
            }
            
            foreach (char c in Input.inputString)
            {
                if (!Input.GetKeyDown(KeyCode.Tab))
                {
                    switch (c)
                    {
                        case '\b':
                            deleteChar();
                            break;
                        case '\n' or '\r':
                            offSet = 0;
                            soundTrigger(0);
                            commandTree();
                            break;
                        default:
                            if (targetText.Length < 45 || mainText.text.Length < 45)
                            {
                                targetText = targetText.Insert(targetText.Length - offSet, c.ToString());
                            }
                            break;
                    }
                }
            }
            
            string suggestion = STC.suggestComplete(targetText);
            mainText.text = targetText;
            if (suggestion != null && !disableSuggestion)
            {
                suggestionText.text = ">" + suggestion;
            }
            else
            {
                suggestionText.text = "";
            }
            
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                if (suggestion != null && !disableSuggestion)
                {
                    mainText.text = suggestionText.text;
                    targetText = mainText.text;
                }
            }
        }
    }

    private void loadDream()
    {
        IEnumerator enumerator()
        {
            SceneManager.LoadScene("adamsdream");
            yield return new WaitForSeconds(1.0f);
        }

        StartCoroutine(enumerator());
    }
    
    private void commandTree()
    {
        if (textCommands.targetLock != "any" && textCommands.pauseSeq && ">" + textCommands.targetLock != targetText)
        {
            clearText();
            return;
        };
        //^^^ Quit in case of tutorial stuff ^^^

        bool oldSEQ = textCommands.pauseSeq;
        if(textCommands.targetLock == "any" || ">" + textCommands.targetLock == targetText){
            textCommands.pauseSeq = false; //Lock only used to lock until command.
        }

        if (textCommands.targetLock == "any" && oldSEQ)
        {
            clearText();
            return;
        }
        
        if (terminal != null)
        {
            terminal.processCommand(targetText);
        }
        else
        {
            Debug.Log("TERMINAL REFERENCE LEFT NULL");
        }
        clearText();
    }

    private void deleteChar()
    {
        if (targetText == ">") targetText = mainText.text;
        if (targetText.Substring(0, targetText.Length - offSet).Length <= 1) return;
        targetText = targetText.Remove(targetText.Length - offSet - 1, 1);
        //targetText = targetText[..^1];
        mainText.text = targetText;
        StartCoroutine(deleteHold());
        
        //For the love of god work well
        //UPDATE: It does, one less reason to off myself I guess
    }

    private IEnumerator deleteHold()
    {
        int divisionCheck = 10;
        int checkLimiter = 0;
        for(int x = 0; x < divisionCheck; x++)
        {
            if (Input.GetKey(KeyCode.Backspace)) // Auto-delete
            {
                checkLimiter++;
            }
            yield return new WaitForSeconds((float)deleteTimer / (float)divisionCheck);
        }

        if (checkLimiter == divisionCheck)
        {
            while (Input.GetKey(KeyCode.Backspace))
            {
                if (!(targetText.Length <= 1))
                {
                    if (targetText == ">") targetText = mainText.text;
                    if (!(targetText.Substring(0, targetText.Length - offSet).Length <= 1))
                    { 
                        targetText = targetText.Remove(targetText.Length - offSet - 1, 1);
                        mainText.text = targetText;
                    }
                }
                yield return new WaitForSeconds(deleteTimer / 10.0f);
            }
        }
    }

    private void clearText()
    {
        targetText = ">";
    }
    
    float GetCanvasScaleFactor()
    {
        Canvas canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        if (canvas != null)
        {
            return canvas.scaleFactor;
        }
        else
        {
            Debug.LogWarning("No parent Canvas found.");
            return 1.0f;
        }
    }
    
    private void updateCursorPosition()
    {
        Vector2 cursorPosition = startingPos;
        cursorPosition.x += widthFetch();
        cursorObject.GetComponent<RectTransform>().anchoredPosition = cursorPosition;
    }
    
    float widthFetch()
    {
        string originalText = mainText.text;
        mainText.text = originalText.Substring(0, originalText.Length - offSet);
        float width = mainText.preferredWidth;
        mainText.text = originalText;
        return width;
        
        // Hi, to the future me reading this. This works. It should not but it does. I spent way too much time to get this to work as intended.
        // Don't touch it. Please don't. The moment you change anything here it will ruin everything. Not a single deity knows how this shit is held together
        // and you sure as hell are not a deity.
        
        // So I am back, about 2 weeks later and let me tell you this shit is NOT working. (for wider aspect ratios it doesn't)
        // New attempt. If this doesn't work I will jump out of a 5th story window at this point
        
        //ARE YOU SHITTING ME THIS JUST WORKS AND THAT IS ALL I NEEDED!??!?!?!
    }


    void Awake()
    {
        TGTX = new TextGenerator();
        lockInput = lockStart;
        
        if (TERMINAL_OBJ != null)
        {
            terminal = TERMINAL_OBJ.GetComponent<terminal>();
        }
        
        im = cursorObject.GetComponent<Image>();
        mainText = textOBJmain.GetComponent<Text>();
        
        startingPos = mainText.GetComponent<RectTransform>().anchoredPosition;
        startingPos.x -= mainText.GetComponent<RectTransform>().rect.width / 2 - 8;
        startingPos.y += mainText.GetComponent<RectTransform>().rect.height / 2;

        if (GameObject.Find("suggestion") != null)
        {
            suggestionText = GameObject.Find("suggestion").GetComponent<Text>();
        }
        else
        {
            disableSuggestion = true;
        }
        
        clearText();
        StartCoroutine(flashCursor());
    }

    IEnumerator flashCursor()
    {
        while(true)
        {
            im.enabled = true;
            yield return new WaitForSeconds(0.6f);
            im.enabled = false;
            yield return new WaitForSeconds(0.6f);
        }
    }

    private void soundTrigger(int idX)
    {
        var allAudio = this.GetComponents<AudioSource>();
        allAudio[idX].Play();
    }
}
