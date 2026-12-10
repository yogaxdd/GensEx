using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FallingSequence : MonoBehaviour
{
	public CinemachineCamera fallCam;

	public CanvasGroup fade;

	public void StartFall()
	{
		((MonoBehaviour)this).StartCoroutine(DoFall());
	}

	private IEnumerator DoFall()
	{
		yield return (object)new WaitForSeconds(1.5f);
		((CinemachineVirtualCameraBase)fallCam).Priority.Enabled = true;
		yield return (object)new WaitForSeconds(3f);
		TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(DOTweenModuleUI.DOFade(fade, 1f, 3f), (Ease)8);
		yield return (object)new WaitForSeconds(3f);
		SceneManager.LoadSceneAsync("end");
	}
}
