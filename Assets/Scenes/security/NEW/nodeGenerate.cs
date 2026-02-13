using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class nodeMAIN
{
    public bool activationStatus = false;
    public GameObject nodeOBJ = null;

    public nodeMAIN(GameObject obj)
    {
        nodeOBJ = obj;
        activationStatus = false;
    }

    IEnumerator glitch()
    {
        STC.glitchBegin();
        yield return new WaitForSeconds(0.2f);
        STC.glitchEnd();
    }

    public void ACTIVATE()
    {
        if(!activationStatus)
        {
            MonoBehaviour instance = nodeOBJ.GetComponent<Text>(); 
            if(nodeGenerate.remainingNodes > 1)
                instance.StartCoroutine(glitch()); // I hate myself for going into so much effort for this. 
            
            activationStatus = true;
            nodeOBJ.GetComponent<Text>().color = new Color(0.8980392f, 0.3254902f, 0.8117647f);
            nodeGenerate.remainingNodes--;
            gameMNG.REPORT("Accessed new connection NODE. Nodes left: " + nodeGenerate.remainingNodes);
        }
    }
}

public class nodeGenerate : MonoBehaviour
{
    public GameObject NODE_OBJ;
    public static List<nodeMAIN> nodes = new List<nodeMAIN>();
    public static int remainingNodes; //Why in the fuck did I make these static???
    
    public Vector2[] nodeRANGE = new Vector2[2];
    public List<Vector2> nodeHistory;
    public float minNodeDistance = 10.0f;
    
    public List<GameObject> enemyList;
    public GameObject unit22;
    public float DEAD_ZONE = 5.0f;

    public Vector2 beginEnemySpawnZone = new (-28.4f, 28.1f);
    public Vector2 endEnemySpawnZone = new (31.1f, -22.8f);
    public int chunkSize = 30;
    
    public void Awake()
    {
        nodeHistory = new List<Vector2>();
        nodes.Clear();
        remainingNodes = 0;
        
        int security_ = dataPASS.securityLVL;
        int difficulty = dataPASS.difficulty;
        if (difficulty == 0) //Easy mode
        {
            if (security_ > 5)
            {
                security_ = 5;
            } 
            difficulty = 1;
        }
        
        nodeRANGE[0] = beginEnemySpawnZone;
        nodeRANGE[1] = endEnemySpawnZone;

        int nodeGENERATION = security_;
        if (nodeGENERATION > 5) { nodeGENERATION = 5;}
        
        if(!dataPASS.UNIT22battle)
        {
            for (int x = 0; x < nodeGENERATION; x++)
            {
                float xPos = Random.Range(nodeRANGE[0].x, nodeRANGE[1].x);
                float yPos = Random.Range(nodeRANGE[0].y, nodeRANGE[1].y);

                bool isValid = true;
                foreach (var nodePast in nodeHistory)
                {
                    if (Mathf.Abs(nodePast.x - xPos) < minNodeDistance
                        && Mathf.Abs(nodePast.y - yPos) < minNodeDistance
                        && Mathf.Abs(xPos - GameObject.Find("pOBJ").transform.position.x) < DEAD_ZONE &&
                        Mathf.Abs(yPos - GameObject.Find("pOBJ").transform.position.y) < DEAD_ZONE)
                    {
                        x--;
                        isValid = false;
                        break;
                    }
                }

                if (isValid)
                {
                    nodeHistory.Add(new Vector2(xPos, yPos));
                    GameObject gb = Instantiate(NODE_OBJ, new Vector2(xPos, yPos), Quaternion.identity);
                    gb.transform.SetParent(GameObject.Find("DISPLAY_CANVAS").transform, true);
                    nodes.Add(new nodeMAIN(gb));
                    remainingNodes = nodes.Count;
                    
                    //Create node guard
                    /*
                     * Add a random amount of enemies between 1-security level to make it feel more engaged.
                     */
                    int guardAmount = 1; //Anything more than one is way too chaotic
                    if (dataPASS.continueTutorial() == 1) guardAmount = 0;
                    for (int guardOn = 0; guardOn < guardAmount; guardOn++)
                    {
                        int range = 2 + security_;
                        if (range > enemyList.Count) range = enemyList.Count;
                        
                        Vector2 direction = -(new Vector2(xPos, yPos) -
                                              (Vector2)GameObject.Find("pOBJ").transform.position);

                        direction.Normalize();
                        float xDirection = direction.x;
                        float yDirection = direction.y;
                        
                        float xG = Random.Range(3.0f, 5.0f);
                        float yG = Random.Range(3.0f, 5.0f);

                        Vector2 finalDestination = new Vector2(xPos + (xDirection * xG), yPos + (yDirection * yG));
                        
                        nodeHistory.Add(new Vector2(finalDestination.x, finalDestination.y));
                        GameObject gb__ = Instantiate(enemyList[Random.Range(0, range)], 
                            new Vector2(finalDestination.x, finalDestination.y),
                            Quaternion.identity);
                        gb__.transform.SetParent(GameObject.Find("DISPLAY_CANVAS").transform, true);
                    }
                }
            }

            gameMNG.REPORT("Necessary CONNECTION_NODES detected. Nodes left: " + nodeGenerate.remainingNodes);
            
            if (dataPASS.continueTutorial() != 1)
            {
                /*
                beginEnemySpawnZone = new Vector2(beginEnemySpawnZone.x + chunkSize/2.0f, 
                    beginEnemySpawnZone.y - chunkSize/2.0f);
                endEnemySpawnZone = new Vector2(endEnemySpawnZone.x - chunkSize/2.0f, 
                    endEnemySpawnZone.y + chunkSize/2.0f);
                    */

                transform.position = beginEnemySpawnZone;
                var currentPosition = transform.position;
                bool exitLoop = false;
                bool moveToNextLine = false;
                var player = GameObject.Find("pOBJ");
                var pPos = player.transform.position;
                
                while(!exitLoop)
                {
                    if (currentPosition.x >= endEnemySpawnZone.x)
                    {
                        if (currentPosition.y <= endEnemySpawnZone.y)
                        {
                            exitLoop = true;
                            currentPosition = endEnemySpawnZone; //Final generation.
                        }
                        else
                        {
                            currentPosition.x = endEnemySpawnZone.x;
                            moveToNextLine = true;
                        }
                    }
                    transform.position = currentPosition;
                    
                    if(!(pPos.x > currentPosition.x - chunkSize / 2.0f && pPos.x < currentPosition.x + chunkSize / 2.0f
                                                                      && pPos.y > currentPosition.y -
                                                                      chunkSize / 2.0f &&
                                                                      pPos.y < currentPosition.y + chunkSize / 2.0f))
                    {
                        for (int x = 0; x < (security_ + 0)*difficulty; x++) // <<< DIFFICULTY DIFFERENCE HERE
                        {
                            int range = 2 + security_;
                            if (difficulty > 1) range++;
                            if (range > enemyList.Count)
                            {
                                range = enemyList.Count;
                            }

                            float xPos = Random.Range(currentPosition.x - chunkSize / 2.0f,
                                currentPosition.x + chunkSize / 2.0f);
                            float yPos = Random.Range(currentPosition.y - chunkSize / 2.0f,
                                currentPosition.y + chunkSize / 2.0f);

                            bool isValid = true;
                            foreach (var nodePast in nodeHistory)
                            {
                                if (Mathf.Abs(nodePast.x - xPos) < 1.0f
                                    && Mathf.Abs(nodePast.y - yPos) < 1.0f)
                                {
                                    x--;
                                    isValid = false;
                                    break;
                                }
                            }

                            if (isValid)
                            {
                                nodeHistory.Add(new Vector2(xPos, yPos));
                                GameObject gb = Instantiate(enemyList[Random.Range(0, range)], new Vector2(xPos, yPos),
                                    Quaternion.identity);
                                gb.transform.SetParent(GameObject.Find("DISPLAY_CANVAS").transform, true);
                            }
                        }
                    }
                    if(!moveToNextLine)
                    {
                        currentPosition.x += chunkSize;
                    }
                    else
                    {
                        currentPosition.x = beginEnemySpawnZone.x;
                        currentPosition.y -= chunkSize;
                        if (currentPosition.y < endEnemySpawnZone.y)
                        {
                            currentPosition.y = endEnemySpawnZone.y;
                        }
                        moveToNextLine = false;
                    }

                }
            }
        }
        else
        {
            GameObject gb = Instantiate(unit22, new Vector2(0.0f, 10.0f), Quaternion.identity); //Spawn the boss
            GameObject.Find("pOBJ").transform.GetChild(1).GetComponent<Text>().enabled = false;
            gb.transform.SetParent(GameObject.Find("DISPLAY_CANVAS").transform, true);
        }
    }
}
