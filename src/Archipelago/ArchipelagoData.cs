using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.Models;
using BluePrinceArchipelago.Models;
using BluePrinceArchipelago.Utils;
namespace BluePrinceArchipelago.Archipelago;

/// <summary>
///     A data structure for storing core data about the current Archipelago session mostly provided by the server.
/// </summary>
/// <param name="uri">The domain and port to connect to. Defaults to localhost:38281</param>
/// <param name="slotName">The slot name to connect to. Defaults to Player1</param>
/// <param name="password">The slot password to use. Defaults to blank.</param>
public class ArchipelagoData (string uri = "localhost:38281", string slotName = "Player1", string password = "")
{
    public string Uri = uri;
    public string SlotName = slotName;
    public string Password = password;
    public int Index = 0;
    public SlotData Options = new();
    public string Seed = "";

    public List<long> CheckedLocations = new();
    public List<string> ReceivedItems = new();
    public Dictionary<long, string> LocationDict = new(); //Stores all locationids and what name that represents.
    public Dictionary<long, string> ItemDict = new(); //Stores all items that are in this game, and their name.
    public Dictionary<long, ScoutedItemInfo> LocationItemMap = new(); //Maps the location id to it's associated item reward.
    public Dictionary<string, Object> OptionsDict = new(); //Stores all options and their values. Key is the option name, value is the option value.
    public List<List<string>> RunHistory = new();
}

public class ArchiepalagoLocationManager
{
    private const string BLUE_PRINCE_GAME = "Blue Prince";

    private readonly ILocationCheckHelper _locationsHelper;

    public ArchiepalagoLocationManager(ArchipelagoSession session)
    {
        _locationsHelper = session.Locations;
    }

    public long GetLocationIdFromName(string locationName)
    {
        return _locationsHelper.GetLocationIdFromName(BLUE_PRINCE_GAME, locationName);
    }

    public string GetLocationNameFromId(long id)
    {
        return _locationsHelper.GetLocationNameFromId(id, BLUE_PRINCE_GAME);
    }

    public Dictionary<string, int> GetMaxTrunkForEachRoom()
    {
        Dictionary<string, int> trunkLocations = [];
        foreach (long locationId in _locationsHelper.AllLocations)
        {
            string locationName = GetLocationNameFromId(locationId);

            // Initialize the Max number of Trunks for each room with trunk Objects
            if (!locationName.StartsWith("Locked Trunk - "))
            {
                continue;
            }
            string[] nameparts = locationName.Split(" - ");
            if (nameparts.Length != 3)
            {
                continue;
            }
            string roomName = nameparts[1].ToUpper();
            int count = int.Parse(nameparts[2]);
            if (trunkLocations.ContainsKey(roomName))
            {
                if (trunkLocations[roomName] < count)
                {
                    trunkLocations[roomName] = count;
                }
            }
            else
            {
                trunkLocations.Add(roomName, count);
            }
        }
        return trunkLocations;
        State.UpdateTrunkCounts(); //TODO
    }

    public Dictionary<long, ScoutedItemInfo> GetHints(List<string> locationNames)
    {
        long[] locationIds = GetLocationIdsFromNames(locationNames);
        Task<Dictionary<long, ScoutedItemInfo>> scoutTask = _locationsHelper.ScoutLocationsAsync(true, locationIds);
        scoutTask.Wait();
        Dictionary<long, ScoutedItemInfo> scoutResult = scoutTask.Result;
        return scoutResult;
    }

    private long[] GetLocationIdsFromNames(List<string> locationNames)
    {
        List<long> locationIds = [];
        foreach (string name in locationNames)
        {
            locationIds.Add(GetLocationIdFromName(name));
        }
        return locationIds.ToArray();
    }

    /// <summary>
    ///     Sends to the server that the location has been checked.
    /// </summary>
    /// <param name="locationid">the id of the location to complete</param>
    public void CheckLocation(long locationid)
    {
        if (_locationsHelper.AllLocationsChecked.Contains(locationid))
        {
            Logging.Log($"Unable to send location for {GetLocationNameFromId(locationid)}. Location has already been sent or is not being used for this seed.", "Locations");
            return;
        }
        _locationsHelper.CompleteLocationChecks(locationid);
        State.UpdateLocations(_locationsHelper.AllLocationsChecked.ToList<long>());
    }
}