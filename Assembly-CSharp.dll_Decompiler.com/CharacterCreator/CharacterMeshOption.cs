using UnityEngine;

namespace CharacterCreator;

[CreateAssetMenu(fileName = "CharacterMeshOption", menuName = "CharacterCreator/Character Mesh Option")]
public class CharacterMeshOption : ScriptableObject
{
	public CharacterMeshOptionType optionType;

	public SkinnedMeshRenderer mesh;

	public MeshRenderer unskinnedMesh;

	public CharaBoneOption unskinnedBoneOption;

	public bool cutHair;

	public Vector3 cutoffPoint;

	public Vector3 cutoffNormal;

	public bool skin;

	public bool castShadows = true;

	public MaterialOption[] materialOptions;

	public MaterialOption[] materialOptions2;

	public MaterialOption[] materialOptions3;

	public CharacterMeshOption[] requiredOtherMeshes;

	public CharacterMeshOption[] disallowedOtherMeshes;

	public Material secondMaterial;

	public bool showInCreator = true;

	public bool copyMatOption;

	public PosterElement[] posterElements;

	public Sprite Icon;

	public bool symbolic;

	public CharacterMeshOption hatDefault;
}
