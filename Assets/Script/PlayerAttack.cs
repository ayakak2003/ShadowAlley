using System.Collections;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite defaultHandsSprite; // صورة الأيدي العادية
    public Sprite kickSprite;         // صورة الركلة

    [Header("Settings")]
    public float kickDuration = 0.4f; // مدة ظهور الركلة بالثواني

    private SpriteRenderer spriteRenderer;
    private bool isAttacking = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (defaultHandsSprite != null)
        {
            spriteRenderer.sprite = defaultHandsSprite;
        }
    }

    void Update()
    {
        // زر الفأرة الأيسر للكمة (يمكن إضافة Sprite للكمة لاحقاً)
        if (Input.GetMouseButtonDown(0) && !isAttacking)
        {
            Punch();
        }

        // زر الفأرة الأيمن أو F للركلة
        if ((Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.F)) && !isAttacking)
        {
            StartCoroutine(PerformKick());
        }
    }

    void Punch()
    {
        Debug.Log("Punch executed!");
        // هنا نضيف منطق الضرب أو تغيير Sprite اللكمة
    }

    IEnumerator PerformKick()
    {
        isAttacking = true;
        spriteRenderer.sprite = kickSprite;

        yield return new WaitForSeconds(kickDuration);

        spriteRenderer.sprite = defaultHandsSprite;
        isAttacking = false;
    }
}