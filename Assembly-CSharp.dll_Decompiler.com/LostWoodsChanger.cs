using Unity.Cinemachine;
using UnityEngine;

public class LostWoodsChanger : MonoBehaviour
{
	public float teleportDistance = 16f;

	public Transform RoomMiddlePos;

	public Transform RoomNorthPos;

	public Transform RoomEastPos;

	public Transform RoomSouthPos;

	public Transform RoomWestPos;

	public LostWoodsRoom currentRoom;

	private void Start()
	{
		LoadRoom(currentRoom);
	}

	public void GoNorth()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		DoJump(Vector3.back);
		LoadRoom(currentRoom?.RoomNorth);
	}

	public void GoEast()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		DoJump(Vector3.left);
		LoadRoom(currentRoom?.RoomEast);
	}

	public void GoSouth()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		DoJump(Vector3.forward);
		LoadRoom(currentRoom?.RoomSouth);
	}

	public void GoWest()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		DoJump(Vector3.right);
		LoadRoom(currentRoom?.RoomWest);
	}

	private void DoJump(Vector3 jump)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		CinemachineCamera cineCam = GameManager.instance.cineCam;
		Rigidbody rb = PlayerController.instance.rb;
		rb.position += jump * teleportDistance;
		((Component)PlayerController.instance).transform.position = PlayerController.instance.rb.position;
		((CinemachineVirtualCameraBase)cineCam).OnTargetObjectWarped(((Component)PlayerController.instance).transform, jump * teleportDistance);
	}

	private void LoadRoom(LostWoodsRoom newRoom)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)currentRoom != (Object)null)
		{
			((Component)currentRoom).gameObject.SetActive(false);
			if ((Object)(object)currentRoom.RoomNorth != (Object)null)
			{
				((Component)currentRoom.RoomNorth).gameObject.SetActive(false);
			}
			if ((Object)(object)currentRoom.RoomEast != (Object)null)
			{
				((Component)currentRoom.RoomEast).gameObject.SetActive(false);
			}
			if ((Object)(object)currentRoom.RoomSouth != (Object)null)
			{
				((Component)currentRoom.RoomSouth).gameObject.SetActive(false);
			}
			if ((Object)(object)currentRoom.RoomWest != (Object)null)
			{
				((Component)currentRoom.RoomWest).gameObject.SetActive(false);
			}
		}
		if ((Object)(object)newRoom != (Object)null)
		{
			((Component)newRoom).transform.position = RoomMiddlePos.position;
			((Component)newRoom).gameObject.SetActive(true);
			if ((Object)(object)newRoom.RoomNorth != (Object)null)
			{
				((Component)newRoom.RoomNorth).transform.position = RoomNorthPos.position;
				((Component)newRoom.RoomNorth).gameObject.SetActive(true);
			}
			if ((Object)(object)newRoom.RoomEast != (Object)null)
			{
				((Component)newRoom.RoomEast).transform.position = RoomEastPos.position;
				((Component)newRoom.RoomEast).gameObject.SetActive(true);
			}
			if ((Object)(object)newRoom.RoomSouth != (Object)null)
			{
				((Component)newRoom.RoomSouth).transform.position = RoomSouthPos.position;
				((Component)newRoom.RoomSouth).gameObject.SetActive(true);
			}
			if ((Object)(object)newRoom.RoomWest != (Object)null)
			{
				((Component)newRoom.RoomWest).transform.position = RoomWestPos.position;
				((Component)newRoom.RoomWest).gameObject.SetActive(true);
			}
		}
		currentRoom = newRoom;
	}
}
