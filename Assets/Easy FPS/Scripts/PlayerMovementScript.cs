using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovementScript : MonoBehaviour {
    Rigidbody rb;

    [Tooltip("Current players speed")]
    public float currentSpeed;
    [Tooltip("Assign players camera here")]
    [HideInInspector] public Transform cameraMain;
    [Tooltip("Position of the camera inside the player")]
    [HideInInspector] public Vector3 cameraPosition;

    // Audio Source الرئيسي للخطوات
    private AudioSource footstepAudioSource;

    void Awake(){
        rb = GetComponent<Rigidbody>();
        cameraMain = transform.Find("Main Camera").transform;
        bulletSpawn = cameraMain.Find ("BulletSpawn").transform;
        ignoreLayer = 1 << LayerMask.NameToLayer ("Player");

        // التأكد من وجود أو إضافة Audio Source للخطوات تلقائياً
        footstepAudioSource = GetComponent<AudioSource>();
        if (footstepAudioSource == null) {
            footstepAudioSource = gameObject.AddComponent<AudioSource>();
        }
        footstepAudioSource.playOnAwake = false;
    }

    private Vector3 slowdownV;
    private Vector2 horizontalMovement;

    void FixedUpdate(){
        RaycastForMeleeAttacks ();
        PlayerMovementLogic ();
    }

    void PlayerMovementLogic(){
        #if UNITY_6000_0_OR_NEWER
        currentSpeed = rb.linearVelocity.magnitude;
        horizontalMovement = new Vector2 (rb.linearVelocity.x, rb.linearVelocity.z);
        #else
        currentSpeed = rb.velocity.magnitude;
        horizontalMovement = new Vector2 (rb.velocity.x, rb.velocity.z);
        #endif

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        int targetMaxSpeed = isRunning ? 7 : 3; 
        maxSpeed = targetMaxSpeed;

        if (horizontalMovement.magnitude > maxSpeed){
            horizontalMovement = horizontalMovement.normalized;
            horizontalMovement *= maxSpeed;    
        }

        Vector3 newVelocity = new Vector3 (horizontalMovement.x, GetVerticalVelocity(), horizontalMovement.y);
        SetVelocity(newVelocity);

        if (grounded){
            Vector3 zeroDampVelocity = new Vector3(0, GetVerticalVelocity(), 0);
            #if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector3.SmoothDamp(rb.linearVelocity, zeroDampVelocity, ref slowdownV, deaccelerationSpeed);
            #else
            rb.velocity = Vector3.SmoothDamp(rb.velocity, zeroDampVelocity, ref slowdownV, deaccelerationSpeed);
            #endif
        }

        if (grounded) {
            rb.AddRelativeForce (Input.GetAxis ("Horizontal") * accelerationSpeed * Time.deltaTime, 0, Input.GetAxis ("Vertical") * accelerationSpeed * Time.deltaTime);
        } else {
            rb.AddRelativeForce (Input.GetAxis ("Horizontal") * accelerationSpeed / 2 * Time.deltaTime, 0, Input.GetAxis ("Vertical") * accelerationSpeed / 2 * Time.deltaTime);
        }

        if (Input.GetAxis ("Horizontal") != 0 || Input.GetAxis ("Vertical") != 0) {
            deaccelerationSpeed = 0.5f;
        } else {
            deaccelerationSpeed = 0.1f;
        }
    }

    float GetVerticalVelocity() {
        #if UNITY_6000_0_OR_NEWER
        return rb.linearVelocity.y;
        #else
        return rb.velocity.y;
        #endif
    }

    void SetVelocity(Vector3 vel) {
        #if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = vel;
        #else
        rb.velocity = vel;
        #endif
    }

    void Update(){
        Crouching();
        WalkingSound ();
    }

    // نظام تشغيل أصوات الخطوات بشكل متقطع ومناسب للحركة
    private float stepTimer;
    void WalkingSound(){
        if (RayCastGrounded () && currentSpeed > 1f) {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f) {
                if (maxSpeed == 3 && _walkSound != null) {
                    footstepAudioSource.PlayOneShot(_walkSound, 0.7f);
                    stepTimer = 0.5f; // الفاصل الزمني لصوت المشي
                } else if (maxSpeed >= 7 && _runSound != null) {
                    footstepAudioSource.PlayOneShot(_runSound, 0.9f);
                    stepTimer = 0.3f; // الفاصل الزمني لصوت الركض (أسرع)
                }
            }
        } else {
            stepTimer = 0f;
        }
    }

    private bool RayCastGrounded(){
        RaycastHit groundedInfo;
        if(Physics.Raycast(transform.position, transform.up *-1f, out groundedInfo, 1, ~ignoreLayer)){
            Debug.DrawRay (transform.position, transform.up * -1f, Color.red, 0.0f);
            if(groundedInfo.transform != null){
                return true;
            }
        }
        return false;
    }

    void Crouching(){
        if(Input.GetKey(KeyCode.C)){
            transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(1,0.6f,1), Time.deltaTime * 15);
        }
        else{
            transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(1,1,1), Time.deltaTime * 15);
        }
    }

    public int maxSpeed = 3;
    public float deaccelerationSpeed = 15.0f;
    public float accelerationSpeed = 50000.0f;
    public bool grounded;

    void OnCollisionStay(Collision other){
        foreach(ContactPoint contact in other.contacts){
            if(Vector2.Angle(contact.normal,Vector3.up) < 60){
                grounded = true;
            }
        }
    }

    void OnCollisionExit (){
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
    private void RaycastForMeleeAttacks(){
        if (meleeAttack_cooldown > -5) {
            meleeAttack_cooldown -= 1 * Time.deltaTime;
        }

        if (GetComponent<GunInventory> () && GetComponent<GunInventory> ().currentGun) {
            if (GetComponent<GunInventory> ().currentGun.GetComponent<GunScript> ()) 
                currentWeapo = "gun";
        }

        ray1 = new Ray (bulletSpawn.position + (bulletSpawn.right*offsetStart), bulletSpawn.forward + (bulletSpawn.right * rayDetectorMeeleSpace));
        ray2 = new Ray (bulletSpawn.position - (bulletSpawn.right*offsetStart), bulletSpawn.forward - (bulletSpawn.right * rayDetectorMeeleSpace));
        ray3 = new Ray (bulletSpawn.position, bulletSpawn.forward);
        ray4 = new Ray (bulletSpawn.position + (bulletSpawn.right*offsetStart) + (bulletSpawn.up*offsetStart), bulletSpawn.forward + (bulletSpawn.right * rayDetectorMeeleSpace) + (bulletSpawn.up * rayDetectorMeeleSpace));
        ray5 = new Ray (bulletSpawn.position - (bulletSpawn.right*offsetStart) + (bulletSpawn.up*offsetStart), bulletSpawn.forward - (bulletSpawn.right * rayDetectorMeeleSpace) + (bulletSpawn.up * rayDetectorMeeleSpace));
        ray6 = new Ray (bulletSpawn.position + (bulletSpawn.up*offsetStart), bulletSpawn.forward + (bulletSpawn.up * rayDetectorMeeleSpace));
        ray7 = new Ray (bulletSpawn.position + (bulletSpawn.right*offsetStart) - (bulletSpawn.up*offsetStart), bulletSpawn.forward + (bulletSpawn.right * rayDetectorMeeleSpace) - (bulletSpawn.up * rayDetectorMeeleSpace));
        ray8 = new Ray (bulletSpawn.position - (bulletSpawn.right*offsetStart) - (bulletSpawn.up*offsetStart), bulletSpawn.forward - (bulletSpawn.right * rayDetectorMeeleSpace) - (bulletSpawn.up * rayDetectorMeeleSpace));
        ray9 = new Ray (bulletSpawn.position -(bulletSpawn.up*offsetStart), bulletSpawn.forward - (bulletSpawn.up * rayDetectorMeeleSpace));

        if (GetComponent<GunInventory> () && GetComponent<GunInventory> ().currentGun) {
            GunScript gunScript = GetComponent<GunInventory> ().currentGun.GetComponent<GunScript> ();
            if (gunScript != null) {
                if (gunScript.meeleAttack == false) {
                    been_to_meele_anim = false;
                }
                if (gunScript.meeleAttack == true && been_to_meele_anim == false) {
                    been_to_meele_anim = true;
                    StartCoroutine ("MeeleAttackWeaponHit");
                }
            }
        }
    }

    IEnumerator MeeleAttackWeaponHit(){
        if (Physics.Raycast (ray1, out hitInfo, 2f, ~ignoreLayer) || Physics.Raycast (ray2, out hitInfo, 2f, ~ignoreLayer) || Physics.Raycast (ray3, out hitInfo, 2f, ~ignoreLayer)
            || Physics.Raycast (ray4, out hitInfo, 2f, ~ignoreLayer) || Physics.Raycast (ray5, out hitInfo, 2f, ~ignoreLayer) || Physics.Raycast (ray6, out hitInfo, 2f, ~ignoreLayer)
            || Physics.Raycast (ray7, out hitInfo, 2f, ~ignoreLayer) || Physics.Raycast (ray8, out hitInfo, 2f, ~ignoreLayer) || Physics.Raycast (ray9, out hitInfo, 2f, ~ignoreLayer)) {
            if (hitInfo.transform.tag=="Dummie") {
                Transform _other = hitInfo.transform.root.transform;
                if (_other.transform.tag == "Dummie") {
                    print ("hit a dummie");
                }
                InstantiateBlood(hitInfo,false);
            }
        }
        yield return new WaitForEndOfFrame ();
    }

    [Header("BloodForMelleAttaacks")]
    RaycastHit hit;
    public GameObject bloodEffect;

    void InstantiateBlood (RaycastHit _hitPos, bool swordHitWithGunOrNot) {    
        if (currentWeapo == "gun") {
            GunScript.HitMarkerSound ();

            if (_hitSound)
                _hitSound.Play ();
            else
                print ("Missing hit sound");
            
            if (!swordHitWithGunOrNot) {
                if (bloodEffect)
                    Instantiate (bloodEffect, _hitPos.point, Quaternion.identity);
                else
                    print ("Missing blood effect prefab in the inspector.");
            }
        } 
    }

    [Header("Player SOUNDS")]
    public AudioSource _hitSound;
    public AudioClip _walkSound;
    public AudioClip _runSound;
    public AudioSource _freakingZombiesSound;
}