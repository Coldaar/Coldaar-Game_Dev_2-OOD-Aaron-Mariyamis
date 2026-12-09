using UnityEngine;

public class Wall : MonoBehaviour
{
	[SerializeField] private bool allowsWallHanging = true;

	public bool AllowsWallHanging => allowsWallHanging;
}