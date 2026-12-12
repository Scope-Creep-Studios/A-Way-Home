using UnityEngine;

public class MusicBox : MonoBehaviour
{

    public int index;
    void Start()
    {
        AudioController.Instance.Stop(SoundCategory.Music);
    }
    void Update()
    {
        AudioController.Instance.Play(SoundCategory.Music,index);
    }

}