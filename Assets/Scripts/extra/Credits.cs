using System;
using System.Collections;
using System.Collections.Generic;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class Credits : MonoBehaviour
{
    IEnumerator creditLoop()
    {
        yield return new WaitForSeconds(3.0f);
        int x = 0;
        while (x <= transform.childCount - 1)
        {
            for (int currentSubChild = transform.GetChild(x).childCount - 1; currentSubChild >= 0; currentSubChild--)
            {
                transform.GetChild(x).GetChild(currentSubChild).GetComponent<Text>().enabled = true;
            }
            
            yield return new WaitForSeconds(5.0f);
            
            for (int currentSubChild = transform.GetChild(x).childCount - 1; currentSubChild >= 0; currentSubChild--)
            {
                transform.GetChild(x).GetChild(currentSubChild).GetComponent<Text>().enabled = false;
            }

            yield return new WaitForSeconds(2.0f);
            
            x++;
        }
        
        GameObject.Find("Main Camera").GetComponent<simplePlay>().stopMusic();
        yield return new WaitForSeconds(5.0f);
        Application.Quit();
    }
    
    private void Start()
    {
        steamFuncs.giveACHV("GAME_END");
        if (dataPASS.difficulty == 3)
        {
            steamFuncs.giveACHV("CRIMSON_SOUL");
        }
        
        StartCoroutine(creditLoop());
    }
}
