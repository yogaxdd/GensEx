using UnityEngine;
using UnityEngine.Events;

public class PressureButton : MonoBehaviour
{
	public float pressDist = 0.1f;

	public UnityEvent onPress;

	public UnityEvent onRelease;

	private bool pressed;

	private float startHeight;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		startHeight = ((Component)this).transform.position.y;
	}

	private void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (!pressed && ((Component)this).transform.position.y < startHeight - pressDist)
		{
			pressed = true;
			onPress.Invoke();
		}
		else if (pressed && ((Component)this).transform.position.y > startHeight - pressDist)
		{
			pressed = false;
			onRelease.Invoke();
		}
	}
}
