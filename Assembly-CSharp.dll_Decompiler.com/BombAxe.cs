using UnityEngine;

public class BombAxe : HeldAxe
{
	public ExplodingPresent exploderPrefab;

	public override bool Swing()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Object.Instantiate<ExplodingPresent>(exploderPrefab, ((Component)this).transform.position, ((Component)this).transform.rotation).Detonate();
		PlayerController.instance.StopHoldingAxe();
		PlayerData.activeFile.RecordAxeBreak(AxeType.Bomb);
		return false;
	}
}
