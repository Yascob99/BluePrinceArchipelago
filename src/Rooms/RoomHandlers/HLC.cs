using BluePrinceArchipelago.Items;
using UnityEngine;
using BluePrinceArchipelago.Archipelago;

namespace BluePrinceArchipelago.Rooms.RoomHandlers;

class HLC : RoomHandler
{
    public override void OnAfterRoomDrafted(GameObject roomGameObject)
    {
        if (ArchipelagoOptions.UpgradeDiskSanity)
        {
            UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_HER_LADYSHIPS_CHAMBER).ChangeItemDropFSM(ROOM.HER_LADYSHIPS_CHAMBER, "State 1", "skip", "Spawn Sanctum Key");
        }
    }
}
