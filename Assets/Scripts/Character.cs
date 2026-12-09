using UnityEngine;

public abstract class Character : MonoBehaviour
{
	[SerializeField, Min(1f)] private float maxHealth = 100f;

	private float currentHealth;

	public float MaxHealth => maxHealth;
	public float CurrentHealth => currentHealth;
	public bool IsAlive => currentHealth > 0f;

	protected virtual void Awake()
	{
		currentHealth = maxHealth;
	}

	public virtual bool TakeDamage(float damage)
	{
		if (damage <= 0f || !IsAlive) return false;

		currentHealth = Mathf.Max(0f, currentHealth - damage);
		if (!IsAlive) OnDeath();
		return true;
	}

	public virtual bool TakeDamage(float damage, Vector2 sourcePosition)
	{
		return TakeDamage(damage);
	}

	public void Heal(float amount)
	{
		if (amount <= 0f || !IsAlive) return;

		currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
	}

	protected virtual void OnDeath()
	{
	}
}