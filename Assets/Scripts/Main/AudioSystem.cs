using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using System;
using UnityEngine.Timeline;
using DG.Tweening;
using FMODUnity;
using FMOD.Studio;
using Unity.VisualScripting;
public class AudioSystem : MonoBehaviour
{
    public static AudioSystem Instance;

    readonly List<EventInstance> instances = new List<EventInstance>();
    readonly List<StudioEventEmitter> eventEmitters = new List<StudioEventEmitter>();

    EventInstance ambienceEventInstance;
    EventInstance musicEventInstance;

    [Header("SFX Events")]
    public EventReference sfxCorrect, sfxWrong;
    public EventReference sfxHurt, sfxLevelUp, sfxGameOver;
    public EventReference sfxThreatOpen, sfxThreatClose;
    public EventReference sfxRankUp, sfxArrowCorrect, sfxSpamPress;

    [Header("Music")]
    public EventReference sfxMusic;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (!sfxMusic.IsNull) InitializeMusic(sfxMusic);
        else Debug.LogWarning("AudioSystem: no music event assigned", this);
    }

    void OnDestroy()
    {
        if (Instance == this) CleanUp();
    }

    public void PlayOnce(EventReference reference, Vector3 pos) => RuntimeManager.PlayOneShot(reference, pos);

    void UI(EventReference r, [System.Runtime.CompilerServices.CallerMemberName] string who = "")
    {
        if (r.IsNull)
        {
            Debug.LogWarning("AudioSystem: no event assigned for " + who, this);
            return;
        }
        PlayOnce(r, Vector3.zero);
    }

    public void PlayCorrect()      => UI(sfxCorrect);
    public void PlayWrong()        => UI(sfxWrong);
    public void PlayHurt()         => UI(sfxHurt);
    public void PlayLevelUp()      => UI(sfxLevelUp);
    public void PlayGameOver()     => UI(sfxGameOver);
    public void PlayThreatOpen()   => UI(sfxThreatOpen);
    public void PlayThreatClose()  => UI(sfxThreatClose);
    public void PlayRankUp()       => UI(sfxRankUp);
    public void PlayArrowCorrect() => UI(sfxArrowCorrect);
    public void PlaySpamPress()    => UI(sfxSpamPress);

    public EventInstance CreateInstance(EventReference reference)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(reference);
        instances.Add(eventInstance);
        return eventInstance;
    }

    public StudioEventEmitter InitializeEventEmitter(EventReference eventReference, GameObject emitterGameObject)
    {
        StudioEventEmitter emitter = emitterGameObject.GetComponent<StudioEventEmitter>();
        eventEmitters.Add(emitter);
        emitter.EventReference = eventReference;
        return emitter;
    }

    void InitializeAmbience(EventReference ambienceEventReference)
    {
        ambienceEventInstance = CreateInstance(ambienceEventReference);
        ambienceEventInstance.start();
    }

    void InitializeMusic(EventReference musicEventReference)
    {
        musicEventInstance = CreateInstance(musicEventReference);
        musicEventInstance.start();
    }

    public void SetAmbienceParameter(string parameterName, float parameterValue) => ambienceEventInstance.setParameterByName(parameterName, parameterValue);
    public void SetMusicArea(Track area) => musicEventInstance.setParameterByName("Track", (float)area);

    void CleanUp()
    {
        foreach (var item in instances)
        {
            item.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            item.release();
        }
        instances.Clear();
    }
}

public enum Track
{
    MainTrack = 0
}