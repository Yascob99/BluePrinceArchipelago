using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.FsmMethods;
using BluePrinceArchipelago.Items;
using BluePrinceArchipelago.Utils;
using UnityEngine;
#if Bep
using HutongGames.PlayMaker;
#endif
#if ML
using Il2Cpp;
#endif
namespace BluePrinceArchipelago.Rooms.RoomHandlers;

class Garage : RoomHandler
{
    protected override void OnAfterRoomDraftedHook(GameObject roomGameObject)
    {
        if (ArchipelagoOptions.UpgradeDiskSanity)
        {
            roomGameObject = ModRoomManager.GetRoomInstance("Garage");
            //Yes, one of these has a (1) at the end and the other does not. Tonda my GOAT. 
            PlayMakerFSM GaragePierceFSM = roomGameObject.transform.Find("_NONSTATIC/PIERCE/Garage Door Button (1)/Button").GetComponent<PlayMakerFSM>();
            PlayMakerFSM GarageCreepFSM = roomGameObject.transform.Find("_NONSTATIC/CREEP/Garage Door Button/Button").GetComponent<PlayMakerFSM>();
            GarageCreepFSM.GetState("Button Press")?.AddFirstAction(CustomFsmMethodManager.GetCallMethod("GarageOpened"));
            GaragePierceFSM.GetState("Button Press")?.AddFirstAction(CustomFsmMethodManager.GetCallMethod("GarageOpened"));
            UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_GARAGE).ChangeItemDropFSM(ROOM.GARAGE, "State 3", "skip", "Spawn Sanctum Key");
        }
    }
}

