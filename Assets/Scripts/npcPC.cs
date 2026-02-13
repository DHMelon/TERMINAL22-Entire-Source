using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using Random = System.Random;

public class npcPC : MonoBehaviour
{
    public string ownerName;
    public int securityLVL = 1;

    public bool power = true;

    public string password = "pA*3k43-1kjN"; // No password;
    public bool passwordExposed = false;

    public Color color;

    private static readonly Random random = new Random();

    [Space(10)] [Header("FILES")] 
    public List<TextAsset> textFiles = new List<TextAsset>();
    public List<string> textPasswords = new List<string>();
    
    [Space(10)]
    public List<VideoClip> videoFiles = new List<VideoClip>();
    public List<string> videoPasswords = new List<string>();

    [Space(10)]
    public List<AudioClip> audioFiles = new List<AudioClip>();
    public List<string> audioPasswords = new List<string>();

    [Space(10)] 
    public string parallelNetwork = "";

    [HideInInspector] public string ip;

    private void Start()
    {
        ip = $"{random.Next(256)}.{random.Next(256)}.{random.Next(256)}.{random.Next(256)}";
        //securityLVL = random.Next(5);
    }
}
