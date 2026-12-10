using UnityEngine;
using UnityEngine.UI;

public class CreditsScreen : MonoBehaviour
{
	public EndScreen otherScreen;

	public Button backBtn;

	public void OpenCredits()
	{
		((Component)this).gameObject.SetActive(true);
		((Selectable)backBtn).Select();
	}

	public void CloseCredits()
	{
		((Component)this).gameObject.SetActive(false);
		otherScreen.btn.Select();
	}
}
