using UnityEngine;

public class Shieldman : Enemy
{
	[SerializeField, Range(0f, 1f)] private float damageReduction = 0.75f;
	[SerializeField, Min(0f)] private float shieldDurability = 100f;

	public float DamageReduction => damageReduction;
	public float ShieldDurability => shieldDurability;
}