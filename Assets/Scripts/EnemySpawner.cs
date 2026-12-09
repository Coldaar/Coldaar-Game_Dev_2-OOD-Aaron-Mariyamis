using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : GameManager
{
	[SerializeField] private bool spawnMacemen = true;
	[SerializeField] private bool spawnArchers = true;
	[SerializeField] private Swordsman macemanPrefab;
	[SerializeField] private Archer archerPrefab;
	[SerializeField] private Transform[] spawnPoints;
	[SerializeField, Min(0.1f)] private float spawnInterval = 5f;
	[SerializeField, Min(1)] private int enemiesPerWave = 3;
	[SerializeField, Min(1)] private int maxWaves = 3;
	[SerializeField, Min(0.1f)] private float timeBetweenWaves = 10f;
	[SerializeField, Min(1)] private int maxAliveEnemies = 4;

	private readonly HashSet<Enemy> spawnedEnemies = new HashSet<Enemy>();
	private bool spawnMacemanNext = true;
	private Coroutine spawnRoutine;
	private int completedWaves;
	private int enemiesSpawnedInCurrentWave;
	private int totalEnemiesSpawned;
	private float nextSpawnTime;
	private float nextWaveTime;
	private bool isFinished;
	private bool isActivated;

	protected override void Awake()
	{
		base.Awake();
		LoadMissingPrefabs();
		if ((!spawnMacemen || macemanPrefab == null)
			&& (!spawnArchers || archerPrefab == null))
		{
			Debug.LogError("EnemySpawner needs at least one enabled enemy prefab.", this);
			DeactivateSpawner();
		}
	}

	public void Activate()
	{
		if (isFinished || isActivated) return;

		if (!gameObject.activeSelf) gameObject.SetActive(true);
		if (!enabled) enabled = true;
		if (!isActiveAndEnabled || isFinished) return;

		isActivated = true;
		if (spawnRoutine == null)
		{
			spawnRoutine = StartCoroutine(SpawnWaves());
		}
	}

	private IEnumerator SpawnWaves()
	{
		yield return null;

		while (!isFinished && isActivated)
		{
			float waitTime = enemiesSpawnedInCurrentWave == 0 && completedWaves > 0
				? nextWaveTime - Time.time
				: totalEnemiesSpawned > 0 ? nextSpawnTime - Time.time : 0f;
			if (waitTime > 0f)
			{
				yield return new WaitForSeconds(waitTime);
			}

			RemoveInactiveEnemies();
			if (spawnedEnemies.Count >= maxAliveEnemies)
			{
				nextSpawnTime = Time.time + spawnInterval;
				yield return new WaitForSeconds(spawnInterval);
				continue;
			}

			if (SpawnEnemy() == null)
			{
				yield return new WaitForSeconds(spawnInterval);
			}
		}

		spawnRoutine = null;
	}

	private void OnDisable()
	{
		if (spawnRoutine != null)
		{
			StopCoroutine(spawnRoutine);
			spawnRoutine = null;
		}

		if (!isFinished) isActivated = false;
	}

	public Enemy SpawnEnemy()
	{
		if (isFinished || !isActivated) return null;

		RemoveInactiveEnemies();
		if (spawnedEnemies.Count >= maxAliveEnemies) return null;

		bool canSpawnMaceman = spawnMacemen && macemanPrefab != null;
		bool canSpawnArcher = spawnArchers && archerPrefab != null;
		if (!canSpawnMaceman && !canSpawnArcher) return null;

		bool spawnMaceman = canSpawnMaceman && (!canSpawnArcher || spawnMacemanNext);
		Transform spawnPoint = GetSpawnPoint();
		Vector3 position = spawnPoint != null ? spawnPoint.position : transform.position;
		Quaternion rotation = spawnPoint != null ? spawnPoint.rotation : transform.rotation;

		Enemy enemy = spawnMaceman
			? Instantiate(macemanPrefab, position, rotation)
			: Instantiate(archerPrefab, position, rotation);

		spawnedEnemies.Add(enemy);
		spawnMacemanNext = !spawnMaceman;
		totalEnemiesSpawned++;
		enemiesSpawnedInCurrentWave++;
		nextSpawnTime = Time.time + spawnInterval;
		if (enemiesSpawnedInCurrentWave >= enemiesPerWave)
		{
			completedWaves++;
			enemiesSpawnedInCurrentWave = 0;
			if (completedWaves >= maxWaves)
			{
				DeactivateSpawner();
			}
			else
			{
				nextWaveTime = Time.time + timeBetweenWaves;
			}
		}

		return enemy;
	}

	private void LoadMissingPrefabs()
	{
		if (spawnMacemen && macemanPrefab == null)
		{
			macemanPrefab = LoadPrefab<Swordsman>("Maceman");
		}

		if (spawnArchers && archerPrefab == null)
		{
			archerPrefab = LoadPrefab<Archer>("Archer");
		}
	}

	private T LoadPrefab<T>(string resourceName) where T : Enemy
	{
		GameObject prefab = Resources.Load<GameObject>(resourceName);
		if (prefab == null)
		{
			Debug.LogError("Enemy prefab not found at Assets/Resources/" + resourceName + ".prefab.", this);
			return null;
		}

		T enemy = prefab.GetComponent<T>();
		if (enemy == null)
		{
			Debug.LogError("Enemy prefab " + resourceName + " is missing its " + typeof(T).Name + " component.", prefab);
		}

		return enemy;
	}

	private Transform GetSpawnPoint()
	{
		if (spawnPoints == null || spawnPoints.Length == 0) return null;

		int firstIndex = Random.Range(0, spawnPoints.Length);
		for (int offset = 0; offset < spawnPoints.Length; offset++)
		{
			Transform point = spawnPoints[(firstIndex + offset) % spawnPoints.Length];
			if (point != null) return point;
		}

		return null;
	}

	private void RemoveInactiveEnemies()
	{
		spawnedEnemies.RemoveWhere(enemy => enemy == null || !enemy.IsAlive);
	}

	private void DeactivateSpawner()
	{
		if (isFinished) return;

		isFinished = true;
		isActivated = false;
		enabled = false;
	}

	private void OnValidate()
	{
		spawnInterval = Mathf.Max(0.1f, spawnInterval);
		enemiesPerWave = Mathf.Max(1, enemiesPerWave);
		maxWaves = Mathf.Max(1, maxWaves);
		timeBetweenWaves = Mathf.Max(0.1f, timeBetweenWaves);
		maxAliveEnemies = Mathf.Max(1, maxAliveEnemies);
	}

	private void OnDrawGizmosSelected()
	{
		if (spawnPoints == null || spawnPoints.Length == 0)
		{
			return;
		}

		foreach (Transform point in spawnPoints)
		{
			if (point != null) Gizmos.DrawWireSphere(point.position, 0.25f);
		}
	}
}
