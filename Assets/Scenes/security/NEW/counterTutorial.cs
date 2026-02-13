using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class counterTutorial : MonoBehaviour
{
    private GameObject player;
    
    void Awake()
    {
        player = GameObject.Find("pOBJ");
        if (dataPASS.continueTutorial() == 1 || dataPASS.counterTutorial)
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.CompareTag("bullet") || dataPASS.counterTutorial || player.GetComponent<move>().nodeRANGE != null) return;
        dataPASS.counterTutorial = true;
        StartCoroutine(reflectTutorial());
    }
    

    IEnumerator reflectTutorial()
    {
        float defaultTime = (float)Time.fixedDeltaTime;
        gameMNG.REPORT("Press [SPACE] or [Q] at the perfect time to reflect projectiles.");
        while (Time.timeScale > 0.1f)
        {
            Time.timeScale -= 0.05f;
            Time.fixedDeltaTime += 0.025f;
            yield return new WaitForEndOfFrame();
        }

        yield return new WaitUntil((() => Input.GetKey(KeyCode.Q) 
                                          || Input.GetKey(KeyCode.Space)));

        Time.timeScale = 1.0f;
        Time.fixedDeltaTime = defaultTime; 
        Destroy(this.gameObject);
    }
}
