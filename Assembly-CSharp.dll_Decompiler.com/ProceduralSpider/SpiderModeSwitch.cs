using UnityEngine;

namespace ProceduralSpider;

[RequireComponent(typeof(SpiderPlayerController))]
[RequireComponent(typeof(SpiderNPCController))]
public class SpiderModeSwitch : MonoBehaviour
{
	public KeyCode keyCodeSwitch = (KeyCode)9;

	public Camera playerCamera;

	public Camera npcCamera;

	private SpiderPlayerController playerController;

	private SpiderNPCController npcController;

	private void Awake()
	{
		playerController = ((Component)this).GetComponent<SpiderPlayerController>();
		npcController = ((Component)this).GetComponent<SpiderNPCController>();
	}

	private void Start()
	{
		if (Object.op_Implicit((Object)(object)playerCamera))
		{
			((Behaviour)playerCamera).enabled = true;
		}
		if (Object.op_Implicit((Object)(object)playerController))
		{
			((Behaviour)playerController).enabled = true;
		}
		if (Object.op_Implicit((Object)(object)npcCamera))
		{
			((Behaviour)npcCamera).enabled = false;
		}
		if (Object.op_Implicit((Object)(object)npcController))
		{
			((Behaviour)npcController).enabled = false;
		}
	}

	private void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (Input.GetKeyDown(keyCodeSwitch))
		{
			if (Object.op_Implicit((Object)(object)playerCamera))
			{
				((Behaviour)playerCamera).enabled = !((Behaviour)playerCamera).enabled;
			}
			if (Object.op_Implicit((Object)(object)npcCamera))
			{
				((Behaviour)npcCamera).enabled = !((Behaviour)npcCamera).enabled;
			}
			if (Object.op_Implicit((Object)(object)npcController))
			{
				((Behaviour)npcController).enabled = !((Behaviour)npcController).enabled;
			}
			if (Object.op_Implicit((Object)(object)playerController))
			{
				((Behaviour)playerController).enabled = !((Behaviour)playerController).enabled;
			}
		}
	}

	public SpiderModeSwitch()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
	}
}
