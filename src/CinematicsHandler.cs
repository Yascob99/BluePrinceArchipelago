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
    public static void SendCinematic(string eventName)
    {
        var cinematicCam = GameObject.Find("VIDEO CAM");
        if (cinematicCam != null) 
        {
            cinematicCam.SetActive(true);
            cinematicCam.GetComponent<PlayMakerFSM>()?.SendEvent(eventName); //Events 21-26 are Alzara 1-6, but the UI and Player are not locked
        }
    }
}