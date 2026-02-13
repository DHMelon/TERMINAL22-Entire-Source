using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class keyHack : MonoBehaviour
{
    public GameObject[] keys;
    private int onKey = 0;

    public int cursorSpeed = 4;
    private bool spacePRESS = false;

    IEnumerator gameMain()
    {
        yield return new WaitForSeconds(0.5f);
        while (onKey < keys.Length)
        {
            var cursor = keys[onKey].transform.GetChild(1).gameObject;
            while (!spacePRESS)
            {
                var rt = cursor.GetComponent<RectTransform>();
                for (int voidVar; rt.localPosition.y > -748.4f;)
                {
                    rt.localPosition = new Vector2(rt.localPosition.x, rt.localPosition.y - cursorSpeed);
                    if (spacePRESS) break;
                    yield return new WaitForFixedUpdate();
                }
                for (int voidVar; rt.localPosition.y < 748.4f;)
                {
                    rt.localPosition = new Vector2(rt.localPosition.x, rt.localPosition.y + cursorSpeed);
                    if (spacePRESS) break;
                    yield return new WaitForFixedUpdate();
                }
                yield return null;
            }

            spacePRESS = false;

            var heightTarget = keys[onKey].transform.GetChild(0).gameObject.GetComponent<RectTransform>().rect.height;
            var xFirst = keys[onKey].transform.GetChild(0).gameObject.GetComponent<RectTransform>().localPosition.y;
            if (cursor.GetComponent<RectTransform>().localPosition.y > (-heightTarget / 2) + xFirst&&
                cursor.GetComponent<RectTransform>().localPosition.y < (heightTarget / 2) + xFirst)
            {
                onKey++;
                if (onKey == 3)
                {
                    StartCoroutine(STC.brokeIn());
                }
            }
            else
            {
                onKey = 0;
                foreach (var gb in keys)
                {
                    GameObject ofSikildimArtikAAAA = gb.transform.GetChild(1).gameObject;
                    ofSikildimArtikAAAA.GetComponent<RectTransform>().localPosition = new Vector2(0.0f, 748.4f);
                }
            }
            GetComponent<musicProgress>().stepOn = onKey;
            setProperty();
            yield return new WaitForEndOfFrame();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            spacePRESS = true;
        }
    }

    private void Start()
    {
       setProperty();
       StartCoroutine(gameMain());
    }

    void setProperty()
    {
        int x = 0;
        foreach (var gb in keys)
        {
            float changePoint = 1.0f;
            if (x > onKey)
            {
                changePoint = 0.25f;
            }

            setAlpha(gb, changePoint);
            for (int currentChild = gb.transform.childCount - 1; currentChild >= 0; currentChild--)
            {
                setAlpha(gb.transform.GetChild(currentChild).gameObject, changePoint);
            }
            
            x++;
        }
    }

    private void setAlpha(GameObject gb, float alpha)
    {
        var colorGl = gb.GetComponent<Image>().color;
        gb.GetComponent<Image>().color = new Color(colorGl.r, colorGl.g, colorGl.b, alpha);
    }
}
