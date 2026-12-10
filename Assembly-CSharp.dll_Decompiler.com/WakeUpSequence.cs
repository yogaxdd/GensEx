using System.Collections;
using UnityEngine;

public class WakeUpSequence : MonoBehaviour
{
	private void Start()
	{
		((MonoBehaviour)this).StartCoroutine(DoWakeUp());
	}

	private IEnumerator DoWakeUp()
	{
		PlayerController player = PlayerController.instance;
		player.blockers.Add((Object)(object)this);
		yield return null;
		player.anim.CrossFade("lyingDown", 0.01f);
		yield return (object)new WaitForSeconds(3f);
		player.anim.CrossFade("sitUp", 0.1f);
		yield return (object)new WaitForSeconds(2f);
		player.anim.CrossFade("default", 0.25f);
		yield return (object)new WaitForSeconds(0.3f);
		player.blockers.Remove((Object)(object)this);
	}
}
