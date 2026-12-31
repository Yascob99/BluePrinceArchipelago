using BluePrinceArchipelago.Archipelago;

namespace BluePrinceArchipelago.FsmMethods.CustomMethods
{
    public class RaisedSatellite : RegisteredCustomFsmMethod
    {
        public new string Name { get; set; } = "RaisedSatellite";

        public override void OnCalled()
        {
            ArchipelagoClient.LocationManager.CheckLocation("Raise Satellite");
        }
    }
}
