using System.Collections;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class EndSequence : MonoBehaviour
{
	public GameObject endScreen;

	public GameObject corpse;

	public CinemachineCamera cineCam;

	public Animation anim;

	public Selectable continueBtn;

	public AudioSource aud;

	private bool started;

	private bool hit;

	public void StartSequence()
	{
		((Component)this).gameObject.SetActive(true);
		((MonoBehaviour)this).StartCoroutine(DoSequence());
	}

	private IEnumerator DoSequence()
	{
		((Behaviour)PlayerController.instance).enabled = false;
		PlayerController.instance.rb.linearVelocity = Vector3.zero;
		PlayerController.instance.anim.SetFloat("speed", 0f);
		ShortcutExtensions.DORotate(((Component)PlayerController.instance).transform, new Vector3(0f, 180f, 0f), 0.3f, (RotateMode)0);
		yield return (object)new WaitForSeconds(0.5f);
		PlayerController.instance.anim.CrossFade("wave_hand", 0.1f);
		started = true;
	}

	private void Update()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (started && !hit && ((Component)PlayerController.instance).transform.position.x - ((Component)this).transform.position.x < 3f)
		{
			GameManager.instance.musicSource.Stop();
			aud.Stop();
			endScreen.SetActive(true);
			continueBtn.Select();
			hit = true;
			((Component)PlayerController.instance).gameObject.SetActive(false);
			((Component)this).transform.Translate(Vector3.right * 4f, (Space)0);
			((Behaviour)((Component)this).GetComponent<LinearFlyTree>()).enabled = false;
			corpse.SetActive(true);
			((Component)cineCam).gameObject.SetActive(true);
		}
	}

	public void PlayEnding()
	{
		aud.Play();
		endScreen.SetActive(false);
		anim.Play();
	}

	public void ToAfterlife()
	{
		GameManager.instance.fadeout.alpha = 1f;
		GameManager.instance.NextLevel();
	}

	public void StartFade()
	{
		DOTweenModuleUI.DOFade(GameManager.instance.fadeout, 1f, 3f);
	}
}
