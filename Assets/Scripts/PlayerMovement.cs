using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerMovement : MonoBehaviour
{
	[SerializeField] private float moveSpeed = 5f;
	[SerializeField] private float jumpForce = 7f;
	[SerializeField] private float groundCheckDistance = 0.1f;
	[SerializeField] private float wallCheckDistance = 0.20f;
	[SerializeField] private float wallJumpHorizontalForce = 7f;
	[SerializeField] private float wallJumpVerticalForce = 7f;

	private Rigidbody2D body;
	private Collider2D playerCollider;
	private readonly List<RaycastHit2D> groundHits = new List<RaycastHit2D>(4);
	private float horizontalInput;
	private bool jumpRequested;
	private bool isGrounded;
	private bool isJumping;
	private bool isWallHanging;
	private bool wallJumpRequested;
	private int wallDirection;
	private int collisionWallDirection;
	private bool previousWallHanging;
	private bool movementLocked;
	private int jumpCount;
	private float knockbackControlTimer;
	private float knockbackHorizontalVelocity;

	public bool IsGrounded => isGrounded;
	public bool IsWallHanging => isWallHanging;
	public float VerticalVelocity => body.linearVelocity.y;

	private void Awake()
	{
		body = GetComponent<Rigidbody2D>();
		playerCollider = GetComponent<Collider2D>();
		body.constraints |= RigidbodyConstraints2D.FreezeRotation;
		body.angularVelocity = 0f;
	}

	public void ProcessInput(float input)
	{
		if (movementLocked)
		{
			horizontalInput = 0f;
			return;
		}

		if (isGrounded) jumpCount = 0;
		horizontalInput = Mathf.Clamp(input, -1f, 1f);

		int detectedWallDirection = CheckWallDirection();
		if (detectedWallDirection == 0)
		{
			detectedWallDirection = collisionWallDirection;
		}

		if (detectedWallDirection != 0 && !isGrounded)
		{
			bool holdingTowardWall = (detectedWallDirection < 0 && horizontalInput < -0.01f)
				|| (detectedWallDirection > 0 && horizontalInput > 0.01f);

			if (holdingTowardWall || isWallHanging)
			{
				wallDirection = detectedWallDirection;
				isWallHanging = true;
			}
		}
		else if (isGrounded)
		{
			if (isWallHanging)
			{
				Debug.Log("Wall hanging ended on ground");
			}
			isWallHanging = false;
			wallDirection = 0;
		}

		if (isWallHanging != previousWallHanging)
		{
			if (isWallHanging)
			{
				Debug.Log($"Wall hanging started: direction {wallDirection}");
			}
			previousWallHanging = isWallHanging;
		}
	}

	public bool RequestJump()
	{
		if (movementLocked) return false;

		if (isWallHanging)
		{
			jumpRequested = true;
			wallJumpRequested = true;
			Debug.Log($"Wall jump requested: direction {wallDirection}");
			return true;
		}

		if (jumpCount == 0)
		{
			jumpRequested = true;
			return true;
		}

		return false;
	}

	public void SetMovementLocked(bool locked)
	{
		if (movementLocked == locked) return;

		movementLocked = locked;
		if (!movementLocked) return;

		horizontalInput = 0f;
		jumpRequested = false;
		wallJumpRequested = false;
		isWallHanging = false;
		wallDirection = 0;
		knockbackControlTimer = 0f;
		knockbackHorizontalVelocity = 0f;
		if (body != null)
		{
			Vector2 velocity = body.linearVelocity;
			velocity.x = 0f;
			body.linearVelocity = velocity;
		}
	}

	public void SetWallHanging(bool wallHanging)
	{
		isWallHanging = wallHanging;
	}

	public void ApplyKnockback(int direction, float horizontalForce, float verticalForce, float controlLockDuration)
	{
		if (body == null) return;

		knockbackHorizontalVelocity = Mathf.Sign(direction) * Mathf.Abs(horizontalForce);
		knockbackControlTimer = Mathf.Max(knockbackControlTimer, controlLockDuration);
		isWallHanging = false;
		wallDirection = 0;
		jumpRequested = false;
		wallJumpRequested = false;
		body.linearVelocity = new Vector2(knockbackHorizontalVelocity, verticalForce);
	}

	private void FixedUpdate()
	{
		Vector2 velocity = body.linearVelocity;
		if (movementLocked)
		{
			jumpRequested = false;
			wallJumpRequested = false;
			velocity.x = 0f;
			body.linearVelocity = velocity;
			body.angularVelocity = 0f;

			if (!isJumping || velocity.y <= 0.05f)
			{
				isGrounded = CheckGrounded();
				if (isGrounded) isJumping = false;
			}

			return;
		}

		bool wallJumpApplied = false;
		if (jumpRequested)
		{
			if (wallJumpRequested)
			{
				Debug.Log($"Wall jump applied: horizontal {-wallDirection * wallJumpHorizontalForce}, vertical {wallJumpVerticalForce}");
				velocity.x = -wallDirection * wallJumpHorizontalForce;
				velocity.y = wallJumpVerticalForce;
				isWallHanging = false;
				wallJumpApplied = true;
				wallJumpRequested = false;
			}
			else
			{
				velocity.y = jumpForce;
			}

			isGrounded = false;
			isJumping = true;
			jumpCount++;
			jumpRequested = false;
		}

		if (!wallJumpApplied && knockbackControlTimer > 0f)
		{
			knockbackControlTimer = Mathf.Max(0f, knockbackControlTimer - Time.fixedDeltaTime);
			velocity.x = knockbackHorizontalVelocity;
		}
		else if (!wallJumpApplied && isWallHanging)
		{
			velocity.x = 0f;
			velocity.y = Mathf.Max(velocity.y, -1f);
			body.rotation = 0f;
		}
		else if (!wallJumpApplied)
		{
			velocity.x = horizontalInput * moveSpeed;
		}

		body.linearVelocity = velocity;
		body.angularVelocity = 0f;

		if (!isJumping || body.linearVelocity.y <= 0.05f)
		{
			isGrounded = CheckGrounded();
			if (isGrounded) isJumping = false;
		}
	}

	private int CheckWallDirection()
	{
		if (isGrounded || body.linearVelocity.y > 0.1f)
		{
			return 0;
		}

		Bounds bounds = playerCollider.bounds;
		float[] yOffsets =
		{
			bounds.center.y,
			bounds.center.y + bounds.extents.y * 0.5f,
			bounds.center.y - bounds.extents.y * 0.5f
		};

		Vector2 boxSize = new Vector2(0.04f, Mathf.Min(bounds.size.y * 0.7f, 0.5f));

		foreach (float y in yOffsets)
		{
			RaycastHit2D leftBoxHit = Physics2D.BoxCast(
				new Vector2(bounds.min.x - 0.01f, y), boxSize, 0f, Vector2.left, wallCheckDistance);
			RaycastHit2D rightBoxHit = Physics2D.BoxCast(
				new Vector2(bounds.max.x + 0.01f, y), boxSize, 0f, Vector2.right, wallCheckDistance);

			if (IsWallHit(leftBoxHit))
			{
				Debug.DrawLine(new Vector2(bounds.min.x, y), leftBoxHit.point, Color.red);
				return -1;
			}

			if (IsWallHit(rightBoxHit))
			{
				Debug.DrawLine(new Vector2(bounds.max.x, y), rightBoxHit.point, Color.red);
				return 1;
			}
		}

		foreach (float y in yOffsets)
		{
			Vector2 leftOrigin = new Vector2(bounds.min.x, y);
			Vector2 rightOrigin = new Vector2(bounds.max.x, y);

			RaycastHit2D leftHit = Physics2D.Raycast(leftOrigin, Vector2.left, wallCheckDistance);
			RaycastHit2D rightHit = Physics2D.Raycast(rightOrigin, Vector2.right, wallCheckDistance);

			if (IsWallHit(leftHit))
			{
				Debug.DrawRay(leftOrigin, Vector2.left * wallCheckDistance, Color.red);
				Debug.Log($"Wall ray hit left at distance {leftHit.distance}");
				return -1;
			}

			if (IsWallHit(rightHit))
			{
				Debug.DrawRay(rightOrigin, Vector2.right * wallCheckDistance, Color.red);
				Debug.Log($"Wall ray hit right at distance {rightHit.distance}");
				return 1;
			}
		}

		return 0;
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		UpdateCollisionWallDirection(collision);
	}

	private void OnCollisionStay2D(Collision2D collision)
	{
		UpdateCollisionWallDirection(collision);
	}

	private void OnCollisionExit2D(Collision2D collision)
	{
		collisionWallDirection = 0;
		if (isWallHanging)
		{
			isWallHanging = false;
			wallDirection = 0;
		}
	}

	private void UpdateCollisionWallDirection(Collision2D collision)
	{
		foreach (ContactPoint2D contact in collision.contacts)
		{
			if (contact.collider != playerCollider && IsWallCollider(contact.collider))
			{
				if (contact.normal.x > 0.5f)
				{
					collisionWallDirection = -1;
				}
				else if (contact.normal.x < -0.5f)
				{
					collisionWallDirection = 1;
				}
				return;
			}
		}
	}

	private bool IsWallHit(RaycastHit2D hit)
	{
		return IsWallCollider(hit.collider);
	}

	private bool IsWallCollider(Collider2D collider)
	{
		if (collider == null || collider == playerCollider || collider.isTrigger) return false;

		Wall wall = collider.GetComponent<Wall>();
		if (wall == null) wall = collider.GetComponentInParent<Wall>();
		return wall == null || wall.AllowsWallHanging;
	}

	private bool CheckGrounded()
	{
		Bounds bounds = playerCollider.bounds;
		float rayLength = groundCheckDistance + 0.02f;
		float[] xOffsets =
		{
			bounds.min.x + 0.02f,
			bounds.center.x,
			bounds.max.x - 0.02f
		};

		groundHits.Clear();
		ContactFilter2D contactFilter = ContactFilter2D.noFilter;
		contactFilter.useTriggers = false;

		foreach (float x in xOffsets)
		{
			Vector2 origin = new Vector2(x, bounds.min.y);
			int hitCount = Physics2D.Raycast(origin, Vector2.down, contactFilter, groundHits, rayLength);

			for (int i = 0; i < hitCount; i++)
			{
				Collider2D hitCollider = groundHits[i].collider;
				if (hitCollider != null && hitCollider != playerCollider && !hitCollider.isTrigger)
				{
					return true;
				}
			}

			groundHits.Clear();
		}

		return false;
	}
}
