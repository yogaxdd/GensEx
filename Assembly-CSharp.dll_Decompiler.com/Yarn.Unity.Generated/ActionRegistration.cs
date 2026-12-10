using System;
using System.CodeDom.Compiler;
using UnityEngine;

namespace Yarn.Unity.Generated;

[GeneratedCode("YarnActionAnalyzer", "1.0.0.0")]
public class ActionRegistration
{
	[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
	public static void AddRegisterFunction()
	{
		Actions.AddRegistrationMethod((Action<IActionRegistration, RegistrationType>)RegisterActions);
	}

	[GeneratedCode("YarnActionAnalyzer", "1.0.0.0")]
	public static void RegisterActions(IActionRegistration target, RegistrationType registrationType)
	{
		ActionRegistrationExtension.AddCommandHandler<string>(target, "specialAction", (Action<string>)GameManager.DoSpecialAction);
		ActionRegistrationExtension.AddFunction<bool>(target, "hasCoin", (Func<bool>)GameManager.HasCoin);
		target.RegisterFunctionDeclaration("hasCoin", typeof(bool), new Type[0]);
	}
}
