using UnityEngine;

namespace BigRookGames.Weapons;

public class GunfireController : MonoBehaviour
{
	public AudioClip GunShotClip;

	public AudioClip ReloadClip;

	public AudioSource source;

	public AudioSource reloadSource;

	public Vector2 audioPitch = new Vector2(0.9f, 1.1f);

	public GameObject muzzlePrefab;

	public GameObject muzzlePosition;

	public bool autoFire;

	public float shotDelay = 0.5f;

	public bool rotate = true;

	public float rotationSpeed = 0.25f;

	public GameObject scope;

	public bool scopeActive = true;

	private bool lastScopeState;

	[Tooltip("The projectile gameobject to instantiate each time the weapon is fired.")]
	public GameObject projectilePrefab;

	[Tooltip("Sometimes a mesh will want to be disabled on fire. For example: when a rocket is fired, we instantiate a new rocket, and disable the visible rocket attached to the rocket launcher")]
	public GameObject projectileToDisableOnFire;

	[SerializeField]
	private float timeLastFired;

	private void Start()
	{
		if ((Object)(object)source != (Object)null)
		{
			source.clip = GunShotClip;
		}
		timeLastFired = 0f;
		lastScopeState = scopeActive;
	}

	private void Update()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (rotate)
		{
			((Component)this).transform.localEulerAngles = new Vector3(((Component)this).transform.localEulerAngles.x, ((Component)this).transform.localEulerAngles.y + rotationSpeed, ((Component)this).transform.localEulerAngles.z);
		}
		if (autoFire && timeLastFired + shotDelay <= Time.time)
		{
			FireWeapon();
		}
		if (Object.op_Implicit((Object)(object)scope) && lastScopeState != scopeActive)
		{
			lastScopeState = scopeActive;
			scope.SetActive(scopeActive);
		}
	}

	public void FireWeapon()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		timeLastFired = Time.time;
		Object.Instantiate<GameObject>(muzzlePrefab, muzzlePosition.transform);
		if ((Object)(object)projectilePrefab != (Object)null)
		{
			Object.Instantiate<GameObject>(projectilePrefab, muzzlePosition.transform.position, muzzlePosition.transform.rotation, ((Component)this).transform);
		}
		if ((Object)(object)projectileToDisableOnFire != (Object)null)
		{
			projectileToDisableOnFire.SetActive(false);
			((MonoBehaviour)this).Invoke("ReEnableDisabledProjectile", 3f);
		}
		if (!((Object)(object)source != (Object)null))
		{
			return;
		}
		if (((Component)source).transform.IsChildOf(((Component)this).transform))
		{
			source.Play();
			return;
		}
		AudioSource val = Object.Instantiate<AudioSource>(source);
		if ((Object)(object)(val = Object.Instantiate<AudioSource>(source)) != (Object)null && (Object)(object)val.outputAudioMixerGroup != (Object)null && (Object)(object)val.outputAudioMixerGroup.audioMixer != (Object)null)
		{
			val.outputAudioMixerGroup.audioMixer.SetFloat("Pitch", Random.Range(audioPitch.x, audioPitch.y));
			val.pitch = Random.Range(audioPitch.x, audioPitch.y);
			val.PlayOneShot(GunShotClip);
			Object.Destroy((Object)(object)((Component)val).gameObject, 4f);
		}
	}

	private void ReEnableDisabledProjectile()
	{
		reloadSource.Play();
		projectileToDisableOnFire.SetActive(true);
	}

	public GunfireController()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
	}
}
