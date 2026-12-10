using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class CustomButton : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, IPointerEnterHandler
{
	public float scaleTime = 0.3f;

	public float selectScale = 1.2f;

	public UnityEvent onPress;

	public UnityEvent onSelect;

	public static bool lastSelectedWithMouse;

	public void OnPointerClick(PointerEventData eventData)
	{
		onPress.Invoke();
	}

	public void OnSubmit(BaseEventData eventData)
	{
		onPress.Invoke();
	}

	public override void OnSelect(BaseEventData eventData)
	{
		((Selectable)this).OnSelect(eventData);
		onSelect.Invoke();
		TweenSettingsExtensions.SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)this).transform, selectScale, scaleTime), true);
		GameManager instance = GameManager.instance;
		if (instance != null)
		{
			AudioSource menuNavSound = instance.menuNavSound;
			if (menuNavSound != null)
			{
				menuNavSound.Play();
			}
		}
		lastSelectedWithMouse = false;
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		((Selectable)this).OnDeselect(eventData);
		TweenSettingsExtensions.SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(((Component)this).transform, 1f, scaleTime), true);
	}

	protected override void OnDisable()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		((Selectable)this).OnDisable();
		DOTween.Kill((object)((Component)this).transform, false);
		((Component)this).transform.localScale = Vector3.one;
	}

	public override void OnPointerEnter(PointerEventData pointerEventData)
	{
		((Selectable)this).Select();
		lastSelectedWithMouse = true;
	}
}
