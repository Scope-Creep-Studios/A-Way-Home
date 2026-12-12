using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class CheckpointJuice : MonoBehaviour
{
    [Header("Floating Animation")]
    [SerializeField] private Transform visual;
    [SerializeField] private float floatHeight = 0.15f;
    [SerializeField] private float floatSpeed = 1.5f;
    [SerializeField] private float swayAmount = 0.05f;

    [Header("Checkpoint Detection")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite unlitSprite;
    [SerializeField] private Sprite litSprite;

    [Header("Activation Effects")]
    [SerializeField] private ParticleSystem lightWave;
    [SerializeField] private ParticleSystem sparkleBurst;

    private Vector3 startPosition;
    private bool wasLit;

    private void Start()
    {
        if (visual == null)
            visual = transform;

        startPosition = visual.localPosition;

        if (spriteRenderer != null && litSprite != null)
            wasLit = spriteRenderer.sprite == litSprite;
    }

    private void Update()
    {
        FloatingEffect();
        CheckActivation();
    }

    private void FloatingEffect()
    {
        float y = Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        float x = Mathf.Sin(Time.time * floatSpeed * 0.7f) * swayAmount;

        visual.localPosition = startPosition + new Vector3(x, y, 0);
    }

    private void CheckActivation()
    {
        if (spriteRenderer == null || litSprite == null)
            return;

        bool isLit = spriteRenderer.sprite == litSprite;

        if (isLit && !wasLit)
        {
            PlayActivationEffect();
        }

        wasLit = isLit;
    }

    private void PlayActivationEffect()
    {
        if (lightWave != null)
            lightWave.Play();

        if (sparkleBurst != null)
            sparkleBurst.Play();
    }
}