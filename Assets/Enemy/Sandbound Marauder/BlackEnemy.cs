using UnityEngine;
using System.Collections; // مكتبة الكوروتين للإيقاف المؤقت

public class BlackEnemy : MonoBehaviour
{
    private Animator anim;
    private Transform player;
    private float nextTargetTime;
    private NetworkEnemy net; // shares this enemy with the other players

    [Header("Movement & Attack Settings")]
    public float runSpeed = 3.5f;          
    public float stoppingDistance = 2.5f;
    public float attackDistance = 1.5f;    

    private float attackCooldown = 2.2f;
    private float lastAttackTime;
    private int comboStep = 0;             

    [Header("Health & Combat Settings")]
    public int maxHealth = 120;            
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

        if (isDead || player == null) return;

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
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, runSpeed * Time.deltaTime);
        }

        transform.LookAt(targetPosition);
    }

    void AttackPlayer()
    {
        if (anim == null) return;

        if (comboStep == 0)
        {
            anim.ResetTrigger("Hit2");
            anim.SetTrigger("Hit1");
            if (net != null) net.SendTrigger("Hit1");
            comboStep = 1;
            Debug.Log("العدو الأسود يضرب بـ Hit1");
        }
        else
        {
            anim.ResetTrigger("Hit1");
            anim.SetTrigger("Hit2");
            if (net != null) net.SendTrigger("Hit2");
            comboStep = 0;
            Debug.Log("العدو الأسود يضرب بـ Hit2");
        }

        // تأخير دمج اللاعب بمقدار 0.75 ثانية (0.5 السابقة + 0.25 الجديدة) لتتزامن مع ضربة السيف بدقة
        StartCoroutine(ApplyDamageWithDelay(0.75f));
    }

    // كوروتين لتأخير دمج اللاعب حتى تصل يد العدو/السيف إليه تماماً
    IEnumerator ApplyDamageWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (player != null && !isDead)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            // نتأكد أن اللاعب ما زال قريباً ولم يهرب خلال هذه المدة
            if (distanceToPlayer <= attackDistance + 0.6f)
            {
                NetworkPlayerSetup.DamagePlayer(player, 15f);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (net != null && !net.IsOwner)
        {
            if (net.IsOnline) net.Rpc_Damage(damage); // ask the room owner to apply it
            return;
        }
        ApplyDamage(damage);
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
        Debug.Log("العدو الأسود تعرض لضربة! الدم المتبقي: " + currentHealth);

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

        Debug.Log("مات العدو الأسود!");

        if (anim != null)
        {
            anim.SetTrigger("Diying");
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