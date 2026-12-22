using BluePrinceArchipelago.Items;

namespace BluePrinceArchipelago.Triggers
{
    public static class TrunkTriggers
    {
        public static void OnTrunkOpened() {
            TrunkManager.OnTrunkOpen();
        }
    }
}
