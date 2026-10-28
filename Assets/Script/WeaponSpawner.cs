using UnityEngine;

public class WeaponSpawner : MonoBehaviour
{
    [Header("Weapon Prefabs")]
    public GameObject gunPrefab;
    public GameObject akPrefab;
    public GameObject mp5Prefab;

    [Header("Spawn Settings")]
    public Transform spawnPoint; // المكان اللي رح يطلع فيه السلاح بالساحة

    // استدعي هذه الدالة لما يبدأ الراوند الجديد
    public void SpawnRandomWeapon()
    {
        // اختيار نوع سلاح عشوائي (0: Gun, 1: AK, 2: MP5)
        int randomIndex = Random.Range(0, 3);
        GameObject weaponToSpawn = null;

        switch (randomIndex)
        {
            case 0:
                weaponToSpawn = gunPrefab;
                break;
            case 1:
                weaponToSpawn = akPrefab;
                break;
            case 2:
                weaponToSpawn = mp5Prefab;
                break;
        }

        if (weaponToSpawn != null && spawnPoint != null)
        {
            // إنشاء السلاح على الأرض في نقطة الـ Spawn
            Instantiate(weaponToSpawn, spawnPoint.position, spawnPoint.rotation);
            Debug.Log("تم رسوبن سلاح جديد في الساحة!");
        }
    }
}