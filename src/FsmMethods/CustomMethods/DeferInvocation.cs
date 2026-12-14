using BluePrinceArchipelago.Items;
using System;

namespace BluePrinceArchipelago.FsmMethods.CustomMethods
{
	/// <summary>
	///     An Unlock event for the BlackBridgeGrotto.
	/// </summary>
	public class DeferInvocation(Action onCallMethod) : RegisteredCustomFsmMethod
	{

		public new string Name { get; set; } = CustomFsmMethodManager.GetDeferedInvocationMethodName(onCallMethod);

		public override void OnCalled()
		{
			onCallMethod();
		}
	}
}
