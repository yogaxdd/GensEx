using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
	public LabeledButton levelBtn;

	public GameObject lockedBtn;

	public RectTransform[] rows;

	private List<GameObject> spawnBtns = new List<GameObject>();

	public void Set(int maxLevel, int saveIndex)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		foreach (GameObject spawnBtn in spawnBtns)
		{
			Object.Destroy((Object)(object)spawnBtn);
		}
		spawnBtns.Clear();
		for (int i = 0; i < GameManager.instance.settings.levels.Length; i++)
		{
			LevelInfo level = GameManager.instance.settings.levels[i];
			if (i <= maxLevel)
			{
				LabeledButton labeledButton = Object.Instantiate<LabeledButton>(levelBtn, (Transform)(object)rows[level.act - 1]);
				labeledButton.label.text = level.displayName;
				spawnBtns.Add(((Component)labeledButton).gameObject);
				labeledButton.btn.onPress.AddListener((UnityAction)(() =>
				{
					GameManager.instance.Load(saveIndex);
					PlayerData.activeFile.checkpoint = -1;
					GameManager.instance.replayMode = true;
					GameManager.instance.JumpToLevel(level.loadName);
				}));
				if (i == 0)
				{
					((Selectable)labeledButton.btn).Select();
				}
			}
			else
			{
				GameObject item = Object.Instantiate<GameObject>(lockedBtn, (Transform)(object)rows[level.act - 1]);
				spawnBtns.Add(item);
			}
		}
	}
}
