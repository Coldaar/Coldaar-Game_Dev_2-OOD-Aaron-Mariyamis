using UnityEngine;

public class Archer : Enemy
{
	[SerializeField] private GameObject projectilePrefab;
	[SerializeField] private Transform firePoint;
	[SerializeField, Min(0.1f)] private float shootingRange = 7f;

	public GameObject ProjectilePrefab => projectilePrefab;
	protected override float EngagementRange => shootingRange;

	protected override void AttackTarget(Player target)
	{
		TriggerAttackAnimation();
		if (projectilePrefab == null) projectilePrefab = Resources.Load<GameObject>("ArrowProjectile");
		if (projectilePrefab == null)
		{
			Debug.LogError("Archer projectile prefab is missing from Assets/Resources.", this);
			return;
		}

		float facingDirection = target.transform.position.x < transform.position.x ? -1f : 1f;
		Vector3 spawnPosition = firePoint != null
			? firePoint.position
			: transform.position + Vector3.right * facingDirection * 0.5f;
		GameObject projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
		Arrow arrow = projectile.GetComponent<Arrow>();
		if (arrow == null)
		{
			Destroy(projectile);
			Debug.LogError("Archer projectile prefab has no Arrow component.", this);
			return;
		}

		arrow.Launch(this, target);
	}
}