#if Bep
using TMPro;
#endif
#if ML
using Il2CppTMPro;
#endif
using BluePrinceArchipelago.Items;
using UnityEngine;
using BluePrinceArchipelago.Rooms.RoomHandlers;


namespace BluePrinceArchipelago.Triggers
{
    public static class UpgradeDiskTriggers
    {
        /// <summary>
        ///     Triggers on the the Trading Post Upgrade Disk being traded for.
        /// </summary>
        public static void OnUpgradeDiskTraded() {
            UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_TRADING_POST_TRADE).OnTrade();
        }

        /// <summary>
        ///     Triggers on the on an Upgrade Disk being used.
        /// </summary>
        /// <param name="upgradeId"></param>
        public static void OnUpgradeDiskUsed(int upgradeId)
        {
            UpgradeDiskManager.GetUpgradeDisk(upgradeId).OnUsed();
        }

        /// <summary>
        ///     Triggers on an Upgrade Disk being picked up.
        /// </summary>
        public static void OnUpgradeDiskPickedUp() {
            string roomName = GameObject.Find("__SYSTEM/HUD/Room Text").GetComponent<TextMeshPro>().text;
            if (roomName == ROOM.COMMISSARY) 
            {
                Commissary.RemoveDiskSwirly();
            }
            UpgradeDiskManager.GetUpgradeDiskByRoomName(roomName).OnFind();
        }
    }
}
