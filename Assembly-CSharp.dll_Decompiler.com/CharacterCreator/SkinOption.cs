using System;
using UnityEngine;

namespace CharacterCreator;

[Serializable]
public class SkinOption
{
	public Sprite icon;

	public Material material;

	public bool showInCreator = true;
}
