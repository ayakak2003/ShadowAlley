using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene"); // تم تغيير الاسم ليطابق القائمة
    }

    public void QuitGame()
    {
        Debug.Log("تم إغلاق اللعبة!");
        Application.Quit();
    }
}