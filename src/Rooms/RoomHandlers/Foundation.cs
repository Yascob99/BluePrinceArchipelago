using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Items;
using UnityEngine;

namespace BluePrinceArchipelago.Rooms.RoomHandlers
{
    class Foundation : RoomHandler
    {
        public static bool StartedDayInHouse { set; get; } = false;

        protected override void OnAfterRoomDraftedHook(GameObject roomGameObject)
        {
            if (ArchipelagoOptions.UpgradeDiskSanity)
            {
                UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_FOUNDATION).ChangeItemDropFSM(ROOM.THE_FOUNDATION, "State 1", "skip", "Spawn Sanctum Key");
            }
        }
    }
}
