using System.Collections.Generic;
using UnityEngine;

public class MainMenuAnimator : AnimatedEntity
{
    [Header("Cycles")]
    public List<Sprite> AirborneCycle;
    public float AirborneFps = 8f;


    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {

        SetCycle(AirborneCycle, AirborneFps); 
        AnimationUpdate();
    }
}
