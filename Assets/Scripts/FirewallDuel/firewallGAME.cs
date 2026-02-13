using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class firewallGAME : MonoBehaviour
{
    public GameObject player;
    public GameObject enemy;

    public float speed = 20.0f;
    public float clickPerTimer = 0.05f;
    
    private bool gameRunning = true;

    void Start()
    {
        StartCoroutine(enemyPlay());
    }

    IEnumerator enemyPlay()
    {
        yield return new WaitUntil(() => gameRunning);
        while(true)
        {
            var rt = enemy.GetComponent<RectTransform>();
            var prop = rt.sizeDelta;
            var rtP = player.GetComponent<RectTransform>();
            var propP = rtP.sizeDelta;

            if (propP.y <= 0 || prop.y <= 0)
            {
                break;
            }       

            rt.sizeDelta = new Vector2(prop.x, prop.y + speed);
            rtP.sizeDelta = new Vector2(propP.x, propP.y - speed);

            yield return new WaitForSeconds(clickPerTimer);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && gameRunning)
        {
            var rt = enemy.GetComponent<RectTransform>();
            var prop = rt.sizeDelta;
            var rtP = player.GetComponent<RectTransform>();
            var propP = rtP.sizeDelta;
            
            if (propP.y <= 0 || prop.y <= 0)
            {
                gameRunning = false;
                if (propP.y <= 0)
                {
                    //LOSE
                }
                else
                {
                    //WIN
                }
            }   
            
            rt.sizeDelta = new Vector2(prop.x, prop.y - speed);
            rtP.sizeDelta = new Vector2(propP.x, propP.y + speed);
        }
    }
}
