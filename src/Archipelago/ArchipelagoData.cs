using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.Models;
using Archipelago.MultiClient.Net.Exceptions;
using BluePrinceArchipelago.Items;
using BluePrinceArchipelago.Models;
using BluePrinceArchipelago.Utils;
using MonoMod.Utils;
using System.Collections.ObjectModel;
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

    public List<string> ReceivedItems = new();
    public Dictionary<long, string> LocationDict = new(); //Stores all locationids and what name that represents.
}

public class ArchipelagoLocationManager(ArchipelagoSession session)
{
    private const string BLUE_PRINCE_GAME = "Blue Prince";
    private const int LOCATION_NOT_FOUND_ID = -1;
    private readonly ILocationCheckHelper _locationsHelper = session.Locations;
    private readonly Dictionary<long, List<PermanentUnlock>> _registeredUnlocks = [];
    private readonly Dictionary<long, ScoutedItemInfo> _scoutedItems = [];
    private readonly List<long> _offlineCompletedLocations = [];

    private ICollection<long> GetAllLocations()
    {
        return _locationsHelper.AllLocations;
    }

    private ICollection<long> GetAllLocationsChecked()
    {
        return _locationsHelper.AllLocationsChecked;
    }

    private ICollection<long> GetAllMissingLocations()
    {
        return _locationsHelper.AllMissingLocations;
    }

    public long GetLocationIdFromName(string locationName)
    {
        long id = _locationsHelper.GetLocationIdFromName(BLUE_PRINCE_GAME, locationName);
        if (id == LOCATION_NOT_FOUND_ID)
        {
            Logging.LogError($"Location not found in APworld: '{locationName}'");
        }   
        return id;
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
    }

    /// <summary>
    ///     Hint the given locations.
    /// </summary>
    /// <param name="locationNames">List of location names</param>
    /// <returns>The location completion rewards</returns>
    public Dictionary<long, ScoutedItemInfo> GetHints(List<string> locationNames)
    {
        return ViewLocationReward(locationNames, true);
    }

    /// <summary>
    ///     Hint the given location
    /// </summary>
    /// <param name="locationName">Location name</param>
    /// <returns>The scout item corresponding to the location</returns>
    public ScoutedItemInfo GetHint(string locationName)
    {
        return SingleLocationViewLocationReward(locationName, true);
    }

    private ScoutedItemInfo SingleLocationViewLocationReward(string locationName, bool sendHint)
    {
        Dictionary<long, ScoutedItemInfo> scoutedItems = ViewLocationReward([locationName], sendHint);
        if (scoutedItems.Count != 1)
        {
            Logging.LogError($"Could not find an item corresponding to location to: {locationName}");
            return null;
        }
        return scoutedItems.Values.Single();
    }

    /// <summary>
    ///     Get the location rewards for the given locations.
    /// </summary>
    /// <param name="locationNames">List of location names</param>
    /// <returns>The location completion rewards</returns>
    public Dictionary<long, ScoutedItemInfo> PeekLocationReward(List<string> locationNames)
    {
        return ViewLocationReward(locationNames, false);
    }

    /// <summary>
    ///     Get the location rewards for the given locations.
    /// </summary>
    /// <param name="locationName">location name</param>
    /// <returns>The location completion rewards</returns>
    public ScoutedItemInfo PeekLocationReward(string locationName)
    {
        return SingleLocationViewLocationReward(locationName, false);
    }

    private Dictionary<long, ScoutedItemInfo> ViewLocationReward(List<string> locationNames, bool sendHint)
    {
        List<long> locationIds = GetLocationIdsFromNames(locationNames);
        if (sendHint)
        {
            return RequestServerScoutLocation(sendHint, locationIds);
        }
        GetAlreadyScoutedResults(locationIds, out Dictionary<long, ScoutedItemInfo> locationRewards, out List<long> missingLocations);
        if (missingLocations.Count == 0)
        {
            return locationRewards;
        }
        Dictionary<long, ScoutedItemInfo> serverResult = RequestServerScoutLocation(sendHint, locationIds);
        locationRewards.AddRange(serverResult);
        return locationRewards;
    }

    private Dictionary<long, ScoutedItemInfo> RequestServerScoutLocation(bool sendHint, List<long> locationIds)
    {
        Task<Dictionary<long, ScoutedItemInfo>> scoutTask = _locationsHelper.ScoutLocationsAsync(sendHint, locationIds.ToArray());
        scoutTask.Wait();
        Dictionary<long, ScoutedItemInfo> serverResult = scoutTask.Result;
        UpdateScoutedItems(serverResult);
        return serverResult;
    }

    private void GetAlreadyScoutedResults(List<long> locationIds, out Dictionary<long, ScoutedItemInfo> locationRewards, out List<long> missingLocations)
    {
        locationRewards = [];
        missingLocations = [];
        foreach (var id in locationIds)
        {
            if (_scoutedItems.ContainsKey(id))
            {
                locationRewards.Add(id, _scoutedItems[id]);
            }
            else
            {
                missingLocations.Add(id);
            }
        }
    }

    private void UpdateScoutedItems(Dictionary<long, ScoutedItemInfo> serverResult)
    {
        foreach (KeyValuePair<long, ScoutedItemInfo> item in serverResult)
        {
            _scoutedItems[item.Key] = item.Value;
        }
    }

    /// <summary>
    ///     Sends to the server that the location has been checked.
    /// </summary>
    /// <param name="locationId">the id of the location to complete</param>
    public void CheckLocation(long locationId)
    {
        if (!_locationsHelper.AllMissingLocations.Contains(locationId))
        {
            Logging.Log($"Unable to send location for {GetLocationNameFromId(locationId)}. Location has already been sent or is not being used for this seed.", "Locations");
            return;
        }
        try
        {
            _locationsHelper.CompleteLocationChecks(locationId);
            CompleteOfflineLocations();
        } 
        catch (ArchipelagoSocketClosedException)
        {
            _offlineCompletedLocations.Add(locationId);
        }
        SaveLocations();
        CheckForCompletedDependencies(locationId);
    }

    public void SaveLocations()
    {
        List<long> allCheckedLocations = GetAllCheckedLocations().ToList<long>();
        allCheckedLocations.AddRange(_offlineCompletedLocations);
        State.UpdateLocations(allCheckedLocations);
    }

    public void CompleteOfflineLocations()
    {
        if (_offlineCompletedLocations.Count == 0)
        {
            return;
        }
        try
        {
            _locationsHelper.CompleteLocationChecksAsync(_offlineCompletedLocations.ToArray());
            _offlineCompletedLocations.Clear();
        }
        catch (ArchipelagoSocketClosedException)
        {
            Logging.LogWarning("Failed to mark locations completed offline as completed.");
        }
    }


    public void CheckLocation(string locationName)
    {
        if (locationName == "First Draft - Bomb Shelter")
        {
            CheckLocation("First Draft - Shelter");
        }
        long locationId = GetLocationIdFromName(locationName);
        CheckLocation(locationId);
    }

    private void CheckForCompletedDependencies(long locationid)
    {
        if (_registeredUnlocks.ContainsKey(locationid))
        {
            foreach (PermanentUnlock unlock in _registeredUnlocks[locationid])
            {
                unlock.OnPrerequisiteCompleted();
            }
        }
    }

    public void RegisterUnlock(PermanentUnlock permanentUnlock, string locationDependency)
    {

        Logging.LogWarning($"Registering location dependency: '{locationDependency}' for '{permanentUnlock.Name}'", "DEBUG PERM");
        long locationDependencyId = GetLocationIdFromName(locationDependency);
        if (_registeredUnlocks.ContainsKey(locationDependencyId))
        {
            _registeredUnlocks[locationDependencyId].Add(permanentUnlock);
            return;
        }
        _registeredUnlocks[locationDependencyId] = [permanentUnlock];
    }

    private List<long> GetLocationIdsFromNames(List<string> locationNames)
    {
        List<long> locationIds = [];
        foreach (string name in locationNames)
        {
            locationIds.Add(GetLocationIdFromName(name));
        }
        return locationIds;
    }

    public bool IsLocationChecked(string locationName)
    {
        long locationId = GetLocationIdFromName(locationName);
        return IsLocationChecked(locationId);
    }

    public bool IsLocationChecked(long locationId)
    {
        return GetAllCheckedLocations().Contains(locationId);
    }

    public void OnDayStart()
    {
        _registeredUnlocks.Clear();
    }

    public List<string> GetCheckedLocations()
    {
        List<string> locationNames = [];
        foreach (var locationId in GetAllCheckedLocations())
        {
            locationNames.Add(GetLocationNameFromId(locationId));
        }
        return locationNames;
    }

    private ICollection<long> GetAllCheckedLocations()
    {
        return _locationsHelper.AllLocationsChecked;
    }

    public void InitialiseFromSave(IList<long> saved)
    {
        ICollection<long> allCheckedLocations = GetAllCheckedLocations();
        for (int i = 0; i < saved.Count; i++)
        {
            if (allCheckedLocations.Contains(saved[i]))
            {
                continue;
            }
            CheckLocation(saved[i]);
        }
    }

    public List<string> GetAllLocationNames()
    {
        return GetNamesFromLocations(GetAllMissingLocations()).ToList();
    }

    private ICollection<string> GetNamesFromLocations(ICollection<long> locationIds)
    {
        List<string> locationNames = [];
        foreach (long id in locationIds)
        {
            locationNames.Add(GetLocationNameFromId(id));
        }
        return locationNames;
    }
}