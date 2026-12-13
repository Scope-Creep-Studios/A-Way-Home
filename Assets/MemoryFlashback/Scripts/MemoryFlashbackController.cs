using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MemoryFlashbackController : MonoBehaviour
{
    [Header("Data")]
    public TextAsset memoryCSV;

    [Header("UI")]
    public TMP_Text dialogueText;
    public TMP_Text nameText;

    [Header("Portraits")]
    public Image girlPortrait;
    public Image dadPortrait;
    public Image momPortrait;

    [Header("Background")]
    public Image backgroundImage;
    public Sprite bg01LivingRoom;
    public Sprite bg02Bedroom;
    public Sprite bg03EntranceHall;

    [Header("Fonts")]
    public TMP_FontAsset girlFont;
    public TMP_FontAsset dadFont;
    public TMP_FontAsset momFont;
    public TMP_FontAsset narrationFont;

    public event Action Finished;

    private readonly List<MemoryLine> lines = new List<MemoryLine>();
    private int currentLine = 0;
    private bool finished = false;
    private bool inputEnabled = true;

    private class MemoryLine
    {
        public string Speaker;
        public string DisplayName;
        public string Dialogue;
        public string Background;
        public string GirlState;
        public string DadState;
        public string MomState;
    }

    private void Start()
    {
        AudioController.Instance.Stop(SoundCategory.Music);
        LoadCSV();

        if (lines.Count == 0)
        {
            Debug.LogError("MemoryFlashback.csv has no readable dialogue lines.");
            return;
        }

        currentLine = 0;
        ShowCurrentLine();
    }

    private void Update()
    {
        AudioController.Instance.muffle(false,20000);
        AudioController.Instance.Play(SoundCategory.Music,2);
        if (lines.Count == 0)
            return;

        if (!inputEnabled)
            return;

        if (Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.E) ||
            Input.GetMouseButtonDown(0))
        {
            NextLine();
        }
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
    }

    private void NextLine()
    {
        if (currentLine >= lines.Count - 1)
        {
            Debug.Log("Memory flashback test finished.");

            if (!finished)
            {
                finished = true;
                if (AudioController.Instance != null)
                {
                    AudioController.Instance.Stop(SoundCategory.Music);
                    AudioController.Instance.Play(SoundCategory.Music,1);
                }
                Finished?.Invoke();
            }

            return;
        }

        currentLine++;
        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        MemoryLine line = lines[currentLine];

        dialogueText.text = line.Dialogue;

        // Narration has no displayed name.
        if (string.IsNullOrWhiteSpace(line.DisplayName))
        {
            nameText.gameObject.SetActive(false);
        }
        else
        {
            nameText.gameObject.SetActive(true);
            nameText.text = line.DisplayName;
        }

        ApplyTextStyle(line);
        ApplyReadableFontSize();

        ApplyPortraitState(girlPortrait, line.GirlState);
        ApplyPortraitState(dadPortrait, line.DadState);
        ApplyPortraitState(momPortrait, line.MomState);

        ApplyBackground(line.Background);

        Debug.Log(
            $"Line {currentLine + 1}: " +
            $"Speaker={line.Speaker}, " +
            $"Background={line.Background}, " +
            $"Girl={line.GirlState}, " +
            $"Dad={line.DadState}"
        );
    }

    private void ApplyPortraitState(Image portrait, string state)
    {
        if (portrait == null)
            return;

        switch (state)
        {
            case "Hidden":
                portrait.gameObject.SetActive(false);
                break;

            case "Bright":
                portrait.gameObject.SetActive(true);
                portrait.color = Color.white;
                break;

            case "Dim":
                portrait.gameObject.SetActive(true);
                portrait.color = new Color(0.35f, 0.35f, 0.35f, 1f);
                break;

            default:
                Debug.LogWarning($"Unknown portrait state: {state}");
                break;
        }
    }

    private void ApplyTextStyle(MemoryLine line)
    {
        switch (line.Speaker)
        {
            case "Girl":
                //sfx listener go here
                if (AudioController.Instance != null)
                {
                AudioController.Instance.ForcePlayRandom(SoundCategory.GirlDialogue);
                }

                if (girlFont != null)
                {
                    dialogueText.font = girlFont;
                    nameText.font = girlFont;
                }

                dialogueText.fontSize = 40f;
                dialogueText.fontStyle = FontStyles.Normal;
                dialogueText.color = new Color32(255, 209, 246, 255);
                nameText.fontStyle = FontStyles.Normal;
                nameText.color = Color.white;
                break;

            case "Dad":
            case "Man":
            
                //sfx listener go here
                
                if (AudioController.Instance != null)
                {
                AudioController.Instance.ForcePlayRandom(SoundCategory.DadDialogue);
                }

                if (dadFont != null)
                {
                    dialogueText.font = dadFont;
                    nameText.font = dadFont;
                }

                dialogueText.fontSize = 38f;
                dialogueText.fontStyle = FontStyles.Normal;
                dialogueText.color = new Color32(136, 176, 192, 255);
                nameText.fontStyle = FontStyles.Normal;
                nameText.color = Color.white;
                break;

            case "Mom":
            case "Woman":

                if (AudioController.Instance != null)
                {
                AudioController.Instance.ForcePlayRandom(SoundCategory.MomDialogue);
                }

                if (momFont != null)
                {
                    dialogueText.font = momFont;
                    nameText.font = momFont;
                }
                else if (narrationFont != null)
                {
                    dialogueText.font = narrationFont;
                    nameText.font = narrationFont;
                }

                dialogueText.fontSize = 46f;
                dialogueText.fontStyle = FontStyles.Normal;
                dialogueText.color = new Color32(201, 167, 232, 255);
                nameText.fontStyle = FontStyles.Normal;
                nameText.color = Color.white;
                break;

            case "Background":
            case "Narration":
                if (narrationFont != null)
                {
                    dialogueText.font = narrationFont;
                }

                dialogueText.fontSize = 46f;
                dialogueText.fontStyle = FontStyles.Normal;
                dialogueText.color = Color.white;
                break;

            case "SpecialNarration":
                if (narrationFont != null)
                {
                    dialogueText.font = narrationFont;
                }

                dialogueText.fontSize = 46f;
                dialogueText.fontStyle = FontStyles.Normal;
                dialogueText.color = new Color32(255, 70, 70, 255);
                break;

            default:
                Debug.LogWarning($"Unknown speaker for text style: {line.Speaker}");
                break;
        }
    }


    private void ApplyReadableFontSize()
    {
        if (dialogueText == null)
            return;

        // Keep text readable: prefer large text, and never shrink below 38.
        dialogueText.enableAutoSizing = false;

        float[] candidateSizes = { 46f, 42f, 38f };

        RectTransform rect = dialogueText.rectTransform;
        float maxWidth = rect.rect.width;
        float maxHeight = rect.rect.height;

        // If Unity has not finished laying out the RectTransform yet,
        // safely fall back to the largest standard size.
        if (maxWidth <= 0f || maxHeight <= 0f)
        {
            dialogueText.fontSize = 46f;
            return;
        }

        foreach (float size in candidateSizes)
        {
            dialogueText.fontSize = size;

            Vector2 preferred = dialogueText.GetPreferredValues(
                dialogueText.text,
                maxWidth,
                0f
            );

            if (preferred.y <= maxHeight)
                return;
        }

        // Never make dialogue smaller than this.
        dialogueText.fontSize = 38f;
    }

    private void ApplyBackground(string background)
    {
        if (backgroundImage == null)
            return;

        if (string.IsNullOrWhiteSpace(background))
            return;

        switch (background)
        {
            case "BLACK":
                backgroundImage.sprite = null;
                backgroundImage.color = Color.black;
                break;

            case "BG01":
                backgroundImage.sprite = bg01LivingRoom;
                backgroundImage.color = Color.white;
                break;

            case "BG02":
                backgroundImage.sprite = bg02Bedroom;
                backgroundImage.color = Color.white;
                break;

            case "BG03":
                backgroundImage.sprite = bg03EntranceHall;
                backgroundImage.color = Color.white;
                break;

            default:
                Debug.LogWarning($"Unknown background: {background}");
                break;
        }
    }

    private void LoadCSV()
    {
        lines.Clear();

        if (memoryCSV == null)
        {
            Debug.LogError("Memory CSV has not been assigned.");
            return;
        }

        string[] rows = memoryCSV.text
            .Replace("\r", "")
            .Split('\n');

        // Row 0 is the header.
        for (int i = 1; i < rows.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(rows[i]))
                continue;

            List<string> columns = ParseCSVLine(rows[i]);

            if (columns.Count < 7)
            {
                Debug.LogWarning($"Skipping invalid CSV row {i + 1}: {rows[i]}");
                continue;
            }

            MemoryLine line = new MemoryLine
            {
                Speaker = columns[0].Trim(),
                DisplayName = columns[1].Trim(),
                Dialogue = columns[2].Trim(),
                Background = columns[3].Trim(),
                GirlState = columns[4].Trim(),
                DadState = columns[5].Trim(),
                MomState = columns[6].Trim()
            };

            lines.Add(line);
        }
    }

    private List<string> ParseCSVLine(string line)
    {
        List<string> result = new List<string>();
        StringBuilder current = new StringBuilder();

        bool insideQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                // Two quotation marks inside a quoted field = literal quote.
                if (insideQuotes &&
                    i + 1 < line.Length &&
                    line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else
                {
                    insideQuotes = !insideQuotes;
                }
            }
            else if (c == ',' && !insideQuotes)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        result.Add(current.ToString());

        return result;
    }
}