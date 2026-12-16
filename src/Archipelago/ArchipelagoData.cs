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

    //Base methods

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

    /// <summary>
    ///     Get the location ID given its name.
    ///     Warning, this is public for optimisation reasons, you may want to use methods with location names in most cases.
    /// </summary>
    /// <param name="locationName"></param>
    /// <returns></returns>
    public long GetLocationIdFromName(string locationName)
    {
        long id = _locationsHelper.GetLocationIdFromName(BLUE_PRINCE_GAME, locationName);
        if (id == LOCATION_NOT_FOUND_ID)
        {
            Logging.LogError($"Location not found in APworld: '{locationName}'");
        }   
        return id;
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

    private string GetLocationNameFromId(long id)
    {
        string name = _locationsHelper.GetLocationNameFromId(id, BLUE_PRINCE_GAME);
        if (name == null)
        {
            Logging.LogError($"Location ID not found in APworld: '{id}'");
        }
        return name;
    }

    //TODO: Rename
    private ICollection<string> GetNamesFromLocations(ICollection<long> locationIds)
    {
        List<string> locationNames = [];
        foreach (long id in locationIds)
        {
            locationNames.Add(GetLocationNameFromId(id));
        }
        return locationNames;
    }

    // Hints

    private Dictionary<long, ScoutedItemInfo> RequestServerScoutLocation(bool sendHint, List<long> locationIds)
    {
        Task<Dictionary<long, ScoutedItemInfo>> scoutTask = _locationsHelper.ScoutLocationsAsync(sendHint, locationIds.ToArray());
        scoutTask.Wait();
        Dictionary<long, ScoutedItemInfo> serverResult = scoutTask.Result;
        UpdateScoutedItems(serverResult);
        return serverResult;
    }

    private void UpdateScoutedItems(Dictionary<long, ScoutedItemInfo> serverResult)
    {
        foreach (KeyValuePair<long, ScoutedItemInfo> scout in serverResult)
        {
            _scoutedItems[scout.Key] = scout.Value;
        }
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
    ///     Hint the given locations.
    /// </summary>
    /// <param name="locationNames">List of location names</param>
    /// <returns>The location completion rewards</returns>
    public Dictionary<long, ScoutedItemInfo> GetHints(List<string> locationNames)
    {
        return ViewLocationReward(locationNames, true);
    }

    /// <summary>
    ///     Hint the given location.
    /// </summary>
    /// <param name="locationName">Location name</param>
    /// <returns>The scout item corresponding to the location</returns>
    public ScoutedItemInfo GetHint(string locationName)
    {
        return SingleLocationViewLocationReward(locationName, true);
    }

    //TODO: Rename plural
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

    // Mark locations as checked

    /// <summary>
    ///     Register an ArchipelagoItem with location dependencies to call it later when completed.
    /// </summary>
    /// <param name="permanentUnlock"></param>
    /// <param name="locationDependency"></param>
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

    /// <summary>
    ///     Sends to the server that the location has been checked.
    /// </summary>
    /// <param name="locationId">the id of the location to complete</param>
    public void CheckLocation(long locationId)
    {
        if (!GetAllMissingLocations().Contains(locationId))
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
        List<long> allCheckedLocations = GetAllLocationsChecked().ToList<long>();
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

    /// <summary>
    ///     Mark the given location as completed.
    /// </summary>
    /// <param name="locationName"></param>
    public void CheckLocation(string locationName)
    {
        if (locationName == "First Draft - Bomb Shelter")
        {
            CheckLocation("First Draft - Shelter");
        }
        long locationId = GetLocationIdFromName(locationName);
        CheckLocation(locationId);
    }

    /// <summary>
    ///     Indicate whether the given location has been completed or not.
    /// </summary>
    /// <param name="locationName"></param>
    /// <returns></returns>
    public bool IsLocationChecked(string locationName)
    {
        long locationId = GetLocationIdFromName(locationName);
        return IsLocationChecked(locationId);
    }

    /// <summary>
    ///     Indicate whether the given location has been completed or not.
    ///     Warning, this uses location ID for optimisation reasons, you may want to use IsLocationChecked(string) instead.
    /// </summary>
    /// <param name="locationId"></param>
    /// <returns></returns>
    public bool IsLocationChecked(long locationId)
    {
        return GetAllLocationsChecked().Contains(locationId);
    }

    // Public methods

    /// <summary>
    ///     Count the locations involving opening a trunk and returns a dictionary with rooms and associated trunk counts.
    /// </summary>
    /// <returns>A dictionary with rooms and associated trunk counts.</returns>
    public Dictionary<string, int> GetMaxTrunkForEachRoom()
    {
        Dictionary<string, int> trunkLocations = [];
        foreach (long locationId in GetAllLocations())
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
    ///     Start of day behavior.
    /// </summary>
    public void OnDayStart()
    {
        _registeredUnlocks.Clear();
    }

    /// <summary>
    ///     Synchronize server and local save file to keep offline completed checks on reconnect.
    /// </summary>
    /// <param name="saved"></param>
    public void InitialiseFromSave(IList<long> saved)
    {
        ICollection<long> allCheckedLocations = GetAllLocationsChecked();
        for (int i = 0; i < saved.Count; i++)
        {
            if (allCheckedLocations.Contains(saved[i]))
            {
                continue;
            }
            CheckLocation(saved[i]);
        }
    }

    /// <summary>
    ///     Get all checked location names.
    /// </summary>
    /// <returns></returns>
    public List<string> GetCheckedLocations()
    {
        return GetNamesFromLocations(GetAllLocationsChecked()).ToList();
    }

    /// <summary>
    ///     Get all missing locations names.
    /// </summary>
    /// <returns></returns>
    public List<string> GetAllMissingLocationNames()
    {
        return GetNamesFromLocations(GetAllMissingLocations()).ToList();
    }
}