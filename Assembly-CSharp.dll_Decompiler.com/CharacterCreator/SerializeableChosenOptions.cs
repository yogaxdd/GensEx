using System;
using System.Collections.Generic;
using UnityEngine;

namespace CharacterCreator;

[Serializable]
public class SerializeableChosenOptions
{
	public int skinIndex;

	public Color eyeColor = Color.blue;

	public List<SerializeableChosenOption> meshOptions;

	public SerializeableChosenOptions(List<SerializeableChosenOption> options, int skinIndex, Color eyeColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		meshOptions = options;
		this.skinIndex = skinIndex;
		this.eyeColor = eyeColor;
	}
}
