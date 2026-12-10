using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CharacterCreator;

public class MaterialOptionButton : MonoBehaviour
{
	public Image iconHolder;

	public CustomButton btn;

	public Image background;

	public Image treeImage;

	public Sprite[] treeSpriteOptions;

	public GameObject selectedGlow;

	public int matIndex;

	private bool fallen;

	public void Set(CharacterCreatorUI ui, Sprite icon, int matIndex, bool allowed, int matNum = 0)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		this.matIndex = matIndex;
		iconHolder.sprite = icon;
		btn.onPress.AddListener((UnityAction)(() =>
		{
			ui.ChooseMaterial(matNum, matIndex);
		}));
		if (!allowed)
		{
			btn.onSelect.AddListener((UnityAction)Fall);
		}
	}

	private void Fall()
	{
		if (!fallen)
		{
			fallen = true;
			((MonoBehaviour)this).StartCoroutine(DoFall());
		}
	}

	private IEnumerator DoFall()
	{
		Sprite sprite = treeSpriteOptions[Random.Range(0, treeSpriteOptions.Length)];
		treeImage.sprite = sprite;
		((Behaviour)btn).enabled = false;
		ShortcutExtensions.DORotate(((Component)btn).transform, Vector3.right * 180f, 0.5f, (RotateMode)0);
		TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOMoveY(((Component)btn).transform, -5000f, 1f, false), (Ease)5);
		yield return null;
		Selectable val = ((Selectable)btn).FindSelectableOnLeft();
		if ((Object)(object)val == (Object)null)
		{
			val = ((Selectable)btn).FindSelectableOnUp();
		}
		if ((Object)(object)val == (Object)null)
		{
			val = ((Selectable)btn).FindSelectableOnRight();
		}
		if ((Object)(object)val == (Object)null)
		{
			val = ((Selectable)btn).FindSelectableOnDown();
		}
		if ((Object)(object)val != (Object)null && (Object)(object)((Component)val).gameObject != (Object)null)
		{
			EventSystem.current.SetSelectedGameObject(((Component)val).gameObject);
		}
	}
}
