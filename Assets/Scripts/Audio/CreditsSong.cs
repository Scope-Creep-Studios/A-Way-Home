using UnityEngine;

public class CreditsSong : MonoBehaviour
{

    public int index;
    void Update()
    {
        AudioController.Instance.Play(SoundCategory.Music,index);
    }

}