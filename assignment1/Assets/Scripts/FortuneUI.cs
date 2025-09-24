using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class FortuneUI : MonoBehaviour
{
    public ScrollAnimator scrollAnimator;
    public Button askButton;

    public TMP_InputField questionTMP;
    public TextMeshProUGUI answerTMP;

    public InputField questionUGUI;
    public Text answerUGUI;

    public bool autoOpenOnFirstAsk = true;
    public KeyCode submitKey = KeyCode.Return;

    bool hasOpened;

    void Awake()
    {
        AutoWire();
    }

    void Start()
    {
        if (askButton == null)
        {
            Debug.LogError("[FortuneUI] AskButton is null. Please assign a Button.");
            return;
        }

        askButton.onClick.RemoveAllListeners();
        askButton.onClick.AddListener(OnAsk);

        string prompt = "Whisper your question upon the scroll and draw the hour-lot.";
        if (answerTMP != null) answerTMP.text = prompt;
        if (answerUGUI != null) answerUGUI.text = prompt;
    }

    void Update()
    {
        if (Input.GetKeyDown(submitKey)) OnAsk();
    }

    void AutoWire()
    {
        if (scrollAnimator == null) scrollAnimator = FindObjectOfType<ScrollAnimator>(true);
        if (askButton == null) askButton = GetComponentInChildren<Button>(true);

        if (questionTMP == null) questionTMP = GetComponentInChildren<TMP_InputField>(true);
        if (answerTMP == null)
        {
            var tmps = GetComponentsInChildren<TextMeshProUGUI>(true);
            if (tmps.Length > 0) answerTMP = tmps[tmps.Length - 1];
        }

        if (questionUGUI == null) questionUGUI = GetComponentInChildren<InputField>(true);
        if (answerUGUI == null)
        {
            var texts = GetComponentsInChildren<Text>(true);
            if (texts.Length > 0) answerUGUI = texts[texts.Length - 1];
        }
    }
    void OnAsk()
    {
        string q = questionTMP != null ? questionTMP.text :
                   (questionUGUI != null ? questionUGUI.text : "");
        if (string.IsNullOrWhiteSpace(q)) q = "Untitled Question";

        string s = FortuneOracle.Draw(q, DateTime.Now);

        if (answerTMP != null) { answerTMP.enableWordWrapping = true; answerTMP.text = s; }
        if (answerUGUI != null) { answerUGUI.supportRichText = true; answerUGUI.text = s; }

        if (autoOpenOnFirstAsk && scrollAnimator != null && !hasOpened)
        {
            hasOpened = true;
            scrollAnimator.Open();
        }
    }
}
