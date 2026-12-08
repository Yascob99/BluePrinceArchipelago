using BluePrinceArchipelago.Items;
using UnityEngine;
using BluePrinceArchipelago.Archipelago;

namespace BluePrinceArchipelago.Rooms.RoomHandlers;

class Vault : RoomHandler
{
    public override void OnAfterRoomDraftedHook(GameObject roomGameObject)
    {
        if (ArchipelagoOptions.UpgradeDiskSanity)
        {
            if (ArchipelagoOptions.UpgradeDiskSanity)
            {
                UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_VAULT).ChangeItemDropFSM(ROOM.VAULT, "State 3", "skip", "Spawn Sanctum Key");
            }
        }
    }
}
