using BluePrinceArchipelago.Triggers;

namespace BluePrinceArchipelago.FsmMethods.CustomMethods
{
    public class SundialScorched : RegisteredCustomFsmMethod
    {
        public new string Name { get; set; } = "SundialScorched";

        public override void OnCalled()
        {
            EventTriggers.OnSundialScorched();
        }
    }
}
