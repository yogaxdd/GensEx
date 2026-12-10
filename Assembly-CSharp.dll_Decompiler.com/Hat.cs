using UnityEngine;

public class Hat : MonoBehaviour
{
	public HatSO hatSO;

	public Transform fullModel;

	public Transform leftHalf;

	public Transform rightHalf;

	public AudioSource aud;

	public void Break(Transform leftHand, Transform rightHand)
	{
		((Component)fullModel).gameObject.SetActive(false);
		((Component)leftHalf).gameObject.SetActive(true);
		leftHalf.SetParent(leftHand, true);
		((Component)rightHalf).gameObject.SetActive(true);
		rightHalf.SetParent(rightHand, true);
		PlayerController.instance.DropHead();
		aud.Play();
	}
}
