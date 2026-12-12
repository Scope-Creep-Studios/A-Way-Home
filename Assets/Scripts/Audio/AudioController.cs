
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioController : MonoBehaviour
{
        private static AudioController _instance;
    public static AudioController Instance {get{return _instance;}}
    private AudioSource audioSource;

    [SerializeField] private SoundGroup[] soundGroups;
    private Dictionary<SoundCategory, SoundGroup> groups =new();

    public MusicMuffler musicMuffler;
    private void Awake()
    {
        _instance=this;
        DontDestroyOnLoad(gameObject);
        foreach(SoundGroup group in soundGroups)
        {
            groups.Add(group.Category,group);
        }  

    }
    void OnDestroy()
    {
        audioSource.Stop();
    }
    void Update()
    {
        audioSource = GetComponent<AudioSource>();
    }
    public bool Play(SoundCategory category,int index)
        {
         return groups[category].TryPlay(index);
        }
        public bool PlayRandom(SoundCategory category)
        {
         return groups[category].TryPlayRandom();
        }
        public void ForcePlay(SoundCategory category, int index)
        {
         groups[category].FPlay(index);
        }
        public void ForcePlayRandom(SoundCategory category)
        {
         groups[category].FPlayRandom();
        }
        public void Stop(SoundCategory category)
        {
         groups[category].FStop();
        }
        public void StopAfter(SoundCategory category, float delay)
        {
         groups[category].InvokeStop(delay);
        }
        public void Mute(SoundCategory category)
        {
        groups[category].MuteSelf();
        }
        public void Unmute(SoundCategory category)
        {
        groups[category].UnmuteSelf();
        }
        public void muffle(bool on, float closedFreq)
        {
            musicMuffler.SetFilter(on,closedFreq);
        }
    }

