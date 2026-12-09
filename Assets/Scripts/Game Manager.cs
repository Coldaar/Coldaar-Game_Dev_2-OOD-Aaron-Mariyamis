using UnityEngine;

public class GameManager : MonoBehaviour
{
	[SerializeField] private bool activatesSpawnersInRegion;
	[SerializeField] private BoxCollider2D spawnerActivationRegion;

	protected virtual void Awake()
	{
		if (!activatesSpawnersInRegion) return;

		if (spawnerActivationRegion == null)
		{
			spawnerActivationRegion = GetComponent<BoxCollider2D>();
		}

		if (spawnerActivationRegion == null)
		{
			Debug.LogError("Spawn region GameManager requires a BoxCollider2D.", this);
			enabled = false;
			return;
		}

		spawnerActivationRegion.isTrigger = true;
	}

	protected virtual void OnTriggerEnter2D(Collider2D other)
	{
		if (!activatesSpawnersInRegion) return;

		Player player = other.GetComponentInParent<Player>();
		if (player == null || !player.IsAlive || spawnerActivationRegion == null) return;

		EnemySpawner[] spawners = FindObjectsByType<EnemySpawner>(
			FindObjectsInactive.Include,
			FindObjectsSortMode.None);
		foreach (EnemySpawner spawner in spawners)
		{
			if (spawner == null || !spawnerActivationRegion.OverlapPoint(spawner.transform.position)) continue;

			spawner.Activate();
		}
	}
}
