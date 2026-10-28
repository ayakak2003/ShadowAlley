using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    public enum WeaponType { Gun, AK, MP5 }
    public WeaponType weaponType; // حدد نوع السلاح من الـ Inspector

    private bool playerNearby = false;

    void Update()
    {
        // إذا اللاعب قريب وضغط زر E بيوخذ السلاح
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            PickUpWeapon();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            Debug.Log("اضغط E لالتقاط السلاح: " + weaponType);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

    void PickUpWeapon()
    {
        // ابحث عن سكربت اللاعب (PlayerCombat) وبلغه بالسلاح الجديد
        PlayerCombat player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCombat>();
        if (player != null)
        {
            player.EquipWeapon(weaponType); // رح نضيف هاي الدالة بالكود تبع اللاعب كمان شوي
            Debug.Log("تم التقاط السلاح بنجاح!");
        }

        // تدمير كائن السلاح من الأرض بعد ما أخذه اللاعب
        Destroy(gameObject);
    }
}