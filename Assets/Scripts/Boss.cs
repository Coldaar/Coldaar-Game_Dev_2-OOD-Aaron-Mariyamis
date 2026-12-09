using UnityEngine;

public class Boss : Enemy
{
	[SerializeField, Min(0f)] private float specialAttackDamage = 25f;
	[SerializeField, Min(0.01f)] private float specialAttackCooldown = 3f;
	[SerializeField, Range(0.01f, 0.99f)] private float phaseChangeHealthRatio = 0.5f;
	[SerializeField, Range(6, 24)] private int deathFragmentCount = 14;
	[SerializeField, Min(0.1f)] private float deathFragmentLifetime = 2f;

	private float nextSpecialAttackTime;
	private Player chargingTarget;
	private static Sprite[] rockFragmentSprites;

	private static readonly Vector2[][] RockShapes =
	{
		new[] { new Vector2(2, 2), new Vector2(7, 1), new Vector2(14, 5), new Vector2(12, 12), new Vector2(6, 15), new Vector2(1, 10) },
		new[] { new Vector2(1, 5), new Vector2(5, 1), new Vector2(12, 3), new Vector2(15, 9), new Vector2(9, 14), new Vector2(3, 12) },
		new[] { new Vector2(3, 1), new Vector2(11, 2), new Vector2(15, 7), new Vector2(11, 14), new Vector2(4, 15), new Vector2(1, 8) },
		new[] { new Vector2(1, 4), new Vector2(8, 1), new Vector2(14, 4), new Vector2(13, 11), new Vector2(7, 15), new Vector2(2, 11) },
		new[] { new Vector2(2, 3), new Vector2(9, 1), new Vector2(15, 6), new Vector2(12, 13), new Vector2(5, 14), new Vector2(1, 9) },
		new[] { new Vector2(1, 6), new Vector2(4, 2), new Vector2(12, 1), new Vector2(15, 8), new Vector2(10, 14), new Vector2(3, 12) }
	};

	public float SpecialAttackDamage => specialAttackDamage;
	public float SpecialAttackCooldown => specialAttackCooldown;
	public float PhaseChangeHealthRatio => phaseChangeHealthRatio;

	protected override void Awake()
	{
		base.Awake();
		Rigidbody2D body = GetComponent<Rigidbody2D>();
		if (body != null) body.constraints |= RigidbodyConstraints2D.FreezeRotation;
	}

	public override bool TakeDamage(float damage)
	{
		bool tookDamage = base.TakeDamage(damage);
		if (tookDamage) chargingTarget = null;
		return tookDamage;
	}

	protected override void AttackTarget(Player player)
	{
		if (Time.time >= nextSpecialAttackTime)
		{
			nextSpecialAttackTime = Time.time + specialAttackCooldown;
			if (TrySetAnimatorTrigger("Charge"))
			{
				chargingTarget = player;
				return;
			}

			if (!TrySetAnimatorTrigger("AttackB")) TriggerAttackAnimation();
			ApplyAttackDamage(player, specialAttackDamage);
			return;
		}

		if (!TrySetAnimatorTrigger("AttackA")) TriggerAttackAnimation();
		ApplyAttackDamage(player, AttackDamage);
	}

	public void ApplyChargeAttackDamage()
	{
		Player target = chargingTarget;
		chargingTarget = null;

		if (!IsAlive || IsStunned || target == null || !target.IsAlive) return;
		ApplyAttackDamage(target, specialAttackDamage);
	}

	protected override void OnDeath()
	{
		chargingTarget = null;
		SpriteRenderer bossRenderer = GetComponentInChildren<SpriteRenderer>();
		SpawnRockFragments(bossRenderer);
		base.OnDeath();

		if (bossRenderer != null) bossRenderer.enabled = false;
		Destroy(gameObject, deathFragmentLifetime);
	}

	private void SpawnRockFragments(SpriteRenderer bossRenderer)
	{
		if (bossRenderer == null) return;

		Bounds bounds = bossRenderer.bounds;
		Sprite[] fragments = GetRockFragmentSprites();
		for (int i = 0; i < deathFragmentCount; i++)
		{
			GameObject fragment = new GameObject("Boss Rock Fragment");
			fragment.transform.position = new Vector3(
				Random.Range(bounds.min.x, bounds.max.x),
				Random.Range(bounds.min.y, bounds.max.y),
				bounds.center.z);
			fragment.transform.localScale = Vector3.one * Random.Range(0.55f, 1f);

			SpriteRenderer renderer = fragment.AddComponent<SpriteRenderer>();
			renderer.sprite = fragments[Random.Range(0, fragments.Length)];
			renderer.sortingLayerID = bossRenderer.sortingLayerID;
			renderer.sortingOrder = bossRenderer.sortingOrder + 1;

			Rigidbody2D fragmentBody = fragment.AddComponent<Rigidbody2D>();
			fragmentBody.gravityScale = 2f;
			fragmentBody.mass = 0.15f;
			fragmentBody.interpolation = RigidbodyInterpolation2D.Interpolate;
			fragmentBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

			CircleCollider2D fragmentCollider = fragment.AddComponent<CircleCollider2D>();
			fragmentCollider.radius = 0.35f;

			Vector2 direction = new Vector2(Random.Range(-1f, 1f), Random.Range(0.4f, 1f)).normalized;
			fragmentBody.linearVelocity = direction * Random.Range(2.5f, 4.5f);
			fragmentBody.AddTorque(Random.Range(-240f, 240f), ForceMode2D.Impulse);
			Destroy(fragment, deathFragmentLifetime);
		}
	}

	private static Sprite[] GetRockFragmentSprites()
	{
		if (rockFragmentSprites != null && rockFragmentSprites[0] != null) return rockFragmentSprites;

		rockFragmentSprites = new Sprite[RockShapes.Length];
		for (int variant = 0; variant < RockShapes.Length; variant++)
		{
			const int textureSize = 16;
			Color32[] pixels = new Color32[textureSize * textureSize];
			Color32 baseColor = new Color32(
				(byte)(86 + variant * 4),
				(byte)(35 + variant * 2),
				(byte)(46 + variant * 2),
				255);
			Color32 outlineColor = new Color32(34, 20, 29, 255);
			Color32 highlightColor = new Color32(132, 66, 66, 255);

			for (int y = 0; y < textureSize; y++)
			{
				for (int x = 0; x < textureSize; x++)
				{
					if (!IsInsideRock(x + 0.5f, y + 0.5f, RockShapes[variant])) continue;

					bool isEdge = !IsInsideRock(x - 0.5f, y + 0.5f, RockShapes[variant])
						|| !IsInsideRock(x + 1.5f, y + 0.5f, RockShapes[variant])
						|| !IsInsideRock(x + 0.5f, y - 0.5f, RockShapes[variant])
						|| !IsInsideRock(x + 0.5f, y + 1.5f, RockShapes[variant]);
					Color32 color = isEdge
						? outlineColor
						: y > 10 && x < 10 && (x + y + variant) % 4 == 0
							? highlightColor
							: baseColor;
					pixels[y * textureSize + x] = color;
				}
			}

			Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false)
			{
				filterMode = FilterMode.Point,
				wrapMode = TextureWrapMode.Clamp
			};
			texture.SetPixels32(pixels);
			texture.Apply(false, true);
			rockFragmentSprites[variant] = Sprite.Create(
				texture,
				new Rect(0f, 0f, textureSize, textureSize),
				new Vector2(0.5f, 0.5f),
				textureSize,
				0,
				SpriteMeshType.FullRect);
		}

		return rockFragmentSprites;
	}

	private static bool IsInsideRock(float x, float y, Vector2[] shape)
	{
		bool inside = false;
		for (int current = 0, previous = shape.Length - 1; current < shape.Length; previous = current++)
		{
			Vector2 a = shape[current];
			Vector2 b = shape[previous];
			bool crossesY = (a.y > y) != (b.y > y);
			if (crossesY && x < (b.x - a.x) * (y - a.y) / (b.y - a.y) + a.x)
			{
				inside = !inside;
			}
		}

		return inside;
	}
}