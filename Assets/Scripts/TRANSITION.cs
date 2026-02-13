using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TRANSITION : MonoBehaviour
{
    public float perZoneSecond = 0.5f;
    public float pixelJump = 20.0f;
    public float after = 0.0f;

    IEnumerator bootSequence()
    {
        yield return new WaitForSeconds(after);
        GameObject gb = this.gameObject;
        var rt = gb.GetComponent<RectTransform>();
        while (rt.sizeDelta.y > 0)
        {
            rt.sizeDelta = new Vector2(rt.sizeDelta.x, rt.sizeDelta.y - pixelJump);
            yield return new WaitForSeconds(perZoneSecond);
        }
        yield return new WaitForEndOfFrame();
    }
    
    void Start()
    {
        StartCoroutine(bootSequence());
    }
}
