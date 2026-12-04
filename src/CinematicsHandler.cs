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
    public static void SendCinematic(string clipNum)
    {
        var cinematicCam = GameObject.Find("VIDEO CAM");
        string[] alzaraClips = ["First Fortune", "2nd Fortune", "Third Fortune", "Fourth Fortune", "Fifth Fortune", "Sixth Fortune"];
        if (cinematicCam != null) 
        {
            cinematicCam.GetComponent<PlayMakerFSM>().Fsm.SetState(alzaraClips[int.Parse(clipNum)-1]); //Plays Alzara 1-6, but the UI and Player are not locked
        }
    }
}