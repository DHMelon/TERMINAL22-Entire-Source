using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class syncGame : MonoBehaviour
{
    public float timeVarianceAllowed = 0.1f;
    public int amount = 5;
    public int subAmount = 5;
    public float setSpeed = 120; // MAX SPEED: 200

    public bool playerMode = false;
    private List<float> clickTimer = new List<float>();
    private float timeKeeper;
    private int playerOnNote;

    public GameObject player;
    public GameObject enemyPC;

    public GameObject textReporter;

    public float lenSpeed = 100.0f;
    

    private IEnumerator gameLoop()
    {
        var rt = enemyPC.GetComponent<RectTransform>();
        playerMode = false;
        clickTimer.Clear();
        timeKeeper = Time.time;

        yield return new WaitForSeconds(1.5f);
        for (int x = 0; x < amount; amount++)
        {
            clickTimer.Clear();
            for (int y = 0; y < subAmount; y++)
            {
                clickTimer.Add(Time.time - timeKeeper);
                GetComponent<AudioSource>().Play();
                for (int temp; rt.rect.height < 1080;)
                {
                    var prop = rt.sizeDelta;
                    rt.sizeDelta = new Vector2(prop.x, prop.y + lenSpeed);
                    yield return new WaitForEndOfFrame();
                }
                yield return new WaitForSeconds(0.2f);
                for (int temp; rt.rect.height > 0;)
                {
                    var prop = rt.sizeDelta;
                    rt.sizeDelta = new Vector2(prop.x, prop.y - lenSpeed);
                    yield return new WaitForEndOfFrame();
                }
                yield return new WaitForSeconds(0.200f - setSpeed/1000 + Random.Range(0.0f, 0.25f));
            }
            
            yield return new WaitForSeconds(1.0f);
            playerMode = true;
            timeKeeper = Time.time;
            playerOnNote = 0;
            textReporter.GetComponent<Text>().text = "MIMIC THE RHYTHM";
            textReporter.GetComponent<Text>().enabled = true;
            yield return new WaitUntil(()=> !playerMode);
            textReporter.GetComponent<Text>().enabled = false;

            yield return new WaitForSeconds(1.0f);
        }
    }

    IEnumerator playerAnimation()
    {
        var rt = player.GetComponent<RectTransform>();
        
        for (int temp; rt.rect.height < 1080;)
        {
            var prop = rt.sizeDelta;
            rt.sizeDelta = new Vector2(prop.x, prop.y + lenSpeed);
            yield return new WaitForEndOfFrame();
        }
        yield return new WaitForSeconds(0.2f);
        for (int temp; rt.rect.height > 0;)
        {
            var prop = rt.sizeDelta;
            rt.sizeDelta = new Vector2(prop.x, prop.y - lenSpeed);
            yield return new WaitForEndOfFrame();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && playerMode)
        {
            GetComponent<AudioSource>().Play();
            if (playerOnNote == 0)
            {
                timeKeeper = Time.time - clickTimer[playerOnNote]; //First hit is always correct to sync you up
            }
            if (Time.time - timeKeeper + timeVarianceAllowed > clickTimer[playerOnNote] && clickTimer[playerOnNote] > Time.time - timeKeeper - timeVarianceAllowed)
            {
                textReporter.GetComponent<Text>().text = "GOOD";
            }
            else
            {
                textReporter.GetComponent<Text>().text = "MISS";
            }
            StartCoroutine(playerAnimation());
            playerOnNote++;
            if (playerOnNote == clickTimer.Count)
            {
                playerMode = false;
            }
        }
    }

    private void Start()
    {
        StartCoroutine(gameLoop());
    }
}
