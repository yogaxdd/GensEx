using System;
using UnityEngine;
using UnityEngine.UI;

public class HatBtn : MonoBehaviour
{
	public CustomButton button;

	public Image icon;

	public Sprite unknownIcon;

	public Image lostIcon;

	public Image selectedIcon;

	private HatSO hat;

	private HatState state = HatState.Found;

	[NonSerialized]
	public PauseMenu menu;

	public void Set(HatSO hatInfo, HatState state, bool selected)
	{
		icon.sprite = ((state == HatState.NotFound) ? unknownIcon : hatInfo.icon);
		((Component)lostIcon).gameObject.SetActive(state == HatState.Lost);
		hat = hatInfo;
		((Component)selectedIcon).gameObject.SetActive(selected);
		this.state = state;
	}

	public void OnPress()
	{
		if (state == HatState.Found)
		{
			int currentHat = (((Object)(object)hat == (Object)null) ? (-1) : Array.IndexOf(GameManager.instance.settings.hats, hat));
			PlayerData.activeFile.currentHat = currentHat;
			PlayerController.instance.SetHat(currentHat);
			menu.RefreshHatStates();
		}
	}
}
