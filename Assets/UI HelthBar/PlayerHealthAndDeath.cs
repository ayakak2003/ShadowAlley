using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerHealthAndDeath : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    private float currentHealth;
    private bool isDead = false;

    [Header("Animation & Camera Settings")]
    public Animator playerAnimator;      // أنيماتور الشخصية
    public Transform playerCamera;       // كاميرا اللاعب
    public GameObject deathScreenUI;     // صورة شاشة الموت (Game Over UI)
    public float fallDuration = 1.2f;    // مدة سقوط الكاميرا للخلف
    public float backAngle = 75f;        // زاوية السقوط على الظهر

    void Start()
    {
        currentHealth = maxHealth;

        if (deathScreenUI != null)
        {
            deathScreenUI.SetActive(false); // إخفاء شاشة الموت في البداية
        }
    }

    // هذه الدالة يستدعيها العدو أو السلاح عندما يضرب اللاعب
    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        Debug.Log("تم ضرب اللاعب! الدم الحالي: " + currentHealth);

        // إذا وصل الدم إلى صفر أو أقل، يموت اللاعب
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // 1. تشغيل أنيميشن الموت (تأكد أن الـ Trigger في الأنيماتور اسمه "Death")
        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("Death");
        }

        // 2. بدء سقوط الكاميرا للخلف بالتزامن مع سقوط الشخصية
        StartCoroutine(CameraFallAndShowDeath());
    }

    IEnumerator CameraFallAndShowDeath()
    {
        if (playerCamera != null)
        {
            Quaternion startRot = playerCamera.localRotation;
            Quaternion endRot = startRot * Quaternion.Euler(backAngle, 0f, 0f);

            float elapsed = 0f;

            // حركة سقوط ناعمة وواقعية للكاميرا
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

        // 3. انتظار لحظة قصيرة بعد اكتمال السقوط قبل إظهار الصورة
        yield return new WaitForSeconds(0.4f);

        // 4. إظهار صورة شاشة الموت النهائية
        if (deathScreenUI != null)
        {
            deathScreenUI.SetActive(true);
        }

        // إيقاف الزمن إذا أردت تجميد اللعبة تماماً
        // Time.timeScale = 0f;
    }

    // (اختياري) للتجربة السريعة: اضغط على زر K لإنقاص الدم وموت الشخصية فوراً
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K) && !isDead)
        {
            TakeDamage(100f);
        }
    }
}