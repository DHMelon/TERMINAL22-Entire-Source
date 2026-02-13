using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class gameMNG : MonoBehaviour
{
    private textEngine engine;
    public static bool debugTutorial = false;
    
    void Start()
    {
        var connectionStrength = 60;
        switch (dataPASS.difficulty)
        {
            case 0: //easy
                connectionStrength += 40;
                break;
            case 3: //nightmare
                connectionStrength -= 20;
                break;
        }
        connectionStrength += 10 * (dataPASS.connection - 1);
        if (dataPASS.UNIT22battle) connectionStrength *= 3;
        
        REPORT("Beginning firewall crack, host connection strength at: " 
               + connectionStrength + "%");
        
        if (debugTutorial || dataPASS.continueTutorial() == 1)
        {
            StartCoroutine(TUTORIAL());
        }
        else
        {
            move.lockMove = false;
        }
    }

    IEnumerator TUTORIAL()
    { 
        move.lockMove = true;
        yield return new WaitUntil(textEngine.COMPLETE_TEXT);
        yield return new WaitForSeconds(1.0f);
        REPORT("FIRST TIME USE DETECTED");
        yield return new WaitUntil(textEngine.COMPLETE_TEXT);
        yield return new WaitForSeconds(4.0f);
        REPORT("In order to breach the security of a system you must find all of the [NODES]");
        yield return new WaitUntil(textEngine.COMPLETE_TEXT);
        yield return new WaitForSeconds(4.0f);
        REPORT("They are represeneted by the: {} characters");
        yield return new WaitUntil(textEngine.COMPLETE_TEXT);
        yield return new WaitForSeconds(4.0f);
        REPORT("You can do this by following the arrow around the [PLAYER_NODE].");
        yield return new WaitUntil(textEngine.COMPLETE_TEXT);
        yield return new WaitForSeconds(4.0f);
        REPORT("You should avoid [SECURITY_NODES], which are represented by other green characters.");
        yield return new WaitUntil(textEngine.COMPLETE_TEXT);
        yield return new WaitForSeconds(4.0f);
        REPORT("There are no security nodes here right now, to allow you to learn the basics.");
        yield return new WaitUntil(textEngine.COMPLETE_TEXT);
        yield return new WaitForSeconds(4.0f);
        REPORT("Use [ARROW KEYS] or [WASD] to move around and roam the [MACHINE-SPACE]");
        move.lockMove = false;
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) ||
                                         Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow) ||
                                         Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) ||
                                         Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow));
        yield return new WaitUntil(textEngine.COMPLETE_TEXT);
        yield return new WaitForSeconds(1.0f);
        REPORT("Use [LSHIFT] to execute DASH_PLAYER.");
    }

    public static void clearREPORT()
    {
        GameObject.Find("textMNG").GetComponent<textEngine>().clearText();
    }
    
    public static void REPORT(string x)
    {
        GameObject.Find("textMNG").GetComponent<textEngine>().addText(x);
    }
}
