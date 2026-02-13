using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class bullet : MonoBehaviour
{
    public static List<GameObject> bullets;
    public static int bulletLimit = 400;
    
    public Vector2 direction = new Vector2(0.0f, 0.0f);
    public float killTimer = 2.0f;
    public float speedRatio = 0.15f;
    public bool playerTargeted = true;

    public bool lockKill = false;

    private bullet(bool TP)
    {
        playerTargeted = TP;
    }

    IEnumerator kill()
    {
        yield return new WaitForSeconds(killTimer);
        
        if(!lockKill)
        {
            StartCoroutine(killFunction());
        }
    }

    public IEnumerator killFunction()
    {
        lockKill = true;
        this.GetComponentInChildren<ParticleSystem>().Play();
        this.GetComponent<Text>().enabled = false;
        this.GetComponent<BoxCollider2D>().enabled = false; //so it won't hit after explosion
        yield return new WaitForSeconds(3.0f); //Particle kill
        try
        {
            Destroy(gameObject);
        }
        catch (MissingReferenceException)
        {
            //ignored
        }
    }

    public void reDirect(Vector3 targetPosition)
    {
        var heading = targetPosition - transform.position;
        var distance = heading.magnitude;
        direction = heading / distance;
        direction = direction.normalized;
    }

    public void Start()
    {
        bullets ??= new List<GameObject>();
        
        bullets.Add(this.gameObject);
        if (bullets.Count > bulletLimit)
        {
            Destroy(bullets[0]);
            bullets.RemoveAt(0);
        }
        
        transform.SetParent(GameObject.Find("DISPLAY_CANVAS").transform);
        if(playerTargeted)
        {
            var heading = GameObject.Find("pOBJ").transform.position - transform.position;
            var distance = heading.magnitude;
            direction = heading / distance;
            direction = direction.normalized;
        }
        
        StartCoroutine(kill());
    }
    
    private void FixedUpdate()
    {
        var tp = transform;
        tp.position = new Vector2(direction.x*speedRatio + tp.position.x, direction.y*speedRatio + tp.position.y);
    }
}
