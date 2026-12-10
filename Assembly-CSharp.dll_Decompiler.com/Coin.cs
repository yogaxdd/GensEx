using System.Collections;
using UnityEngine;

public class Coin : MonoBehaviour
{
	[SerializeField]
	private string coinId;

	[SerializeField]
	private AudioSource aud;

	[SerializeField]
	private AnimationCurve heightCurve;

	[SerializeField]
	private float maxHeight = 30f;

	[SerializeField]
	private float ascendTime = 2f;

	private bool collected;

	private void Start()
	{
		if (PlayerData.activeFile.coinsCollected.Contains(coinId))
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	public void Collect()
	{
		if (!collected)
		{
			((MonoBehaviour)this).StartCoroutine(DoCollect());
		}
	}

	private IEnumerator DoCollect()
	{
		if (!PlayerData.activeFile.coinsCollected.Contains(coinId))
		{
			PlayerData.activeFile.coinsCollected.Add(coinId);
			PlayerData.activeFile.coinCount++;
		}
		aud.Play();
		float startHeight = ((Component)this).transform.position.y;
		for (float t = 0f; t < ascendTime; t += Time.deltaTime)
		{
			((Component)this).transform.position = new Vector3(((Component)this).transform.position.x, startHeight + heightCurve.Evaluate(t / ascendTime) * maxHeight, ((Component)this).transform.position.z);
			yield return null;
		}
		Object.Destroy((Object)(object)((Component)((Component)this).transform.root).gameObject);
	}
}
