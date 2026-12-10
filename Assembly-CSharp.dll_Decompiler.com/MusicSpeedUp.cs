using UnityEngine;

public class MusicSpeedUp : MonoBehaviour
{
	public float maxPitch = 2f;

	public float timeToMax = 10f;

	private PlayerController player;

	private bool inZone;

	private float pitch = 1f;

	private void OnTriggerEnter(Collider other)
	{
		if (((Behaviour)this).enabled && Object.op_Implicit((Object)(object)((Component)other).GetComponent<PlayerController>()))
		{
			PlayerController component = ((Component)other).GetComponent<PlayerController>();
			if ((Object)(object)component != (Object)null && !component.dead)
			{
				player = component;
				inZone = true;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (((Behaviour)this).enabled)
		{
			PlayerController component = ((Component)other).GetComponent<PlayerController>();
			if ((Object)(object)component != (Object)null && !component.dead)
			{
				inZone = false;
				player = null;
				GameManager.instance.musicSource.pitch = 1f;
				GameManager.instance.audioMixer.SetFloat("MusicPitch", 1f);
				pitch = 1f;
			}
		}
	}

	private void Update()
	{
		if (inZone && (Object)(object)player != (Object)null && !player.dead)
		{
			pitch = Mathf.Clamp(pitch + (maxPitch - 1f) / timeToMax * Time.deltaTime, 1f, maxPitch);
			GameManager.instance.musicSource.pitch = pitch;
			GameManager.instance.audioMixer.SetFloat("MusicPitch", 1f / pitch);
		}
	}
}
