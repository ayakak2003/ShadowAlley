using UnityEngine;
using System.Collections;

public class PistolShooting : MonoBehaviour
{
    [Header("Shooting Settings")]
    public KeyCode shootKey = KeyCode.Mouse0;
    public float fireRate = 0.3f; // معدل إطلاق أبطأ للمسدس
    private float nextFireTime = 0f;

    [Header("Muzzle Flash")]
    public GameObject flashObjectA;
    public GameObject flashObjectB;
    public float flashDuration = 0.04f;

    private bool useFlashA = true;
    private Coroutine flashRoutine;

    [Header("Recoil Settings")]
    public Transform weaponModel;
    public float recoilBackAmount = 0.05f; // مسافة الارتداد للخلف للمسدس
    private Vector3 originalWeaponPos;
    private Coroutine recoilRoutine;

    void Start()
    {
        if (weaponModel != null)
            originalWeaponPos = weaponModel.localPosition;

        if (flashObjectA != null)
            flashObjectA.SetActive(false);

        if (flashObjectB != null)
            flashObjectB.SetActive(false);
    }

    void Update()
    {
        // استخدام GetMouseButtonDown للمسدس إذا بدك طلقة بطلقة، أو GetKey لو بدك إياه سريع
        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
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

        // ارتداد السلاح (مع ضمان الرجوع للوضع الأصلي)
        if (weaponModel != null)
        {
            if (recoilRoutine != null)
                StopCoroutine(recoilRoutine);

            recoilRoutine = StartCoroutine(DoRecoil());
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
        // الذهاب للخلف فوراً
        Vector3 recoilPos = originalWeaponPos - new Vector3(0, 0, recoilBackAmount);
        weaponModel.localPosition = recoilPos;

        // الانتظار قليلاً
        yield return new WaitForSeconds(0.04f);

        // العودة للوضع الأصلي تماماً
        if (weaponModel != null)
        {
            weaponModel.localPosition = originalWeaponPos;
        }

        recoilRoutine = null;
    }
}