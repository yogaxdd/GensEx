using System;

namespace CharacterCreator;

[Serializable]
public class SerializeableChosenOption
{
	public int meshIndex;

	public int materialIndex;

	public int materialIndex2;

	public int materialIndex3;

	public CharacterMeshOptionType optionType;

	public SerializeableChosenOption(int meshIndex, int materialIndex, int matIndex2, int matIndex3, CharacterMeshOptionType optionType)
	{
		this.meshIndex = meshIndex;
		this.materialIndex = materialIndex;
		this.optionType = optionType;
		materialIndex2 = matIndex2;
		materialIndex3 = matIndex3;
	}
}
