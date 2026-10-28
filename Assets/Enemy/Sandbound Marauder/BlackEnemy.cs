using UnityEngine;

public class BlackEnemy : MonoBehaviour
{
    private Animator anim;
    private Transform player;

    [Header("Movement & Attack Settings")]
    public float runSpeed = 3.5f;        // سرعة ركض العدو الأسود
    public float stoppingDistance = 2.5f;
    public float attackDistance = 1.5f;   // مسافة الهجوم

    private float attackCooldown = 2.2f;
    private float lastAttackTime;
    private int comboStep = 0;           // للتبديل بين Hit1 و Hit2

    [Header("Health & Combat Settings")]
    public int maxHealth = 120;          // دم العدو الأسود
    private int currentHealth;
    private bool isDead = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }

        currentHealth = maxHealth;

        // البحث عن اللاعب باللعبة تلقائياً
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (isDead || player == null) return;

        Vector3 playerPosWithoutY = new Vector3(player.position.x, transform.position.y, player.position.z);
        float distanceToPlayer = Vector3.Distance(transform.position, playerPosWithoutY);

        // إرسال المسافة للأنيماتور (لتشغيل الـ IdleBrething أو الـ Run)
        if (anim != null)
        {
            anim.SetFloat("Distance", distanceToPlayer);
        }

        Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);

        // منطق الحركة والهجوم
        if (distanceToPlayer <= attackDistance)
        {
            // إذا وصل قرب اللاعب، يبدأ بالهجوم
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                AttackPlayer();
                lastAttackTime = Time.time;
            }
        }
        else
        {
            // الركض نحو اللاعب باستخدام أنيميشن Run
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, runSpeed * Time.deltaTime);
        }

        // جعل العدو يواجه اللاعب دائماً
        transform.LookAt(targetPosition);
    }

    void AttackPlayer()
    {
        if (anim == null) return;

        // تبديل ذكي بين Hit1 و Hit2
        if (comboStep == 0)
        {
            anim.ResetTrigger("Hit2");
            anim.SetTrigger("Hit1");
            comboStep = 1;
            Debug.Log("العدو الأسود يضرب بـ Hit1");
        }
        else
        {
            anim.ResetTrigger("Hit1");
            anim.SetTrigger("Hit2");
            comboStep = 0;
            Debug.Log("العدو الأسود يضرب بـ Hit2");
        }
    }

    // دالة تلقي الضرر من اللاعب
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log("العدو الأسود تعرض لضربة! الدم المتبقي: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // تشغيل أنيميشن تلقي الضربة TakenDamge
            if (anim != null)
            {
                anim.ResetTrigger("TakenDamge");
                anim.SetTrigger("TakenDamge");
            }
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("مات العدو الأسود!");

        // تشغيل أنيميشن الموت بالاسم الصحيح Diying
        if (anim != null)
        {
            anim.SetTrigger("Diying");
        }

        // إيقاف الـ Colliders عشان اللاعب يبطل يتفاعل معه
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        // إيقاف الـ Rigidbody إن وجد
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
        }

        // تدمير الكائن بعد 3 ثواني (عشان يلحق يخلص أنيميشن الموت)
        Destroy(gameObject, 3f);
    }
}