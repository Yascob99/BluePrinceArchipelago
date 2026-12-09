using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Items;

namespace BluePrinceArchipelago.FsmMethods.CustomMethods
{
	/// <summary>
	///     An unlock event for the Gemstone Caverns.
	/// </summary>
	public class UtilityClosetLeverTriggered : RegisteredCustomFsmMethod
	{

		public new string Name { get; set; } = "UtilityClosetLeverTriggered";

		public override void OnCalled()
		{
			ArchipelagoClient.LocationManager.CheckLocation("VAC Controls");
		}
	}
}