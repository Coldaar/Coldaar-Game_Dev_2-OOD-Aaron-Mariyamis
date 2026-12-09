using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Arrow : MonoBehaviour
{
	[SerializeField, Min(0.1f)] private float damage = 8f;
	[SerializeField, Min(0.1f)] private float speed = 10f;
	[SerializeField, Min(0.1f)] private float lifetime = 5f;

	private Rigidbody2D body;
	private Enemy owner;
	private Player target;
	private float lifetimeRemaining;
	private bool launched;
	private bool spent;

	public float Damage => damage;

	private void Awake()
	{
		body = GetComponent<Rigidbody2D>();
	}

	public void Launch(Enemy firingEnemy, Player intendedTarget)
	{
		if (firingEnemy == null || intendedTarget == null)
		{
			Debug.LogError("Arrow launch requires both an enemy owner and a player target.", this);
			Destroy(gameObject);
			return;
		}

		owner = firingEnemy;
		target = intendedTarget;
		lifetimeRemaining = lifetime;
		launched = true;

		Vector2 direction = (target.transform.position - transform.position).normalized;
		if (direction == Vector2.zero)
		{
			direction = Vector2.right;
		}

		body.linearVelocity = direction * speed;
		body.rotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
	}

	private void Update()
	{
		if (!launched || spent) return;

		lifetimeRemaining -= Time.deltaTime;
		if (lifetimeRemaining <= 0f)
		{
			spent = true;
			Destroy(gameObject);
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (!launched || spent) return;

		Enemy hitEnemy = other.GetComponentInParent<Enemy>();
		if (hitEnemy != null && hitEnemy == owner) return;

		Player hitPlayer = other.GetComponentInParent<Player>();
		if (hitPlayer != null)
		{
			if (hitPlayer == target)
			{
				hitPlayer.TakeDamage(damage, transform.position);
				if (hitPlayer.WasLastDamageBlocked && owner != null) owner.Stun();
			}
			spent = true;
			Destroy(gameObject);
			return;
		}

		if (other.isTrigger) return;

		spent = true;
		Destroy(gameObject);
	}
}
