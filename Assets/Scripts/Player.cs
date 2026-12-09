using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement), typeof(PlayerAnimation), typeof(PlayerHealthBar))]
public class Player : Character
{
	private PlayerMovement movement;
	private PlayerAnimation playerAnimation;
	private float horizontalInput;
	private int facingDirection = 1;

	[SerializeField, Min(0f)] private float meleeDamage = 20f;
	[SerializeField, Min(0.1f)] private float meleeRange = 1.25f;
	[SerializeField, Min(0.1f)] private float meleeHeight = 1f;
	[SerializeField, Min(0f)] private float invulnerabilityDuration = 1f;
	[SerializeField, Min(0f)] private float knockbackHorizontalForce = 6f;
	[SerializeField, Min(0f)] private float knockbackVerticalForce = 2.5f;
	[SerializeField, Min(0f)] private float knockbackControlLockDuration = 0.25f;
	[SerializeField, Min(0f)] private float blockHealAmount = 5f;

	private float invulnerableUntil;

	public bool IsInvulnerable => Time.time < invulnerableUntil;
	public bool WasLastDamageBlocked { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		movement = GetComponent<PlayerMovement>();
		playerAnimation = GetComponent<PlayerAnimation>();
		if (GetComponent<PlayerHealthBar>() == null) gameObject.AddComponent<PlayerHealthBar>();
	}

	private void Update()
	{
		if (!IsAlive)
		{
			movement.SetMovementLocked(false);
			movement.ProcessInput(0f);
			playerAnimation.SetBlocking(false);
			playerAnimation.SetInvulnerable(false);
			return;
		}

		Mouse mouse = Mouse.current;
		bool isGuarding = mouse != null && mouse.rightButton.isPressed;
		playerAnimation.SetBlocking(isGuarding);
		movement.SetMovementLocked(isGuarding);

		horizontalInput = 0f;
		Keyboard keyboard = Keyboard.current;
		if (keyboard != null)
		{
			if (keyboard.aKey.isPressed) horizontalInput -= 1f;
			if (keyboard.dKey.isPressed) horizontalInput += 1f;
		}

		Gamepad gamepad = Gamepad.current;
		if (gamepad != null)
		{
			horizontalInput += gamepad.leftStick.ReadValue().x;
		}

		horizontalInput = Mathf.Clamp(horizontalInput, -1f, 1f);
		if (isGuarding) horizontalInput = 0f;
		if (horizontalInput < -0.01f) facingDirection = -1;
		else if (horizontalInput > 0.01f) facingDirection = 1;
		movement.ProcessInput(horizontalInput);

		if (!isGuarding && keyboard != null)
		{
			if (keyboard.spaceKey.wasPressedThisFrame) RequestJump();
			if (keyboard.jKey.wasPressedThisFrame) RequestAttack();
		}

		if (!isGuarding && gamepad != null)
		{
			if (gamepad.buttonSouth.wasPressedThisFrame) RequestJump();
			if (gamepad.rightShoulder.wasPressedThisFrame) RequestAttack();
		}

		if (!isGuarding && mouse != null && mouse.leftButton.wasPressedThisFrame)
		{
			RequestAttack();
		}

		playerAnimation.UpdateMovement(
			horizontalInput,
			movement.VerticalVelocity,
			movement.IsGrounded,
			movement.IsWallHanging);
		playerAnimation.SetInvulnerable(IsInvulnerable);
	}

	public void SetWallHanging(bool wallHanging)
	{
		movement.SetWallHanging(wallHanging);
		playerAnimation.SetWallHanging(wallHanging);
	}

	public bool TryBlockDamage()
	{
		return playerAnimation.TryBlockDamage();
	}

	public override bool TakeDamage(float damage)
	{
		Vector2 defaultSource = (Vector2)transform.position + Vector2.right * facingDirection;
		return TakeDamage(damage, defaultSource);
	}

	public override bool TakeDamage(float damage, Vector2 sourcePosition)
	{
		WasLastDamageBlocked = false;
		if (damage <= 0f || !IsAlive) return false;
		if (playerAnimation != null && playerAnimation.TryBlockDamage())
		{
			WasLastDamageBlocked = true;
			Heal(blockHealAmount);
			return false;
		}
		if (IsInvulnerable) return false;

		if (!base.TakeDamage(damage)) return false;
		if (!IsAlive) return true;

		invulnerableUntil = Time.time + invulnerabilityDuration;
		int knockbackDirection = sourcePosition.x < transform.position.x
			? 1
			: sourcePosition.x > transform.position.x
				? -1
				: -facingDirection;
		movement.ApplyKnockback(
			knockbackDirection,
			knockbackHorizontalForce,
			knockbackVerticalForce,
			knockbackControlLockDuration);
		playerAnimation.TriggerDamage();
		playerAnimation.SetInvulnerable(true);
		return true;
	}

	protected override void OnDeath()
	{
		base.OnDeath();
		if (movement != null)
		{
			movement.SetMovementLocked(false);
			movement.ProcessInput(0f);
		}
		if (playerAnimation != null)
		{
			playerAnimation.SetBlocking(false);
			playerAnimation.SetInvulnerable(false);
			playerAnimation.TriggerDeath();
		}
	}

	private void RequestAttack()
	{
		if (playerAnimation.IsBlocking) return;

		playerAnimation.TriggerAttack();

		Vector2 hitboxSize = new Vector2(meleeRange, meleeHeight);
		Vector2 hitboxCenter = (Vector2)transform.position
			+ Vector2.right * facingDirection * (meleeRange * 0.5f);
		Collider2D[] hitColliders = Physics2D.OverlapBoxAll(hitboxCenter, hitboxSize, 0f);

		Enemy closestEnemy = null;
		float closestDistanceSquared = float.MaxValue;
		foreach (Collider2D hitCollider in hitColliders)
		{
			Enemy enemy = hitCollider.GetComponentInParent<Enemy>();
			if (enemy == null || !enemy.IsAlive) continue;

			float distanceSquared = ((Vector2)enemy.transform.position - hitboxCenter).sqrMagnitude;
			if (distanceSquared < closestDistanceSquared)
			{
				closestDistanceSquared = distanceSquared;
				closestEnemy = enemy;
			}
		}

		if (closestEnemy != null) closestEnemy.TakeDamage(meleeDamage);
	}

	private void RequestJump()
	{
		if (playerAnimation.IsBlocking) return;

		if (movement.RequestJump())
		{
			playerAnimation.TriggerJump();
		}
	}
}
