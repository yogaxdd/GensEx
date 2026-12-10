using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using Yarn.Markup;
using Yarn.Unity.Attributes;

namespace Yarn.Unity;

[HelpURL("https://docs.yarnspinner.dev/using-yarnspinner-with-unity/components/dialogue-view/line-view")]
public sealed class CustomLinePresenter : DialoguePresenterBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRunLineAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public YarnTaskMethodBuilder _003C_003Et__builder;

		public CustomLinePresenter _003C_003E4__this;

		public LocalizedLine line;

		public LineCancellationToken token;

		private MarkupParseResult _003Ctext_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_051f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0407: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0542: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03df: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_0373: Unknown result type (might be due to invalid IL or missing references)
			//IL_0493: Unknown result type (might be due to invalid IL or missing references)
			//IL_0498: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CustomLinePresenter customLinePresenter = _003C_003E4__this;
			try
			{
				YarnTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				List<IActionMarkupHandler>.Enumerator enumerator;
				CancellationToken cancellationToken;
				switch (num)
				{
				default:
					if ((Object)(object)customLinePresenter.lineText == (Object)null)
					{
						Debug.LogError((object)("Line view does not have a text view. Skipping line " + line.TextID + " (\"" + line.RawText + "\")"));
						break;
					}
					if (customLinePresenter.showCharacterNameInLineView)
					{
						if ((Object)(object)customLinePresenter.characterNameText == (Object)null)
						{
							Debug.LogWarning((object)"Line view is configured to show character names, but no character name text view was provided.", (Object)(object)customLinePresenter);
						}
						else
						{
							customLinePresenter.characterNameText.text = line.CharacterName;
						}
						_003Ctext_003E5__2 = line.TextWithoutCharacterName;
						MarkupParseResult text = line.Text;
						MarkupAttribute item = default;
						if (text.TryGetAttributeWithName("character", ref item))
						{
							_003Ctext_003E5__2.Attributes.Add(item);
						}
					}
					else
					{
						if ((Object)(object)customLinePresenter.characterNameContainer != (Object)null)
						{
							customLinePresenter.characterNameContainer.SetActive(false);
						}
						_003Ctext_003E5__2 = line.TextWithoutCharacterName;
					}
					customLinePresenter.lineText.text = _003Ctext_003E5__2.Text;
					if (customLinePresenter.useTypewriterEffect)
					{
						customLinePresenter.lineText.maxVisibleCharacters = 0;
						enumerator = ((DialoguePresenterBase)customLinePresenter).ActionMarkupHandlers.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								enumerator.Current.OnPrepareForLine(_003Ctext_003E5__2, customLinePresenter.lineText);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					else
					{
						customLinePresenter.lineText.maxVisibleCharacters = _003Ctext_003E5__2.Text.Length;
					}
					if ((Object)(object)customLinePresenter.canvasGroup != (Object)null)
					{
						if (customLinePresenter.useFadeEffect)
						{
							val3 = Effects.FadeAlphaAsync(customLinePresenter.canvasGroup, 0f, 1f, customLinePresenter.fadeDownDuration, token.HurryUpToken);
							val2 = val3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitOnCompleted<Awaiter, _003CRunLineAsync_003Ed__17>(ref val2, ref this);
								return;
							}
							goto IL_0244;
						}
						customLinePresenter.canvasGroup.alpha = 1f;
					}
					goto IL_025d;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0244;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02fd;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03a8;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0416;
				case 4:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04f3;
					}
					IL_03a8:
					val.GetResult();
					goto IL_041e;
					IL_0244:
					val2.GetResult();
					goto IL_025d;
					IL_041e:
					enumerator = ((DialoguePresenterBase)customLinePresenter).ActionMarkupHandlers.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.OnLineWillDismiss();
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if ((Object)(object)customLinePresenter.canvasGroup != (Object)null)
					{
						if (customLinePresenter.useFadeEffect)
						{
							val3 = Effects.FadeAlphaAsync(customLinePresenter.canvasGroup, 1f, 0f, customLinePresenter.fadeDownDuration, token.HurryUpToken);
							val = val3.SuppressCancellationThrow().GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitOnCompleted<Awaiter<bool>, _003CRunLineAsync_003Ed__17>(ref val, ref this);
								return;
							}
							goto IL_04f3;
						}
						customLinePresenter.canvasGroup.alpha = 0f;
						break;
					}
					break;
					IL_02fd:
					val2.GetResult();
					goto IL_0304;
					IL_0304:
					cancellationToken = (token.HurryUpToken.IsCancellationRequested ? token.NextLineToken : token.HurryUpToken);
					if (customLinePresenter.autoAdvance)
					{
						val3 = YarnTask.Delay((int)(customLinePresenter.autoAdvanceDelay * 1000f), cancellationToken);
						val = val3.SuppressCancellationThrow().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitOnCompleted<Awaiter<bool>, _003CRunLineAsync_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_03a8;
					}
					val3 = YarnTask.WaitUntilCanceled(cancellationToken);
					val = val3.SuppressCancellationThrow().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitOnCompleted<Awaiter<bool>, _003CRunLineAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0416;
					IL_025d:
					if (customLinePresenter.useTypewriterEffect)
					{
						val3 = new BasicTypewriter
						{
							ActionMarkupHandlers = ((DialoguePresenterBase)customLinePresenter).ActionMarkupHandlers,
							Text = customLinePresenter.lineText,
							CharactersPerSecond = customLinePresenter.typewriterEffectSpeed
						}.RunTypewriter(_003Ctext_003E5__2, token.HurryUpToken);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitOnCompleted<Awaiter, _003CRunLineAsync_003Ed__17>(ref val2, ref this);
							return;
						}
						goto IL_02fd;
					}
					goto IL_0304;
					IL_0416:
					val.GetResult();
					goto IL_041e;
					IL_04f3:
					val.GetResult();
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctext_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctext_003E5__2 = default;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Space]
	[MustNotBeNull(null)]
	public CanvasGroup? canvasGroup;

	[MustNotBeNull(null)]
	public TMP_Text? lineText;

	[Group("Character", false)]
	[Label("Shows Name")]
	public bool showCharacterNameInLineView = true;

	[Group("Character", false)]
	[ShowIf("showCharacterNameInLineView")]
	[Label("Name field")]
	[MustNotBeNullWhen("showCharacterNameInLineView", "A text field must be provided when Shows Name is set")]
	public TMP_Text? characterNameText;

	[Group("Character", false)]
	[ShowIf("showCharacterNameInLineView")]
	public GameObject? characterNameContainer;

	[Group("Fade", false)]
	[Label("Fade UI")]
	public bool useFadeEffect = true;

	[Group("Fade", false)]
	[ShowIf("useFadeEffect")]
	public float fadeUpDuration = 0.25f;

	[Group("Fade", false)]
	[ShowIf("useFadeEffect")]
	public float fadeDownDuration = 0.1f;

	[Group("Automatically Advance Dialogue", false)]
	public bool autoAdvance;

	[Group("Automatically Advance Dialogue", false)]
	[ShowIf("autoAdvance")]
	[Label("Delay before advancing")]
	public float autoAdvanceDelay = 1f;

	[Group("Typewriter", false)]
	public bool useTypewriterEffect = true;

	[Group("Typewriter", false)]
	[ShowIf("useTypewriterEffect")]
	[Label("Letters per second")]
	[Min(0f)]
	public int typewriterEffectSpeed = 60;

	[Group("Typewriter", false)]
	[ShowIf("useTypewriterEffect")]
	[Label("Event Handler")]
	[FormerlySerializedAs("actionMarkupHandlers")]
	[SerializeField]
	private List<ActionMarkupHandler> eventHandlers = new List<ActionMarkupHandler>();

	public override YarnTask OnDialogueCompleteAsync()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)canvasGroup != (Object)null)
		{
			canvasGroup.alpha = 0f;
		}
		return YarnTask.CompletedTask;
	}

	public override YarnTask OnDialogueStartedAsync()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)canvasGroup != (Object)null)
		{
			canvasGroup.alpha = 0f;
		}
		return YarnTask.CompletedTask;
	}

	private void Awake()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		if (useTypewriterEffect)
		{
			PauseEventProcessor item = new PauseEventProcessor();
			((DialoguePresenterBase)this).ActionMarkupHandlers.Insert(0, (IActionMarkupHandler)(object)item);
		}
		if ((Object)(object)characterNameContainer == (Object)null && (Object)(object)characterNameText != (Object)null)
		{
			characterNameContainer = ((Component)characterNameText).gameObject;
		}
	}

	private void Start()
	{
		((DialoguePresenterBase)this).ActionMarkupHandlers.AddRange((IEnumerable<IActionMarkupHandler>)eventHandlers);
	}

	[AsyncStateMachine(typeof(_003CRunLineAsync_003Ed__17))]
	public override YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRunLineAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = YarnTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.line = line;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunLineAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override YarnTask<DialogueOption?> RunOptionsAsync(DialogueOption[] dialogueOptions, CancellationToken cancellationToken)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return YarnTask<DialogueOption>.FromResult((DialogueOption)null);
	}
}
