using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events; // 这是一个“钩子”，能钩住并执行你设置的其他功能

// 这行代码让你能在 Unity 窗口里像创建文件夹一样创建“对话节点”文件
[CreateAssetMenu(fileName = "NewDialogue", menuName = "冒险游戏/对话节点V3")]
public class DialogueData : ScriptableObject
{
    [Header("人物信息")]
    public string characterName;    // 谁在说话？（名字）
    public Sprite characterSprite; // 说话人的长相（图片）

    [Header("对话内容")]
    [TextArea(3, 10)] // 给输入框留大一点的空间，写长句子不憋屈
    public string content;    // 说了什么话？

    [Header("场景设置")]
    public Sprite backgroundSprite; // 说话时的背景图（比如在学校还是在森林）

    [Header("分支选项")]
    public List<Choice> choices; // 给玩家选的分岔路口（比如：1.答应他 2.拒绝他）

    [Header("无选项时的自动跳转")]
    public DialogueData autoNextNode; // 如果没给玩家选，点一下屏幕就跳到哪一句？
}

// 这是一个小零件，专门用来描述“每一个选项”长什么样
[System.Serializable] // 必须写这个，选项才能在 Unity 面板里露出来
public class Choice
{
    public string text;           // 选项按钮上显示的文字（比如“确定”）
    public DialogueData nextNode; // 点了之后跳到哪个剧本片段？

    [Header("额外功能")]
    public UnityEvent customEvent; // 特殊功能，比如点这个选项顺便“加10分”或“播个音效”
}