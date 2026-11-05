using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovementScript : MonoBehaviour
{
    Rigidbody rb;

    [Tooltip("Current players speed")]
    public float currentSpeed;
    [HideInInspector] public Transform cameraMain;
    [HideInInspector] public Vector3 cameraPosition;

    private AudioSource walkAudio;
    private AudioSource runAudio;

    [Header("أصوات المشي والركض (اسحب ملفات الصوت هنا مباشرة)")]
    public AudioClip walkClip;
    public AudioClip runClip;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // إنشاء وتشغيل مصادر الصوت
        walkAudio = gameObject.AddComponent<AudioSource>();
        walkAudio.clip = walkClip;
        walkAudio.loop = true;
        walkAudio.playOnAwake = false;
        walkAudio.spatialBlend = 0f;

        runAudio = gameObject.AddComponent<AudioSource>();
        runAudio.clip = runClip;
        runAudio.loop = true;
        runAudio.playOnAwake = false;
        runAudio.spatialBlend = 0f;

        // 💡 خطوة سرية لمنع الديلي: تشغيل الصوت وإيقافه سريعاً في الخلفية لتجهيزه في الذاكرة (Warmup)
        if (walkClip != null) { walkAudio.Play(); walkAudio.Stop(); }
        if (runClip != null) { runAudio.Play(); runAudio.Stop(); }

        Transform camTransform = transform.Find("Main Camera");
        if (camTransform != null)
        {
            cameraMain = camTransform;
            Transform spawnTransform = cameraMain.Find("BulletSpawn");
            if (spawnTransform != null)
                bulletSpawn = spawnTransform;
        }

        ignoreLayer = 1 << LayerMask.NameToLayer("Player");
    }

    private Vector3 slowdownV;
    private Vector2 horizontalMovement;

    void FixedUpdate()
    {
        RaycastForMeleeAttacks();
        PlayerMovementLogic();
    }

    void PlayerMovementLogic()
    {
#if UNITY_6000_0_OR_NEWER
        currentSpeed = rb.linearVelocity.magnitude;
        horizontalMovement = new Vector2(rb.linearVelocity.x, rb.linearVelocity.z);
#else
        currentSpeed = rb.velocity.magnitude;
        horizontalMovement = new Vector2 (rb.velocity.x, rb.velocity.z);
#endif

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        int targetMaxSpeed = isRunning ? 7 : 3;
        maxSpeed = targetMaxSpeed;

        if (horizontalMovement.magnitude > maxSpeed)
        {
            horizontalMovement = horizontalMovement.normalized;
            horizontalMovement *= maxSpeed;
        }

        Vector3 newVelocity = new Vector3(horizontalMovement.x, GetVerticalVelocity(), horizontalMovement.y);
        SetVelocity(newVelocity);

        if (grounded)
        {
            Vector3 zeroDampVelocity = new Vector3(0, GetVerticalVelocity(), 0);
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector3.SmoothDamp(rb.linearVelocity, zeroDampVelocity, ref slowdownV, deaccelerationSpeed);
#else
            rb.velocity = Vector3.SmoothDamp(rb.velocity, zeroDampVelocity, ref slowdownV, deaccelerationSpeed);
#endif
        }

        if (grounded)
        {
            rb.AddRelativeForce(Input.GetAxis("Horizontal") * accelerationSpeed * Time.deltaTime, 0, Input.GetAxis("Vertical") * accelerationSpeed * Time.deltaTime);
        }
        else
        {
            rb.AddRelativeForce(Input.GetAxis("Horizontal") * accelerationSpeed / 2 * Time.deltaTime, 0, Input.GetAxis("Vertical") * accelerationSpeed / 2 * Time.deltaTime);
        }

        if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
        {
            deaccelerationSpeed = 0.5f;
        }
        else
        {
            deaccelerationSpeed = 0.1f;
        }
    }

    float GetVerticalVelocity()
    {
#if UNITY_6000_0_OR_NEWER
        return rb.linearVelocity.y;
#else
        return rb.velocity.y;
#endif
    }

    void SetVelocity(Vector3 vel)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = vel;
#else
        rb.velocity = vel;
#endif
    }

    void Update()
    {
        Crouching();
        WalkingSound();
    }

    // نظام أصوات فوري مع إلغاء تام للديلي
    void WalkingSound()
    {
        if (walkAudio && runAudio)
        {
            bool isMoving = (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0) && RayCastGrounded() && currentSpeed > 0.5f;
            bool isRunning = Input.GetKey(KeyCode.LeftShift);

            if (isMoving)
            {
                if (isRunning)
                {
                    if (walkAudio.isPlaying) walkAudio.Stop();
                    if (!runAudio.isPlaying && runClip != null)
                    {
                        runAudio.Play();
                    }
                }
                else
                {
                    if (runAudio.isPlaying) runAudio.Stop();
                    if (!walkAudio.isPlaying && walkClip != null)
                    {
                        walkAudio.Play();
                    }
                }
            }
            else
            {
                if (walkAudio.isPlaying) walkAudio.Stop();
                if (runAudio.isPlaying) runAudio.Stop();
            }
        }
    }

    private bool RayCastGrounded()
    {
        RaycastHit groundedInfo;
        if (Physics.Raycast(transform.position, transform.up * -1f, out groundedInfo, 1, ~ignoreLayer))
        {
            Debug.DrawRay(transform.position, transform.up * -1f, Color.red, 0.0f);
            if (groundedInfo.transform != null)
            {
                return true;
            }
        }
        return false;
    }

    void Crouching()
    {
        if (Input.GetKey(KeyCode.C))
        {
            transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(1, 0.6f, 1), Time.deltaTime * 15);
        }
        else
        {
            transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(1, 1, 1), Time.deltaTime * 15);
        }
    }

    public int maxSpeed = 3;
    public float deaccelerationSpeed = 15.0f;
    public float accelerationSpeed = 50000.0f;
    public bool grounded;

    void OnCollisionStay(Collision other)
    {
        foreach (ContactPoint contact in other.contacts)
        {
            if (Vector2.Angle(contact.normal, Vector3.up) < 60)
            {
                grounded = true;
            }
        }
    }

    void OnCollisionExit()
    {
        grounded = false;
    }

    RaycastHit hitInfo;
    private float meleeAttack_cooldown;
    private string currentWeapo;
    private LayerMask ignoreLayer;
    Ray ray1, ray2, ray3, ray4, ray5, ray6, ray7, ray8, ray9;
    private float rayDetectorMeeleSpace = 0.15f;
    private float offsetStart = 0.05f;

    [HideInInspector]
    public Transform bulletSpawn;

    public bool been_to_meele_anim = false;
    private void RaycastForMeleeAttacks()
    {
        if (meleeAttack_cooldown > -5)
        {
            meleeAttack_cooldown -= 1 * Time.deltaTime;
        }

        if (bulletSpawn != null)
        {
            ray1 = new Ray(bulletSpawn.position + (bulletSpawn.right * offsetStart), bulletSpawn.forward + (bulletSpawn.right * rayDetectorMeeleSpace));
            ray2 = new Ray(bulletSpawn.position - (bulletSpawn.right * offsetStart), bulletSpawn.forward - (bulletSpawn.right * rayDetectorMeeleSpace));
            ray3 = new Ray(bulletSpawn.position, bulletSpawn.forward);
            ray4 = new Ray(bulletSpawn.position + (bulletSpawn.right * offsetStart) + (bulletSpawn.up * offsetStart), bulletSpawn.forward + (bulletSpawn.right * rayDetectorMeeleSpace) + (bulletSpawn.up * rayDetectorMeeleSpace));
            ray5 = new Ray(bulletSpawn.position - (bulletSpawn.right * offsetStart) + (bulletSpawn.up * offsetStart), bulletSpawn.forward - (bulletSpawn.right * rayDetectorMeeleSpace) + (bulletSpawn.up * rayDetectorMeeleSpace));
            ray6 = new Ray(bulletSpawn.position + (bulletSpawn.up * offsetStart), bulletSpawn.forward + (bulletSpawn.up * rayDetectorMeeleSpace));
            ray7 = new Ray(bulletSpawn.position + (bulletSpawn.right * offsetStart) - (bulletSpawn.up * offsetStart), bulletSpawn.forward + (bulletSpawn.right * rayDetectorMeeleSpace) - (bulletSpawn.up * rayDetectorMeeleSpace));
            ray8 = new Ray(bulletSpawn.position - (bulletSpawn.right * offsetStart) - (bulletSpawn.up * offsetStart), bulletSpawn.forward - (bulletSpawn.right * rayDetectorMeeleSpace) - (bulletSpawn.up * rayDetectorMeeleSpace));
            ray9 = new Ray(bulletSpawn.position - (bulletSpawn.up * offsetStart), bulletSpawn.forward - (bulletSpawn.up * rayDetectorMeeleSpace));
        }

        if (GetComponent<GunInventory>() && GetComponent<GunInventory>().currentGun)
        {
            GunScript gunScript = GetComponent<GunInventory>().currentGun.GetComponent<GunScript>();
            if (gunScript != null)
            {
                if (gunScript.meeleAttack == false)
                {
                    been_to_meele_anim = false;
                }
                if (gunScript.meeleAttack == true && been_to_meele_anim == false)
                {
                    been_to_meele_anim = true;
                    StartCoroutine("MeeleAttackWeaponHit");
                }
            }
        }
    }

    IEnumerator MeeleAttackWeaponHit()
    {
        if (Physics.Raycast(ray1, out hitInfo, 2f, ~ignoreLayer) || Physics.Raycast(ray2, out hitInfo, 2f, ~ignoreLayer) || Physics.Raycast(ray3, out hitInfo, 2f, ~ignoreLayer)
            || Physics.Raycast(ray4, out hitInfo, 2f, ~ignoreLayer) || Physics.Raycast(ray5, out hitInfo, 2f, ~ignoreLayer) || Physics.Raycast(ray6, out hitInfo, 2f, ~ignoreLayer)
            || Physics.Raycast(ray7, out hitInfo, 2f, ~ignoreLayer) || Physics.Raycast(ray8, out hitInfo, 2f, ~ignoreLayer) || Physics.Raycast(ray9, out hitInfo, 2f, ~ignoreLayer))
        {
            if (hitInfo.transform.tag == "Dummie")
            {
                Transform _other = hitInfo.transform.root.transform;
                if (_other.transform.tag == "Dummie")
                {
                    print("hit a dummie");
                }
            }
        }
        yield return new WaitForEndOfFrame();
    }
}