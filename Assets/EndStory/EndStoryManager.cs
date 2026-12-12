
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class EndStoryManager : MonoBehaviour
{
    public TMP_Text rightPageText;
    public Image pageIllustration;
    public Sprite[] pageImages;
    public GameObject continueIcon;

    public CanvasGroup pageContentGroup;
    public CanvasGroup illustrationGroup;
    public Material softEdgeMaterial;

    [TextArea(3, 12)]
    public string[] storyPages;

    [Header("Typing Settings")]
    public float typingSpeed = 0.04f;

    [Header("Book Animation Settings")]
    public Image pageAnimationImage;
    public Sprite[] flipPageFrames;
    public Sprite[] closeBookFrames;
    public float animationFPS = 12f;
    public Image journalPageImage;

    [Header("Ending Intro Settings")]
    public RectTransform imageViewport;
    public float shrinkDuration = 2f;

    [Header("First Page Font Settings")]
    public TMP_FontAsset firstPageFont;
    public float firstPageFontSize = 40f;

    private TMP_FontAsset originalFont;
    private float originalFontSize;
    private TextAlignmentOptions originalAlignment;

    public event Action Finished;

    private int currentPage = 0;
    private int currentSentence = 0;

    private string[] sentences;
    private int[] sentenceEndCharacters;

    private Coroutine typingCoroutine;

    private bool isTyping = false;
    private bool isTransitioning = false;
    private bool storyFinished = false;

    private Vector2 originalViewportSize;
    private Vector3 originalViewportPosition;

    public MusicMuffler cutsceneMuffle;

    void Start()
    {
        if (AudioController.Instance != null)
        {
            AudioController.Instance.Play(SoundCategory.Music, 1);
        }

        if (rightPageText == null ||
            pageContentGroup == null ||
            illustrationGroup == null ||
            storyPages == null ||
            storyPages.Length == 0 ||
            imageViewport == null ||
            pageIllustration == null)
        {
            return;
        }

        originalViewportSize = imageViewport.rect.size;
        originalViewportPosition = imageViewport.localPosition;

        pageContentGroup.alpha = 0;
        illustrationGroup.alpha = 1;

        if (journalPageImage != null)
        {
            journalPageImage.enabled = false;
        }

        if (pageAnimationImage != null)
        {
            pageAnimationImage.enabled = false;
            pageAnimationImage.gameObject.SetActive(false);
        }

        originalFont = rightPageText.font;
        originalFontSize = rightPageText.fontSize;
        originalAlignment = rightPageText.alignment;

        SetupPage();

        StartCoroutine(ShowFirstPage());
    }

    void Update()
    {
        if (storyFinished ||
            isTransitioning ||
            !Input.GetKeyDown(KeyCode.E))
        {
            return;
        }

        if (isTyping)
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }

            rightPageText.maxVisibleCharacters =
                sentenceEndCharacters[currentSentence];

            isTyping = false;
            typingCoroutine = null;
        }
        else
        {
            currentSentence++;

            if (currentSentence < sentences.Length)
            {
                typingCoroutine =
                    StartCoroutine(TypeCurrentSentence());
            }
            else
            {
                StartCoroutine(NextPageTransition());
            }
        }
    }

    void SetupPage()
    {
        if (currentPage >= storyPages.Length)
        {
            return;
        }

        sentences = storyPages[currentPage].Split(
            new char[] { '\n' },
            StringSplitOptions.RemoveEmptyEntries
        );
        currentSentence = 0;
        sentenceEndCharacters = new int[sentences.Length];

        rightPageText.text =
            string.Join("\n\n", sentences);

        rightPageText.maxVisibleCharacters = 0;
        if (currentPage == 0)
        {
            if (firstPageFont != null)
                rightPageText.font = firstPageFont;
            rightPageText.fontSize = firstPageFontSize;
            rightPageText.alignment = TextAlignmentOptions.Center;
        }
        else
        {
            rightPageText.font = originalFont;
            rightPageText.fontSize = originalFontSize;
            rightPageText.alignment = originalAlignment;
        }

        if (pageIllustration != null)
        {
            Sprite currentSprite = null;

            if (pageImages != null &&
                currentPage < pageImages.Length)
            {
                currentSprite = pageImages[currentPage];
            }

            pageIllustration.sprite = currentSprite;
            pageIllustration.enabled = currentSprite != null;

            if (currentPage == 0)
            {
                pageIllustration.material = null;
            }
            else
            {
                pageIllustration.material = softEdgeMaterial;
            }
        }

        int characterCount = 0;

        for (int i = 0; i < sentences.Length; i++)
        {
            characterCount += sentences[i].Trim().Length;
            sentenceEndCharacters[i] = characterCount;

            if (i < sentences.Length - 1)
            {
                characterCount += 2;
            }
        }
    }

    IEnumerator ShowFirstPage()
    {
        pageContentGroup.alpha = 0;
        illustrationGroup.alpha = 1;

        if (journalPageImage != null)
        {
            journalPageImage.enabled = false;
        }

        if (pageIllustration != null &&
            pageImages != null &&
            pageImages.Length > 0)
        {
            pageIllustration.sprite = pageImages[0];
            pageIllustration.material = null;
            pageIllustration.enabled = true;
        }

        yield return StartCoroutine(PlayEndingIntro());

        if (journalPageImage != null)
        {
            journalPageImage.enabled = true;
        }
        continueIcon.SetActive(true);
        pageContentGroup.alpha = 1;
        illustrationGroup.alpha = 1;

        if (sentences.Length > 0)
        {
            typingCoroutine =
                StartCoroutine(TypeCurrentSentence());
        }
    }

    IEnumerator PlayEndingIntro()
    {
        RectTransform parentRect =
            imageViewport.parent as RectTransform;

        if (parentRect == null)
        {
            yield break;
        }

        Vector2 fullScreenSize = parentRect.rect.size;

        imageViewport.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            fullScreenSize.x
        );

        imageViewport.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            fullScreenSize.y
        );

        imageViewport.localPosition = Vector3.zero;

        float elapsed = 0f;

        while (elapsed < shrinkDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f,
                1f,
                Mathf.Clamp01(elapsed / shrinkDuration)
            );

            Vector2 currentSize = Vector2.Lerp(
                fullScreenSize,
                originalViewportSize,
                t
            );

            Vector3 currentPosition = Vector3.Lerp(
                Vector3.zero,
                originalViewportPosition,
                t
            );

            imageViewport.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                currentSize.x
            );

            imageViewport.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical,
                currentSize.y
            );

            imageViewport.localPosition = currentPosition;

            yield return null;
        }

        imageViewport.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            originalViewportSize.x
        );

        imageViewport.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            originalViewportSize.y
        );

        imageViewport.localPosition =
            originalViewportPosition;
    }

    IEnumerator PlayFrameAnimation(Sprite[] frames)
    {
        if (pageAnimationImage == null ||
            frames == null ||
            frames.Length == 0)
        {
            yield break;
        }

        pageAnimationImage.gameObject.SetActive(true);
        pageAnimationImage.enabled = true;

        float frameDuration =
            1f / Mathf.Max(animationFPS, 0.01f);

        for (int i = 0; i < frames.Length; i++)
        {
            if (frames[i] == null)
            {
                continue;
            }

            pageAnimationImage.sprite = frames[i];

            yield return new WaitForSeconds(frameDuration);
        }

        pageAnimationImage.enabled = false;
        pageAnimationImage.gameObject.SetActive(false);
    }

    IEnumerator NextPageTransition()
    {
        isTransitioning = true;
        continueIcon.SetActive(false);
        pageContentGroup.alpha = 0;
        illustrationGroup.alpha = 0;

        if (pageIllustration != null)
        {
            pageIllustration.enabled = false;
        }

        if (currentPage == storyPages.Length - 1)
        {
            if (imageViewport != null)
            {
                imageViewport.gameObject.SetActive(false);
            }

            if (journalPageImage != null)
            {
                journalPageImage.enabled = false;
            }

            yield return StartCoroutine(
                PlayFrameAnimation(closeBookFrames)
            );

            FinishStory();
            yield break;
        }

        if (journalPageImage != null)
        {
            journalPageImage.enabled = false;
        }
        yield return StartCoroutine(
            PlayFrameAnimation(flipPageFrames)
        );

        currentPage++;

        SetupPage();

        if (journalPageImage != null)
        {
            journalPageImage.enabled = true;
        }
        continueIcon.SetActive(true);
        if (pageIllustration != null)
        {
            pageIllustration.enabled =
                pageIllustration.sprite != null;
        }

        pageContentGroup.alpha = 1;
        illustrationGroup.alpha = 1;

        if (sentences.Length > 0)
        {
            typingCoroutine =
                StartCoroutine(TypeCurrentSentence());
        }

        isTransitioning = false;
    }

    void FinishStory()
    {
        if (storyFinished)
        {
            return;
        }

        storyFinished = true;

        if (cutsceneMuffle != null)
        {
            cutsceneMuffle.SetFilter(true, 20);
        }

        Finished?.Invoke();

        SceneManager.LoadScene("Credits");
    }

    IEnumerator TypeCurrentSentence()
    {
        if (sentences == null ||
            currentSentence >= sentences.Length)
        {
            yield break;
        }

        isTyping = true;

        int startCharacter = currentSentence == 0
            ? 0
            : sentenceEndCharacters[currentSentence - 1] + 2;

        int endCharacter =
            sentenceEndCharacters[currentSentence];

        for (int i = startCharacter; i < endCharacter; i++)
        {
            rightPageText.maxVisibleCharacters = i + 1;

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }
}