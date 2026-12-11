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
    public HashSet<string> AllowanceTokens { get; } = [];

    private static Dictionary<string, List<PermanentUnlock>> _registeredUnlocks = [];

    public virtual void OnRoomDrafted(GameObject roomGameObject) {}

    public void OnAfterRoomDrafted(GameObject roomGameObject)
    {
        string roomName = roomGameObject.name;
        if (_registeredUnlocks.ContainsKey(roomName))
        {
            foreach (var unlock in _registeredUnlocks[roomName])
            {
                GameObject roomInstance = ModRoomManager.GetRoomInstance(roomName);
                if (roomInstance == null)
                {
                    Logging.LogError($"Failure getting the room instance for {roomName}.");
                    return;
                }
                unlock.OnRoomDrafted(roomInstance);
            }
        }
        OnAfterRoomDraftedHook(roomGameObject);
    }

    //TODO : Make it protected
    public virtual void OnAfterRoomDraftedHook(GameObject roomGameObject) {}
    public virtual void OnAllowanceTokenCollected(string token) {}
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
        {"UNDERPASS", new Underpass()},
        {"SANCTUMS", new Sanctums()},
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
            "CLOCK TOWER" => new ClockTower(),
            "CLOISTER" => new Cloister(),
            "CLOSED EXHIBIT" => new ClosedExhibit(),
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
            "MASTER BEDROOM" => new MasterBedroom(),
            "MECHANARIUM" => new Mechanarium(),
            "MORNING ROOM" => new MorningRoom(),
            "OFFICE" => new Office(),
            "SHOWROOM" => new Showroom(),
            "SOLARIUM" => new Solarium(),
            "THE ARMORY" => new Armory(),
            "THE FOUNDATION" => new Foundation(),
            "THRONE ROOM" => new ThroneRoom(),
            "TOMB" => new Tomb(),
            "TRADING POST" => new TradingPost(),
            "TUNNEL" => new Tunnel(),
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