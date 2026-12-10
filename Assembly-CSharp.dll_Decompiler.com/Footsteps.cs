using System.Linq;
using UnityEngine;
using UnityEngine.VFX;

public class Footsteps : MonoBehaviour
{
	public Transform[] feet;

	public GenericDictionary<string, AudioClip> clips = new GenericDictionary<string, AudioClip>();

	public VisualEffect leftFootEffect;

	public VisualEffect rightFootEffect;

	public LayerMask layerMask;

	private float stepPos = 0.2f;

	private AudioSource aud;

	private float[] lastYs;

	private void Start()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		aud = ((Component)this).GetComponent<AudioSource>();
		lastYs = new float[feet.Length];
		for (int i = 0; i < lastYs.Length; i++)
		{
			lastYs[i] = feet[i].position.y;
		}
	}

	private void Update()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = default;
		for (int i = 0; i < feet.Length; i++)
		{
			float num = feet[i].position.y - ((Component)this).transform.position.y;
			if (num <= stepPos && lastYs[i] > stepPos)
			{
				AudioClip val2;
				if (Physics.Raycast(((Component)this).transform.position + Vector3.up * 0.5f, Vector3.down, ref val, 1f, LayerMask.op_Implicit(layerMask), (QueryTriggerInteraction)1))
				{
					string tag = ((Component)val.collider).tag;
					val2 = ((!clips.ContainsKey(tag)) ? clips.First().Value : clips[tag]);
				}
				else
				{
					val2 = clips.First().Value;
				}
				if ((Object)(object)val2 != (Object)(object)aud.clip)
				{
					aud.clip = val2;
				}
				aud.time = 0f;
				aud.Play();
				if ((Object)(object)leftFootEffect != (Object)null && (Object)(object)rightFootEffect != (Object)null)
				{
					((((Component)leftFootEffect).transform.position.y < ((Component)rightFootEffect).transform.position.y) ? leftFootEffect : rightFootEffect).SendEvent("Burst");
				}
			}
			lastYs[i] = num;
		}
	}
}
