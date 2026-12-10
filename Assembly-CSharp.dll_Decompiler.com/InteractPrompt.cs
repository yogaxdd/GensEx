using TMPro;
using UnityEngine;

public class InteractPrompt : MonoBehaviour
{
	public TMP_Text label;

	public Canvas canvas;

	private Transform target;

	private float promptHeight = 2f;

	public void Set(Transform target, string text, float promptHeight)
	{
		((Component)this).gameObject.SetActive(true);
		label.SetText(text);
		this.promptHeight = promptHeight;
		this.target = target;
		UpdatePos();
	}

	public void Hide()
	{
		target = null;
		((Component)this).gameObject.SetActive(false);
	}

	private void FixedUpdate()
	{
		if ((Object)(object)target != (Object)null)
		{
			UpdatePos();
		}
		else
		{
			Hide();
		}
	}

	private void UpdatePos()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Vector2 screenSpace = Vector2.op_Implicit(Camera.main.WorldToScreenPoint(target.position + Vector3.up * promptHeight));
		Vector2 anchoredPosition = ScreenSpaceToUISpace(screenSpace);
		((RectTransform)((Component)this).transform).anchoredPosition = anchoredPosition;
	}

	private Vector2 ScreenSpaceToUISpace(Vector2 screenSpace)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		float num = Screen.height;
		float num2 = Screen.width;
		float num3 = screenSpace.x - num2 / 2f;
		float num4 = screenSpace.y - num / 2f;
		float scaleFactor = canvas.scaleFactor;
		return new Vector2(num3, num4) / scaleFactor;
	}
}
