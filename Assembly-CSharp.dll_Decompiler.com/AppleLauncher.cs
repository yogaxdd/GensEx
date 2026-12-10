using System.Collections;
using UnityEngine;

public class AppleLauncher : MonoBehaviour
{
	[SerializeField]
	private Rigidbody apple;

	[SerializeField]
	private Rigidbody brick;

	[SerializeField]
	private float timeBetweenLaunches = 0.5f;

	[SerializeField]
	private float launchSpeed = 20f;

	[SerializeField]
	private Vector3 maxRandomOffset;

	[SerializeField]
	private float aimHeight = 2.5f;

	[SerializeField]
	private float timeReduction = 0.95f;

	[SerializeField]
	private float brickTime = 0.05f;

	private void Start()
	{
		((MonoBehaviour)this).StartCoroutine(LaunchApples());
	}

	private IEnumerator LaunchApples()
	{
		Vector3 val;
		Vector3 val3;
		while (true)
		{
			val = new Vector3(Random.Range(0f - maxRandomOffset.x, maxRandomOffset.x), Random.Range(0f - maxRandomOffset.y, maxRandomOffset.y), Random.Range(0f - maxRandomOffset.z, maxRandomOffset.z));
			if (timeBetweenLaunches <= brickTime)
			{
				break;
			}
			Rigidbody val2 = Object.Instantiate<Rigidbody>(apple, ((Component)this).transform.position + val, Random.rotation);
			val3 = ((Component)PlayerController.instance).transform.position + Vector3.up * aimHeight - ((Component)val2).transform.position;
			val2.linearVelocity = val3.normalized * launchSpeed;
			yield return (object)new WaitForSeconds(timeBetweenLaunches);
			timeBetweenLaunches *= timeReduction;
		}
		Rigidbody val4 = Object.Instantiate<Rigidbody>(brick, ((Component)this).transform.position + val, Random.rotation);
		val3 = ((Component)PlayerController.instance).transform.position + Vector3.up * aimHeight - ((Component)val4).transform.position;
		val4.linearVelocity = val3.normalized * launchSpeed;
	}
}
