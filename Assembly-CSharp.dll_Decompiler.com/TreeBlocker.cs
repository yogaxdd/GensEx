using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TreeBlocker : MonoBehaviour
{
	public Animator anim;

	public int stateCount = 3;

	public UnityEvent onAllStatesVisited;

	private List<string> visitedStates = new List<string>();

	public void SetBlock(string blockType, bool blocked)
	{
		anim.SetBool(blockType, blocked);
		if (!visitedStates.Contains(blockType))
		{
			visitedStates.Add(blockType);
			if (visitedStates.Count == stateCount)
			{
				onAllStatesVisited.Invoke();
			}
		}
	}
}
