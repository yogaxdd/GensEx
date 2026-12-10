using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Yarn.Markup;
using Yarn.Unity.Attributes;

namespace Yarn.Unity;

public class DialogueAdvanceButton : ActionMarkupHandler
{
	[MustNotBeNull(null)]
	[SerializeField]
	private Button? continueButton;

	[MustNotBeNullWhen("continueButton", "A DialogueRunner must be provided for the continue button to work.")]
	[SerializeField]
	private DialogueRunner? dialogueRunner;

	private void Start()
	{
		if ((Object)(object)continueButton == (Object)null)
		{
			Debug.LogWarning((object)"The continueButton is null, is it not connected in the inspector?", (Object)(object)this);
		}
		else
		{
			((Component)continueButton).gameObject.SetActive(false);
		}
	}

	public override void OnPrepareForLine(MarkupParseResult line, TMP_Text text)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		if ((Object)(object)continueButton == (Object)null)
		{
			Debug.LogWarning((object)"The continueButton is null, is it not connected in the inspector?", (Object)(object)this);
			return;
		}
		((Component)continueButton).gameObject.SetActive(false);
		((UnityEvent)continueButton.onClick).AddListener((UnityAction)(() =>
		{
			if ((Object)(object)dialogueRunner == (Object)null)
			{
				Debug.LogWarning((object)"Continue button was clicked, but dialogueRunner is null!", (Object)(object)this);
			}
			else
			{
				dialogueRunner.RequestNextLine();
			}
		}));
	}

	public override void OnLineDisplayBegin(MarkupParseResult line, TMP_Text text)
	{
	}

	public override YarnTask OnCharacterWillAppear(int currentCharacterIndex, MarkupParseResult line, CancellationToken cancellationToken)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return YarnTask.CompletedTask;
	}

	public override void OnLineDisplayComplete()
	{
		if ((Object)(object)continueButton == (Object)null)
		{
			Debug.LogWarning((object)"The continueButton is null, is it not connected in the inspector?", (Object)(object)this);
		}
		else
		{
			((Component)continueButton).gameObject.SetActive(true);
		}
	}

	public override void OnLineWillDismiss()
	{
		if (!((Object)(object)continueButton == (Object)null))
		{
			((UnityEventBase)continueButton.onClick).RemoveAllListeners();
			((Component)continueButton).gameObject.SetActive(false);
		}
	}
}
