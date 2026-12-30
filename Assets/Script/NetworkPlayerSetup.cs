using Fusion;
using UnityEngine;

// Goes on Player.prefab. Each person controls only their own player.
public class NetworkPlayerSetup : NetworkBehaviour
{
    [Networked, OnChangedRender(nameof(ShowWeapon))] int Weapon { get; set; }

    PlayerCombat myCombat;

    public override void Spawned()
    {
        myCombat = GetComponentInChildren<PlayerCombat>(true);
        if (HasStateAuthority) SetupMine();
        else SetupOther();
    }

    // My player: keep the controls on and connect the HUD in the scene to it.
    void SetupMine()
    {
        // CharacterController already handles gravity. Stop the Rigidbody from also pulling
        // the player through the thin floor or tipping it over.
        var body = GetComponent<Rigidbody>();
        if (body != null)
            body.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;

        var combat = GetComponentInChildren<PlayerCombat>(true);
        var look = GetComponentInChildren<SimpleLookPrompt>(true);

        // The prefab can't reference scene UI, so copy those links from the old offline player.
        foreach (var other in FindObjectsByType<PlayerCombat>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (combat != null && combat.promptTextObject == null && other.promptTextObject != null)
                combat.promptTextObject = other.promptTextObject;

        foreach (var other in FindObjectsByType<SimpleLookPrompt>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (look != null && look.pressEImageUI == null && other.pressEImageUI != null)
                look.pressEImageUI = other.pressEImageUI;

        var hud = FindAnyObjectByType<PlayerHUDManager>();
        if (hud != null)
        {
            var cam = GetComponentInChildren<Camera>(true);
            if (cam != null) hud.playerCamera = cam.transform;
            if (combat != null) hud.handsObject = combat.gameObject;
        }
    }

    // Someone else's player: only NetworkTransform may move it.
    void SetupOther()
    {
        Off<FirstPersonController>();
        Off<PlayerMovementScript>();
        Off<PlayerCombat>();
        Off<WeaponShooting>();
        Off<SimpleLookPrompt>();
        Off<Camera>();
        Off<AudioListener>();
        Off<Canvas>();

        var controller = GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;
        var body = GetComponent<Rigidbody>();
        if (body != null) body.isKinematic = true;

        ShowWeapon();
    }

    public override void FixedUpdateNetwork()
    {
        if (HasStateAuthority && myCombat != null) Weapon = myCombat.CurrentWeapon;
    }

    // Show the weapon another player is holding.
    void ShowWeapon()
    {
        if (HasStateAuthority || myCombat == null) return;
        for (int i = 0; i < myCombat.weapons.Length; i++)
            if (myCombat.weapons[i] != null) myCombat.weapons[i].SetActive(i == Weapon - 1);
        if (myCombat.bareHandsObject != null) myCombat.bareHandsObject.SetActive(Weapon == 0);
    }

    void Off<T>() where T : UnityEngine.Behaviour
    {
        foreach (var c in GetComponentsInChildren<T>(true)) c.enabled = false;
    }

    // Used by enemies. Also works offline.
    public static Transform FindNearest(Vector3 from)
    {
        Transform best = null;
        float bestDistance = float.MaxValue;
        foreach (var p in GameObject.FindGameObjectsWithTag("Player"))
        {
            float d = (p.transform.position - from).sqrMagnitude;
            if (d < bestDistance) { bestDistance = d; best = p.transform; }
        }
        return best;
    }

    // Used by enemies. The damage is applied in the game of the player who was hit.
    public static void DamagePlayer(Transform target, float amount)
    {
        var player = target.GetComponent<NetworkPlayerSetup>();
        if (player != null && player.Object != null && player.Object.IsValid) player.Rpc_TakeDamage(amount);
        else DamageMyHud(amount);
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    void Rpc_TakeDamage(float amount) { DamageMyHud(amount); }

    static void DamageMyHud(float amount)
    {
        var hud = FindAnyObjectByType<PlayerHUDManager>();
        if (hud != null) hud.TakeDamage(amount);
    }
}
