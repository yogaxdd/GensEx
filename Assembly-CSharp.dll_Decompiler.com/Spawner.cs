using UnityEngine;

public class Spawner : MonoBehaviour
{
	public GameObject objectToSpawn;

	public float scale = 1f;

	public void Spawn()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Transform transform = Object.Instantiate<GameObject>(objectToSpawn, ((Component)this).transform.position, ((Component)this).transform.rotation).transform;
		transform.localScale *= scale;
	}
}
