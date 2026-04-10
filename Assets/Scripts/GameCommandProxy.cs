using UnityEngine;
using UnityEngine.SceneManagement; // 专门管场景跳转（换地图）的工具箱

// 把它也做成一个文件，方便你在任何地方点击调用
[CreateAssetMenu(fileName = "GameCommandProxy", menuName = "冒险游戏/命令中转站")]
public class GameCommandProxy : ScriptableObject
{
    // 1. 命令：关闭对话框
    public void ExecuteCloseDialogue()
    {
        // 找到那个“对话经理”，告诉他：“你可以下班关门了”
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.CloseDialogue();
        }
    }

    // 2. 命令：回到主菜单
    public void BackToMenu()
    {
        // 就像电视换台，把当前画面切到名为 "MenuScene" 的菜单场景
        SceneManager.LoadScene("MenuScene");
    }

    // 3. 命令：在黑板上（控制台）写一句话
    public void LogToConsole(string message)
    {
        // 专门给程序员看的，用来检查代码运行到哪了
        Debug.Log("收到对话指令: " + message);
    }
}