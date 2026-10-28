using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    private Animator anim;
    private bool isRightTurn = true;

    [Header("Combat Settings")]
    public float attackRange = 1.5f;
    public int attackDamage = 25;
    public float pushPower = 8f;
    public float pushDuration = 0.25f;
    public float damageDelay = 0.35f;

    [Header("Weapons References")]
    public GameObject gunObject;
    public GameObject akObject;
    public GameObject mp5Object;
    private GameObject currentWeaponObject = null; // السلاح الممسوك حالياً

    // متغيرات لتحديد السلاح القريب من اللاعب
    private GameObject nearbyWeapon;
    private string nearbyWeaponType;

    void Start()
    {
        anim = GetComponent<Animator>();
        if (anim == null) anim = GetComponentInChildren<Animator>();
        HideAllWeapons();
    }

    void Update()
    {
        // 1. اختبار مؤقت وفوري: ضغط زر E لتشغيل أنيميشن الالتقاط والتأكد من استجابة الكود
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("تم ضغط زر E بنجاح!");
            if (anim != null)
            {
                anim.SetTrigger("Grab");
            }

            // إذا كان هناك سلاح قريب فعلياً، نقوم بالتقاطه أيضاً
            if (nearbyWeapon != null)
            {
                PickUpWeapon(nearbyWeaponType);
                Destroy(nearbyWeapon); // حذف السلاح من على الأرض
                nearbyWeapon = null;
            }
        }

        // 2. التحكم بالقتال أو إطلاق النار
        if (currentWeaponObject != null)
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (anim != null) anim.SetTrigger("Shoot");
                Debug.Log("إطلاق نار!");
            }
        }
        else
        {
            // اللكم والدفع باليدين
            if (Input.GetMouseButtonDown(0))
            {
                if (anim != null)
                {
                    if (isRightTurn) anim.SetTrigger("PunchRight");
                    else anim.SetTrigger("PunchLeft");
                    isRightTurn = !isRightTurn;
                }
                Invoke("DealDamageToEnemy", damageDelay);
            }

            if (Input.GetMouseButtonDown(1))
            {
                if (anim != null) anim.SetTrigger("Push");
                PushEnemy();
            }
        }
    }

    // دالة لتفعيل السلاح في إيد اللاعب حسب نوعه
    void PickUpWeapon(string type)
    {
        HideAllWeapons();

        if (type == "Gun" && gunObject != null)
        {
            gunObject.SetActive(true);
            currentWeaponObject = gunObject;
        }
        else if (type == "AK" && akObject != null)
        {
            akObject.SetActive(true);
            currentWeaponObject = akObject;
        }
        else if (type == "MP5" && mp5Object != null)
        {
            mp5Object.SetActive(true);
            currentWeaponObject = mp5Object;
        }

        Debug.Log("تم التقاط السلاح وتفعيله بنجاح!");
    }

    void HideAllWeapons()
    {
        if (gunObject != null) gunObject.SetActive(false);
        if (akObject != null) akObject.SetActive(false);
        if (mp5Object != null) mp5Object.SetActive(false);
        currentWeaponObject = null;
    }

    // مراقبة دخول السلاح في نطاق اللاعب
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Gun"))
        {
            nearbyWeapon = other.gameObject;
            nearbyWeaponType = "Gun";
            Debug.Log("اقتربت من سلاح Gun - اضغط E لالتقاطه");
        }
        else if (other.CompareTag("AK"))
        {
            nearbyWeapon = other.gameObject;
            nearbyWeaponType = "AK";
            Debug.Log("اقتربت من سلاح AK - اضغط E لالتقاطه");
        }
        else if (other.CompareTag("MP5"))
        {
            nearbyWeapon = other.gameObject;
            nearbyWeaponType = "MP5";
            Debug.Log("اقتربت من سلاح MP5 - اضغط E لالتقاطه");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Gun") || other.CompareTag("AK") || other.CompareTag("MP5"))
        {
            nearbyWeapon = null;
            nearbyWeaponType = "";
        }
    }

    // دوال الضربة والدفع
    void DealDamageToEnemy()
    {
        Collider[] hitEnemies = Physics.OverlapSphere(transform.position, attackRange);
        foreach (Collider col in hitEnemies)
        {
            EnemyAI oldEnemy = col.GetComponent<EnemyAI>();
            if (oldEnemy != null) { oldEnemy.TakeDamage(attackDamage); break; }

            BlackEnemy blackEnemy = col.GetComponent<BlackEnemy>();
            if (blackEnemy != null) { blackEnemy.TakeDamage(attackDamage); break; }
        }
    }

    void PushEnemy()
    {
        Collider[] hitEnemies = Physics.OverlapSphere(transform.position, attackRange);
        foreach (Collider col in hitEnemies)
        {
            EnemyAI oldEnemy = col.GetComponent<EnemyAI>();
            if (oldEnemy != null) { StartCoroutine(PushEnemyRoutine(oldEnemy.transform)); break; }

            BlackEnemy blackEnemy = col.GetComponent<BlackEnemy>();
            if (blackEnemy != null) { StartCoroutine(PushEnemyRoutine(blackEnemy.transform)); break; }
        }
    }

    System.Collections.IEnumerator PushEnemyRoutine(Transform enemyTransform)
    {
        float elapsed = 0f;
        if (enemyTransform == null) yield break;
        Vector3 pushDir = (enemyTransform.position - transform.position).normalized;
        pushDir.y = 0;
        while (elapsed < pushDuration)
        {
            if (enemyTransform == null) yield break;
            enemyTransform.position += pushDir * pushPower * Time.deltaTime;
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}