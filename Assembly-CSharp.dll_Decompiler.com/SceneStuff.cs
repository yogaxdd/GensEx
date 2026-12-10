using System;
using Unity.Cinemachine;
using UnityEngine;

public class SceneStuff : MonoBehaviour
{
	public Checkpoint[] checkpoints;

	[SerializeField]
	private Collider camConfiner;

	[SerializeField]
	private float camAngle = 30f;

	[SerializeField]
	private float camDistance = 15f;

	[SerializeField]
	private AudioClip music;

	[SerializeField]
	private GameObject challengeTraps;

	public int levelIndex = -1;

	[NonSerialized]
	public AllAxesCheck allAxesCheck;

	public static SceneStuff inst;

	[Header("Debug")]
	public bool forceKaizo;

	private void Awake()
	{
		inst = this;
	}

	private void Start()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (levelIndex >= 0)
		{
			GameManager.instance.currentLevel = levelIndex;
		}
		((Component)GameManager.instance.cineCam).GetComponent<CinemachineConfiner3D>().BoundingVolume = camConfiner;
		((Component)GameManager.instance.cineCam).transform.rotation = Quaternion.Euler(Vector3.right * camAngle);
		((Component)GameManager.instance.cineCam).GetComponent<CinemachinePositionComposer>().CameraDistance = camDistance;
		if ((Object)(object)music != (Object)null)
		{
			GameManager.instance.StartMusic(music);
		}
		if (PlayerData.activeFile.Kaizo && (Object)(object)challengeTraps != (Object)null)
		{
			challengeTraps.SetActive(true);
		}
	}

	private void OnDestroy()
	{
		if ((Object)(object)music != (Object)null)
		{
			GameManager.instance.StopMusic(music);
		}
	}
}
