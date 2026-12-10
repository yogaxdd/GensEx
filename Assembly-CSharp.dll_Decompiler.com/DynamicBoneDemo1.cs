using UnityEngine;

public class DynamicBoneDemo1 : MonoBehaviour
{
	public GameObject m_Player;

	private float m_weight = 1f;

	private void Update()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		m_Player.transform.Rotate(new Vector3(0f, Input.GetAxis("Horizontal") * Time.deltaTime * 200f, 0f));
		m_Player.transform.Translate(((Component)this).transform.forward * Input.GetAxis("Vertical") * Time.deltaTime * 4f);
	}

	private void OnGUI()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		float num = 50f;
		float num2 = 50f;
		float num3 = 100f;
		float num4 = 200f;
		float num5 = 24f;
		GUI.Label(new Rect(num, num2, num4, num5), "Press arrow key to move");
		Animation componentInChildren = m_Player.GetComponentInChildren<Animation>();
		num2 += num5;
		((Behaviour)componentInChildren).enabled = GUI.Toggle(new Rect(num, num2, num4, num5), ((Behaviour)componentInChildren).enabled, "Play animation");
		num2 += num5 * 2f;
		DynamicBone[] components = m_Player.GetComponents<DynamicBone>();
		GUI.Label(new Rect(num, num2, num4, num5), "Choose dynamic bone:");
		num2 += num5;
		((Behaviour)components[0]).enabled = GUI.Toggle(new Rect(num, num2, num3, num5), ((Behaviour)components[0]).enabled, "Breasts");
		num2 += num5;
		((Behaviour)components[1]).enabled = GUI.Toggle(new Rect(num, num2, num3, num5), ((Behaviour)components[1]).enabled, "Tail");
		num2 += num5;
		GUI.Label(new Rect(num, num2, num4, num5), "Weight");
		m_weight = GUI.HorizontalSlider(new Rect(num + 50f, num2 + 5f, num3, num5), m_weight, 0f, 1f);
		DynamicBone[] array = components;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetWeight(m_weight);
		}
	}
}
