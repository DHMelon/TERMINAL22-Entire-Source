using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = System.Random;

public class playerNode : MonoBehaviour
{
    public Camera mainCam;
    public List<GameObject> nodes;

    public GameObject timer;
    public GameObject connectionStrength;
    public GameObject enemySecurity;
    private float startTime;

    private bool threadLock = false;
    
    // Calculation metrics
    private float secondTransilation;
    private float maxTimerSize;
    
    public int cs = 100;
    private float perTransCS;
    public int enemyHealth = 100;
    private float perTransEH;

    private Random _random = new Random();

    public float perTurnTime = 2.0f;
    public float attackDelay;

    private bool updateTimer = true;
    public Color playerTimerColor = new Color();
    public Color enemyTimerColor = new Color();

    void game()
    {
        clickCheck();
        UpdateBars();
        
        if (!threadLock)
        { 
            threadLock = true; 
            StartCoroutine(playBit());
        }
    }

    IEnumerator extend(GameObject node, int targetHeight)
    {
        RectTransform rt = node.GetComponent<RectTransform>();
        float beginHeight = rt.rect.height;
        for (int x = 50; rt.rect.height < targetHeight;)
        {
            rt.SetSizeWithCurrentAnchors
                (RectTransform.Axis.Vertical, rt.rect.height + x);
            yield return new WaitForSeconds(0.005f);
        }
        
        rt.SetSizeWithCurrentAnchors
            (RectTransform.Axis.Vertical, targetHeight);

        yield return new WaitForSeconds(0.2f);
        
        for (int x = 50; rt.rect.height > beginHeight;)
        {
            rt.SetSizeWithCurrentAnchors
                (RectTransform.Axis.Vertical, rt.rect.height - x);
            yield return new WaitForSeconds(0.005f);
        }
        
        rt.SetSizeWithCurrentAnchors
            (RectTransform.Axis.Vertical, beginHeight);
    }

    void mainTurnPlay(bool playerTurn = false)
    {
        bool[] playerActivated = new [] {false, false, false, false};
        bool[] enemyActivated = new[] { false, false, false, false };

        foreach (var node in nodes.Where(checkNode))
        {
            playerActivated[nodes.IndexOf(node)] = true;
        }

        int onEnemy = 0;
        int enemyCounter = 0;
        List<GameObject> gb = fetchEnemyNodes();
        foreach (var node in gb)
        {
            if(checkNode(node))
            {
                enemyActivated[onEnemy] = true;
                enemyCounter++;
            }
            onEnemy++;
        }

        int pH = 0;
        int eH = 0;
        for (int x = 0; x < playerActivated.Length; x++)
        {
            if (playerActivated[x])
            {
                if (enemyActivated[x])
                {
                    if(playerTurn)
                    {
                        StartCoroutine(extend(nodes[x], 550));
                    }
                    else
                    {
                        StartCoroutine(extend(fetchEnemyNodes()[x], 550));
                    }

                }
                else
                {
                    if(playerTurn)
                    {
                        StartCoroutine(extend(nodes[x], 600));
                        eH += 10;
                    }
                }
            }
            else
            {
                if (enemyActivated[x])
                {
                    if(enemyCounter == 2 && !playerTurn)
                    {
                        pH += 10;
                        StartCoroutine(extend(fetchEnemyNodes()[x], 600));
                    }
                    else if(!playerTurn)
                    {
                        pH += 10;
                        StartCoroutine(extend(fetchEnemyNodes()[x], 600));
                    }
                }
            }
        }
        StartCoroutine(detractPlayerHealth(pH));
        StartCoroutine(detractEnemyHealth(eH));
    }

    IEnumerator detractEnemyHealth(int minus)
    {
        for (int x = enemyHealth; enemyHealth > x - minus; enemyHealth--)
        {
            yield return new WaitForFixedUpdate();
        }

        if (enemyHealth <= 0)
        {
            SceneManager.LoadScene("mainGame"); //Change with actual transition
        }
    }
    
    IEnumerator detractPlayerHealth(int minus)
    {
        for (int x = cs; cs > x - minus; cs--)
        {
            yield return new WaitForFixedUpdate();
        }
        
        if (cs <= 0)
        {
            dataPASS.bootTarget = null;
            SceneManager.LoadScene("mainGame"); //Change with actual transition
        }
    }

    IEnumerator playBit()
    {
        for(int times = 0;  times < 2;  times++)
        {
            if (times == 0)
            {
                timer.GetComponent<Image>().color = enemyTimerColor;
                GameObject.Find("reporter").GetComponent<Text>().text = "CLICK ON THE NODES AND DEFEND";
                GameObject.Find("musicMNG").GetComponent<musicProgress>().stepOn = 1;
            }
            else
            {
                timer.GetComponent<Image>().color = playerTimerColor; 
                GameObject.Find("reporter").GetComponent<Text>().text = "CLICK ON THE NODES AND ATTACK";
                GameObject.Find("musicMNG").GetComponent<musicProgress>().stepOn = 2;
            }
            
            for (int x; Time.time - startTime < perTurnTime;)
            {
                resetAllEnemy();
                resetAll();

                enemyPick();
                yield return new WaitForSeconds(attackDelay);
                if (times == 1)
                {
                    
                    mainTurnPlay(true);
                }
                else
                {
                    
                    mainTurnPlay();
                }
                yield return new WaitForSeconds(attackDelay);
            }

            updateTimer = false;
            
            RectTransform tt = timer.GetComponent<RectTransform>();
            for (float x = maxTimerSize; tt.rect.width < maxTimerSize;)
            {
                tt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, tt.rect.width + perTurnTime * 2);
                yield return new WaitForEndOfFrame();
            }
            startTime = Time.time;
            updateTimer = true;

        }

        resetAll();
        resetAllEnemy();
        threadLock = false;
        startTime = Time.time;
    }

    void enemyPick()
    {
        GameObject eObj = GameObject.Find("enemy");
        for (int x = 0; x < 2; x++)
        {
            GameObject gbCurrent = eObj.transform.GetChild(_random.Next(0, 4)).gameObject;
            Color cSave = gbCurrent.GetComponent<Image>().color;
            gbCurrent.GetComponent<Image>().color 
                = new Color(cSave.r,  cSave.g, cSave.b, 1.0f);
        }
    }

    void hitNode(GameObject node)
    {
        Image sp = node.GetComponent<Image>();
        if(sp.color.a == 1.0f)
        {
            sp.color = new Color(sp.color.r, sp.color.g, sp.color.b, 0.3f);
        }
        else
        {
            sp.color = new Color(sp.color.r, sp.color.g, sp.color.b, 1.0f);
        }

        if (countActive() >= 3)
        {
            resetAll();
        }
    }

    bool checkNode(GameObject node)
    {
        Image sp = node.GetComponent<Image>();
        if(sp.color.a == 1.0f)
        {
            return true;
        }
        return false;
    } 

    void clickCheck()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 mousePos2D = new Vector2(mousePos.x, mousePos.y);
            
        RaycastHit2D hit = Physics2D.Raycast(mousePos2D, Vector2.zero);
        if (hit.collider != null) {
            if (nodes.Contains(hit.collider.gameObject))
            {
                hitNode(hit.collider.gameObject);
            }
        }
    }

    int countActive()
    {
        int counter = 0;
        foreach (var node in nodes)
        {
            Image sp = node.GetComponent<Image>();
            if (sp.color.a == 1.0f)
            {
                counter++;
            }
        }

        return counter;
    }

    void resetAll()
    {
        foreach (var node in nodes)
        {
            Image sp = node.GetComponent<Image>();
            sp.color = new Color(sp.color.r, sp.color.g, sp.color.b, 0.3f);
        }
    }

    void resetAllEnemy()
    {
        GameObject enemy = GameObject.Find("enemy");
        for (int x = 0; x < enemy.transform.childCount; x++)
        {
            Image sp = enemy.transform.GetChild(x).GetComponent<Image>();
            sp.color = new Color(sp.color.r, sp.color.g, sp.color.b, 0.3f);
        }
    }

    List<GameObject> fetchEnemyNodes()
    {
        GameObject enemy = GameObject.Find("enemy");
        List<GameObject> enemynodes = new List<GameObject>();
        for (int x = 0; x < enemy.transform.childCount; x++)
        {
            enemynodes.Add(enemy.transform.GetChild(x).gameObject);
        }

        return enemynodes;
    }

    void UpdateBars() 
    {
        if(updateTimer)
        {
            timer.GetComponent<RectTransform>().SetSizeWithCurrentAnchors
                (RectTransform.Axis.Horizontal, maxTimerSize - ((Time.time - startTime) * secondTransilation));
        }
        
        connectionStrength.GetComponent<RectTransform>().SetSizeWithCurrentAnchors
            (RectTransform.Axis.Horizontal, cs * perTransCS);
            
        enemySecurity.GetComponent<RectTransform>().SetSizeWithCurrentAnchors
            (RectTransform.Axis.Horizontal, enemyHealth * perTransEH);
    }

    void turnBegin()
    {
        startTime = Time.time;
    }

    void Update () {
        game();
    }

    private void aspectFix()
    {
        var rt = enemySecurity.GetComponent<RectTransform>();
        var rt2 = connectionStrength.GetComponent<RectTransform>(); 
        int screenWidth = Screen.width;
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, screenWidth);
        rt2.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, screenWidth);
    }

    private void Start()
    {
        secondTransilation = timer.GetComponent<RectTransform>().rect.width / perTurnTime;
        maxTimerSize = timer.GetComponent<RectTransform>().rect.width;
        
        aspectFix();
        
        perTransCS = connectionStrength.GetComponent<RectTransform>().rect.width / cs;
        perTransEH = enemySecurity.GetComponent<RectTransform>().rect.width / enemyHealth;
        
        for (int x = 0; x < transform.childCount; x++)
        {
            nodes.Add(transform.GetChild(x).gameObject);
        }
        
        turnBegin();
    }
}
