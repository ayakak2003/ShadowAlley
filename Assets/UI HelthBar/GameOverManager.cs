using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    // هذه الدالة تربطها بزر Try Again
    public void RestartGame()
    {
        // تأكد أن الزمن شغال طبيعي لو كنت مجمد الزمن (Time.timeScale = 1)
        Time.timeScale = 1f;

        // استبدل "SampleScene" باسم سين اللعب الأساسي عندك
        SceneManager.LoadScene("SampleScene");
    }

    // (اختياري) زر للرجوع للقائمة الرئيسية لو احتجته لاحقاً
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }
}