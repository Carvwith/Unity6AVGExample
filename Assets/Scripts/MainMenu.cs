using UnityEngine;
using UnityEngine.SceneManagement; // 必须有它，按钮才能带你去别的场景

public class MainMenu : MonoBehaviour
{
    // 按钮 1：点击进入游戏
    public void PlayGame()
    {
        // 加载你的游戏主关卡，名字一定要写对，不然会迷路（报错）
        SceneManager.LoadScene("GameScene");
    }

    // 按钮 2：打开设置
    public void OpenSettings()
    {
        // 现在还没做设置界面，先在控制台打个招呼占个位
        Debug.Log("点击了设置按钮！");
    }

    // 按钮 3：退出并关掉游戏
    public void QuitGame()
    {
        Debug.Log("游戏已退出");
        Application.Quit(); // 真的把游戏进程关掉（但在 Unity 编辑器里无效，打包后有效）
    }

    // 按钮 4：从别的地方跳回菜单
    public void BackToMenu()
    {
        SceneManager.LoadScene("MenuScene"); // 重新加载菜单场景
    }
}