using System;
using System.Collections.Generic;
using BluePrinceArchipelago.Items;
using HarmonyLib;
#if Bep
using HutongGames.PlayMaker;
#endif
#if ML
using Il2CppHutongGames.PlayMaker;
#endif
using UnityEngine;

namespace BluePrinceArchipelago.Rooms.RoomHandlers;

public abstract class RoomHandler
{
    protected static GameObject UIOverlayCam => GameObject.Find("UI OVERLAY CAM");
    public GameObject RoomGameObject { get; set; }

    public Dictionary<string, HashSet<string>> ObservedFSMStates { get; } = [];

    private static readonly Dictionary<string, List<PermanentUnlock>> _registeredUnlocks = [];

    public virtual void OnRoomDrafted(GameObject roomGameObject) {}

    public virtual void OnAfterRoomDrafted(GameObject roomGameObject)
    {
        string roomName = roomGameObject.name;
        if (_registeredUnlocks.ContainsKey(roomName))
        {
            foreach (PermanentUnlock unlock in _registeredUnlocks[roomName])
            {
                unlock.OnRoomDrafted(ModRoomManager.GetRoomInstance(roomName));
            }
        }
        OnAfterRoomDraftedHook(roomGameObject);
    }

    protected virtual void OnAfterRoomDraftedHook(GameObject roomGameObject) {}
    public virtual void OnRoomUnlocked(ModRoom room) {}
    public virtual void OnItemCodeComplete() { }
    public virtual void SetupEventHooks(){}
    
    public static void RegisterUnlock(PermanentUnlock unlock, string roomName)
    {
        if (_registeredUnlocks.ContainsKey(roomName))
        {
            _registeredUnlocks[roomName].Add(unlock);
        }
        else
        {
            _registeredUnlocks[roomName] = [unlock];
        }
    }

    public static void OnDayStart()
    {
        _registeredUnlocks.Clear();
    }

    public static readonly Dictionary<string, RoomHandler> RoomHandlers = new Dictionary<string, RoomHandler>()
    {
    };

    public static RoomHandler CreateRoomHandler(string roomName)
    {
        if (RoomHandlers.TryGetValue(roomName, out var handler))
        {
            return handler;
        }

        handler = roomName switch
        {
            "ARCHIVES" => new Archives(),
            "BOOKSHOP" => new Bookshop(),
            "COMMISSARY" => new Commissary(),
            "DRAFTING STUDIO" => new DraftingStudio(),
            "ENTRANCE HALL" => new EntranceHall(),
            "FREEZER" => new Freezer(),
            "GARAGE" => new Garage(),
            "GIFT SHOP" => new GiftShop(),
            "GREAT HALL" => new GreatHall(),
            "HER LADYSHIP\'S CHAMBER" => new HLC(),
            "LABORATORY" => new Laboratory(),
            "LOCKSMITH" => new Locksmith(),
            "LOST & FOUND" => new LostAndFound(),
            "MECHANARIUM" => new Mechanarium(),
            "MORNING ROOM" => new MorningRoom(),
            "OFFICE" => new Office(),
            "SHOWROOM" => new Showroom(),
            "THE ARMORY" => new Armory(),
            "THE FOUNDATION" => new Foundation(),
            "TOMB" => new Tomb(),
            "TRADING POST" => new TradingPost(),
            "UTILITY CLOSET" => new UtilityCloset(),
            "VAULT" => new Vault(),
            "WORKSHOP" => new Workshop(),
            _ => null
        };

        if (handler != null)
        {
            RoomHandlers[roomName] = handler;
            Logging.Log($"Created RoomHandler for {roomName}.", "RoomHandler");
        }
        return handler;
    }
}