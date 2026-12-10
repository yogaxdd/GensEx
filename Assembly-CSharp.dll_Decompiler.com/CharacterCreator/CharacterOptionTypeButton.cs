using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CharacterCreator;

public class CharacterOptionTypeButton : MonoBehaviour
{
	public TextMeshProUGUI label;

	public CustomButton btn;

	public Image image;

	public CharacterMeshOptionType optionType;

	public void Set(CharacterCreatorUI ui, CharacterMeshOptionType option)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		optionType = option;
		((TMP_Text)label).SetText(option.ToString());
		btn.onPress.AddListener((UnityAction)(() =>
		{
			ui.ChooseOptionType(option);
		}));
	}
}
