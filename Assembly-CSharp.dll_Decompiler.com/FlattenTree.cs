using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class FlattenTree : MonoBehaviour
{
	public Vector3 flatScale;

	public float flattenTime = 0.4f;

	public float stayFlatTime = 0.4f;

	public float unflattenTime = 1f;

	public UnityEvent onFlat;

	private bool flattening;

	private Vector3 startScale;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		startScale = ((Component)this).transform.localScale;
	}

	public void Flatten()
	{
		if (!flattening)
		{
			((MonoBehaviour)this).StartCoroutine(DoFlattening());
		}
	}

	private IEnumerator DoFlattening()
	{
		flattening = true;
		Vector3 val = new Vector3(startScale.x * flatScale.x, startScale.y * flatScale.y, startScale.z * flatScale.z);
		ShortcutExtensions.DOScale(((Component)this).transform, val, flattenTime);
		yield return (object)new WaitForSeconds(flattenTime);
		onFlat.Invoke();
		yield return (object)new WaitForSeconds(stayFlatTime);
		ShortcutExtensions.DOScale(((Component)this).transform, startScale, flattenTime);
		yield return (object)new WaitForSeconds(unflattenTime);
		flattening = false;
	}
}
