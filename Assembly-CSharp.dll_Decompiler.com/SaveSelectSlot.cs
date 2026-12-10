using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SaveSelectSlot : MonoBehaviour
{
	public CustomButton button;

	[SerializeField]
	private TMP_Text levelDisplay;

	[SerializeField]
	private WantedPoster poster;

	[SerializeField]
	private Transform challengeMode;

	public void Set(MainMenu menu, PlayerData data)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		string displayName = GameManager.instance.settings.levels[data.levelReached].displayName;
		levelDisplay.SetText(displayName);
		((Component)challengeMode).gameObject.SetActive(data.kaizo);
		button.onPress.AddListener((UnityAction)(() =>
		{
			menu.ConfirmSave(data.fileId);
		}));
		button.onSelect.AddListener((UnityAction)(() =>
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			if (!CustomButton.lastSelectedWithMouse)
			{
				RectTransform content = menu.saveScrollView.content;
				ScrollRect saveScrollView = menu.saveScrollView;
				Transform transform = ((Component)this).transform;
				((Transform)content).localPosition = Vector2.op_Implicit(saveScrollView.GetSnapToPositionToBringChildIntoView((RectTransform)(object)((transform is RectTransform) ? transform : null)));
			}
		}));
		poster.Generate(data.appearance);
	}
}
