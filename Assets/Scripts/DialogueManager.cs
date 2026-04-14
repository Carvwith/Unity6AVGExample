using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("对话框")]
    public GameObject dialoguePanel1;
    public TextMeshProUGUI nameText1;
    public TextMeshProUGUI contentText1;

    public GameObject dialoguePanel2;
    public TextMeshProUGUI nameText2;
    public TextMeshProUGUI contentText2;

    [Header("角色立绘")]
    public Image characterImage1;
    public Image characterImage2;

    [Header("角色张嘴/闭嘴贴图")]
    public Sprite character1Open;
    public Sprite character1Close;
    public Sprite character2Open;
    public Sprite character2Close;

    [Header("背景")]
    public Image backgroundImage;

    [Header("打字机设置")]
    public bool useTypewriter = true;
    public float typeSpeed = 0.05f;       // 每个字出现间隔
    public float mouthAnimationSpeed = 0.1f; // 张嘴闭嘴动画间隔
    private Coroutine typeCoroutine;
    private bool isTyping = false;
    private string currentFullContent;

    [Header("选项设置")]
    public GameObject choiceButtonPrefab;
    public Transform choiceContainer;

    [Header("游戏数据")]
    public DialogueData startNode;
    private DialogueData currentNode;

    void Awake() => Instance = this;

    void Start()
    {
        if (startNode != null)
            ShowDialogue(startNode);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            OnDialogueClick();
    }

    public void OnDialogueClick()
    {
        if (isTyping)
        {
            StopCoroutine(typeCoroutine);
            contentText1.text = currentFullContent;
            contentText2.text = currentFullContent;
            SetAllCharactersClosed();
            isTyping = false;

            // 打字机结束后显示选项
            GenerateChoices(currentNode);
        }
        else if (currentNode != null && (currentNode.choices == null || currentNode.choices.Count == 0))
        {
            if (currentNode.autoNextNode != null)
                ShowDialogue(currentNode.autoNextNode);
            else
                CloseDialogue();
        }
    }

    public void ShowDialogue(DialogueData data)
    {
        if (data == null) return;
        currentNode = data;

        // 更新背景
        if (data.backgroundSprite != null)
        {
            backgroundImage.sprite = data.backgroundSprite;
            backgroundImage.enabled = true;
        }

        // 默认关闭对话框
        dialoguePanel1.SetActive(false);
        dialoguePanel2.SetActive(false);

        // 当前说话者显示对话框，更新名字和台词
        if (data.characterName == "Character1")
        {
            dialoguePanel1.SetActive(true);
            nameText1.text = data.characterName;
            currentFullContent = data.content;

            characterImage1.sprite = data.characterSprite;
            characterImage1.enabled = characterImage1.sprite != null;

            if (characterImage2.sprite != null) characterImage2.sprite = character2Close;

            if (typeCoroutine != null) StopCoroutine(typeCoroutine);
            if (useTypewriter)
                typeCoroutine = StartCoroutine(TypeTextWithMouth(contentText1, characterImage1, character1Open, character1Close, data.content));
            else
            {
                contentText1.text = data.content;
                characterImage1.sprite = character1Close;
                GenerateChoices(data);
            }
        }
        else // Character2
        {
            dialoguePanel2.SetActive(true);
            nameText2.text = data.characterName;
            currentFullContent = data.content;

            characterImage2.sprite = data.characterSprite;
            characterImage2.enabled = characterImage2.sprite != null;

            if (characterImage1.sprite != null) characterImage1.sprite = character1Close;

            if (typeCoroutine != null) StopCoroutine(typeCoroutine);
            if (useTypewriter)
                typeCoroutine = StartCoroutine(TypeTextWithMouth(contentText2, characterImage2, character2Open, character2Close, data.content));
            else
            {
                contentText2.text = data.content;
                characterImage2.sprite = character2Close;
                GenerateChoices(data);
            }
        }

        // 清除旧按钮
        foreach (Transform child in choiceContainer)
            Destroy(child.gameObject);
    }

    // 打字机 + 张嘴闭嘴同步
    IEnumerator TypeTextWithMouth(TextMeshProUGUI targetText, Image characterImg, Sprite openSprite, Sprite closeSprite, string text)
    {
        isTyping = true;
        targetText.text = "";
        characterImg.sprite = closeSprite;

        foreach (char letter in text)
        {
            characterImg.sprite = openSprite;
            targetText.text += letter;
            yield return new WaitForSeconds(typeSpeed);

            characterImg.sprite = closeSprite;
            yield return new WaitForSeconds(mouthAnimationSpeed);
        }

        characterImg.sprite = closeSprite;
        isTyping = false;

        // 打字机结束后生成选项
        GenerateChoices(currentNode);
    }

    // 生成选项按钮
    void GenerateChoices(DialogueData data)
    {
        if (data == null || data.choices == null || data.choices.Count == 0) return;

        foreach (Choice choice in data.choices)
        {
            Choice capturedChoice = choice;
            GameObject btnObj = Instantiate(choiceButtonPrefab, choiceContainer);
            btnObj.GetComponentInChildren<TextMeshProUGUI>().text = capturedChoice.text;
            btnObj.GetComponent<Button>().onClick.AddListener(() =>
            {
                capturedChoice.customEvent?.Invoke();
                if (capturedChoice.nextNode != null)
                    ShowDialogue(capturedChoice.nextNode);
                else
                    CloseDialogue();
            });
        }
    }

    void SetAllCharactersClosed()
    {
        if (characterImage1.sprite != null) characterImage1.sprite = character1Close;
        if (characterImage2.sprite != null) characterImage2.sprite = character2Close;
    }

    public void CloseDialogue()
    {
        dialoguePanel1.SetActive(false);
        dialoguePanel2.SetActive(false);
        SetAllCharactersClosed();
        currentNode = null;

        // 清除按钮
        foreach (Transform child in choiceContainer)
            Destroy(child.gameObject);
    }
}