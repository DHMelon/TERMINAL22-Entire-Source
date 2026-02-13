using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class keyGenerate : MonoBehaviour
{
    private GameObject key;
    
    public float minX = -200;
    public float maxX = 200;
    public float width = 300.0f;

    void Start()
    {
        key = transform.GetChild(0).gameObject;
        key.GetComponent<RectTransform>().localPosition = new Vector2(0.0f, Random.Range(minX, maxX));
        key.GetComponent<RectTransform>().sizeDelta = new Vector2(key.GetComponent<RectTransform>().sizeDelta.x, width);
    }
}
