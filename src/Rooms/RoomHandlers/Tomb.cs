using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Items;
using UnityEngine;

namespace BluePrinceArchipelago.Rooms.RoomHandlers;

class Tomb : RoomHandler
{
    protected override void OnAfterRoomDraftedHook(GameObject roomGameObject)
    {
        if (ArchipelagoOptions.UpgradeDiskSanity)
        {
            UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_TOMB).ChangeItemDropFSM(ROOM.TOMB, "State 3", "skip", "Spawn Sanctum Key");
        }
    }
}