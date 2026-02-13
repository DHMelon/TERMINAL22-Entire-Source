using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class INTRO : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(holdVideo());
    } 

    IEnumerator holdVideo()
    {
        yield return new WaitForSeconds(3.0f);
        GetComponent<VideoPlayer>().Play();
        yield return new WaitUntil(() => GetComponent<VideoPlayer>().isPlaying);
        yield return new WaitUntil(() => !GetComponent<VideoPlayer>().isPlaying);
        Destroy(this.GetComponent<VideoPlayer>());
        yield return new WaitForSeconds(3.0f);
        string filePath = Path.Combine(Application.persistentDataPath, "data.json");
        string path = Path.Combine(Application.persistentDataPath, "savedPasswords.json");
        File.Delete(filePath);
        File.Delete(path);
        SceneManager.LoadScene("mainGame");
    }
}
