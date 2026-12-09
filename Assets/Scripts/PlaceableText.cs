using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(TextMesh), typeof(MeshRenderer))]
public class PlaceableText : GameManager
{
	private const string DefaultFontResourcePath = "arcadeclassic/ARCADECLASSIC";

	[SerializeField, TextArea] private string displayedText = "Place text here";
	[SerializeField] private Player player;
	[SerializeField] private Color backgroundColor = new Color32(19, 25, 24, 255);
	[SerializeField, Min(0f)] private float whiteDistance = 3f;
	[SerializeField, Min(0.01f)] private float fadeStartDistance = 7f;
	[SerializeField, Min(1)] private int fontSize = 16;
	[SerializeField, Min(0.01f)] private float characterSize = 0.3f;
	[SerializeField] private Font font;
	[SerializeField] private int sortingOrder = 20;

	private TextMesh textMesh;
	private MeshRenderer textRenderer;
	private float nextPlayerSearchTime;
	private static Font resourceFont;

	protected override void Awake()
	{
		if (Application.isPlaying) base.Awake();

		textMesh = GetComponent<TextMesh>();
		textRenderer = GetComponent<MeshRenderer>();
		if (font == null) font = LoadResourceFont();
		if (font == null)
		{
			Debug.LogError("PlaceableText could not load its default font from Assets/Resources/arcadeclassic.", this);
			enabled = false;
			return;
		}

		ApplyTextSettings();
		if (Application.isPlaying) FindPlayer();
	}

	private void LateUpdate()
	{
		if (textMesh == null) return;
		if (textMesh.text != displayedText) textMesh.text = displayedText;

		if (!Application.isPlaying)
		{
			textMesh.color = Color.white;
			return;
		}

		if (player == null && Time.unscaledTime >= nextPlayerSearchTime)
		{
			FindPlayer();
		}

		if (player == null)
		{
			textMesh.color = backgroundColor;
			return;
		}

		float distance = Vector2.Distance(transform.position, player.transform.position);
		float whiteAmount = 1f - Mathf.InverseLerp(whiteDistance, fadeStartDistance, distance);
		textMesh.color = Color.Lerp(backgroundColor, Color.white, whiteAmount);
	}

	private void OnValidate()
	{
		whiteDistance = Mathf.Max(0f, whiteDistance);
		fadeStartDistance = Mathf.Max(whiteDistance + 0.01f, fadeStartDistance);
		fontSize = Mathf.Max(1, fontSize);
		characterSize = Mathf.Max(0.01f, characterSize);

		if (textMesh == null) textMesh = GetComponent<TextMesh>();
		if (textRenderer == null) textRenderer = GetComponent<MeshRenderer>();
		ApplyTextSettings();
	}

	private void FindPlayer()
	{
		player = FindFirstObjectByType<Player>();
		nextPlayerSearchTime = Time.unscaledTime + 1f;
	}

	private void ApplyTextSettings()
	{
		if (textMesh != null)
		{
			textMesh.text = displayedText;
			textMesh.fontSize = fontSize;
			textMesh.characterSize = characterSize;
			textMesh.fontStyle = FontStyle.Normal;
			textMesh.anchor = TextAnchor.MiddleCenter;
			textMesh.alignment = TextAlignment.Center;
			textMesh.richText = false;
			textMesh.color = Application.isPlaying ? backgroundColor : Color.white;
			Font configuredFont = font != null ? font : LoadResourceFont();
			if (configuredFont != null)
			{
				textMesh.font = configuredFont;
				if (textRenderer != null) textRenderer.sharedMaterial = configuredFont.material;
			}
		}

		if (textRenderer != null) textRenderer.sortingOrder = sortingOrder;
	}

	private static Font LoadResourceFont()
	{
		if (resourceFont == null)
		{
			resourceFont = Resources.Load<Font>(DefaultFontResourcePath);
		}

		return resourceFont;
	}
}
