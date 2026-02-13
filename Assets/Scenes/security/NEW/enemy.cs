using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;
using Quaternion = UnityEngine.Quaternion;
using Random = UnityEngine.Random;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class enemy : MonoBehaviour
{
    [Header("BASIC")]
    public int typeOf = 1;
    public GameObject bullet;
    private float sight = 8.5f;
    private GameObject player;

    [Header("Circle")]
    public int numberOfBullets = 10;
    public int numberOfLOOOOOOOOPS = 2;
    public float circleWaiter = 0.1f;

    [Header("STALKER")]
    public float speedRatio = 0.3f;
    public bool backOff = false;
    private bool directionLock = false;
    private Vector2 DIRECTION_STALKER = new Vector2(0.0f, 0.0f);

    [Header("UNIT22")] 
    public float dashTimer = 2.0f;
    public int MAX_TELEPORT_INBETWEEN = 3;
    public TextAsset unit22Lines;
    public TextAsset eveLINES;
    private bool quitAI = false;

    [Header("Box")] 
    public GameObject boxOBJ;
    public float circleRADIUS = 5.0f;
    public static bool boxATTACklock = false;

    [Header("Dash Enemy")] 
    public float dashCharge = 1.0f;
    public float dashDistance = 8.0f;

    [Header("Line Release")] 
    public int lengthOfLine = 40;
    public float waitLine = 3.0f;

    [Header("Push thingy")] 
    public float pushMult = 5.24f;

    [Space(10)] 
    public int shootAtPlayerAmount = 10;
    public float shootBulletWait = 0.1f;
    
    private void Start()
    {
        boxATTACklock = false;
        player = GameObject.Find("pOBJ");
        
        switch (typeOf)
        {
            case 1:
                StartCoroutine(mainLoop());
                break;
            case 2:
                StartCoroutine(fuck_unity());
                break;
            case 3:
                sight = 8.0f;
                StartCoroutine(stalker());
                break;
            case 4:
                sight = 8.0f;
                StartCoroutine(stalker());
                break;
            case 5:
                StartCoroutine(splitAttack());
                break;
            case 6:
                StartCoroutine(boxPerson());
                break;
            case 7:
                sight = 8.0f;
                StartCoroutine(stalker());
                StartCoroutine(dasher());
                break;
            case 8:
                sight = 20.0f;
                StartCoroutine(wallGenerator());
                break;
            case 9:
                sight = 8.0f;
                StartCoroutine(stalker());
                break;
            case 99:
                sight = 99;
                StartCoroutine(stalker());
                StartCoroutine(UNIT22());
                StartCoroutine(tellLines());
                break;
        }
    }

    public void pushPlayer(move movePlayer)
    {
        MelonMomentumUnity melonMomentumUnity = GetComponent<MelonMomentumUnity>();
        Vector2 currentVelocity = melonMomentumUnity.actualMomentum;
        currentVelocity *= pushMult;
        movePlayer.actualMomentum += currentVelocity;
    }

    IEnumerator wallGenerator()
    {
        while (true)
        {
            yield return new WaitUntil(inSight);
            float target = 0.0f;
            Vector2 targetDirections = new Vector2(0.0f, 1.0f);
            if (transform.rotation.z == 0.0f)
            {
                target = 90.0f;
                targetDirections = new Vector2(1.0f, 0.0f);
            }

            for (int count = 0; count < lengthOfLine; count++)
            {
                Vector2[] targets = new[] { targetDirections, targetDirections * -1 };
                foreach (var VARIABLE in targets)
                {
                    GameObject bulletInstance = Instantiate(bullet, transform.position, Quaternion.identity);
                    bulletInstance.GetComponent<bullet>().direction = VARIABLE;
                    bulletInstance.GetComponent<bullet>().playerTargeted = false;
                    bulletInstance.GetComponent<bullet>().killTimer = 6;
                    yield return new WaitForSeconds(0.1f);
                }
            }
            
            float tolerance = 0.01f;
            while (Mathf.Abs(transform.rotation.eulerAngles.z - target) > tolerance)
            {
                if (target == 90.0f)
                {
                    transform.rotation = Quaternion.Euler(0.0f, 0.0f, transform.rotation.eulerAngles.z + 5.0f);
                }
                else if (target == 0.0f)
                {
                    transform.rotation = Quaternion.Euler(0.0f, 0.0f, transform.rotation.eulerAngles.z - 5.0f);
                }
                yield return new WaitForFixedUpdate();
            }
            transform.rotation = Quaternion.Euler(0.0f, 0.0f, target);
            yield return new WaitForSeconds(1.0f);
        }
    }

    IEnumerator dasher()
    {
        while (true)
        {
            yield return new WaitUntil(inSight);
            yield return new WaitForSeconds(dashCharge);
            if (inSight())
            {
                directionLock = true;
                var oldSpeed = speedRatio;
                GetComponent<MelonMomentumUnity>().actualMomentum *= dashDistance;
                
                var AFTERIMAGE = transform.GetChild(0);
                AFTERIMAGE.GetComponent<Text>().enabled = true;
                var display = GameObject.Find("DISPLAY_CANVAS").transform;
                AFTERIMAGE.parent = display;
                AFTERIMAGE.transform.position = transform.position;
                List<GameObject> allAfterImages = new List<GameObject>();
                for (int x = 0; x < 25; x++)
                {
                    yield return new WaitForFixedUpdate();
                    var currentOBJ = Instantiate(AFTERIMAGE, transform.position, Quaternion.identity);
                    currentOBJ.GetComponent<Text>().enabled = true;
                    currentOBJ.parent = display;
                    allAfterImages.Add(currentOBJ.gameObject);
                    if (allAfterImages.Count > 5)
                    {
                        AFTERIMAGE.GetComponent<Text>().enabled = false;
                        Destroy(allAfterImages[0].gameObject);
                        allAfterImages.RemoveAt(0);
                    }
                }

                foreach (var VARIABLE in allAfterImages)
                {
                    Destroy(VARIABLE.gameObject);
                    yield return new WaitForFixedUpdate();
                }
                speedRatio = 0.0f;
                yield return new WaitForSeconds(1.0f);
                AFTERIMAGE.GetComponent<Text>().enabled = false;
                AFTERIMAGE.parent = this.transform;
                speedRatio = oldSpeed;
                directionLock = false;
            }
        }
    }

    IEnumerator boxPerson()
    {
        while (true)
        {
            yield return new WaitUntil(inSight);
            yield return new WaitForSeconds(2.0f);
            if (inSight() && !boxATTACklock)
            {
                boxATTACklock = true;
                
                var gb = Instantiate(boxOBJ, player.transform.position, Quaternion.identity);
                gb.transform.SetParent(GameObject.Find("DISPLAY_CANVAS").transform);

                var offset = Random.Range(0, 360);
                
                for (int i = 0; i < numberOfBullets/2; i++)
                {
                    float angle = i * (180.0f / numberOfBullets) + offset;
                    Vector3 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad),
                        Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;
                    GameObject bulletInstance = Instantiate(bullet, gb.transform.position 
                                                                    + (direction * circleRADIUS), Quaternion.identity);
                }
                
                yield return new WaitForSeconds(5.0f);
                
                boxATTACklock = false;
                Destroy(gb);
            }
        }
    }

    IEnumerator tellLines()
    {
        string[] allText = unit22Lines.text.Split("\n");
        int onLine = 0;
        yield return new WaitForSeconds(5.0f);
        while (onLine < allText.Length)
        {
            StartCoroutine(STC.bigTextGlitch(0.0f, 2.0f, allText[onLine]));
            if(onLine < allText.Length/2)
            {
                yield return new WaitForSeconds(7.0f);
            }
            else
            {
                yield return new WaitForSeconds(3.0f);
            }
            onLine++;
        }

        quitAI = true;

        if (!move.lockMove)
        { 
            move mv = player.GetComponent<move>();
            mv.noDamage = true;
            move.lockMove = true;

            onLine = 0;
            allText = eveLINES.text.Split("\n");
            var textOverlay = GameObject.Find("TEXT_LARGE").GetComponent<Text>();
            var overlay = GameObject.Find("OVERLAY").GetComponent<Image>();
            overlay.color = Color.black;
            overlay.enabled = true;

            dataPASS.activeMusicHandle.GetComponent<musicProgress>().stopNow();
            STC.glitchBegin();
            while (onLine < allText.Length)
            {
                textOverlay.enabled = true;
                string[] currentString = allText[onLine].Split("|");
                switch (currentString[1]) // Please work please work please work please work
                {
                    case "1": // Eveline
                        textOverlay.color = Color.magenta;
                        break;
                    case "22": // UNIT22 (Adam??)
                        textOverlay.color = Color.green;
                        break;
                }

                textOverlay.text = currentString[0];
                
                var x = GameObject.Find("extraAUDIO"); // Only used for this one part
                x.GetComponents<AudioSource>()[0].Play();
                yield return new WaitForSeconds(3.0f);
                textOverlay.enabled = false;
                if (currentString[0] != "[CORE_MNG]: WV_BUILD22 REMOVED FROM SYSTEM")
                {
                    x.GetComponents<AudioSource>()[0].Stop();
                    yield return new WaitForSeconds(1.0f);
                }
                else
                {
                    STC.glitchEnd();
                }

                onLine++;
            }

            try {
                GameObject.Find("extraAUDIO").GetComponents<AudioSource>()[0].Stop();
            } catch (Exception e) { Debug.Log("nothing lmao"); }
            yield return new WaitForSeconds(4.0f);
            SceneManager.LoadScene("Evaline");
        }
    }

    IEnumerator splitAttack()
    {
        //StartCoroutine(stalker());
        while (true)
        {
            if (inSight())
            {
                yield return new WaitForSeconds(2.0f);
                GameObject bCurrent = Instantiate(bullet, transform.position, Quaternion.identity);
                var bulletComponent = bCurrent.GetComponent<bullet>();
                Vector3 pT = player.transform.position;
                bulletComponent.Start();
                bulletComponent.reDirect(new Vector3(pT.x, pT.y - 10.0f, pT.z));
            }
        }
    }
    
    IEnumerator UNIT22()
    {
        int counter_teleport = 0;
        
        GameObject[] gbs = GameObject.FindGameObjectsWithTag("node");
        foreach (var gb in gbs)
        {
            Destroy(gb);
        }

        int lastRollCode = -1;
        
        while (!quitAI)
        {
            yield return new WaitForFixedUpdate();
            
            int CODE = UnityEngine.Random.Range(0, 5);
            while (CODE == lastRollCode)
            {
                CODE = UnityEngine.Random.Range(0, 5);
            }lastRollCode = CODE;
            
            if (counter_teleport >= MAX_TELEPORT_INBETWEEN)
            {
                counter_teleport = 0;
                if(!quitAI) CODE = 3; // Just so it doesn't escape to this
            }
            counter_teleport++;

            switch (CODE)
            {
                case 0:
                {
                    yield return new WaitUntil(inSight);
                    float offSET = 0.0f;
                    for(int x = 0; x<numberOfLOOOOOOOOPS; x++)
                    {
                        for (int i = 0; i < numberOfBullets; i++)
                        {
                            float angle = i * (360.0f / numberOfBullets) + offSET;
                            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;
                            GameObject bulletInstance = Instantiate(bullet, transform.position, Quaternion.identity);
                            bulletInstance.GetComponent<bullet>().direction = direction.normalized;
                            bulletInstance.GetComponent<bullet>().playerTargeted = false;
                            bulletInstance.GetComponent<bullet>().killTimer = 4;
                            yield return new WaitForSeconds(circleWaiter);
                        }
                        offSET += 10;
                    }
                    break;
                }
                case 1:
                {
                    float oldSpeed = speedRatio;
                    speedRatio = oldSpeed * 10;
                    yield return new WaitForSeconds(dashTimer);
                    speedRatio = oldSpeed;
                    break;
                }
                case 2:
                {
                    yield return new WaitUntil(inSight);
                    float offSET = 0.0f;
                    for(int x = 0; x<numberOfLOOOOOOOOPS; x++)
                    {
                        for (int i = 0; i < numberOfBullets*3; i++)
                        {
                            float angle = i * (360.0f / numberOfBullets) + offSET;
                            Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;
                            GameObject bulletInstance = Instantiate(bullet, transform.position, Quaternion.identity);
                            bulletInstance.GetComponent<bullet>().direction = direction.normalized;
                            bulletInstance.GetComponent<bullet>().playerTargeted = false;
                            bulletInstance.GetComponent<bullet>().killTimer = 4;
                        }

                        offSET += 10;
                        yield return new WaitForSeconds(0.1f);
                    }
                    break;
                }
                case 3:
                {
                    int roll = UnityEngine.Random.Range(0, 4);
                    if(roll == 2)
                    {
                        STC.glitchBegin();
                        yield return new WaitForSeconds(0.4f);
                        player.transform.position = new Vector2(0.0f, 0.0f);
                        GameObject.Find("Main Camera").transform.position = new Vector3(0.0f, 0.0f, -10.0f);
                        
                        var xPos = UnityEngine.Random.Range(-5.0f, 5.0f);
                        var yPos = UnityEngine.Random.Range(-5.0f, 5.0f);
                        while (Math.Abs(xPos) <= 3.0f && Math.Abs(yPos) <= 3.0f)
                        {
                            xPos = UnityEngine.Random.Range(-5.0f, 5.0f);
                            yPos = UnityEngine.Random.Range(-5.0f, 5.0f);
                        }
                        
                        this.transform.position = new Vector2(0.0f + xPos, 0.0f + yPos);
                        if (!GameObject.Find("OVERLAY").GetComponent<Image>().enabled)
                        { // if it is just keep the glitch on and let the text handle it
                            STC.glitchEnd();
                        }
                    }
                    break;
                }
                case 4:
                {
                    for (int x = 0; x < shootAtPlayerAmount; x++)
                    {
                        GameObject gb = Instantiate(bullet, transform.position, Quaternion.identity);
                        gb.GetComponent<bullet>().speedRatio = 0.22f;
                        yield return new WaitForSeconds(shootBulletWait);
                    }
                    break;
                }
            }

            yield return new WaitForEndOfFrame();
        }
    }

    IEnumerator stalker(Transform target=null)
    {
        if (target == null)
        {
            target = GameObject.Find("pOBJ").transform;
        }
        
        while (true)
        {
            yield return new WaitForFixedUpdate();
            
            if (inSight() && !boxATTACklock)
            {
                if(!directionLock)
                {
                    var heading = target.position - transform.position;
                    var distance = heading.magnitude;
                    DIRECTION_STALKER = heading / distance;
                    DIRECTION_STALKER = DIRECTION_STALKER.normalized;
                    if (backOff)
                    {
                        DIRECTION_STALKER = -DIRECTION_STALKER;
                    }
                }

                var tp = transform;
                
                MelonMomentumUnity.setSpeed(this.gameObject, DIRECTION_STALKER.x * speedRatio,
                    DIRECTION_STALKER.y * speedRatio);
                MelonMomentumUnity.engineUpdate(this.gameObject);

                if (distanceCheck(0.1f) && !backOff)
                {
                    backOff = true;
                    yield return new WaitForSeconds(0.05f);
                }
            }
            if (!distanceCheck(5.0f) && backOff)
            {
                backOff = false;
                yield return new WaitForSeconds(0.05f);
            }
        }
    }
        
    IEnumerator fuck_unity()
    {
        while (true)
        {
            float wait = UnityEngine.Random.Range(0.0f, 0.5f);
            yield return new WaitForSeconds(1f + wait);
            yield return new WaitUntil(inSight);
            
            for(int x = 0; x<numberOfLOOOOOOOOPS; x++)
            {
                for (int i = 0; i < numberOfBullets; i++)
                {
                    float angle = i * (360.0f / numberOfBullets);
                    Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;
                    GameObject bulletInstance = Instantiate(bullet, transform.position, Quaternion.identity);
                    bulletInstance.GetComponent<bullet>().direction = direction.normalized;
                    bulletInstance.GetComponent<bullet>().playerTargeted = false;
                    yield return new WaitForSeconds(circleWaiter);
                }
            }
        }
    }

    IEnumerator mainLoop()
    {
        while (true)
        {
            float wait = UnityEngine.Random.Range(0.0f, 0.3f);
            yield return new WaitForSeconds(0.7f + wait);
            yield return new WaitUntil(inSight);
            Instantiate(bullet, transform.position, Quaternion.identity);
        }
    }

    private bool inSight()
    {
        return Mathf.Abs(transform.position.x - player.transform.position.x) <= sight &&
               Mathf.Abs(transform.position.y - player.transform.position.y) <= sight;
    }
    
    private bool distanceCheck(float check)
    {
        return Mathf.Abs(transform.position.x - player.transform.position.x) <= check &&
               Mathf.Abs(transform.position.y - player.transform.position.y) <= check;
    }
}
