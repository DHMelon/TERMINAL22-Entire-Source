using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class move : MonoBehaviour
{ 
    public float speedP = 0.34f;
    public float acc = 0.02f;
    public Vector2 momentumTarget = new Vector2(0.0f, 0.0f);
    public Vector2 actualMomentum = new Vector2(0.0f, 0.0f);
    private Vector2 notNormalizedMomentum = new Vector2(0.0f, 0.0f);
    
    private bool[] directINPUT = new bool[7];
    public GameObject nodeRANGE = null;
    
    private bool lockDASH = false;
    private bool STUMP = true;
    public float unlockDASH = 1.0f;
    public float dashTimer = 0.2f;
    public Vector2 dashDirection = new Vector2();

    public GameObject PARTICLE;

    public int connectionStrength = 60;
    private bool NO_HIT = true;

    public static bool lockMove = false;
    private bool lockKillProcess = false;

    private bool wallLock = false;

    public bool counter = false;
    private bool counterLock = false;
    public float counterTimer = 0.2f;
    public GameObject reflector;

    private float defaultTime;
    [HideInInspector]public bool noDamage = false;  

    
    Dictionary<KeyCode, int> keyToIndex = new Dictionary<KeyCode, int>
    {
        { KeyCode.W, 0 },
        { KeyCode.UpArrow, 0 },
        { KeyCode.A, 1 },
        { KeyCode.LeftArrow, 1 },
        { KeyCode.S, 2 },
        { KeyCode.DownArrow, 2 },
        { KeyCode.D, 3 },
        { KeyCode.RightArrow, 3 }
    };

    private void INTERACT()
    {
        nodeMAIN nm = null;
        foreach (var x in nodeGenerate.nodes)
        {
            if (x.nodeOBJ == nodeRANGE)
            {
                nm = x;
            }
        }

        if (nm != null)
        {
            nm.ACTIVATE();
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.transform.CompareTag("wall"))
        {
            actualMomentum = new Vector2(0.0f, 0.0f);
            wallLock = true;
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.transform.CompareTag("wall"))
        {
            wallLock = false;
            Debug.Log("Unlock");
        }
    }

    IEnumerator counterHIT(float defaultTime)
    {
        Time.timeScale = 0.3f;
        Time.fixedDeltaTime = 0.3f;
        Camera.main.GetComponent<Animator>().SetTrigger("HIT");
        
        foreach (var x in GameObject.FindGameObjectsWithTag("bullet"))
        {
            if(x.GetComponent<bullet>() != null && !x.GetComponent<bullet>().lockKill)
            {
                StartCoroutine(x.GetComponent<bullet>().killFunction());
            }
        }
        
        yield return new WaitForSeconds(0.1f);
        Time.timeScale = 1;
        Time.fixedDeltaTime = defaultTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("node"))
        {
            nodeRANGE = other.gameObject;
            if ((gameMNG.debugTutorial || dataPASS.continueTutorial() == 1))
            {
                gameMNG.REPORT("Use [SPACE] to connect to [NODE].");
            }
        }
        else if (other.gameObject.CompareTag("bullet"))
        {
            if (counter)
            {
                if (other.GetComponent<bullet>() != null)
                {
                    other.GetComponent<bullet>().direction *= -1;
                }
                else
                {
                    other.GetComponent<MelonMomentumUnity>().actualMomentum = 
                        other.GetComponent<MelonMomentumUnity>().momentumTarget * -10;
                }

                GetComponents<AudioSource>()[2].Play();
                StartCoroutine(counterHIT(defaultTime));
                return;
            }
            if (other.GetComponent<bullet>() != null) {
                StartCoroutine(other.GetComponent<bullet>().killFunction()); // Make the bullet explode for the sake of effect.
            }
            else
            {
                enemy e = other.GetComponent<enemy>();
                if (e != null && e.typeOf == 9)
                {
                    e.pushPlayer(this);
                }
            }

            if (noDamage || lockKillProcess) return;
            noDamage = true;
            StartCoroutine(IFRAME());

            connectionStrength -= 10;
            NO_HIT = false;
            
            if (lockKillProcess) return;
            GetComponents<AudioSource>()[1].Play();
            gameMNG.REPORT("Connection interrupted, host connection strength at: " + connectionStrength + "%");

            if (connectionStrength <= 0 && !lockKillProcess)
            {
                lockKillProcess = true;

                if (!dataPASS.UNIT22battle)
                {
                    //dataPASS.activeMusicHandle.GetComponent<musicProgress>().musicMute();
                    dataPASS.bootTarget = null;
                }

                lockMove = true;
                noDamage = true;
                
                if (!dataPASS.UNIT22battle)
                {
                    fullScreenResult(false);
                    StartCoroutine(STC.brokeIn(3.5f));
                }
                else StartCoroutine(comeBack());
            }
        }
    }

    IEnumerator IFRAME()
    {
        var tL = GetComponent<Text>();
        for (int x = 0; x < 5; x++)
        {
            tL.enabled = false;
            yield return new WaitForSeconds(0.1f);
            tL.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }
        
        noDamage = false;
    }

    IEnumerator dodgeframe()
    {
        noDamage = true;
        
        for(int x = 3; x > 0; x--)
        {
            yield return new WaitForFixedUpdate();
        }
        
        if (!lockKillProcess)
        {
            noDamage = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("node"))
        {
            nodeRANGE = null;
        }
    }

    IEnumerator unlock()
    {
        yield return new WaitForSeconds(dashTimer);
        STUMP = true;
        StartCoroutine(barStart(unlockDASH));
        yield return new WaitForSeconds(unlockDASH);
        lockDASH = false;
    }

    private void BURST()
    {
        GetComponents<AudioSource>()[0].Play();
        var ps = Instantiate(PARTICLE, transform.position, Quaternion.identity);
        ps.GetComponent<ParticleSystem>().Play();
        StartCoroutine(unlock());
        StartCoroutine(killParticle(ps));
    }

    IEnumerator killParticle(GameObject ps)
    {
        yield return new WaitForSeconds(5.5f);
        Destroy(ps);
    }

    private void Start()
    {
        defaultTime = (float)Time.fixedDeltaTime;
        
        //DIFFICULTY BASED HEALTH CHANGE:
        switch (dataPASS.difficulty)
        {
            case 0: //easy
                connectionStrength += 40;
                break;
            case 3: //nightmare
                connectionStrength -= 20;
                break;
        }
        connectionStrength += 10 * (dataPASS.connection - 1);
        speedP += 0.005f * (dataPASS.speed - 1);
        acc += 0.001f * (dataPASS.speed - 1);
        unlockDASH -= 0.1f * (dataPASS.dash - 1);

        if (dataPASS.UNIT22battle) connectionStrength *= 3; // Cause it is literally too hard
        
        if (nodeGenerate.nodes.Count > 1)
        {
            var baseObject = GameObject.Find("showGOAL"); // Number based search fucks me up all the time so not doing that anymore
            for (int x = 1; x < nodeGenerate.nodes.Count; x++)
            {
                GameObject clonedObject = Instantiate(baseObject, new Vector3(0, 0, 0), Quaternion.identity).gameObject;
                clonedObject.transform.SetParent(GameObject.Find("pOBJ").transform, false);
                clonedObject.transform.SetSiblingIndex(1);
            }
        }
    }

    void UPDATE_HINTS()
    {
        foreach (var x in nodeGenerate.nodes)
        {
            if(!x.activationStatus)
            {
                try
                {
                    var obj = transform.GetChild(nodeGenerate.nodes.IndexOf(x) + 1);
                    Vector3 directionToTarget = x.nodeOBJ.transform.position - obj.transform.position;
                    float angle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
                    Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));
                    obj.transform.rotation = rotation;
                }
                catch (Exception e)
                { 
                    Debug.Log("INVALID NODE:" + e);
                }
            }
            else if(!lockMove)
            {
                transform.GetChild(nodeGenerate.nodes.IndexOf(x) + 1).gameObject.SetActive(false);
                if (nodeGenerate.nodes.Where(x => !x.activationStatus).ToList().Count <= 0)
                {
                    lockMove = true;
                    noDamage = true;
                    
                    //dataPASS.activeMusicHandle.GetComponent<musicProgress>().musicMute();
                    if(NO_HIT && dataPASS.securityLVL >= 4) steamFuncs.giveACHV("NOHIT");
                    bool checkForIT = dataPASS.trainingRunCheck();
                    
                    fullScreenResult(true, checkForIT);
                    StartCoroutine(checkForIT ? STC.brokeIn(3.5f, "TERMINAL_LEARN") : STC.brokeIn(3.5f));
                }
            }
        }
    }

    private void fullScreenResult(bool success=false, bool noMusic=false)
    {
        Time.timeScale = 1;
        Time.fixedDeltaTime = defaultTime;
        IEnumerator messageReportTransition()
        {
            yield return new WaitForSeconds(0.42f);
            
            GameObject.Find("seperator").SetActive(false);
        
            GameObject background = GameObject.Find("bg");
            var sizeHolder = background.GetComponent<RectTransform>();
            sizeHolder.sizeDelta = new Vector2(sizeHolder.sizeDelta.x, Screen.currentResolution.height*2); // really odd way to do this but ehhh
                
            var anchorHolder = GameObject.Find("text").GetComponent<RectTransform>();
            anchorHolder.anchorMin = new Vector2(0, 1);
            anchorHolder.anchorMax = new Vector2(0, 1);
            anchorHolder.pivot = new Vector2(0, 1);
            anchorHolder.anchoredPosition = new Vector2(18f, -10.0f);
            anchorHolder.sizeDelta = new Vector2(anchorHolder.sizeDelta.x, Screen.currentResolution.height - 50);
            GameObject.Find("textMNG").GetComponent<textEngine>().overwriteLineLimit = 25;

            List<string> messages = new List<string>();
            switch (success)
            {
                case true:
                    messages = new List<string>
                    {
                        "UNIT22 - REBOUND_CONNECTION() - RUN REPORT",
                        "[C_RPT] PROCESS LOCATION: 0x302A",
                        "[C_RPT] X_SS ENGINE: COMPLETE",
                        "[C_RPT] DATA CHECK: 22/22 PASSED",
                        "[R_SCN] PASSWORD: LOCATED",
                        "[R_SCN] FETCHING PROCESS: SUCCESSFUL",
                        "[R_SCAN] SECURITY CHECK: 43/43 PASSED",
                        "[R_SCAN] COMPLETE",
                        "[C_RPT] COMPLETE",
                    };
                    break;
                case false:
                    messages = new List<string>
                    {
                        "UNIT22 - REBOUND_CONNECTION() - RUN REPORT",
                        "[C_RPT] PROCESS LOCATION: 0x302A",
                        "[C_RPT] X_SS ENGINE: COMPLETE",
                        "[C_RPT] DATA CHECK: 20/22 PASSED",
                        "[C_RPT] EXCEPTION THROWN: From R_SCN",
                        "[R_SCN] PASSWORD: FAILED TO LOCATE",
                        "[R_SCN] FETCHING PROCESS: FAILED",
                        "[R_SCAN] SECURITY CHECK: 35/43 PASSED",
                        "[R_SCAN] EXCEPTION THROWN",
                        "[C_RPT] TERMINATING THREAD...",
                    };
                    break;
            }
            
            gameMNG.clearREPORT();
            CRTPostEffecter crt = GameObject.Find("Main Camera").GetComponent<CRTPostEffecter>();
            crt.flickeringStrength = 0.002f;
            crt.flickeringCycle = 111;
            foreach (string x in messages)
            {
                gameMNG.REPORT(x);
                yield return new WaitForSeconds(0.3f);
            }
            
            if(!noMusic)
            {
                if(!dataPASS.deepSYSTEM) textCommands.switchMusic("mainMusic");
                else textCommands.switchMusic("deepSystem");
            }

            
            crt.flickeringStrength = 999;
            crt.flickeringCycle = 120;
        }

        StartCoroutine(messageReportTransition());
    }

    private IEnumerator comeBack()
    {
        StartCoroutine(STC.bigTextGlitch(0.0f, 3.0f, "YOU ARE NOT GOING ANYWHERE"));
        yield return new WaitForSeconds(2.0f);
        lockMove = false;
        StartCoroutine(STC.brokeIn("INSANE_IDEA"));
    }

    private IEnumerator barStart(float unlockDash)
    {
        GameObject bar = gameObject.transform.GetChild(0).gameObject;
        RectTransform transformbar = bar.GetComponent<RectTransform>();
        float counterFixedUpdate = unlockDash / Time.fixedDeltaTime;
        float perUpdate = transformbar.rect.width / counterFixedUpdate;

        float savedFinalsize = transformbar.sizeDelta.x;
        float savedY = transformbar.sizeDelta.y;
        transformbar.sizeDelta = new Vector2(0.0f, savedY);
        bar.GetComponent<Image>().enabled = true;
        Color cCurrent = bar.GetComponent<Image>().color;
        bar.GetComponent<Image>().color = new Color(cCurrent.r, cCurrent.g, cCurrent.b, 1.0f);

        while (transformbar.sizeDelta.x < savedFinalsize)
        {
            transformbar.sizeDelta = new Vector2(transformbar.sizeDelta.x + perUpdate, savedY);
            yield return new WaitForFixedUpdate();
        }

        transformbar.sizeDelta = new Vector2(savedFinalsize, savedY);
        while (bar.GetComponent<Image>().color.a > 0.0f)
        {
            bar.GetComponent<Image>().color = new Color(cCurrent.r, cCurrent.g, cCurrent.b, 
                bar.GetComponent<Image>().color.a - 0.12f);
            yield return new WaitForFixedUpdate();
        }
    }
    
    void SetMomentumTarget(KeyCode key, float value)
    {
        if (key == KeyCode.W || key == KeyCode.UpArrow)
        {
            momentumTarget.y = value;
        }
        else if (key == KeyCode.S || key == KeyCode.DownArrow)
        {
            momentumTarget.y = -value;
        }
        else if ((key == KeyCode.A || key == KeyCode.LeftArrow))
        {
            momentumTarget.x = -value;
        }
        else if (key == KeyCode.D || key == KeyCode.RightArrow)
        {
            momentumTarget.x = value;
        }

        notNormalizedMomentum = momentumTarget;
        momentumTarget = MelonMomentumUnity.normalizeVector(momentumTarget, speedP);
    }

    void Update()
    {
        UPDATE_HINTS();
        
        momentumTarget = new Vector2(0.0f, 0.0f); //Reset Momentum
        
        if (lockMove) return;
        foreach (var kvp in keyToIndex)
        {
            KeyCode key = kvp.Key;
            int index = kvp.Value;
            if (Input.GetKey(key))
            {
                directINPUT[index] = true;
                SetMomentumTarget(key, speedP);
            }
        }
        
        directINPUT[4] = Input.GetKey(KeyCode.Return) // INTERACT
                         || Input.GetKey(KeyCode.F) 
                         || Input.GetKey(KeyCode.E)
                         || Input.GetKey(KeyCode.Space);

        directINPUT[5] = Input.GetKey(KeyCode.Q) || (Input.GetKey(KeyCode.Space) && nodeRANGE == null); // COUNTER
        if (directINPUT[5] && !counterLock)
        {
            counter = true;
            counterLock = true;
            reflector.GetComponent<Animator>().SetTrigger("reflect");
            StartCoroutine(counterHandle());
        }

        directINPUT[6] = Input.GetKey(KeyCode.LeftShift); // DASH
    }

    IEnumerator counterHandle()
    {
        yield return new WaitForSeconds(counterTimer);
        counter = false;
        yield return new WaitForSeconds(counterTimer * 4);
        counterLock = false;
    }

    private void FixedUpdate()
    {
        var position = transform.position;
        
        for (int cTX = 0; cTX < directINPUT.Length; cTX++)
        {
            if (directINPUT[cTX])
            {
                switch (cTX)
                {
                    case 4: //INTERACT
                        if (nodeRANGE != null) INTERACT();
                        break;
                    
                    case 6: //DASH
                        if(!lockDASH && !(momentumTarget.x == 0 && momentumTarget.y == 0) && !wallLock)
                        {
                            STUMP = false;
                            lockDASH = true;
                            Vector2 dashVelocity = momentumTarget * 5.0f;
                            dashVelocity = MelonFunctions.normalizeVectorLimited(dashVelocity, speedP * 5.0f);
                            
                            if (dashVelocity.x != 0) actualMomentum.x = dashVelocity.x;
                            if (dashVelocity.y != 0) actualMomentum.y = dashVelocity.y;
                            BURST();
                            
                            StartCoroutine(dodgeframe());
                        }
                        break;
                }
            }
        }
        
        position.x += actualMomentum.x;
        position.y += actualMomentum.y;
        transform.position = position;

        actualMomentum.x += Math.Sign(momentumTarget.x - actualMomentum.x) * acc;
        actualMomentum.y += Math.Sign(momentumTarget.y - actualMomentum.y) * acc;
        
        if (Math.Abs(momentumTarget.y - actualMomentum.y) < acc && momentumTarget.y == 0)
        {
            actualMomentum.y = 0.0f;
        }
        if (Math.Abs(momentumTarget.x - actualMomentum.x) < acc && momentumTarget.x == 0)
        {
            actualMomentum.x = 0.0f;
        } 
    }
}
