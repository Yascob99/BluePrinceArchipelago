using BluePrinceArchipelago.Items;
using UnityEngine;
using BluePrinceArchipelago.Archipelago;

namespace BluePrinceArchipelago.Rooms.RoomHandlers;

class Mechanarium : RoomHandler
{
    protected override void OnAfterRoomDraftedHook(GameObject roomGameObject)
    {
        if (ArchipelagoOptions.UpgradeDiskSanity)
        {
            UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_MECHANARIUM).ChangeItemDropFSM(ROOM.MECHANARIUM, "Upgrae Disk", "skip", "Spawn Sanctum Key 2");
        }
    }
}

