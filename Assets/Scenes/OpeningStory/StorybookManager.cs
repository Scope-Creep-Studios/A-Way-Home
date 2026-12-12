using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class StorybookManager : MonoBehaviour
{
    public TMP_Text rightPageText;
    public Image pageIllustration;
    public Sprite[] pageImages;
    public CanvasGroup pageContentGroup;
    public Material softEdgeMaterial;
    public GameObject continueIcon;

    [Header("Page Settings")]
    public Image journalPageImage;

    [TextArea(3, 12)]
    public string[] storyPages;

    [Header("Typing Settings")]
    public float typingSpeed = 0.04f;

    [Header("Fade Settings")]
    public float fadeDuration = 0.6f;

    [Header("Book Animation Settings")]
    public Image pageAnimationImage;
    public Sprite[] openBookFrames;
    public Sprite[] flipPageFrames;
    public float animationFPS = 12f;

    [Header("Final Page Image Settings")]
    public RectTransform imageViewport;
    public Canvas storyCanvas;
    public float initialZoom = 2f;
    public float textFadeDuration = 0.5f;
    public float revealDuration = 2f;
    public TMP_FontAsset finalPageFont;
    public float finalPageFontSize = 32f;

    private int currentPage = 0;
    private int currentSentence = 0;

    private string[] sentences;
    private int[] sentenceEndCharacters;

    private Coroutine typingCoroutine;
    private bool isTyping = false;
    private bool isTransitioning = false;
    private bool storyFinished = false;

    private Vector3 originalImageScale;
    private TMP_FontAsset originalFont;
    private float originalFontSize;
    private TextAlignmentOptions originalAlignment;

    public MusicMuffler cutsceneMuffle;

    void Start()
    {
        if (rightPageText == null ||
            pageContentGroup == null ||
            storyPages == null ||
            storyPages.Length == 0)
        {
            return;
        }

        pageContentGroup.alpha = 0;
        if (pageIllustration != null)
        {
            originalImageScale =
                pageIllustration.rectTransform.localScale;
        }

        if (journalPageImage != null)
        {
            journalPageImage.enabled = false;
        }

        if (pageAnimationImage != null)
        {
            pageAnimationImage.gameObject.SetActive(false);
        }
        originalFont = rightPageText.font;
        originalFontSize = rightPageText.fontSize;
        originalAlignment = rightPageText.alignment;

        SetupPage();
        StartCoroutine(ShowFirstPage());
        AudioController.Instance.Stop(SoundCategory.Music);
        
        AudioController.Instance.Play(SoundCategory.Music,0);
    }

    void Update()
    {
        if (storyFinished || isTransitioning ||
            !Input.GetKeyDown(KeyCode.E))
            return;

        if (isTyping)
        {
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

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
            storyFinished = true;

            
            SceneManager.LoadScene("Level1Beta");
            AudioController.Instance.Stop(SoundCategory.Music);
            return;
        }

        sentences = storyPages[currentPage].Split(
            new char[] { '\n' },
            System.StringSplitOptions.RemoveEmptyEntries
        );
        currentSentence = 0;
        sentenceEndCharacters = new int[sentences.Length];

        rightPageText.text =
            string.Join("\n\n", sentences);

        rightPageText.maxVisibleCharacters = 0;

        bool isFinalPage =
            currentPage == storyPages.Length - 1;

        if (isFinalPage)
        {
            if (finalPageFont != null)
                rightPageText.font = finalPageFont;

            rightPageText.fontSize = finalPageFontSize;
            rightPageText.alignment = TextAlignmentOptions.Center;
        }
        else
        {
            rightPageText.font = originalFont;
            rightPageText.fontSize = originalFontSize;
            rightPageText.alignment = originalAlignment;
        }

        if (pageImages != null &&
            currentPage < pageImages.Length &&
            pageIllustration != null)
        {
            pageIllustration.sprite =
                pageImages[currentPage];
        }

        if (pageIllustration != null)
        {
            if (isFinalPage)
            {
                pageIllustration.material = null;

                pageIllustration.rectTransform.localScale =
                    originalImageScale * initialZoom;

                pageIllustration.preserveAspect = true;
            }
            else
            {
                pageIllustration.material = softEdgeMaterial;

                pageIllustration.rectTransform.localScale =
                    originalImageScale;
            }
        }

        int characterCount = 0;

        for (int i = 0; i < sentences.Length; i++)
        {
            characterCount += sentences[i].Trim().Length;
            sentenceEndCharacters[i] = characterCount;

            if (i < sentences.Length - 1)
                characterCount += 2;
        }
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
        AudioController.Instance.Play(SoundCategory.Music,0);

        float frameDuration =
            1f / Mathf.Max(animationFPS, 0.01f);

        foreach (Sprite frame in frames)
        {
            if (frame == null)
                continue;

            pageAnimationImage.sprite = frame;

            yield return new WaitForSeconds(frameDuration);
        }

        pageAnimationImage.enabled = false;
        pageAnimationImage.gameObject.SetActive(false);
    }

    IEnumerator ShowFirstPage()
    {
        pageContentGroup.alpha = 0;

        if (journalPageImage != null)
        {
            journalPageImage.enabled = false;
        }

        yield return StartCoroutine(
            PlayFrameAnimation(openBookFrames)
        );

        if (journalPageImage != null)
        {
            journalPageImage.enabled = true;
        }
        continueIcon.SetActive(true);

        yield return StartCoroutine(Fade(0, 1));

        typingCoroutine =
            StartCoroutine(TypeCurrentSentence());
    }

    IEnumerator NextPageTransition()
    {
        isTransitioning = true;

        continueIcon.SetActive(false);
        if (currentPage == storyPages.Length - 1)
        {
            yield return StartCoroutine(FinalPageTransition());
            yield break;
        }

        pageContentGroup.alpha = 0;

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

        yield return StartCoroutine(Fade(0, 1));

        typingCoroutine =
            StartCoroutine(TypeCurrentSentence());

        isTransitioning = false;
    }

    IEnumerator FinalPageTransition()
    {
        storyFinished = true;

        if (pageIllustration == null ||
            imageViewport == null ||
            storyCanvas == null ||
            pageIllustration.sprite == null)
        {


            AudioController.Instance.Stop(SoundCategory.Music);
            SceneManager.LoadScene("Level1Beta");
            yield break;
        }

        Color originalColor = rightPageText.color;
        float elapsed = 0f;

        while (elapsed < textFadeDuration)
        {
            elapsed += Time.deltaTime;

            Color newColor = originalColor;

            newColor.a = Mathf.Lerp(
                originalColor.a,
                0f,
                Mathf.Clamp01(elapsed / textFadeDuration)
            );

            rightPageText.color = newColor;

            yield return null;
        }

        rightPageText.color = new Color(
            originalColor.r,
            originalColor.g,
            originalColor.b,
            0f
        );

        RectTransform viewport = imageViewport;
        RectTransform imageRect =
            pageIllustration.rectTransform;

        RectTransform parentRect =
            viewport.parent as RectTransform;

        if (parentRect == null)
        {
            if (cutsceneMuffle != null)
            {
                cutsceneMuffle.SetFilter(true, 20);
            }
            
            SceneManager.LoadScene("Level1Beta");
            yield break;
        }

        Vector2 startSize = viewport.rect.size;
        Vector3 startPosition = viewport.localPosition;

        Vector3[] imageCorners = new Vector3[4];

        imageRect.GetWorldCorners(imageCorners);

        Vector2 min = new Vector2(
            float.MaxValue,
            float.MaxValue
        );

        Vector2 max = new Vector2(
            float.MinValue,
            float.MinValue
        );

        for (int i = 0; i < 4; i++)
        {
            Vector3 localCorner =
                parentRect.InverseTransformPoint(
                    imageCorners[i]
                );

            min = Vector2.Min(min, localCorner);
            max = Vector2.Max(max, localCorner);
        }

        Vector2 targetSize = max - min;

        Vector3 targetPosition = new Vector3(
            (min.x + max.x) * 0.5f,
            (min.y + max.y) * 0.5f,
            startPosition.z
        );

        elapsed = 0f;

        while (elapsed < revealDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(
                0f,
                1f,
                Mathf.Clamp01(elapsed / revealDuration)
            );

            Vector2 currentSize = Vector2.Lerp(
                startSize,
                targetSize,
                t
            );

            Vector3 currentPosition = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            viewport.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                currentSize.x
            );

            viewport.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical,
                currentSize.y
            );

            viewport.localPosition = currentPosition;

            yield return null;
        }

        viewport.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            targetSize.x
        );

        viewport.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            targetSize.y
        );

        viewport.localPosition = targetPosition;

        if (cutsceneMuffle != null)
        {
            cutsceneMuffle.SetFilter(true, 20);
        }

        AsyncOperation operation =
            SceneManager.LoadSceneAsync("Level1Beta");

        while (!operation.isDone)
        {
            yield return null;
        }
    }

    IEnumerator Fade(float startAlpha, float targetAlpha)
    {
        float elapsed = 0f;

        pageContentGroup.alpha = startAlpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            pageContentGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        pageContentGroup.alpha = targetAlpha;
    }

    IEnumerator TypeCurrentSentence()
    {
        isTyping = true;

        string sentence =
            sentences[currentSentence].Trim();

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