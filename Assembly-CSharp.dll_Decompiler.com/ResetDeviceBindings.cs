using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class ResetDeviceBindings : MonoBehaviour
{
	[SerializeField]
	private InputActionAsset inputActions;

	[SerializeField]
	private string targetControlScheme;

	public void ResetAllBindings()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<InputActionMap> enumerator = inputActions.actionMaps.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				InputActionRebindingExtensions.RemoveAllBindingOverrides((IInputActionCollection2)(object)enumerator.Current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public void ResetControlSchemeBinding()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<InputActionMap> enumerator = inputActions.actionMaps.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				Enumerator<InputAction> enumerator2 = enumerator.Current.actions.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						InputActionRebindingExtensions.RemoveBindingOverride(enumerator2.Current, InputBinding.MaskByGroup(targetControlScheme));
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}
}
