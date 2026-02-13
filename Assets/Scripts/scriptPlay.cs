using System;
using System.Collections;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class scriptPlay : MonoBehaviour
{
    public TextAsset text;
    public string[] lines;
    public AudioClip[] lineAudio;

    public GameObject tEngine;
    private textEngine engine;

    public string loadTrigger = "title";
    public bool lockOnStart = false;

    public bool oneLine = false; //Probably just for the final EVE sequence.
    public float waitPerLine = 1.5f;

    public bool beginOnWake = true;

    public static bool isScriptHappening = false;

    void Start()
    {
        lines = text.text.Split('\n');
        engine = tEngine.GetComponent<textEngine>();

        if(beginOnWake)
        {
            playerEngine.lockInput = true;
            IEnumerator enumerator()
            {
                if (oneLine)
                {
                    engine.setText("");
                }
                else{
                    yield return new WaitForSeconds(3.0f);
                    engine.addText("-NEW COMMS CONNECTION-");
                }
                try
                {
                    tEngine.GetComponents<AudioSource>()[1].Play();
                }
                catch (IndexOutOfRangeException e)
                {
                    //ignored
                }
                StartCoroutine(runSequence());
            }

            StartCoroutine(enumerator());
        }
    }

    public void manualStart()
    {
        if(gameObject.name != "intro3" && gameObject.name != "intro2")
        {
            engine.addText("-NEW COMMS CONNECTION-");
            tEngine.GetComponents<AudioSource>()[1].Play();
        }
        StartCoroutine(runSequence());
    }

    IEnumerator runSequence()
    {
        if(SceneManager.GetActiveScene().name != "Evaline")
        {
            dataPASS.activeMusicHandle.GetComponent<musicProgress>().musicMute(0.3f);
        }
        else
        {
            engine.setText("");
        }
        
        isScriptHappening = true;
        playerEngine.lockInput = true;
        yield return new WaitForSeconds(2.0f);
        if (oneLine)
        {
            engine.setText("");
        }

        int index_ = 0;
        foreach (string line in lines)
        {
            yield return new WaitForSeconds(waitPerLine);
            if (line.Contains("[wait") && !line.Contains("[wait-input"))
            {
                var resultString = Regex.Match(line, @"\d+").Value;
                yield return new WaitUntil(() => engine.targetText == engine.mainText.text);
                yield return new WaitUntil(() => !textCommands.pauseSeq);
                yield return new WaitForSeconds(Int32.Parse(resultString));
            }
            else if (line.Contains("[wait-input"))
            {
                textCommands.scanCommand(line);
                yield return new WaitUntil(() => engine.targetText == engine.mainText.text);
                yield return new WaitUntil(() => !textCommands.pauseSeq);
            }
            else
            {
                if (textCommands.scanCommand(line)) continue;
                yield return new WaitUntil(() => engine.targetText == engine.mainText.text);
                yield return new WaitUntil(() => !textCommands.pauseSeq);

                yield return new WaitForSeconds(waitPerLine);
                if (oneLine)
                {
                    engine.setText(line);
                }
                else
                {
                    engine.addText(line);
                }

                if (lineAudio.Length > index_ && lineAudio[index_] != null)
                {
                    GetComponent<AudioSource>().clip = lineAudio[index_];
                    GetComponent<AudioSource>().Play();
                    yield return new WaitUntil(() => !GetComponent<AudioSource>().isPlaying);
                }

                index_++;
            }
        }
        
        yield return new WaitForSeconds(0.1f);
        if(!gameObject.name.Contains("intro"))
        {
            dataPASS.storyViewed.Add(gameObject.name);
            //Save before scene load fucking dumbass
            //ACTUALLY, no past me it made sense that I saved AFTER the scene load so it would not save the tutorial progress naturally and just restart the tutorial if...
            // Well fucker in line two, no, IT NEEDS TO BE BEFORE or else it will reload the tutorial every god damn time just right an exception for tutorial saving
            // FINAL NOTE: This is going to be quirky either way
        }
        else if(gameObject.name == "intro3") // THIS is the way to solve the mid-tutorial quit issue
        {
            dataPASS.storyViewed.Add(gameObject.name);
            dataPASS.storyViewed.Add("intro2");
            dataPASS.storyViewed.Add("intro");
            
            dataPASS.actuallyCompleted.Add("introLast");
        }
        
        
        if(SceneManager.GetActiveScene().name != "Evaline") this.gameObject.SetActive(false);
        
        isScriptHappening = false;
        if(loadTrigger != "")
        {
            SceneManager.LoadScene(loadTrigger);
        }
        playerEngine.lockInput = false;

        if (gameObject.name == "liamEVE")
        {
            dataPASS.midGameDream = true;
        }
        
        if(SceneManager.GetActiveScene().name != "Evaline" && transform.name != "intro2" && transform.name != "intro")
        {
            engine.addText("-CONNECTION TERMINATED-");
            dataPASS.autoSave();
        }
        if (SceneManager.GetActiveScene().name != "Evaline" 
            && transform.name != "intro2" 
            && transform.name != "intro" 
            && transform.name != "michael"
            && transform.name != "liamEVE")
        {
            tEngine.GetComponents<AudioSource>()[1].Play();
            dataPASS.activeMusicHandle.GetComponent<musicProgress>().musicComeBack();
        }
        else if(SceneManager.GetActiveScene().name == "Evaline")
        {
            StartCoroutine(transitionOutFinalScene());
        }
    }

    IEnumerator transitionOutFinalScene()
    {
        yield return new WaitForSeconds(5.0f);
        GameObject.Find("musicMNG").GetComponent<simplePlay>().stopMusic();
        var textOBJ = GameObject.Find("text").GetComponent<Text>();
        while(textOBJ.color.a >= 0)
        {
            Color colorCurrent = textOBJ.color;
            colorCurrent.a -= 0.005f;
            textOBJ.color = colorCurrent;
            yield return null;
        }

        yield return new WaitForSeconds(5.0f);
        SceneManager.LoadScene("credits");
    }
}
