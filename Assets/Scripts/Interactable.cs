using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
	[SerializeField] private bool canInteract = true;
	[SerializeField] private string interactionPrompt = "Interact";
	[SerializeField, Min(0f)] private float interactionRange = 1.5f;

	public bool CanInteract => canInteract;
	public string InteractionPrompt => interactionPrompt;
	public float InteractionRange => interactionRange;
}