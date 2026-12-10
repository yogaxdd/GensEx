using System.Collections;
using UnityEngine;

public class CowerLoop : MonoBehaviour
{
	[SerializeField]
	private Animator playerAnim;

	[SerializeField]
	private PunchTree tree1;

	[SerializeField]
	private PunchTree tree2;

	[SerializeField]
	private float timeBetweenPunches;

	[SerializeField]
	private AudioSource aud;

	[SerializeField]
	private ParticleSystem ps1;

	[SerializeField]
	private ParticleSystem ps2;

	private IEnumerator Start()
	{
		playerAnim.SetBool("cower", true);
		bool secondTree = false;
		while (true)
		{
			PunchTree punchTree = (secondTree ? tree2 : tree1);
			ParticleSystem ps = (secondTree ? ps2 : ps1);
			punchTree.DoGroundPunch();
			secondTree = !secondTree;
			aud.Play();
			yield return (object)new WaitForSeconds(0.08f);
			playerAnim.SetTrigger("takeHit");
			ps.Play();
			yield return (object)new WaitForSeconds(timeBetweenPunches - 0.08f);
		}
	}
}
