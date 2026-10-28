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
    
    private int attackIndex = 0; // للتبديل بين الضربات بالترتيب

    void Start()
    {
        anim = GetComponent<Animator>();
        if (anim == null)
        {
            anim = gameObject.AddComponent<Animator>();
        }
        
        // البحث عن اللاعب عبر الـ Tag
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogError("الرجاء التأكد من إعطاء اللاعب Tag باسم Player!");
        }
    }

    void Update()
    {
        if (player == null) return;

        Vector3 playerPosWithoutY = new Vector3(player.position.x, transform.position.y, player.position.z);
        float distanceToPlayer = Vector3.Distance(transform.position, playerPosWithoutY);

        if (anim != null)
        {
            anim.SetFloat("Distance", distanceToPlayer);
        }

        Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);

        // منطق الهجوم والحركة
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
        // 1. إرسال نوع الضربة للأنيماتور (0 أو 1 بالتناوب)
        anim.SetInteger("AttackType", attackIndex);

        // 2. تفعيل تريغر الهجوم
        anim.SetTrigger("Attack");

        // 3. تبديل الدور للضربة التالية
        attackIndex = (attackIndex + 1) % 2; 
    }
}