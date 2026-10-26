using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private Animator anim;
    private Transform player;

    [Header("Movement Settings")]
    public float runSpeed = 3f;
    public float walkSpeed = 1.5f;
    public float stoppingDistance = 2f; // المسافة اللي بيتحول عندها من الركض للمشي (WalkLeft)

    void Start()
    {
        anim = GetComponent<Animator>();
        
        // البحث عن اللاعب تلقائياً باستخدام الـ Tag
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogError("الرجاء تأكد من إعطاء اللاعب Tag باسم Player!");
        }
    }

    void Update()
    {
        if (player == null) return;

        // 1. حساب المسافة بين العدو واللاعب
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // 2. إرسال قيمة المسافة للـ Animator (المتغير اللي سميناه Distance)
        anim.SetFloat("Distance", distanceToPlayer);

        // 3. التحكم بالحركة والاقتراب
        if (distanceToPlayer > stoppingDistance)
        {
            // إذا كان بعيد: يركض نحو اللاعب
            transform.position = Vector3.MoveTowards(transform.position, player.position, runSpeed * Time.deltaTime);
        }
        else
        {
            // إذا صار قريب: يقترب ببطء (مع أنميشن WalkLeft)
            transform.position = Vector3.MoveTowards(transform.position, player.position, walkSpeed * Time.deltaTime);
        }

        // جعل العدو يواجه اللاعب دائماً
        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
    }

    // دوال يمكنك استدعاؤها لاحقاً لتفعيل الضرب أو الموت
    public void TriggerHit()
    {
        anim.SetTrigger("Hit");
    }

    public void TriggerDie()
    {
        anim.SetTrigger("Die");
        enabled = false; // إيقاف السكريبت عند الموت
    }
}