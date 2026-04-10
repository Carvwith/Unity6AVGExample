using UnityEngine;
using UnityEngine.UI;
using TMPro; // 使用更漂亮的文字组件（TextMeshPro）
using System.Collections;

// 这个脚本负责管理游戏里所有的对话显示
public class DialogueManager : MonoBehaviour
{
    // 静态变量，方便其他脚本直接通过 DialogueManager.Instance 找到它，不用到处连线
    public static DialogueManager Instance;

    [Header("UI 组件引用")] // 在 Unity 界面显示的标题，方便整理
    public TextMeshProUGUI nameText;    // 显示说话者名字的文本框
    public TextMeshProUGUI contentText; // 显示对话内容的文本框
    public GameObject dialoguePanel;    // 整个对话框的底板（显示或隐藏）

    [Header("图像组件引用")]
    public Image backgroundImage; // 背景图
    public Image characterImage;  // 说话角色的立绘

    [Header("打字机设置")]
    public bool useTypewriter = true;   // 是否开启打字机效果（一个字一个字蹦出来）
    public float typeSpeed = 0.05f;     // 每个字出来的间隔时间
    private Coroutine typeCoroutine;    // 记录正在运行的打字“程序”，方便随时停止它
    private bool isTyping = false;      // 记录现在是不是正在吐字，还没吐完
    private string currentFullContent;  // 偷偷存一份完整的对话，防止玩家想跳过时找不到原文

    [Header("选项设置")]
    public GameObject choiceButtonPrefab; // 选项按钮的“模具”（克隆用）
    public Transform choiceContainer;    // 存放这些按钮的盒子（排版用）

    [Header("游戏数据")]
    public DialogueData startNode;      // 游戏开始时的第一句话
    private DialogueData currentNode;   // 现在正在说的是哪一句话

    // 当游戏物体被创建时，立刻执行
    void Awake()
    {
        Instance = this; // 让自己成为那个唯一的“经理”
    }

    // 游戏开始的第一帧执行
    void Start()
    {
        if (startNode != null)
        {
            ShowDialogue(startNode); // 如果有第一句话，就开始显示
        }
    }

    // 游戏运行时，电脑每一秒钟会刷新几十次，每次都会执行这个
    void Update()
    {
        // 只要玩家按下了鼠标左键（或者手指戳了下手机屏幕）
        if (Input.GetMouseButtonDown(0))
        {
            OnDialogueClick(); // 去执行“点击”后的逻辑
        }
    }

    // 处理“点击屏幕”这门学问
    public void OnDialogueClick()
    {
        // 第一种情况：如果字还没吐完，玩家就点了
        if (isTyping)
        {
            StopCoroutine(typeCoroutine);     // 强行关掉打字“程序”
            contentText.text = currentFullContent; // 瞬间把字补全，别墨迹
            isTyping = false;                 // 告诉系统：字已经显完了
        }
        // 第二种情况：如果字显完了，且这一句没有选项按钮
        else if (currentNode != null && (currentNode.choices == null || currentNode.choices.Count == 0))
        {
            // 如果这一句后面连着下一句（自动跳转）
            if (currentNode.autoNextNode != null)
            {
                ShowDialogue(currentNode.autoNextNode); // 显示下一句
            }
            else
            {
                CloseDialogue(); // 没话了，把对话框关了
            }
        }
    }

    // 核心功能：把一句话的数据“画”到屏幕上
    public void ShowDialogue(DialogueData data)
    {
        if (data == null) return; // 如果没给数据，直接罢工
        currentNode = data;       // 记住现在说的是哪句

        if (dialoguePanel != null) dialoguePanel.SetActive(true); // 把对话框露出来

        // --- 更新图片 ---
        if (data.backgroundSprite != null) // 如果这句对话要换背景
        {
            backgroundImage.sprite = data.backgroundSprite; // 换上新背景
            backgroundImage.enabled = true;                // 确保它显示出来
        }
        if (data.characterSprite != null) // 如果有角色的图片
        {
            characterImage.sprite = data.characterSprite; // 换上角色图
            characterImage.enabled = true;                // 显示角色
        }
        else
        {
            characterImage.enabled = false; // 没角色图就把它藏起来，防止显示白块
        }

        // --- 更新文字 ---
        nameText.text = data.characterName; // 显示名字
        currentFullContent = data.content;  // 记住这句完整的台词

        if (typeCoroutine != null) StopCoroutine(typeCoroutine); // 如果之前还在打字，先停掉

        if (useTypewriter)
        {
            typeCoroutine = StartCoroutine(TypeText(data.content)); // 开启打字机效果
        }
        else
        {
            contentText.text = data.content; // 直接显示全文，不玩花样
            isTyping = false;
        }

        // --- 更新选项按钮 ---
        // 1. 拆迁：把之前留下的旧按钮全部删掉
        foreach (Transform child in choiceContainer)
        {
            Destroy(child.gameObject);
        }

        // 2. 施工：根据数据生成新的按钮
        foreach (Choice choice in data.choices)
        {
            // 克隆一个按钮模具，放进盒子里
            GameObject btnObj = Instantiate(choiceButtonPrefab, choiceContainer);
            // 改掉按钮上的文字
            btnObj.GetComponentInChildren<TextMeshProUGUI>().text = choice.text;

            // 给按钮装上“触发器”：当玩家点击这个按钮时
            btnObj.GetComponent<Button>().onClick.AddListener(() => {
                choice.customEvent?.Invoke(); // 如果策划设置了特殊任务（比如加分），执行它
                if (choice.nextNode != null)
                {
                    ShowDialogue(choice.nextNode); // 跳到这个选项指向的下一句话
                }
                else
                {
                    CloseDialogue(); // 没下文了，关掉
                }
            });
        }
    }

    // 这个“协程”就是实现打字机效果的秘密魔法
    IEnumerator TypeText(string text)
    {
        isTyping = true;       // 告诉大家：正在打字中...
        contentText.text = ""; // 先把文本框清空

        // 把整句话拆成一个一个的字符
        foreach (char letter in text.ToCharArray())
        {
            contentText.text += letter;    // 每次吐出一个字
            yield return new WaitForSeconds(typeSpeed); // 休息一丁点时间再吐下一个
        }

        isTyping = false; // 字吐完了，打字结束
    }

    // 关闭对话框，打完收工
    public void CloseDialogue()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false); // 隐藏对话框
            characterImage.enabled = false; // 隐藏角色
        }
        currentNode = null; // 清空当前节点记录
    }
}