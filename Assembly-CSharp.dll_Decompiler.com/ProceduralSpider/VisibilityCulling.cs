using UnityEngine;

namespace ProceduralSpider;

[DefaultExecutionOrder(-1)]
public class VisibilityCulling : MonoBehaviour
{
	[Tooltip("If enabled, will regard the object as invisible if its a certain distance away from the current camera.")]
	public bool useCameraDistanceCulling = true;

	[Tooltip("The distance from the main camera at which we regard the object as culled if distance culling is enabled.")]
	public float cullDistance = 300f;

	[Tooltip("The mono behaviours that should be disabled when this component culls.")]
	public MonoBehaviour[] monoBehavioursToDisable;

	private Renderer rend;

	private Visibility visibility;

	private VisibilityEvent visibilityEvent;

	private void Awake()
	{
		rend = ((Component)this).GetComponentInChildren<Renderer>();
		if (!Object.op_Implicit((Object)(object)rend))
		{
			Debug.LogWarning((object)("The Visibility Culling Component did not find a renderer. Dependent components might assume " + ((Object)this).name + " is invisible and perform culling."));
		}
	}

	private void Update()
	{
		UpdateStatus();
		ApplyCulling();
	}

	public void UpdateStatus()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)rend))
		{
			return;
		}
		bool flag = rend.isVisible;
		if (flag && useCameraDistanceCulling)
		{
			Camera main = Camera.main;
			if (Object.op_Implicit((Object)(object)main) && Vector3.SqrMagnitude(((Component)rend).transform.position - ((Component)main).transform.position) > cullDistance * cullDistance)
			{
				flag = false;
			}
		}
		if (flag && visibility != Visibility.Visible)
		{
			visibilityEvent = VisibilityEvent.GotVisible;
		}
		else if (!flag && visibility != Visibility.Invisible)
		{
			visibilityEvent = VisibilityEvent.GotInvisible;
		}
		else
		{
			visibilityEvent = VisibilityEvent.None;
		}
		visibility = (flag ? Visibility.Visible : Visibility.Invisible);
	}

	public void ApplyCulling()
	{
		MonoBehaviour[] array = monoBehavioursToDisable;
		foreach (MonoBehaviour val in array)
		{
			switch (visibilityEvent)
			{
			case VisibilityEvent.GotVisible:
				if (Object.op_Implicit((Object)(object)val) && !((Behaviour)val).enabled)
				{
					((Behaviour)val).enabled = true;
				}
				break;
			case VisibilityEvent.GotInvisible:
				if (Object.op_Implicit((Object)(object)val) && ((Behaviour)val).enabled)
				{
					((Behaviour)val).enabled = false;
				}
				break;
			}
		}
	}

	public VisibilityEvent GetVisibilityEvent()
	{
		return visibilityEvent;
	}

	public bool IsVisible()
	{
		return visibility == Visibility.Visible;
	}
}
