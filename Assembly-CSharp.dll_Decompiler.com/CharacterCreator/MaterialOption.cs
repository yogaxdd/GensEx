using System;
using UnityEngine;

namespace CharacterCreator;

[Serializable]
public class MaterialOption
{
	public Sprite icon;

	public Material material;

	public bool allowed = true;
}
