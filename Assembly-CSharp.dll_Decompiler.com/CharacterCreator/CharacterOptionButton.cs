using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CharacterCreator;

public class CharacterOptionButton : MonoBehaviour
{
	public Image iconHolder;

	public Image background;

	public CustomButton btn;

	public GameObject selectedGlow;

	public CharacterMeshOption option;

	public void Set(CharacterCreatorUI ui, CharacterMeshOption option)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		this.option = option;
		iconHolder.sprite = option.Icon;
		btn.onPress.AddListener((UnityAction)(() =>
		{
			ui.ChooseOption(option);
		}));
	}
}
