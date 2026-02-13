using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class textEngine : MonoBehaviour
{
    public GameObject textOBJmain;
    public GameObject cursorObject;
    private Image im;

    public string targetText = ">";
    private int onChar = 0;
    public Text mainText;

    public float overwriteTextTimer = -1.0f;
    private float _time;

    public int pageLimiter = 22;
    public int overwriteLineLimit = 20;
    public bool useLIMIT = false;

    private bool writeOperationProces = false;

    private int frameLimit;
    private int developmentFrame = 120;

    [HideInInspector]
    public Vector2 startingPos = new Vector2(0, 0);
    
    int width()
    {
        int totalLength = 0;
 
        Font myFont = mainText.font;  //chatText is my Text component
        CharacterInfo characterInfo = new CharacterInfo();
 
        char[] arr = mainText.text.Split("\n\n")
            [mainText.text.Split("\n\n").Length - 1].ToCharArray();
 
        foreach(char c in arr)
        {
            myFont.GetCharacterInfo(c, out characterInfo, mainText.fontSize);
            totalLength += characterInfo.advance;
        }
 
        return totalLength;
    }

    void Awake()
    {
        frameLimit = Application.targetFrameRate;
        if (frameLimit > 120 && overwriteTextTimer == -1)
        {
            overwriteTextTimer = 0.005f;
        }
        
        _time = Time.time;
        
        if(cursorObject != null)
        {
            im = cursorObject.GetComponent<Image>();
        }
        mainText = textOBJmain.GetComponent<Text>();
        clearText();
        
        if(cursorObject != null)
        {
            StartCoroutine(flashCursor());
        }
        
        startingPos = new Vector2(startingPos.x - textOBJmain.transform.GetComponent<RectTransform>().rect.width/2 + 10, 
            startingPos.y + textOBJmain.transform.GetComponent<RectTransform>().rect.height/2 - 15);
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
    
    public void clearText(string extra = "")
    {
        targetText = ">" + extra;
        mainText.text = "";
        onChar = 0;
    }

    public void setColor(Color c)
    {
        mainText.color = c;
    }

    public void setText(string s)
    {
       clearText();
       if (totalHeight(s) > Screen.height - Screen.height/4.0f)
       {
           int currentPAGEmax = 0;
           string temp = "";
           foreach (var currentChar in s)
           {
               temp += currentChar;
               currentPAGEmax = temp.Split('\n').Length;
               if (totalHeight(temp) > Screen.height - Screen.height/4.0f)
               {
                   break;
               }
           }
           
           pageLimiter = currentPAGEmax;
           StartCoroutine(multiplePageEngine(s));
       }
       else
       {
           targetText = s;
       }
    }

    IEnumerator multiplePageEngine(string s)
    {
        var beginIndex = 0;
        quickPage(s, beginIndex);
        yield return new WaitUntil(() => terminal.inFile);
        var splitCheck = s.Split('\n');
        while(terminal.inFile)
        {
            if(Input.GetKeyDown(KeyCode.RightArrow) && beginIndex+pageLimiter < splitCheck.Length)
            {
                beginIndex += pageLimiter;
                quickPage(s, beginIndex);
            }

            if (Input.GetKeyDown(KeyCode.LeftArrow) && beginIndex-pageLimiter >= 0)
            {
                beginIndex -= pageLimiter;
                quickPage(s, beginIndex);
            }
            yield return null;
        }
    }

    private void quickPage(string s, int beginIndex)
    {
        clearText();
        targetText = "";
        var splitCheck = s.Split('\n');
        for (int x = beginIndex; x < beginIndex + pageLimiter; x++)
        {
            try {
                targetText += splitCheck[x] + "\n";
            } catch(IndexOutOfRangeException) {}
        }

        targetText += "\n" + "[USE ARROW KEYS TO NAVIGATE THE PAGES]";
    }

    private float totalHeight(string customDBG = "")
    {
        TextGenerator textGen = new TextGenerator();
        TextGenerationSettings generationSettings = mainText.GetGenerationSettings(mainText.rectTransform.rect.size); 
        if(customDBG == "")
        {
            return textGen.GetPreferredHeight(targetText, generationSettings);
        }
        return textGen.GetPreferredHeight(customDBG, generationSettings);;
    }

    public void addText(string s)
    {
        string pastTarget = targetText;
        if (targetText != "" && targetText != ">" + terminal.currentDirectorySubset)
        {
            targetText += "\n\n>";
        }
        else
        {
            targetText += ""; // <- What the fuck does this do huh???
        }
        targetText += s;

        var splitCheck = targetText.Split('\n');

        if (useLIMIT && splitCheck.Length > overwriteLineLimit)
        {
            var splitr = mainText.text.Split('\n');
            var newArray = splitr.Skip(2);
            onChar -= splitr[0].Length + 2;
            string newText = String.Join('\n', newArray);
            mainText.text = newText;

            var splitTarget = targetText.Split('\n');
            var newTarget = splitTarget.Skip(2);
            string newValue = String.Join('\n', newTarget);
            targetText = newValue;
        }
        else
        {
            if (targetText.Length > 2300
                || totalHeight() > Screen.height - Screen.height / 5.0f) // UPDATED
            {
                for (int x; totalHeight() > Screen.height - Screen.height / 5.0f;)
                {
                    var splitr = mainText.text.Split('\n');
                    
                    int JMP = 2;
                    try
                    {
                        if (splitr[1] != "\n")
                        {
                            JMP = 1;
                        }
                    }
                    catch (Exception e)
                    {
                        // Ignored
                    }

                    var newArray = splitr.Skip(JMP);
                    onChar -= splitr[0].Length + JMP;
                    string newText = String.Join('\n', newArray);
                    mainText.text = newText;

                    var splitTarget = targetText.Split('\n');
                    var newTarget = splitTarget.Skip(JMP);
                    string newValue = String.Join('\n', newTarget);
                    targetText = newValue;
                }
            }
        }
    }

    private int lineCounter()
    {
        return targetText.Split("\n").Length - 1;
    }

    public static bool COMPLETE_TEXT()
    {
        var x = GameObject.Find("textMNG").GetComponent<textEngine>();
        return x.mainText.text == x.targetText;
    }
    
    void Update()
    {
        if (mainText.text != targetText)
        {
            writeOperationProces = true;
            if(overwriteTextTimer == -1 || Time.time - _time > overwriteTextTimer)
            {
                var usageFrameBoost = (int)(developmentFrame / frameLimit);
                if (usageFrameBoost <= 0) usageFrameBoost = 1;
                try
                {
                    for (int x = usageFrameBoost; x > 0; x--)
                    {
                        if (targetText.Length <= onChar) break;
                        
                        mainText.text += targetText[onChar];
                        if (cursorObject != null)
                        {
                            cursorObject.transform.localPosition = new Vector2(startingPos.x + width() - 20.0f,
                                startingPos.y - (lineCounter() * (mainText.lineSpacing - 0.03f) * mainText.fontSize));
                        }

                        _time = Time.time;
                        onChar++;
                    }
                }
                catch (IndexOutOfRangeException)
                {
                    onChar = 0; //Just to fix the tutorial/hit bug.
                }
            }
        }
        else
        {
            writeOperationProces = false;
        }
    }
}
