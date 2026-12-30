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

    [Header("Hands & Weapons References")]
    public GameObject bareHandsObject; 
    public GameObject[] weapons; // [0] Pistol, [1] AK, [2] MP5
    public bool[] hasWeapon; 
    private int currentWeaponIndex = 0; 
    public int CurrentWeapon => currentWeaponIndex; // 0 = hands

    [Header("UI Prompt")]
    public GameObject promptTextObject; 
    public float pickupRange = 3f; 
    private GameObject nearbyWeapon; 
    private int nearbyWeaponIndex = -1;

    void Start()
    {
        anim = GetComponent<Animator>();
        if (anim == null) anim = GetComponentInChildren<Animator>();

        if (hasWeapon == null || hasWeapon.Length != weapons.Length)
        {
            hasWeapon = new bool[weapons.Length];
        }

        if (promptTextObject != null) promptTextObject.SetActive(false);
        SelectWeapon(0); 
    }

    void Update()
    {
        CheckNearbyWeapons();

        // التقاط السلاح عند ضغط E (فقط لو فيه سلاح على الأرض وقريب)
        if (Input.GetKeyDown(KeyCode.E) && nearbyWeapon != null)
        {
            Debug.Log("تم التقاط السلاح بنجاح!");
            if (anim != null) anim.SetTrigger("Grab");

            if (nearbyWeaponIndex >= 0 && nearbyWeaponIndex < hasWeapon.Length)
            {
                hasWeapon[nearbyWeaponIndex] = true;
                SelectWeapon(nearbyWeaponIndex + 1); 
            }

            // إخفاء النص وتدمير السلاح من الأرض فقط
            if (promptTextObject != null) promptTextObject.SetActive(false);
            
            GameObject weaponToDestroy = nearbyWeapon;
            nearbyWeapon = null;
            nearbyWeaponIndex = -1;
            
            if (weaponToDestroy != null)
            {
                Destroy(weaponToDestroy);
            }
            return;
        }

        // التبديل بالأرقام (1 للإيدين، 2 للمسدس، 3 للـ AK، 4 للـ MP5)
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectWeapon(0); 
        if (Input.GetKeyDown(KeyCode.Alpha2) && weapons.Length > 0 && hasWeapon[0]) SelectWeapon(1);
        if (Input.GetKeyDown(KeyCode.Alpha3) && weapons.Length > 1 && hasWeapon[1]) SelectWeapon(2);
        if (Input.GetKeyDown(KeyCode.Alpha4) && weapons.Length > 2 && hasWeapon[2]) SelectWeapon(3);

        // التبديل بعجلة الماوس
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f)
        {
            currentWeaponIndex = (currentWeaponIndex + 1) % (weapons.Length + 1);
            CheckAndSelectScroll();
        }
        else if (scroll < 0f)
        {
            currentWeaponIndex = (currentWeaponIndex - 1 + (weapons.Length + 1)) % (weapons.Length + 1);
            CheckAndSelectScroll();
        }

        // الهجوم وإطلاق النار
        if (currentWeaponIndex > 0)
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (anim != null) anim.SetTrigger("Shoot");
            }
        }
        else
        {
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

    void CheckNearbyWeapons()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, pickupRange);
        GameObject foundWeapon = null;
        int foundIndex = -1;

        foreach (Collider col in hits)
        {
            // تأكد أن الكائن ليس جزءاً من الأسلحة التي يحملها اللاعب في يده
            bool isHeldWeapon = false;
            foreach (GameObject heldWp in weapons)
            {
                if (heldWp != null && (col.gameObject == heldWp || col.transform.IsChildOf(heldWp.transform)))
                {
                    isHeldWeapon = true;
                    break;
                }
            }

            if (isHeldWeapon) continue; // تخطي سلاح اليد لمنع حذفه بالخطأ

            if (col.CompareTag("Gun"))
            {
                foundWeapon = col.gameObject;
                foundIndex = 0; 
                break;
            }
            else if (col.CompareTag("AK"))
            {
                foundWeapon = col.gameObject;
                foundIndex = 1; 
                break;
            }
            else if (col.CompareTag("MP5"))
            {
                foundWeapon = col.gameObject;
                foundIndex = 2; 
                break;
            }
        }

        if (foundWeapon != null)
        {
            nearbyWeapon = foundWeapon;
            nearbyWeaponIndex = foundIndex;
            if (promptTextObject != null) promptTextObject.SetActive(true);
        }
        else
        {
            nearbyWeapon = null;
            nearbyWeaponIndex = -1;
            if (promptTextObject != null) promptTextObject.SetActive(false);
        }
    }

    void SelectWeapon(int index)
    {
        currentWeaponIndex = index;

        if (index == 0)
        {
            if (bareHandsObject != null) bareHandsObject.SetActive(true);
            for (int i = 0; i < weapons.Length; i++)
            {
                if (weapons[i] != null) weapons[i].SetActive(false);
            }
        }
        else
        {
            if (bareHandsObject != null) bareHandsObject.SetActive(false);

            int weaponArrayIndex = index - 1;
            for (int i = 0; i < weapons.Length; i++)
            {
                if (weapons[i] != null)
                {
                    if (i == weaponArrayIndex && hasWeapon[i])
                    {
                        weapons[i].SetActive(true);
                    }
                    else
                    {
                        weapons[i].SetActive(false);
                    }
                }
            }
        }
    }

    void CheckAndSelectScroll()
    {
        if (currentWeaponIndex == 0)
        {
            SelectWeapon(0);
        }
        else
        {
            if (hasWeapon[currentWeaponIndex - 1])
            {
                SelectWeapon(currentWeaponIndex);
            }
            else
            {
                currentWeaponIndex = 0;
                SelectWeapon(0);
            }
        }
    }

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

        // Online, the room owner moves the enemy.
        NetworkEnemy net = enemyTransform.GetComponent<NetworkEnemy>();
        if (net != null && !net.IsOwner)
        {
            if (net.IsOnline) net.Rpc_Push(pushDir, pushPower, pushDuration);
            yield break;
        }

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
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}