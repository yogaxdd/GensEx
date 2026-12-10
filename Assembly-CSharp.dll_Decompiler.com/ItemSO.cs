using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "Scriptable Objects/ItemSO")]
public class ItemSO : ScriptableObject
{
	public string itemName;

	public Sprite icon;

	public GameObject getPrefab;

	public virtual void GetItem()
	{
	}

	public virtual bool HasItem()
	{
		return false;
	}
}
