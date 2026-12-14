using BluePrinceArchipelago.Items;
using System;

namespace BluePrinceArchipelago.FsmMethods.CustomMethods
{
	/// <summary>
	///     An Unlock event for the BlackBridgeGrotto.
	/// </summary>
	public class DeferInvocation(Action onCallMethod, string name) : RegisteredCustomFsmMethod
	{

		public new string Name { get; set; } = name;

		public override void OnCalled()
		{
			onCallMethod();
		}
	}
}
