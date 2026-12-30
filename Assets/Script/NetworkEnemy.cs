using System;
using System.Collections;
using Fusion;
using UnityEngine;

// Goes on each enemy in the scene, beside EnemyAI or BlackEnemy.
// The room owner's game runs the enemy. Everyone else sees a synced copy.
// Without a room (offline) the enemy works as before.
public class NetworkEnemy : NetworkBehaviour, IStateAuthorityChanged
{
    [Networked] public int DamageTaken { get; set; }
    [Networked] float Distance { get; set; }
    [Networked] TickTimer RemoveTimer { get; set; }
    [Networked, OnChangedRender(nameof(OnDeadChanged))] public NetworkBool Dead { get; set; }

    public event Action<int> Damaged;   // runs only on the room owner
    public event Action Died;           // runs on everyone else

    Animator anim;

    public bool IsOnline => Object != null && Object.IsValid;

    // True when this game should run the AI.
    public bool IsOwner => IsOnline ? HasStateAuthority : NetworkRunner.Instances.Count == 0;

    void Awake()
    {
        anim = GetComponent<Animator>();
        if (anim == null) anim = GetComponentInChildren<Animator>();
    }

    public override void Spawned() { UpdateBody(); }
    public void StateAuthorityChanged() { UpdateBody(); }

    // Physics only runs on the owner, otherwise it fights with the synced position.
    void UpdateBody()
    {
        var body = GetComponent<Rigidbody>();
        if (body != null) body.isKinematic = !HasStateAuthority || Dead;
    }

    public override void FixedUpdateNetwork()
    {
        if (!HasStateAuthority) return;
        if (anim != null) Distance = anim.GetFloat("Distance");
        if (Dead && RemoveTimer.Expired(Runner)) Runner.Despawn(Object);
    }

    public override void Render()
    {
        if (!HasStateAuthority && anim != null) anim.SetFloat("Distance", Distance);
    }

    void OnDeadChanged()
    {
        if (Dead && !HasStateAuthority) Died?.Invoke();
    }

    // Called by the owner when the enemy dies.
    public void MarkDead(float removeAfter)
    {
        Dead = true;
        RemoveTimer = TickTimer.CreateFromSeconds(Runner, removeAfter);
    }

    // Called by the owner so the animation also plays for everyone else.
    public void SendTrigger(string trigger, int attackType = -1)
    {
        if (IsOnline && HasStateAuthority) Rpc_Trigger(Animator.StringToHash(trigger), attackType);
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.Proxies)]
    void Rpc_Trigger(int trigger, int attackType)
    {
        if (anim == null) return;
        if (attackType >= 0) anim.SetInteger("AttackType", attackType);
        anim.SetTrigger(trigger);
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void Rpc_Damage(int damage) { Damaged?.Invoke(damage); }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void Rpc_Push(Vector3 direction, float power, float duration)
    {
        StartCoroutine(Push(direction, power, duration));
    }

    IEnumerator Push(Vector3 direction, float power, float duration)
    {
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            transform.position += direction * power * Time.deltaTime;
            yield return null;
        }
    }
}
