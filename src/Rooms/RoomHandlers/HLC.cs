using BluePrinceArchipelago.Items;
using UnityEngine;
using BluePrinceArchipelago.Archipelago;

namespace BluePrinceArchipelago.Rooms.RoomHandlers;

class HLC : RoomHandler
{
    protected override void OnAfterRoomDraftedHook(GameObject roomGameObject)
    {
        if (ArchipelagoOptions.UpgradeDiskSanity)
        {
            UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_HER_LADYSHIPS_CHAMBER).ChangeItemDropFSM(ROOM.HER_LADYSHIPS_CHAMBER, "State 3", "skip", "Spawn Sanctum Key");
        }
    }
}
