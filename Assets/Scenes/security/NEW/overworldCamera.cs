using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class overworldCamera : MonoBehaviour
{
    public float cameraSpeed = 5f; 
    private GameObject player;
    public float[] correctDistance = {0,0};

    private Vector2 shakeExtraForPositions;
    public int shakeAmount = 6;
    public float shakePeriod = 0.05f;

    public float explosionRange = 0.5f;

    public bool lockCamera = false;
    public Vector3 customTarget = new Vector3();

    private IEnumerator shakeEffect()
    {
        for(int x = 0; x < shakeAmount; x++)
        {
            shakeExtraForPositions = new Vector2(Random.Range(-explosionRange, explosionRange), Random.Range(-explosionRange, explosionRange));
            yield return new WaitForSeconds(shakePeriod);
        }
        shakeExtraForPositions = new Vector2(0, 0);
    }

    public void shakeCamera()
    {
        StartCoroutine(shakeEffect());
    }

    private void Start()
    {
        shakeExtraForPositions = new Vector2(0, 0);
        player = GameObject.Find("pOBJ");
    }

    private void FixedUpdate()
    {
        if(!lockCamera)
        {
            Vector2 targetPos = new Vector2(player.transform.position.x + correctDistance[0], player.transform.position.y + correctDistance[1]);
            Vector2 smoothPos = Vector2.Lerp(transform.position, targetPos, cameraSpeed * Time.deltaTime);
            transform.position = new Vector3(smoothPos.x + shakeExtraForPositions.x, smoothPos.y + shakeExtraForPositions.y, transform.position.z); 
        }
        else
        {
            Vector2 targetPos = new Vector2(customTarget.x, customTarget.y);
            Vector2 smoothPos = Vector2.Lerp(transform.position, targetPos, cameraSpeed * Time.deltaTime);
            transform.position = new Vector3(smoothPos.x + shakeExtraForPositions.x, smoothPos.y + shakeExtraForPositions.y, transform.position.z);
        }
    }
}
