using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using Yarn.Unity;

public class DialogueSelectFix : MonoBehaviour
{
	public DialogueRunner dialogueRunner;

	private void Start()
	{
		((UnityEvent<string>)(object)dialogueRunner.onNodeComplete).AddListener((UnityAction<string>)DeselectUIItem);
	}

	private void DeselectUIItem(string node)
	{
		EventSystem current = EventSystem.current;
		if ((Object)(object)current != (Object)null && (Object)(object)current.currentSelectedGameObject != (Object)null)
		{
			current.SetSelectedGameObject((GameObject)null);
		}
	}
}
