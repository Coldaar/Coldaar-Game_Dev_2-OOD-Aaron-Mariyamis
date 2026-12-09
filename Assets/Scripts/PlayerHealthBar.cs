using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
	private const float FrameWidth = 288f;
	private const float FrameHeight = 48f;

	private Player player;
	private Image healthFill;
	private GameObject canvasObject;

	private void Awake()
	{
		player = GetComponent<Player>();
		if (player == null)
		{
			Debug.LogError("PlayerHealthBar must be attached to a Player object.", this);
			enabled = false;
			return;
		}

		Sprite frameSprite = Resources.Load<Sprite>("HealthBarFrame");
		Sprite fillSprite = Resources.Load<Sprite>("HealthBarFill");
		if (frameSprite == null || fillSprite == null)
		{
			Debug.LogError("Player health bar sprites were not found in Assets/Resources.", this);
			enabled = false;
			return;
		}

		CreateHealthBar(frameSprite, fillSprite);
		UpdateHealthBar();
	}

	private void LateUpdate()
	{
		UpdateHealthBar();
	}

	private void OnDestroy()
	{
		if (canvasObject != null) Destroy(canvasObject);
	}

	private void CreateHealthBar(Sprite frameSprite, Sprite fillSprite)
	{
		canvasObject = new GameObject(
			"Player HUD",
			typeof(RectTransform),
			typeof(Canvas),
			typeof(CanvasScaler));

		Canvas canvas = canvasObject.GetComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 100;

		CanvasScaler canvasScaler = canvasObject.GetComponent<CanvasScaler>();
		canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		canvasScaler.referenceResolution = new Vector2(1920f, 1080f);
		canvasScaler.matchWidthOrHeight = 0.5f;

		GameObject frameObject = new GameObject(
			"Player Health Bar",
			typeof(RectTransform),
			typeof(CanvasRenderer),
			typeof(Image));
		RectTransform frameRect = frameObject.GetComponent<RectTransform>();
		frameRect.SetParent(canvas.transform, false);
		frameRect.anchorMin = new Vector2(0f, 1f);
		frameRect.anchorMax = new Vector2(0f, 1f);
		frameRect.pivot = new Vector2(0f, 1f);
		frameRect.anchoredPosition = new Vector2(24f, -24f);
		frameRect.sizeDelta = new Vector2(FrameWidth, FrameHeight);

		Image frameImage = frameObject.GetComponent<Image>();
		frameImage.sprite = frameSprite;
		frameImage.raycastTarget = false;

		GameObject fillObject = new GameObject(
			"Health Fill",
			typeof(RectTransform),
			typeof(CanvasRenderer),
			typeof(Image));
		RectTransform fillRect = fillObject.GetComponent<RectTransform>();
		fillRect.SetParent(frameRect, false);
		fillRect.anchorMin = new Vector2(30f / 192f, 9f / 32f);
		fillRect.anchorMax = new Vector2(184f / 192f, 23f / 32f);
		fillRect.pivot = new Vector2(0f, 0.5f);
		fillRect.offsetMin = Vector2.zero;
		fillRect.offsetMax = Vector2.zero;

		healthFill = fillObject.GetComponent<Image>();
		healthFill.sprite = fillSprite;
		healthFill.type = Image.Type.Filled;
		healthFill.fillMethod = Image.FillMethod.Horizontal;
		healthFill.fillOrigin = (int)Image.OriginHorizontal.Left;
		healthFill.raycastTarget = false;
	}

	private void UpdateHealthBar()
	{
		if (healthFill == null || player == null) return;

		float maxHealth = player.MaxHealth;
		healthFill.fillAmount = maxHealth > 0f
			? Mathf.Clamp01(player.CurrentHealth / maxHealth)
			: 0f;
	}
}
