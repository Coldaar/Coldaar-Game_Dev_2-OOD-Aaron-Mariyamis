using UnityEngine;

public abstract class NPC : Character
{
	[SerializeField] private string displayName = "NPC";
	[SerializeField, TextArea] private string dialogue;

	public string DisplayName => displayName;
	public string Dialogue => dialogue;
}