using System.Collections;
using System.Collections.Generic;
using FMOD.Studio;
using UnityEngine;

public class musicProgress : MonoBehaviour
{
    public bool startOnStart = true;
    private int _stepOn;
    public int startOnDebug = 0;
    public float oldVolume;
    public float knobRate = 0.01f;

    public static Dictionary<string, int> musicProgressSave = new Dictionary<string, int>();
    
    public int stepOn
    {
        get {return _stepOn;}
        set {
            _stepOn = value;
            if (onChange != null)
                onChange(_stepOn);
        }
    }
    
    public delegate void OnVariableChangeDelegate(int newVal);
    public event OnVariableChangeDelegate onChange;
    
    public FMODUnity.EventReference targetMusic;
    public FMOD.Studio.EventInstance musicEv;

    public int displaySTEP = 0;

    bool checkValidity()
    {
        return gameObject.transform.parent.parent != null;
    }
    
    void Start()
    {
        onChange -= doOnChange;
        onChange += doOnChange;
        if(startOnStart)
        {
            musicEv = FMODUnity.RuntimeManager.CreateInstance(targetMusic);
            startMusic();
        }
    }

    void doOnChange(int newValue)
    {
        displaySTEP = newValue;
        runAudioCommand();
    }

    public void setMusicProperty()
    {
        musicEv = FMODUnity.RuntimeManager.CreateInstance(targetMusic);
    }

    public void stopMusic()
    {
        musicEv.stop(STOP_MODE.ALLOWFADEOUT);
    }

    public void stopNow()
    {
        musicEv.stop(STOP_MODE.IMMEDIATE);
    }

    public void startMusic()
    {
        musicEv.start();
    }

    public void frameMute()
    {
        float vol = 0.0f;
        musicEv.getVolume(out vol);
        oldVolume = (float)vol;
        musicEv.setVolume(0.0f);
    }

    public void unmuteFrame()
    {
        musicEv.setVolume(oldVolume);
    }

    public void musicMute(float muteTo = 0.0f)
    {
        IEnumerator mute()
        {
            float vol = 0.0f;
            musicEv.getVolume(out vol);
            oldVolume = (float)vol;
            while (vol > muteTo)
            {
                if(vol - knobRate > muteTo)
                {
                    musicEv.setVolume(vol - knobRate);
                    vol -= knobRate;
                    yield return new WaitForFixedUpdate();
                }
                else
                {
                    break;
                }
            }
            musicEv.setVolume(muteTo);
        }
        
        StartCoroutine(mute());
    }
    
    public void musicComeBack()
    {
        IEnumerator unmute()
        {
            float vol = 0.0f;
            musicEv.start();
            while (vol + knobRate < oldVolume)
            {
                musicEv.setVolume(vol + knobRate);
                vol += knobRate;
                yield return new WaitForFixedUpdate();
            }
            musicEv.setVolume(oldVolume);
        }

        StartCoroutine(unmute());
    }

    private void runAudioCommand()
    {
        musicEv.setParameterByName("position", stepOn);
        musicEv.getParameterByName("position", out float f);
        Debug.Log(f);
    }
}
