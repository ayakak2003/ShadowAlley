using UnityEngine;
using System.Collections;
using TMPro;

public class WeaponShooting : MonoBehaviour
{
    [Header("Shooting Settings")]
    public KeyCode shootKey = KeyCode.Mouse0;
    public KeyCode reloadKey = KeyCode.R;
    public float fireRate = 0.15f;
    private float nextFireTime = 0f;
    public float fireRange = 100f;   // مدى رصاصة السلاح
    public int damageAmount = 25;    // مقدار الضرر للعدو

    [Header("Ammo Settings")]
    public int maxAmmo = 30;
    private int currentAmmo;
    public float reloadTime = 1.5f;
    private bool isReloading = false;

    [Header("UI Ammo Display")]
    public GameObject ammoUIParent;      // الكائن الرئيسي للواجهة (النص + الأيقونة)
    public TextMeshProUGUI ammoText;     // نص عرض الرقم

    [Header("Audio Settings")]
    public AudioSource audioSource;
    [Range(0f, 1f)] public float soundVolume = 0.5f;
    public AudioClip shootSound;
    public AudioClip reloadSound;
    public AudioClip equipSound;

    [Header("Muzzle Flash")]
    public GameObject flashObjectA;
    public GameObject flashObjectB;
    public float flashDuration = 0.06f;

    private bool useFlashA = true;
    private Coroutine flashRoutine;

    [Header("Recoil & Reload Animation (By Code)")]
    public Transform weaponModel;
    public float recoilBackAmount = 0.09f;
    private Vector3 originalWeaponPos;
    private Coroutine recoilRoutine;
    private Coroutine reloadRoutine;

    [Header("Bullet Tracer (Line Renderer)")]
    public LineRenderer bulletLineRenderer; // اسحب الـ Line Renderer هنا
    public Transform bulletSpawnPoint;      // نقطة خروج الطلقة من السلاح
    public float tracerDuration = 0.05f;    // مدة ظهور الخط

    void OnEnable()
    {
        if (ammoUIParent != null)
            ammoUIParent.SetActive(true);

        currentAmmo = maxAmmo;
        UpdateAmmoUI();
    }

    void OnDisable()
    {
        if (ammoUIParent != null)
            ammoUIParent.SetActive(false);

        if (bulletLineRenderer != null)
            bulletLineRenderer.enabled = false;
    }

    void Start()
    {
        currentAmmo = maxAmmo;
        UpdateAmmoUI();

        if (weaponModel != null)
            originalWeaponPos = weaponModel.localPosition;

        if (flashObjectA != null) flashObjectA.SetActive(false);
        if (flashObjectB != null) flashObjectB.SetActive(false);

        if (bulletLineRenderer != null)
            bulletLineRenderer.enabled = false;

        if (audioSource != null && equipSound != null)
        {
            audioSource.PlayOneShot(equipSound, soundVolume);
        }
    }

    void Update()
    {
        if (isReloading) return;

        if (Input.GetKeyDown(reloadKey) && currentAmmo < maxAmmo)
        {
            StartReload();
            return;
        }

        if (Input.GetKey(shootKey) && Time.time >= nextFireTime)
        {
            if (currentAmmo <= 0)
            {
                StartReload();
                return;
            }

            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        currentAmmo--;
        UpdateAmmoUI();

        if (audioSource != null && shootSound != null)
        {
            audioSource.PlayOneShot(shootSound, soundVolume);
        }

        GameObject selectedFlash = useFlashA ? flashObjectA : flashObjectB;
        useFlashA = !useFlashA;

        if (selectedFlash != null)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(ShowFlash(selectedFlash));
        }

        if (weaponModel != null)
        {
            if (recoilRoutine != null) StopCoroutine(recoilRoutine);
            recoilRoutine = StartCoroutine(DoRecoil());
        }

        // --- نظام إطلاق النار وإصابة العدو مع دعم كلا نوعي الأعداء ---
        Vector3 rayOrigin = Camera.main.transform.position;
        Vector3 rayDirection = Camera.main.transform.forward;

        Vector3 hitEndPoint = rayOrigin + (rayDirection * fireRange);

        RaycastHit hit;
        if (Physics.Raycast(rayOrigin, rayDirection, out hit, fireRange))
        {
            Debug.Log("أصاب الشعاع كائن: " + hit.transform.name);
            hitEndPoint = hit.point; // نقطة الاصطدام الفعلية

            // فحص وتطبيق الضرر على BlackEnemy
            BlackEnemy blackEnemy = hit.transform.GetComponent<BlackEnemy>();
            if (blackEnemy != null)
            {
                blackEnemy.TakeDamage(damageAmount);
            }

            // فحص وتطبيق الضرر على EnemyAI
            EnemyAI enemyAI = hit.transform.GetComponent<EnemyAI>();
            if (enemyAI != null)
            {
                enemyAI.TakeDamage(damageAmount);
            }
        }

        // تشغيل خط الطلقة
        if (bulletLineRenderer != null)
        {
            Vector3 startPos = bulletSpawnPoint != null ? bulletSpawnPoint.position : rayOrigin;
            StartCoroutine(ShowBulletTracer(startPos, hitEndPoint));
        }
    }

    IEnumerator ShowBulletTracer(Vector3 startPoint, Vector3 endPoint)
    {
        bulletLineRenderer.enabled = true;
        bulletLineRenderer.positionCount = 2;
        bulletLineRenderer.SetPosition(0, startPoint);
        bulletLineRenderer.SetPosition(1, endPoint);

        yield return new WaitForSeconds(tracerDuration);

        bulletLineRenderer.enabled = false;
    }

    void StartReload()
    {
        if (reloadRoutine != null)
            StopCoroutine(reloadRoutine);

        reloadRoutine = StartCoroutine(ReloadRoutine());
    }

    IEnumerator ReloadRoutine()
    {
        isReloading = true;

        if (audioSource != null && reloadSound != null)
        {
            audioSource.PlayOneShot(reloadSound, soundVolume);
        }

        float elapsedTime = 0f;
        Vector3 reloadPos = originalWeaponPos - new Vector3(0, -0.15f, 0.1f);

        while (elapsedTime < reloadTime / 2)
        {
            weaponModel.localPosition = Vector3.Lerp(originalWeaponPos, reloadPos, (elapsedTime / (reloadTime / 2)));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        elapsedTime = 0f;
        while (elapsedTime < reloadTime / 2)
        {
            weaponModel.localPosition = Vector3.Lerp(reloadPos, originalWeaponPos, (elapsedTime / (reloadTime / 2)));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        weaponModel.localPosition = originalWeaponPos;

        currentAmmo = maxAmmo;
        UpdateAmmoUI();
        isReloading = false;
    }

    void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = currentAmmo.ToString();
        }
    }

    IEnumerator ShowFlash(GameObject flash)
    {
        if (flashObjectA != null) flashObjectA.SetActive(false);
        if (flashObjectB != null) flashObjectB.SetActive(false);

        if (flash == null) yield break;

        flash.SetActive(true);
        yield return new WaitForSeconds(flashDuration);

        if (flash != null) flash.SetActive(false);
        flashRoutine = null;
    }

    IEnumerator DoRecoil()
    {
        weaponModel.localPosition = originalWeaponPos;
        Vector3 recoilPos = originalWeaponPos - new Vector3(0, 0, recoilBackAmount);
        weaponModel.localPosition = recoilPos;

        yield return new WaitForSeconds(0.05f);

        if (weaponModel != null)
            weaponModel.localPosition = originalWeaponPos;

        recoilRoutine = null;
    }
}