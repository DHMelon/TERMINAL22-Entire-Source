using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class dreamPlay : MonoBehaviour
{
    public VideoPlayer vp;

    IEnumerator videoHold()
    {
        yield return new WaitUntil(() => !vp.isPlaying);
        steamFuncs.giveACHV("MEMORY");
        textCommands.switchMusic("mainMusic");
        dataPASS.activeMusicHandle.GetComponent<musicProgress>().musicComeBack();
        dataPASS.midGameDream = false;
        StartCoroutine(STC.brokeIn("mainGame"));
    }
    
    void Start()
    {
        StartCoroutine(videoHold());
    }
}