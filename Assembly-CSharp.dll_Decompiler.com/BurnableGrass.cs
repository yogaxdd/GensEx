using UnityEngine;

public class BurnableGrass : MonoBehaviour
{
	public float spreadTime = 3f;

	public float spreadDistance = 2f;

	public GameObject fire;

	public bool burning;

	public void Burn()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		burning = true;
		Object.Instantiate<GameObject>(fire, ((Component)this).transform.position, Quaternion.identity);
		((MonoBehaviour)this).Invoke("Spread", spreadTime);
	}

	private void Spread()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Collider[] array = Physics.OverlapSphere(((Component)this).transform.position, spreadDistance);
		for (int i = 0; i < array.Length; i++)
		{
			BurnableGrass component = ((Component)array[i]).GetComponent<BurnableGrass>();
			if ((Object)(object)component != (Object)null && !component.burning)
			{
				component.Burn();
			}
		}
	}
}
