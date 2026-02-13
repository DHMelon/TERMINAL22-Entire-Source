using FMOD.Studio;
using UnityEngine;

public class simplePlay : MonoBehaviour
{
    public FMODUnity.EventReference targetMusic;
    public FMOD.Studio.EventInstance musicEv;
    void Start()
    {
        musicEv = FMODUnity.RuntimeManager.CreateInstance(targetMusic);
        musicEv.start();
        musicEv.release();
    }

    public void setMusicAgain()
    {
        musicEv = FMODUnity.RuntimeManager.CreateInstance(targetMusic);
    }

    public void stopMusic()
    {
        musicEv.stop(STOP_MODE.ALLOWFADEOUT);
    }
}
