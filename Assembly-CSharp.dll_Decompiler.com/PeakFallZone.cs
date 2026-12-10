using Unity.Cinemachine;
using UnityEngine;

public class PeakFallZone : MonoBehaviour
{
	public CinemachineCamera cam;

	public void Fall()
	{
		PlayerController.instance.autoRespawn = false;
		PlayerController.instance.Kill();
		((CinemachineVirtualCameraBase)cam).Priority.Enabled = true;
	}
}
