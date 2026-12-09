using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class EscapeDoor : Interactable
{
	private bool escaped;
	private float previousTimeScale = 1f;
	private bool previousAudioPaused;
	private GUIStyle escapeTextStyle;

	private void Awake()
	{
		GetComponent<BoxCollider2D>().isTrigger = true;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (escaped) return;

		Player player = other.GetComponentInParent<Player>();
		if (player == null || !player.IsAlive) return;

		escaped = true;
		previousTimeScale = Time.timeScale;
		previousAudioPaused = AudioListener.pause;
		Time.timeScale = 0f;
		AudioListener.pause = true;

		DisableScene();
	}

	private void OnDestroy()
	{
		if (!escaped) return;

		Time.timeScale = previousTimeScale;
		AudioListener.pause = previousAudioPaused;
	}

	private void OnGUI()
	{
		if (!escaped) return;

		Color previousColor = GUI.color;
		GUI.color = new Color(0f, 0f, 0f, 0.8f);
		GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
		GUI.color = Color.white;

		if (escapeTextStyle == null)
		{
			escapeTextStyle = new GUIStyle(GUI.skin.label);
			escapeTextStyle.alignment = TextAnchor.MiddleCenter;
			escapeTextStyle.fontStyle = FontStyle.Bold;
			escapeTextStyle.fontSize = Mathf.Clamp(Screen.height / 10, 32, 96);
			escapeTextStyle.normal.textColor = Color.white;
		}

		GUI.Label(
			new Rect(0f, Screen.height * 0.35f, Screen.width, Screen.height * 0.3f),
			"You escaped",
			escapeTextStyle);
		GUI.color = previousColor;
	}

	private void DisableScene()
	{
		GameObject doorRoot = transform.root.gameObject;
		Scene activeScene = SceneManager.GetActiveScene();
		GameObject[] rootObjects = activeScene.GetRootGameObjects();
		foreach (GameObject rootObject in rootObjects)
		{
			Camera[] cameras = rootObject.GetComponentsInChildren<Camera>(true);
			foreach (Camera sceneCamera in cameras)
			{
				sceneCamera.transform.SetParent(null, true);
				sceneCamera.gameObject.SetActive(true);
				sceneCamera.enabled = true;
			}
		}

		rootObjects = activeScene.GetRootGameObjects();
		foreach (GameObject rootObject in rootObjects)
		{
			if (rootObject == doorRoot)
			{
				Behaviour[] behaviours = rootObject.GetComponentsInChildren<Behaviour>(true);
				foreach (Behaviour behaviour in behaviours)
				{
					if (behaviour != this) behaviour.enabled = false;
				}

				Collider2D[] colliders = rootObject.GetComponentsInChildren<Collider2D>(true);
				foreach (Collider2D sceneCollider in colliders)
				{
					sceneCollider.enabled = false;
				}

				Renderer[] renderers = rootObject.GetComponentsInChildren<Renderer>(true);
				foreach (Renderer sceneRenderer in renderers)
				{
					sceneRenderer.enabled = false;
				}
			}
			else if (rootObject.GetComponentInChildren<Camera>(true) == null)
			{
				rootObject.SetActive(false);
			}
		}
	}
}
