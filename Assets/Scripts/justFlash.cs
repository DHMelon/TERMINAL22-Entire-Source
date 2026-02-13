using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class justFlash : MonoBehaviour
{

    private Image cursor;
    public float initialDelay = 1.5f;
    public bool beginFlash = true;
    public float cursorFlashTimer = 0.5f;
    
    void Start()
    {
        cursor = GetComponent<Image>();
        if(beginFlash)
        {
            StartCoroutine(flash());
        }
    }

    public IEnumerator flash()
    {
        yield return new WaitForSeconds(initialDelay);
        while(true)
        {
            yield return new WaitForSeconds(cursorFlashTimer);
            cursor.enabled = true;
            yield return new WaitForSeconds(cursorFlashTimer);
            cursor.enabled = false;
        }
    }
}
