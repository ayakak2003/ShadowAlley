using UnityEngine;
using System.Collections;

public class WeaponShooting : MonoBehaviour
{
    [Header("Shooting Settings")]
    public KeyCode shootKey = KeyCode.Mouse0;
    public KeyCode reloadKey = KeyCode.R;
    public float fireRate = 0.15f;
    private float nextFireTime = 0f;

    [Header("Ammo Settings")]
    public int maxAmmo = 30;
    private int currentAmmo;
    public float reloadTime = 1.5f;
    private bool isReloading = false;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    [Range(0f, 1f)] public float soundVolume = 0.5f; // التحكم بمستوى الصوت
    public AudioClip shootSound;     // صوت إطلاق النار (طخ)
    public AudioClip reloadSound;    // صوت إعادة التعبئة
    public AudioClip equipSound;     // صوت مسك السلاح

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

    void Start()
    {
        currentAmmo = maxAmmo;

        if (weaponModel != null)
            originalWeaponPos = weaponModel.localPosition;

        if (flashObjectA != null)
            flashObjectA.SetActive(false);

        if (flashObjectB != null)
            flashObjectB.SetActive(false);

        // تشغيل صوت مسك السلاح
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

        // تشغيل صوت الطخ
        if (audioSource != null && shootSound != null)
        {
            audioSource.PlayOneShot(shootSound, soundVolume);
        }

        // اختيار ومضة بالتناوب
        GameObject selectedFlash = useFlashA ? flashObjectA : flashObjectB;
        useFlashA = !useFlashA;

        // تشغيل الوميض
        if (selectedFlash != null)
        {
            if (flashRoutine != null)
                StopCoroutine(flashRoutine);

            flashRoutine = StartCoroutine(ShowFlash(selectedFlash));
        }

        // ارتداد السلاح
        if (weaponModel != null)
        {
            if (recoilRoutine != null)
                StopCoroutine(recoilRoutine);

            recoilRoutine = StartCoroutine(DoRecoil());
        }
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

        // تشغيل صوت الريلود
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
        isReloading = false;
    }

    IEnumerator ShowFlash(GameObject flash)
    {
        if (flashObjectA != null)
            flashObjectA.SetActive(false);

        if (flashObjectB != null)
            flashObjectB.SetActive(false);

        if (flash == null)
            yield break;

        flash.SetActive(true);

        yield return new WaitForSeconds(flashDuration);

        if (flash != null)
            flash.SetActive(false);

        flashRoutine = null;
    }

    IEnumerator DoRecoil()
    {
        weaponModel.localPosition = originalWeaponPos;

        Vector3 recoilPos = originalWeaponPos - new Vector3(0, 0, recoilBackAmount);
        weaponModel.localPosition = recoilPos;

        yield return new WaitForSeconds(0.05f);

        // تم تصحيح الخطأ هنا وتأكيد التحقق من الـ weaponModel بكل سلامة
        if (weaponModel != null)
            weaponModel.localPosition = originalWeaponPos;

        recoilRoutine = null;
    }
}