using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Video;

public class dreamGameplay : MonoBehaviour
{
    [SerializeField] private GameObject vpOBJ;
    private List<BoxCollider2D> collider = new List<BoxCollider2D>();
    private VideoPlayer vp;

    [SerializeField] private Texture2D[] mouseTexture;

    private int onSCENE = 0;

    [SerializeField] private List<VideoClip> clips = new List<VideoClip>();
    [SerializeField] private List<int> codes = new List<int>();
    [SerializeField]  private List<string> transitionalCodes = new List<string>(); // As a string
    [SerializeField] private float transitionLength;

    private bool isInTransition = false;
    
    private void Update()
    {
        int counter = 0;
        Cursor.SetCursor(mouseTexture[0], new Vector2(12, 12), CursorMode.Auto);
        foreach (var x in collider)
        {
            bool onCollider = mouseCheck(x);
            if (onCollider && !isInTransition)
            {
               int code = transitionScenePresent(counter);
               if(code != -1)
               {
                   Cursor.SetCursor(mouseTexture[counter + 1], new Vector2(12, 12), CursorMode.Auto);
                   if (Input.GetMouseButtonDown(0))
                   {
                       onSCENE = code;
                       isInTransition = true;
                       StartCoroutine(transitionMain());
                   }
               }
            }

            counter++;
        }
    }

    IEnumerator transitionMain()
    {
        Cursor.visible = false;
        Camera.main!.GetComponent<CRTPostEffecter>().enabled = true;
        yield return new WaitForSeconds(transitionLength);
        vp.clip = clips[onSCENE];
        Camera.main.GetComponent<CRTPostEffecter>().enabled = false;
        Cursor.visible = true;
    }

    private int transitionScenePresent(int clickedIndex)
    {
        var codes = decodeTransitionalCodes(transitionalCodes[onSCENE]);
        var switchTo = codes[clickedIndex];
        return switchTo;
    }
    
    private bool mouseCheck(BoxCollider2D check)
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);
        return hit.collider != null && hit.collider == check;
    }
    
    private void Awake()
    {
        vp = vpOBJ.GetComponent<VideoPlayer>();
        collider = GetComponents<BoxCollider2D>().ToList();

        Cursor.visible = true;
        Cursor.SetCursor(mouseTexture[0], new Vector2(12, 12), CursorMode.Auto);
    }

    private List<int> decodeTransitionalCodes(string code)
    {
        return code.Split(",").Select(s => int.Parse(s)).ToList();
    }
}
