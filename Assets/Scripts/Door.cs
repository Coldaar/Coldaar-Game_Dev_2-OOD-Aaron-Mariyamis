using UnityEngine;

public class Door : Interactable
{
	[SerializeField] private bool isLocked;
	[SerializeField] private bool startsOpen;
	[SerializeField] private string requiredKeyId;
	[SerializeField] private SpriteRenderer doorSpriteRenderer;
	[SerializeField] private Collider2D blockingCollider;
	[SerializeField] private Sprite closedSprite;
	[SerializeField] private Sprite openSprite;
	[SerializeField] private string blockingEnemyTag = "Enemy";
	[SerializeField, Min(0.1f)] private float enemyCheckInterval = 0.25f;
	[SerializeField] private int foregroundSortingOrder = 5;

	private bool isOpen;
	private float nextEnemyCheckTime;

	public bool IsLocked => isLocked;
	public bool StartsOpen => startsOpen;
	public string RequiredKeyId => requiredKeyId;
	public bool IsOpen => isOpen;

	private void Awake()
	{
		if (doorSpriteRenderer == null) doorSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
		if (blockingCollider == null) blockingCollider = GetComponent<Collider2D>();

		if (doorSpriteRenderer == null || blockingCollider == null
			|| closedSprite == null || openSprite == null)
		{
			Debug.LogError("Door needs a SpriteRenderer, blocking Collider2D, and open/closed sprites.", this);
			enabled = false;
			return;
		}

		doorSpriteRenderer.sortingOrder = foregroundSortingOrder;
		UpdateDoorState();
	}

	private void Update()
	{
		if (Time.time < nextEnemyCheckTime) return;

		nextEnemyCheckTime = Time.time + enemyCheckInterval;
		UpdateDoorState();
	}

	private void UpdateDoorState()
	{
		bool enemiesRemain = HasLivingEnemies();
		isLocked = enemiesRemain;
		isOpen = !enemiesRemain;
		doorSpriteRenderer.sprite = isOpen ? openSprite : closedSprite;
		blockingCollider.enabled = !isOpen;
	}

	private bool HasLivingEnemies()
	{
		GameObject[] enemies = GameObject.FindGameObjectsWithTag(blockingEnemyTag);
		foreach (GameObject enemyObject in enemies)
		{
			Enemy enemy = enemyObject.GetComponentInParent<Enemy>();
			if (enemy == null || enemy.IsAlive) return true;
		}

		return false;
	}

	private void OnValidate()
	{
		enemyCheckInterval = Mathf.Max(0.1f, enemyCheckInterval);
	}
}