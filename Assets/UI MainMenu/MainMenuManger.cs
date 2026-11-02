using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene"); // اكتب اسم مشهد اللعبة تماماً كما سميته
    }

    public void QuitGame()
    {
        Debug.Log("تم إغلاق اللعبة!");
        Application.Quit();
    }
}