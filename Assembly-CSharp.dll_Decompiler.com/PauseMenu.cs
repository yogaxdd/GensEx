using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
	[SerializeField]
	private GameObject firstMenu;

	[SerializeField]
	private GameObject quitConfirmMenu;

	[SerializeField]
	private Selectable defaultBtn;

	[SerializeField]
	private GameObject hatMenu;

	[SerializeField]
	private HatBtn hatDefaultBtn;

	public SettingsMenu settingsMenu;

	[SerializeField]
	private Selectable settingsDefaultBtn;

	[SerializeField]
	private Selectable quitConfirmDefaultBtn;

	[SerializeField]
	private Transform hatList;

	[SerializeField]
	private HatBtn hatBtnPrefab;

	[SerializeField]
	private TMP_Text coinCount;

	[Header("Tree Button")]
	[SerializeField]
	private GameObject treeBtn;

	[SerializeField]
	private RectTransform attackTree;

	[SerializeField]
	private RectTransform windUpPos;

	[SerializeField]
	private float windUpTime = 1f;

	[SerializeField]
	private float waitTime = 1f;

	[SerializeField]
	private float attackSpeed = 1000f;

	[SerializeField]
	private float attackLife = 3f;

	[SerializeField]
	private float hitForce = 2000f;

	[NonSerialized]
	public bool showing;

	private Vector3 treeStartLocalPos;

	private Transform treeStartParent;

	private Vector3 treeStartScale;

	private List<HatBtn> hatBtns = new List<HatBtn>();

	private IEnumerator attackCoroutine;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		treeStartLocalPos = ((Transform)attackTree).localPosition;
		treeStartParent = ((Transform)attackTree).parent;
		treeStartScale = ((Transform)attackTree).localScale;
		hatDefaultBtn.menu = this;
		for (int i = 0; i < PlayerData.activeFile.hatStates.Length; i++)
		{
			HatBtn hatBtn = Object.Instantiate<HatBtn>(hatBtnPrefab, hatList);
			hatBtn.menu = this;
			hatBtns.Add(hatBtn);
		}
		RefreshHatStates();
	}

	public void RefreshHatStates()
	{
		for (int i = 0; i < PlayerData.activeFile.hatStates.Length; i++)
		{
			hatBtns[i].Set(GameManager.instance.settings.hats[i], PlayerData.activeFile.hatStates[i], PlayerData.activeFile.currentHat == i);
		}
	}

	public void Toggle()
	{
		if (showing || (!((Object)(object)PlayerController.instance == (Object)null) && !PlayerController.instance.blocked && !PlayerController.instance.dead))
		{
			showing = !showing;
			if (showing)
			{
				Show();
			}
			else
			{
				Hide();
			}
		}
	}

	private void Show()
	{
		PlayerController.instance?.blockers.Add((Object)(object)this);
		Time.timeScale = 0f;
		firstMenu.SetActive(true);
		defaultBtn.Select();
		GameManager.instance.interactPrompt.Hide();
	}

	private void Hide()
	{
		PlayerController.instance?.blockers.Remove((Object)(object)this);
		Time.timeScale = 1f;
		firstMenu.SetActive(false);
		hatMenu.SetActive(false);
		((Component)settingsMenu).gameObject.SetActive(false);
		quitConfirmMenu.SetActive(false);
		EventSystem.current.SetSelectedGameObject((GameObject)null);
	}

	public void ToFirstMenu()
	{
		firstMenu.SetActive(true);
		((Component)settingsMenu).gameObject.SetActive(false);
		hatMenu.SetActive(false);
		quitConfirmMenu.SetActive(false);
		defaultBtn.Select();
	}

	public void ToHatMenu()
	{
		RefreshHatStates();
		coinCount.text = $"Coins: {PlayerData.activeFile.coinCount}";
		firstMenu.SetActive(false);
		hatMenu.SetActive(true);
		((Selectable)hatDefaultBtn.button).Select();
	}

	public void ToSettingsMenu()
	{
		firstMenu.SetActive(false);
		((Component)settingsMenu).gameObject.SetActive(true);
		settingsDefaultBtn.Select();
	}

	public void ToQuitConfirm()
	{
		firstMenu.SetActive(false);
		quitConfirmMenu.SetActive(true);
		quitConfirmDefaultBtn.Select();
	}

	public void ToMainMenu()
	{
		CancelTreeBtn();
		showing = false;
		Hide();
		SceneManager.LoadScene(0);
	}

	public void Quit()
	{
		Application.Quit();
	}

	public void WishlistLink()
	{
		Application.OpenURL("https://store.steampowered.com/app/4171850/Trees_Hate_You");
	}

	public void TreeBtn()
	{
		treeBtn.SetActive(false);
		((Component)attackTree).gameObject.SetActive(true);
		((Transform)attackTree).SetParent(((Component)this).transform, true);
		((Transform)attackTree).SetAsFirstSibling();
		Toggle();
		attackCoroutine = DoAttack();
		((MonoBehaviour)GameManager.instance).StartCoroutine(attackCoroutine);
	}

	private IEnumerator DoAttack()
	{
		DOTweenModuleUI.DOAnchorPos(attackTree, windUpPos.anchoredPosition, 1f, false);
		ShortcutExtensions.DOScale((Transform)(object)attackTree, ((Transform)windUpPos).localScale, 1f);
		yield return (object)new WaitForSeconds(windUpTime + waitTime);
		bool hit = false;
		Vector2 val = RectTransformUtility.WorldToScreenPoint(Camera.main, ((Component)PlayerController.instance).transform.position + Vector3.up);
		Vector2 playerAnchorPos = Vector2.op_Implicit(((Component)this).transform.InverseTransformPoint(Vector2.op_Implicit(val)));
		Vector2 diff = playerAnchorPos - attackTree.anchoredPosition;
		for (float t = 0f; t < attackLife; t += Time.deltaTime)
		{
			RectTransform val2 = attackTree;
			val2.anchoredPosition += diff.normalized * attackSpeed * Time.deltaTime;
			if (!hit && Vector2.Distance(attackTree.anchoredPosition, playerAnchorPos) < 50f)
			{
				PlayerController.instance.Kill();
				PlayerController.instance.ragdoll.AddForce(Vector2.op_Implicit(diff.normalized * hitForce));
				Object.Instantiate<GameObject>(GameManager.instance.impactEffect, ((Component)PlayerController.instance).transform.position + Vector3.up, Quaternion.identity);
				hit = true;
			}
			yield return null;
		}
		((Component)attackTree).gameObject.SetActive(false);
		((Transform)attackTree).SetParent(treeStartParent);
		((Transform)attackTree).localPosition = treeStartLocalPos;
		((Transform)attackTree).localScale = treeStartScale;
		treeBtn.SetActive(true);
	}

	private void CancelTreeBtn()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (attackCoroutine != null)
		{
			DOTween.Kill((object)attackTree, false);
			((MonoBehaviour)GameManager.instance).StopCoroutine(attackCoroutine);
			((Component)attackTree).gameObject.SetActive(false);
			((Transform)attackTree).SetParent(treeStartParent);
			((Transform)attackTree).localPosition = treeStartLocalPos;
			((Transform)attackTree).localScale = treeStartScale;
			treeBtn.SetActive(true);
		}
	}
}
