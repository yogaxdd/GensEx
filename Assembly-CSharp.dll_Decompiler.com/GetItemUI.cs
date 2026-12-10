using TMPro;
using UnityEngine;

public class GetItemUI : MonoBehaviour
{
	[SerializeField]
	private TMP_Text text;

	public void Set(string itemName)
	{
		((Component)this).gameObject.SetActive(true);
		text.text = "You found a <color=yellow>" + itemName + "</color>";
	}

	public void Hide()
	{
		((Component)this).gameObject.SetActive(false);
	}
}
