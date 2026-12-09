using UnityEngine;
using UnityEngine.Serialization;

public class PlayerAnimation : MonoBehaviour
{
	[SerializeField] private Animator animator;
	[SerializeField] private RuntimeAnimatorController animatorController;
	[FormerlySerializedAs("blockAnimation")]
	[SerializeField] private AnimationClip guardAnimation;

	private SpriteRenderer spriteRenderer;
	private Color spriteColor;
	private bool attackTwoNext;
	private bool isBlocking;
	private bool isInvulnerable;
	private float guardAnimationTime;
	private float blockImpactTimer;

	private const float BlockImpactDuration = 0.2f;

	public bool IsBlocking => isBlocking;

	private void Awake()
	{
		spriteRenderer = GetComponent<SpriteRenderer>();
		if (spriteRenderer != null) spriteColor = spriteRenderer.color;
		if (animator == null) animator = GetComponent<Animator>();
		if (animator == null) animator = gameObject.AddComponent<Animator>();
		if (animatorController != null)
		{
			animator.runtimeAnimatorController = animatorController;
		}

		if (guardAnimation == null)
		{
			Debug.LogError("Player guard animation is not assigned.", this);
		}
	}

	private void LateUpdate()
	{
		if (isBlocking && guardAnimation != null && guardAnimation.length > 0f)
		{
			guardAnimationTime = Mathf.Min(guardAnimationTime + Time.deltaTime, guardAnimation.length);
			guardAnimation.SampleAnimation(gameObject, guardAnimationTime);
		}
		else
		{
			guardAnimationTime = 0f;
		}

		if (blockImpactTimer > 0f)
		{
			blockImpactTimer = Mathf.Max(0f, blockImpactTimer - Time.deltaTime);
		}

		float impactPulse = blockImpactTimer > 0f
			? Mathf.Sin((1f - blockImpactTimer / BlockImpactDuration) * Mathf.PI)
			: 0f;
		if (spriteRenderer != null)
		{
			Color color = Color.Lerp(spriteColor, new Color(1f, 0.82f, 0.35f), impactPulse);
			if (isInvulnerable && Mathf.FloorToInt(Time.time * 12f) % 2 == 0)
			{
				color.a = 0.35f;
			}
			spriteRenderer.color = color;
		}
	}

	public void UpdateMovement(float horizontalInput, float verticalVelocity, bool isGrounded, bool isWallHanging)
	{
		if (spriteRenderer != null)
		{
			if (horizontalInput < -0.01f) spriteRenderer.flipX = true;
			if (horizontalInput > 0.01f) spriteRenderer.flipX = false;
		}

		if (animator != null)
		{
			animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
			animator.SetFloat("VerticalVelocity", verticalVelocity);
			animator.SetBool("IsGrounded", isGrounded);
			animator.SetBool("IsWallHanging", isWallHanging);
		}
	}

	public void SetBlocking(bool blocking)
	{
		if (isBlocking == blocking) return;
		isBlocking = blocking;
		guardAnimationTime = 0f;
	}

	public bool TryBlockDamage()
	{
		if (!isBlocking) return false;
		blockImpactTimer = BlockImpactDuration;
		return true;
	}

	public void SetInvulnerable(bool invulnerable)
	{
		isInvulnerable = invulnerable;
	}

	public void SetWallHanging(bool wallHanging)
	{
		if (animator != null) animator.SetBool("IsWallHanging", wallHanging);
	}

	public void TriggerJump()
	{
		if (animator != null) animator.SetTrigger("Jump");
	}

	public void TriggerAttack()
	{
		if (animator == null) return;
		animator.SetTrigger(attackTwoNext ? "Attack2" : "Attack");
		attackTwoNext = !attackTwoNext;
	}

	public void TriggerDamage()
	{
		if (HasTrigger("Damage")) animator.SetTrigger("Damage");
	}

	public void TriggerDeath()
	{
		if (animator == null) return;

		animator.ResetTrigger("Damage");
		animator.ResetTrigger("Attack");
		animator.ResetTrigger("Attack2");
		animator.ResetTrigger("Jump");
		if (HasTrigger("Death")) animator.SetTrigger("Death");
	}

	private bool HasTrigger(string parameterName)
	{
		if (animator == null) return false;

		foreach (AnimatorControllerParameter parameter in animator.parameters)
		{
			if (parameter.name == parameterName && parameter.type == AnimatorControllerParameterType.Trigger)
			{
				return true;
			}
		}

		return false;
	}
}
