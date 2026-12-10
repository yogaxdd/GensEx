using System;
using UnityEngine;

namespace CharacterCreator;

[Serializable]
public class PosterElement
{
	public Sprite sprite;

	public int sortingOrder;

	public int matIndex = -1;
}
