using UnityEngine;

namespace CharacterCreator;

[CreateAssetMenu(fileName = "CharacterOptions", menuName = "CharacterCreator/Character Options")]
public class CharacterOptions : ScriptableObject
{
	public GenericDictionary<CharacterMeshOptionType, CharacterMeshOption[]> options;

	public SkinOption[] skinMaterialOptions;

	public Color[] posterSkinOptions;

	public Color[] posterHairOptions;
}
