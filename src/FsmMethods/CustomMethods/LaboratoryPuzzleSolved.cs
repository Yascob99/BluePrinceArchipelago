using BluePrinceArchipelago.Archipelago;

namespace BluePrinceArchipelago.FsmMethods.CustomMethods
{
    /// <summary>
    ///     An Unlock event for the BlackBridgeGrotto.
    /// </summary>
    public class LaboratoryPuzzleSolved : RegisteredCustomFsmMethod
    {

        public new string Name { get; set; } = "LaboratoryPuzzleSolved";

        public override void OnCalled()
        {
            ArchipelagoClient.LocationManager.CheckLocation("Laboratory Puzzle");
        }
    }
}