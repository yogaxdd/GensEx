using CharacterCreator;
using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Scriptable Objects/GameSettings")]
public class GameSettings : ScriptableObject
{
	public LevelInfo[] levels;

	public HatSO[] hats;

	public SerializeableChosenOptions defaultChara;
}
