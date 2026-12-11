using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Items;
using UnityEngine;

namespace BluePrinceArchipelago.Rooms.RoomHandlers;

class ClockTower: RoomHandler
{
    public override void OnAfterRoomDrafted(GameObject roomGameObject)
    {
        roomGameObject = ModRoomManager.GetRoomInstance("Clock Tower");
        roomGameObject.transform.Find("_CULLABLE/_Non Static/OUTER EDGE").gameObject.SetActive(true);
        roomGameObject.transform.Find("_GAMEPLAY/TIME CHECK").gameObject.SetActive(false);
    }
}