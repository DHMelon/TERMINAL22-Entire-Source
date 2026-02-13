using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class writeToTextOBJ : MonoBehaviour
{
    public GameObject textObject;
    public string targetText;

    private Text txt;

    public bool isTitle = false;
    public float firstWait = 1.0f;
    public float waitChar = 0.1f;

    private void Start()
    {
        txt = textObject.GetComponent<Text>();
        StartCoroutine(textUpdater());
    }

    IEnumerator textUpdater()
    {
        yield return new WaitForSeconds(firstWait);
        foreach (var current in targetText)
        {
            txt.text += current;
            yield return new WaitForSeconds(waitChar);
        }

        if (isTitle)
        {
            yield return new WaitForSeconds(2.0f);
            SceneManager.LoadScene("mainGame");
        }
    }
}
