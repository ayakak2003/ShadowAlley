using UnityEngine;
using System.Collections; // مكتبة الكوروتين لتأخير دمج اللاعب

public class EnemyAI : MonoBehaviour
{
    private Animator anim;
    private Transform player;
    private float nextTargetTime;
    private NetworkEnemy net; // shares this enemy with the other players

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

        net = GetComponent<NetworkEnemy>();
        if (net != null)
        {
            net.Damaged += ApplyDamage;
            net.Died += Die;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (net != null && !net.IsOwner) return; // only the room owner runs the AI

        // Follow the nearest player (checked twice a second)
        if (Time.time >= nextTargetTime)
        {
            nextTargetTime = Time.time + 0.5f;
            player = NetworkPlayerSetup.FindNearest(transform.position);
        }

        if (isDead) return;

        if (player == null) return;

        Vector3 playerPosWithoutY = new Vector3(player.position.x, transform.position.y, player.position.z);
        float distanceToPlayer = Vector3.Distance(transform.position, playerPosWithoutY);

        if (anim != null)
        {
            anim.SetFloat("Distance", distanceToPlayer);
        }

        Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);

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
        if (anim == null) return;

        anim.SetInteger("AttackType", attackIndex);
        anim.SetTrigger("Attack");
        if (net != null) net.SendTrigger("Attack", attackIndex);
        Debug.Log("العدو يهاجم بـ AttackType: " + attackIndex);
        
        attackIndex = (attackIndex + 1) % 2;

        // تأخير دمج اللاعب بمقدار 0.75 ثانية ليتزامن تماماً مع وصول ضربة العدو
        StartCoroutine(ApplyDamageWithDelay(0.75f));
    }

    IEnumerator ApplyDamageWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (player != null && !isDead)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            if (distanceToPlayer <= attackDistance + 0.6f)
            {
                NetworkPlayerSetup.DamagePlayer(player, 15f);
            }
        }
    }

    // دوال تلقي الضرر لتتوافق مع أي سلاح (سواء كان يرسل int أو float)
    public void TakeDamage(int damage)
    {
        if (net != null && !net.IsOwner)
        {
            if (net.IsOnline) net.Rpc_Damage(damage); // ask the room owner to apply it
            return;
        }
        ApplyDamage(damage);
    }

    public void TakeDamage(float damage)
    {
        TakeDamage(Mathf.RoundToInt(damage));
    }

    private void ApplyDamage(int damage)
    {
        if (isDead) return;

        if (net != null && net.IsOnline)
        {
            net.DamageTaken += damage;
            currentHealth = maxHealth - net.DamageTaken;
        }
        else currentHealth -= damage;
        Debug.Log("تم ضرب العدو EnemyAI بنجاح! الدم الحالي: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (anim != null)
            {
                anim.ResetTrigger("TakenDamge"); 
                anim.SetTrigger("TakenDamge");
                if (net != null) net.SendTrigger("TakenDamge");
            }
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (anim != null)
        {
            anim.ResetTrigger("Dying");
            anim.SetTrigger("Dying");
        }

        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
        }

        if (net == null || !net.IsOnline) Destroy(gameObject, 3f);
        else if (net.HasStateAuthority) net.MarkDead(3f); // removes it for everyone
    }
}