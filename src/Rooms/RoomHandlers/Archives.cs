using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Items;
using UnityEngine;

namespace BluePrinceArchipelago.Rooms.RoomHandlers;

class Archives: RoomHandler
{
    protected override void OnAfterRoomDraftedHook(GameObject roomGameObject)
    {
        if (ArchipelagoOptions.UpgradeDiskSanity)
        {
            roomGameObject = ModRoomManager.GetRoomInstance("Archives");
            UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_ARCHIVES).ChangeItemDropFSM(ROOM.ARCHIVES, "State", "skip", "Spawn Sanctum Key");
        }
    }
}