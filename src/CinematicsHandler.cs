#if Bep
using HutongGames.PlayMaker;
#endif
#if ML
using Il2Cpp;
using Il2CppHutongGames.PlayMaker;
#endif
using UnityEngine;

public static class CinematicsHandler
{
    public static void SendCinematic()
    {
        var cinematicCam = GameObject.Find("VIDEO CAM").GetComponent<PlayMakerFSM>();
        var skipCinematic = cinematicCam.Fsm.GetState("State 4").actions[8];
        skipCinematic.Enabled = false;
        
        var prophecy = UnityEngine.GameObject.Find("Global Persitent Manager").GetComponent<PlayMakerFSM>().FsmVariables.FindFsmInt("PROPHECY");

        prophecy.Value++;
        if (prophecy.Value > 6)
        {
            prophecy.Value = 3;
            cinematicCam.SendEvent("Event 1");
            prophecy.Value = 6;
        }
        else cinematicCam.SendEvent("Event 1");

        skipCinematic.Enabled = true;
    }
}