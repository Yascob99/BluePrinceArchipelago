using BluePrinceArchipelago.Items;
#if Bep
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
#endif
#if ML
using Il2Cpp;
using Il2CppHutongGames.PlayMaker;
using Il2CppHutongGames.PlayMaker.Actions;
#endif
using BluePrinceArchipelago.Utils;
using UnityEngine;
using BluePrinceArchipelago.Archipelago;

namespace BluePrinceArchipelago.Rooms.RoomHandlers;

class LostAndFound : RoomHandler
{
    public LostAndFound()
    {
        AllowanceTokens.Add("Lost & Found");
    }
    public override void OnAllowanceTokenCollected(string token)
    {
        ModInstance.ModEventHandler.OnMoraJaiSolved("Lost & Found");
    }
    public override void OnAfterRoomDrafted(GameObject roomGameObject)
    {
        if (ArchipelagoOptions.UpgradeDiskSanity)
        {
            GameObject RoomSpawnPools = GameObject.Find("__SYSTEM/Room Spawn Pools");
            roomGameObject = ModRoomManager.GetRoomInstance("Lost & Found");
            if (roomGameObject != null)
            {
                PlayMakerFSM ItemDropFSM = roomGameObject.transform.Find("_GAMEPLAY").transform.Find("9").GetComponent<PlayMakerFSM>();

                if (ItemDropFSM != null)
                {
                    bool found = UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_LOST_AND_FOUND).Found;
                    Logging.LogWarning(found);
                    FsmBool CanSpawnDisk = ItemDropFSM.GetBoolVariable("CanSpawnDisk");
                    CanSpawnDisk.Value = found;
                    ItemDropFSM.GetState("UPGRADE CHECK").GetFirstActionOfType<BoolTest>().boolVariable = CanSpawnDisk;
                    ItemDropFSM.GetState("State 2").ChangeTransition("skip", "Spawn Upgrade Disk");
                    //ArrayListContains CheckInInventory = ItemDropFSM.GetState("State 2").GetFirstActionOfType<ArrayListContains>();
                    //FsmState CoatCheckCheck = ItemDropFSM.GetState("Coat Check Check");
                    //CoatCheckCheck.ChangeTransition("cont", "Spawn Upgrade Disk");
                    //if (!found)
                    //{
                    //    IntCompare KeyIntCheck = CoatCheckCheck.GetFirstActionOfType<IntCompare>();
                    //    KeyIntCheck.equal = KeyIntCheck.lessThan;
                    //}
                    //if (CheckInInventory != null)
                    //{
                    //    BoolTest CheckFound = new BoolTest() { boolVariable = CanSpawnDisk, isTrue = CheckInInventory.isContainedEvent, isFalse = CheckInInventory.isNotContainedEvent, everyFrame = false };
                    //    ItemDropFSM.GetState("State 2").ReplaceAction(CheckFound, 4);
                    //    return;
                    //}
                    Logging.LogWarning("Error changing Lost and Found Upgrade disk spawn logic.");
                    return;
                }
                Logging.LogWarning("Error changing Lost and Found Upgrade disk spawn logic. Couldn't get Item Drop FSM.S");
                return;
            }
            Logging.LogWarning("Error changing Lost and Found Upgrade disk spawn logic. Couldn't Find Room Instance.");

        }
    }
}