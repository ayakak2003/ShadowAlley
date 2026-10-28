using System.Collections;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite defaultHandsSprite; // صورة الأيدي العادية
    public Sprite kickSprite;         // صورة الركلة

    [Header("Settings")]
    public float kickDuration = 0.4f; // مدة ظهور الركلة بالثواني
    public float attackRange = 1.5f;  // مسافة ضرب العدو
    public LayerMask enemyLayer;      // طبقة العدو (Enemy Layer) للتحقق منها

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
        // زر الفأرة الأيسر للكمة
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

        // التحقق مما إذا كان العدو أمام اللاعب ضمن مسافة الضرب
        Collider[] hitEnemies = Physics.OverlapSphere(transform.position, attackRange);

        foreach (Collider enemy in hitEnemies)
        {
            // فحص إذا كان الكائن يحتوي على سكريبت EnemyAI
            EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();
            if (enemyAI != null)
            {
                enemyAI.TakeDamage(25); // خصم 25 نقطة دم من العدو بكل لكمة
                break; // ضرب عدو واحد لكل لكمة
            }
        }
    }

    IEnumerator PerformKick()
    {
        isAttacking = true;
        spriteRenderer.sprite = kickSprite;

        // تنفيذ الضرر أثناء الركلة أيضاً
        Collider[] hitEnemies = Physics.OverlapSphere(transform.position, attackRange);
        foreach (Collider enemy in hitEnemies)
        {
            EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();
            if (enemyAI != null)
            {
                enemyAI.TakeDamage(25); // خصم 25 نقطة دم بالركلة
                break;
            }
        }

        yield return new WaitForSeconds(kickDuration);

        spriteRenderer.sprite = defaultHandsSprite;
        isAttacking = false;
    }

    // رسم دائرة مسافة الضرب في الـ Scene للتوضيح
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}