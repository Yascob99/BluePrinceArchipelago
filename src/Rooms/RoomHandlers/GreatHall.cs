using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Items;
using BluePrinceArchipelago.Utils;
using System.Collections.Generic;
using UnityEngine;

namespace BluePrinceArchipelago.Rooms.RoomHandlers;

class GreatHall : RoomHandler
{
    protected override void OnAfterRoomDraftedHook(GameObject roomGameObject)
    {
        if (ArchipelagoOptions.UpgradeDiskSanity)
        {
            roomGameObject = ModRoomManager.GetRoomInstance("Great Hall");
            if (roomGameObject != null)
            {
                List<GameObject> itemDropGameObjects = GetItemDropObjects(roomGameObject);
                foreach (GameObject itemDropGameObject in itemDropGameObjects)
                {

                    if (itemDropGameObject != null)
                    {
                        UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_GREAT_HALL).ChangeItemDropFSM(itemDropGameObject, "State 3", "skip", "Spawn Sanctum Key");
                    }
                    else
                    {
                        Logging.LogWarning("Error changing Great Hall Upgrade disk spawn logic.");
                    }
                }
            }

        }
    }
    private List<GameObject> GetItemDropObjects(GameObject roomGameObject)
    {
        List<GameObject> ItemDropGOs = new List<GameObject>();
        Transform SubWalls = roomGameObject.FindDescendant("_GAMEPLAY/SubWalls").transform;
        if (SubWalls != null)
        {
            for (int i = 0; i < SubWalls.childCount; i++)
            {
                Transform Side = SubWalls.GetChild(i);
                if (Side != null)
                {
                    for (int j = 0; j < Side.childCount; j++)
                    {
                        Transform Subwall = Side.GetChild(j);
                        GameObject ItemDropGO = Subwall.gameObject.FindChildGameObjectsRecursive("8")[0].gameObject;
                        if (ItemDropGO != null)
                        {
                            ItemDropGOs.Add(ItemDropGO);
                        }
                    }
                }
            }
        }
        return ItemDropGOs;
    }
}


