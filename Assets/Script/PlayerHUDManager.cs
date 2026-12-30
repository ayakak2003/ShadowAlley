using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // مهم جداً عشان الانتقال بين السينات

public class PlayerHUDManager : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    private float currentHealth;
    private bool isDead = false;

    [Header("UI References")]
    public Image blood;             // شريط الدم الأحمر
    public Image face;              // صورة الوجه
    public Animator bloodAnimator;  // مرجع لأنيميشن الدم

    [Header("Death & Camera Settings")]
    public GameObject handsObject;       // كائن الإيدين أو السلاح (ليختفي عند الموت)
    public Transform playerCamera;       // كاميرا اللاعب (لسقوط الكاميرا للخلف)
    public float fallDuration = 1.2f;    // مدة سقوط الكاميرا
    public float backAngle = 75f;        // زاوية سقوط الكاميرا على الظهر

    [Header("Face Sprites (3 Stages)")]
    public Sprite[] faceSprites;     
    // [0] = الوجه العادي
    // [1] = وجه الدمج
    // [2] = وجه الخطر

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHUD();
    }

    // دالة لتلقي الضرر
    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHUD();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHUD()
    {
        // 1. تحديث شريط الـ Blood
        if (blood != null)
        {
            blood.fillAmount = currentHealth / maxHealth;
        }

        // 2. تحديث سرعة أنيميشن الدم بناءً على نسبة الصحة
        if (bloodAnimator != null)
        {
            float healthPercent = currentHealth / maxHealth;
            
            if (healthPercent <= 0.2f)
            {
                bloodAnimator.speed = 2.0f; // نبض سريع جداً وقت الخطر
            }
            else if (healthPercent <= 0.5f)
            {
                bloodAnimator.speed = 1.3f; // نبض متوسط عند النصف
            }
            else
            {
                bloodAnimator.speed = 1.0f; // الحركة العادية
            }
        }

        // 3. تحديث الـ Face بناءً على النسبة المئوية
        if (faceSprites != null && faceSprites.Length >= 3 && face != null)
        {
            float healthPercent = currentHealth / maxHealth;

            if (healthPercent > 0.5f)
            {
                face.sprite = faceSprites[0]; // الوجه العادي
            }
            else if (healthPercent > 0.2f)
            {
                face.sprite = faceSprites[1]; // وجه الدمج
            }
            else
            {
                face.sprite = faceSprites[2]; // وجه الخطر
            }
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Player is Dead! Starting death sequence...");

        // تحرير وإظهار الماوس عشان يقدر اللاعب يضغط على الأزرار في شاشة الموت
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // 1. إخفاء الإيدين أو السلاح فوراً
        if (handsObject != null)
        {
            handsObject.SetActive(false);
        }

        // 2. بدء كوروتين سقوط الكاميرا والانتقال لسين الموت
        StartCoroutine(CameraFallAndSwitchScene());
    }

    IEnumerator CameraFallAndSwitchScene()
    {
        if (playerCamera != null)
        {
            Quaternion startRot = playerCamera.localRotation;
            Quaternion endRot = startRot * Quaternion.Euler(backAngle, 0f, 0f);

            float elapsed = 0f;

            // حركة سقوط ناعمة وتدريجية للكاميرا (ترفع رأسها للخلف)
            while (elapsed < fallDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / fallDuration;
                t = t * t * (3f - 2f * t); // Smoothstep curve

                playerCamera.localRotation = Quaternion.Lerp(startRot, endRot, t);
                yield return null;
            }
            playerCamera.localRotation = endRot;
        }

        // انتظار لحظة قصيرة بعد اكتمال السقوط
        yield return new WaitForSeconds(0.4f);

        // Online: leave the room first, so the others can keep playing.
        var runner = FindAnyObjectByType<Fusion.NetworkRunner>();
        if (runner != null && runner.IsRunning)
        {
            var leaving = runner.Shutdown();
            while (!leaving.IsCompleted) yield return null;
        }

        // 3. الانتقال إلى سين الموت عبر رقم السين في الـ Build Settings (رقم 2 هو DeadScene)
        SceneManager.LoadScene(2);
    }

    // للتجربة السريعة عبر زر K في الكيبورد
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K) && !isDead)
        {
            TakeDamage(100f); // يموت اللاعب مباشرة للتجربة
        }
    }
}