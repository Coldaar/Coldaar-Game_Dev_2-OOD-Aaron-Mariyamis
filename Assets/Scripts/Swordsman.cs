using UnityEngine;

public class Swordsman : Enemy
{
	[SerializeField, Min(1)] private int comboAttackCount = 3;
	[SerializeField, Min(0f)] private float comboResetTime = 0.75f;
	[SerializeField, Range(0f, 1f)] private float attackImpactNormalizedTime = 0.33f;

	private Player pendingAttackTarget;
	private float attackRequestedAt;

	public int ComboAttackCount => comboAttackCount;
	public float ComboResetTime => comboResetTime;

	protected override void Update()
	{
		base.Update();
		ResolveAttackImpact();
	}

	protected override void AttackTarget(Player player)
	{
		pendingAttackTarget = player;
		attackRequestedAt = Time.time;
		TriggerAttackAnimation();
	}

	private void ResolveAttackImpact()
	{
		if (IsStunned)
		{
			pendingAttackTarget = null;
			return;
		}

		if (pendingAttackTarget == null || !pendingAttackTarget.IsAlive)
		{
			pendingAttackTarget = null;
			return;
		}

		if (CharacterAnimator == null)
		{
			ApplyAttackDamage(pendingAttackTarget, AttackDamage);
			pendingAttackTarget = null;
			return;
		}

		AnimatorStateInfo attackState = CharacterAnimator.GetCurrentAnimatorStateInfo(0);
		if (attackState.IsName("Base Layer.Attack")
			&& attackState.normalizedTime >= attackImpactNormalizedTime)
		{
			ApplyAttackDamage(pendingAttackTarget, AttackDamage);
			pendingAttackTarget = null;
		}
		else if (Time.time - attackRequestedAt > 1.5f)
		{
			pendingAttackTarget = null;
		}
	}
}