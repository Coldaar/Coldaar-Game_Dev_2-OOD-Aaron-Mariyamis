using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public abstract class Enemy : NPC
{
	[SerializeField, Min(0f)] private float movementSpeed = 3f;
	[SerializeField, Min(0f)] private float detectionRange = 6f;
	[SerializeField, Min(0f)] private float attackRange = 1.5f;
	[SerializeField, Min(0f)] private float attackDamage = 10f;
	[SerializeField, Min(0.01f)] private float attackCooldown = 1f;
	[SerializeField, Min(0f)] private float stunDuration = 1f;
	[SerializeField] private Player target;
	[SerializeField, Min(0.1f)] private float targetSearchInterval = 1f;

	private Rigidbody2D body;
	private Collider2D bodyCollider;
	private Animator animator;
	private SpriteRenderer spriteRenderer;
	private Collider2D targetCollider;
	private float nextAttackTime;
	private float nextTargetSearchTime;
	private float moveDirection;
	private float stunnedUntil;

	public Player Target => target;
	public float MovementSpeed => movementSpeed;
	public float DetectionRange => detectionRange;
	public float AttackRange => attackRange;
	public float AttackDamage => attackDamage;
	public float AttackCooldown => attackCooldown;
	public float StunDuration => stunDuration;
	public bool IsStunned => Time.time < stunnedUntil;
	protected Animator CharacterAnimator => animator;

	protected virtual float EngagementRange => attackRange;

	protected override void Awake()
	{
		base.Awake();
		body = GetComponent<Rigidbody2D>();
		bodyCollider = GetComponent<Collider2D>();
		animator = GetComponentInChildren<Animator>();
		spriteRenderer = GetComponentInChildren<SpriteRenderer>();
		RefreshTarget();
	}

	protected virtual void Update()
	{
		if (!IsAlive) return;
		if (IsStunned)
		{
			moveDirection = 0f;
			SetAnimatorSpeed(0f);
			return;
		}

		if (target == null || !target.IsAlive)
		{
			RefreshTarget();
		}

		if (target == null || !target.IsAlive)
		{
			moveDirection = 0f;
			SetAnimatorSpeed(0f);
			return;
		}

		Vector2 offset = target.transform.position - transform.position;
		float distance = bodyCollider != null && targetCollider != null
			? Mathf.Max(0f, bodyCollider.Distance(targetCollider).distance)
			: offset.magnitude;
		bool withinDetectionRange = distance <= detectionRange;
		moveDirection = withinDetectionRange && distance > EngagementRange
			? Mathf.Sign(offset.x)
			: 0f;

		if (spriteRenderer != null && Mathf.Abs(offset.x) > 0.01f)
		{
			spriteRenderer.flipX = offset.x < 0f;
		}

		SetAnimatorSpeed(Mathf.Abs(moveDirection) * movementSpeed);

		if (withinDetectionRange && distance <= EngagementRange && Time.time >= nextAttackTime)
		{
			nextAttackTime = Time.time + attackCooldown;
			AttackTarget(target);
		}
	}

	protected virtual void FixedUpdate()
	{
		if (!IsAlive || body == null || !body.simulated) return;

		Vector2 velocity = body.linearVelocity;
		velocity.x = IsStunned ? 0f : moveDirection * movementSpeed;
		body.linearVelocity = velocity;
	}

	public override bool TakeDamage(float damage)
	{
		bool tookDamage = base.TakeDamage(damage);
		if (tookDamage && IsAlive)
		{
			if (!TrySetAnimatorTrigger("Hit")) TrySetAnimatorTrigger("Damage");
		}

		return tookDamage;
	}

	protected virtual void AttackTarget(Player player)
	{
		TriggerAttackAnimation();
		ApplyAttackDamage(player, attackDamage);
	}

	protected void ApplyAttackDamage(Player player, float damage)
	{
		if (player == null) return;

		player.TakeDamage(damage, transform.position);
		if (player.WasLastDamageBlocked) Stun();
	}

	public void Stun()
	{
		if (!IsAlive || stunDuration <= 0f) return;

		stunnedUntil = Time.time + stunDuration;
		moveDirection = 0f;
		if (body != null)
		{
			Vector2 velocity = body.linearVelocity;
			velocity.x = 0f;
			body.linearVelocity = velocity;
		}

		SetAnimatorSpeed(0f);
		if (!TrySetAnimatorTrigger("Hit")) TrySetAnimatorTrigger("Damage");
	}

	protected virtual void TriggerAttackAnimation()
	{
		if (TrySetAnimatorTrigger("Attack")) return;
		if (TrySetAnimatorTrigger("Shoot")) return;
		if (TrySetAnimatorTrigger("AttackA")) return;
		TrySetAnimatorTrigger("AttackB");
	}

	protected bool TrySetAnimatorTrigger(string parameterName)
	{
		if (animator == null) return false;

		foreach (AnimatorControllerParameter parameter in animator.parameters)
		{
			if (parameter.name == parameterName && parameter.type == AnimatorControllerParameterType.Trigger)
			{
				animator.SetTrigger(parameterName);
				return true;
			}
		}

		return false;
	}

	protected override void OnDeath()
	{
		moveDirection = 0f;
		SetAnimatorSpeed(0f);
		TrySetAnimatorTrigger("Die");

		foreach (Collider2D hitbox in GetComponentsInChildren<Collider2D>())
		{
			hitbox.enabled = false;
		}

		if (body != null)
		{
			body.linearVelocity = Vector2.zero;
			body.simulated = false;
		}
	}

	private void RefreshTarget()
	{
		if (Time.time < nextTargetSearchTime) return;

		nextTargetSearchTime = Time.time + targetSearchInterval;
		if (target == null || !target.IsAlive)
		{
			target = FindFirstObjectByType<Player>();
		}

		targetCollider = target != null ? target.GetComponent<Collider2D>() : null;
	}

	private void SetAnimatorSpeed(float speed)
	{
		if (animator == null) return;

		foreach (AnimatorControllerParameter parameter in animator.parameters)
		{
			if (parameter.name == "Speed" && parameter.type == AnimatorControllerParameterType.Float)
			{
				animator.SetFloat("Speed", speed);
				return;
			}
		}
	}
}