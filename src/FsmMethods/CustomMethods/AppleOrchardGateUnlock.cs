using BluePrinceArchipelago.Archipelago;

namespace BluePrinceArchipelago.FsmMethods.CustomMethods
{
    /// <summary>
    ///     A unlock event for the Apple Orchard.
    /// </summary>
    public class AppleOrchardGateUnlock : RegisteredCustomFsmMethod
    {

        public new string Name { get; set; } = "AppleOrchardGateUnlock";

        public override void OnCalled()
        {
            ArchipelagoClient.LocationManager.CheckLocation("Orchard Gate");
        }
    }
}