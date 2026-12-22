using BluePrinceArchipelago.Items;
using UnityEngine;
using BluePrinceArchipelago.Archipelago;

namespace BluePrinceArchipelago.Rooms.RoomHandlers;

class Office : RoomHandler
{
    protected override void OnAfterRoomDraftedHook(GameObject roomGameObject)
    {
        if (ArchipelagoOptions.UpgradeDiskSanity)
        {
            UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_OFFICE).ChangeItemDropFSM(ROOM.OFFICE, "State 3", "skip", "Spawn Sanctum Key");
        }
    }
}

