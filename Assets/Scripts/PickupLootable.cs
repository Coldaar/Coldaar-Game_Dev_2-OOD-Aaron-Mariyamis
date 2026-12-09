using UnityEngine;

public class PickupLootable : Interactable
{
	[SerializeField] private string itemId;
	[SerializeField, Min(1)] private int quantity = 1;
	[SerializeField] private GameObject itemPrefab;

	public string ItemId => itemId;
	public int Quantity => quantity;
	public GameObject ItemPrefab => itemPrefab;
}