using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private Animator anim;
    private Transform player;

    [Header("Movement & Attack Settings")]
    public float runSpeed = 3f;
    public float walkSpeed = 1.5f;
    public float stoppingDistance = 2.5f;
    public float attackDistance = 1.5f;

    private float attackCooldown = 2f;
    private float lastAttackTime;
    private int attackIndex = 0;

    [Header("Health & Combat Settings")]
    public int maxHealth = 100;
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

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        // إذا مات العدو، أوقف بالكامل أي كود حركة أو هجوم
        if (isDead) return;

        if (player == null) return;

        Vector3 playerPosWithoutY = new Vector3(player.position.x, transform.position.y, player.position.z);
        float distanceToPlayer = Vector3.Distance(transform.position, playerPosWithoutY);

        if (anim != null)
        {
            anim.SetFloat("Distance", distanceToPlayer);
        }

        Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);

        // منطق الحركة والهجوم
        if (distanceToPlayer <= attackDistance)
        {
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                AttackPlayer();
                lastAttackTime = Time.time;
            }
        }
        else if (distanceToPlayer > attackDistance && distanceToPlayer <= stoppingDistance)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, walkSpeed * Time.deltaTime);
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, runSpeed * Time.deltaTime);
        }

        transform.LookAt(targetPosition);
    }

    void AttackPlayer()
    {
        anim.SetInteger("AttackType", attackIndex);
        anim.SetTrigger("Attack");
        attackIndex = (attackIndex + 1) % 2;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log("تم ضرب العدو! الدم الحالي: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // تفعيل أنيميشن تلقي الضربة
            if (anim != null)
            {
                anim.ResetTrigger("TakenDamge"); // لتفادي أي تعليق بالتريغر
                anim.SetTrigger("TakenDamge");
            }
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // تشغيل أنيميشن الموت فوراً
        if (anim != null)
        {
            anim.ResetTrigger("Dying");
            anim.SetTrigger("Dying");
        }

        // إيقاف الـ Colliders عشان اللاعب يبطل يتفاعل معه
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        // إيقاف الـ Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
        }

        // تدمير الكائن بعد 3 ثواني بغض النظر عن مكان اللاعب
        Destroy(gameObject, 3f);
    }
}