using System.Collections;
using System.Collections.Generic;
using CharacterCreator;
using UnityEngine;
using UnityEngine.UI;

public class WantedPoster : MonoBehaviour
{
	[SerializeField]
	private CharacterOptions options;

	[SerializeField]
	private SpriteRenderer protoSprite;

	[SerializeField]
	private Image protoImage;

	[SerializeField]
	private bool autoGenerate = true;

	private List<GameObject> sprites = new List<GameObject>();

	private void Start()
	{
		if (autoGenerate)
		{
			((MonoBehaviour)this).StartCoroutine(GenerateOnDelay());
		}
	}

	private IEnumerator GenerateOnDelay()
	{
		yield return null;
		Generate();
	}

	public void Generate()
	{
		Generate(PlayerData.activeFile.appearance);
	}

	public void Generate(SerializeableChosenOptions appearance)
	{
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		foreach (GameObject sprite in sprites)
		{
			Object.Destroy((Object)(object)sprite);
		}
		sprites.Clear();
		foreach (SerializeableChosenOption meshOption in appearance.meshOptions)
		{
			if (meshOption == null || !((Object)(object)options != (Object)null) || options.options == null || !options.options.ContainsKey(meshOption.optionType))
			{
				continue;
			}
			CharacterMeshOption[] array = options.options[meshOption.optionType];
			if (array == null)
			{
				continue;
			}
			CharacterMeshOption characterMeshOption = array[meshOption.meshIndex];
			if (!((Object)(object)characterMeshOption != (Object)null))
			{
				continue;
			}
			PosterElement[] posterElements = characterMeshOption.posterElements;
			foreach (PosterElement posterElement in posterElements)
			{
				if (!((Object)(object)posterElement.sprite != (Object)null) || (posterElement.matIndex >= 0 && posterElement.matIndex != meshOption.materialIndex))
				{
					continue;
				}
				if ((Object)(object)protoSprite != (Object)null)
				{
					SpriteRenderer val = Object.Instantiate<SpriteRenderer>(protoSprite, ((Component)protoSprite).transform.position, ((Component)protoSprite).transform.rotation);
					((Component)val).transform.SetParent(((Component)this).transform);
					val.sprite = posterElement.sprite;
					((Renderer)val).sortingOrder = posterElement.sortingOrder;
					((Component)val).gameObject.SetActive(true);
					((Component)val).transform.localScale = ((Component)protoSprite).transform.localScale;
					sprites.Add(((Component)val).gameObject);
					if (characterMeshOption.optionType == CharacterMeshOptionType.Head)
					{
						Color color = options.posterSkinOptions[appearance.skinIndex];
						val.color = color;
					}
					else if (characterMeshOption.optionType == CharacterMeshOptionType.Hair || characterMeshOption.optionType == CharacterMeshOptionType.FacialHair)
					{
						Color color2 = options.posterHairOptions[meshOption.materialIndex];
						val.color = color2;
					}
				}
				else
				{
					Image val2 = Object.Instantiate<Image>(protoImage, ((Component)protoImage).transform.position, ((Component)protoImage).transform.rotation);
					((Component)val2).transform.SetParent(((Component)this).transform);
					val2.sprite = posterElement.sprite;
					((Component)val2).transform.SetSiblingIndex(posterElement.sortingOrder);
					((Component)val2).gameObject.SetActive(true);
					((Component)val2).transform.localScale = ((Component)protoImage).transform.localScale;
					sprites.Add(((Component)val2).gameObject);
					if (characterMeshOption.optionType == CharacterMeshOptionType.Head)
					{
						Color color3 = options.posterSkinOptions[appearance.skinIndex];
						((Graphic)val2).color = color3;
					}
					else if (characterMeshOption.optionType == CharacterMeshOptionType.Hair || characterMeshOption.optionType == CharacterMeshOptionType.FacialHair)
					{
						Color color4 = options.posterHairOptions[meshOption.materialIndex];
						((Graphic)val2).color = color4;
					}
				}
			}
		}
	}
}
