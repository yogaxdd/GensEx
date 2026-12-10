using UnityEngine;

public class DemoAnimationSelector : MonoBehaviour
{
	private Animator m_Animator;

	public void SwitchAnimation(int index)
	{
		if (!Object.op_Implicit((Object)(object)m_Animator))
		{
			m_Animator = ((Component)this).GetComponentInChildren<Animator>();
		}
		if (Object.op_Implicit((Object)(object)m_Animator))
		{
			m_Animator.SetInteger("Mode", index);
		}
	}
}
