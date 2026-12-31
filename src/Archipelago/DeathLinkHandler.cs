using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
#if Bep
using TMPro;
using HutongGames.PlayMaker;
#endif
#if ML
using Il2Cpp;
using Il2CppTMPro;
using Il2CppHutongGames.PlayMaker;
#endif
using BluePrinceArchipelago.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using BluePrinceArchipelago.Resources;

namespace BluePrinceArchipelago.Archipelago;

/// <summary>
///     The handler for DeathLinks and related settings.
/// </summary>
public class DeathLinkHandler
{
    public static bool DeathLinkOverride = false;

    public static DeathLinkType DeathLinkTypeOverride = DeathLinkType.option_none;
    public static bool deathLinkEnabled
    {
        get {
            if (DeathLinkOverride) {
                return !(DeathLinkTypeOverride == DeathLinkType.option_none);
            }
            return !(ArchipelagoOptions.DeathLinkType == DeathLinkType.option_none);
        }
    }

    public static DeathLinkType deathLinkType {
        get {
            if (DeathLinkOverride) {
                return DeathLinkTypeOverride;
            }
            return ArchipelagoOptions.DeathLinkType;
        }
    }

    public static int DeathLinkCount { get; set; } = 0;
    public static int TotalDeathLinksSent = 0;
    private string slotName;
    private readonly DeathLinkService service;
    private readonly Queue<DeathLink> deathLinks = new();
    public static int BlockedDeathLinks = 0;
    public static bool processingDeathLink = false;
    private static bool room46Entered = false;

    // 0 = Off, any other is the max number that can be queued at once.
    public static int MaxQueuedDeathLinks = 0;

    /// <summary>
    ///     Instantiates our DeathLink handler, sets up the hook for receiving DeathLinks, and enables DeathLink if needed
    /// </summary>
    /// <param name="deathLinkService">The new DeathLinkService that our handler will use to send and
    /// receive DeathLinks.</param>
    /// <param name="name">The Slot name of the player.</param>
    public DeathLinkHandler(DeathLinkService deathLinkService, string name)
    {
        service = deathLinkService;
        service.OnDeathLinkReceived += DeathLinkReceived;
        slotName = name;
        DeathLinkMessages.Initialize();

        if (deathLinkEnabled)
        {
            service.EnableDeathLink();
            State.UpdateDeathLinkData();
        }
        else {
            service.DisableDeathLink();
            State.UpdateDeathLinkData();
        }
    }

    public bool ChangeDeathLinkType(DeathLinkType type) {
        if (type == deathLinkType) {
            DeathLinkTypeOverride = type;
            return false;
        }
        bool previousEnabled = deathLinkEnabled;
        DeathLinkOverride = true;
        DeathLinkTypeOverride = type;
        if (deathLinkEnabled != previousEnabled) {
            if (deathLinkEnabled) {
                service.EnableDeathLink();
                return true;
            }
            service.DisableDeathLink();
            return true;
        }
        return true;
    }

    /// <summary>
    ///     What happens when we receive a DeathLink
    /// </summary>
    /// <param name="deathLink">Received DeathLink object to handle</param>
    private void DeathLinkReceived(DeathLink deathLink)
    {
        Logging.Log(string.IsNullOrWhiteSpace(deathLink.Cause)
            ? $"Received DeathLink from: {deathLink.Source}"
            : deathLink.Cause, "DeathLink");
        if (ArchipelagoOptions.DeathLinkMonkException && ModInstance.GlobalPersistentManager.GetStringVariable("Blessing").Value == "Monk")
        {
            ArchipelagoConsole.LogMessage("Received DeathLink was prevented by having the Blessing of the Monk.", "DeathLink");
            return;
        }
        if (MaxQueuedDeathLinks > 0 && deathLinks.Count >= MaxQueuedDeathLinks) 
        {
            Logging.Log("Skipping DeathLink due to exceeding the maximum number of queued DeathLinks.", "Deathlink");
            return;
        }
        deathLinks.Enqueue(deathLink);

        KillPlayer();
    }

    /// <summary>
    ///     Can be called when in a valid state to kill the player, dequeueing and immediately killing the player with a
    ///     message if we have a DeathLink in the queue
    /// </summary>
    public void KillPlayer()
    {
        try
        {
            if (!ModInstance.IsInRun) return;
            if (deathLinks.Count < 1) return;
            if (!deathLinkEnabled) return;
            var deathLink = deathLinks.Dequeue();
            var cause = string.IsNullOrWhiteSpace(deathLink.Cause) ? GetDeathLinkCause(deathLink) : deathLink.Cause;

            if (ArchipelagoOptions.DeathLinkProtection > BlockedDeathLinks)
            {
                BlockedDeathLinks++;
                State.UpdateDeathLinkData();
                ArchipelagoConsole.LogMessage($"{cause}. DeathLink protection is active. {ArchipelagoOptions.DeathLinkProtection - BlockedDeathLinks} deaths until the next DeathLink will be received.", "DeathLink");
                return;
            }
            else
            {
                BlockedDeathLinks = 0;
                State.UpdateDeathLinkData();
            }
            ModInstance.Instance.StartCoroutine(KillPlayer(cause, deathLink));
        }
        catch (Exception e)
        {
            Logging.Log(e, "DeathLink");
        }
    }

    /// <summary>
    ///     Forcibly kills the player regardless of all other settings.
    /// </summary>
    /// <param name="cause">The cause of the player death.</param>
    public static void ForceKillPlayer(string cause)
    {
        try
        {
            ModInstance.Instance.StartCoroutine(KillPlayer(cause));
        }
        catch (Exception e)
        {
            Logging.LogError(e, "DeathLink");
        }
    }

    /// <summary>
    ///     Prevents entering Room 46 for the first time from killing the player since this automatically ends the current day.
    /// </summary>
    public static void OnRoom46FirstEntered()
    {
        FsmBool room46PreviouslyEntered = GameObject.Find("Global Persitent Manager").GetComponent<PlayMakerFSM>().FsmVariables.FindFsmBool("Room 46 Reached");
        if (!room46PreviouslyEntered.Value && deathLinkEnabled)
        {
            room46Entered = true;
        }
    }

    /// <summary>
    ///     An enumerator for processing a received DeathLink.
    /// </summary>
    /// <param name="cause">The cause of the death.</param>
    /// <param name="deathLink">The received DeathLink. Defaults to null.</param>
    /// <returns></returns>
    private static System.Collections.IEnumerator KillPlayer(string cause, DeathLink deathLink = null)
    {
        
        yield return null;
        ArchipelagoConsole.LogMessage($"Attempting to execute DeathLink: {cause}", "DeathLink");

        yield return null;
        ResourceManager.AdjustSteps(-1000000);
        processingDeathLink = true;
        // ZERO STEP ENDING: Send Event- State 8
    }

    /// <summary>
    ///     Returns message for the player to see when a DeathLink is received without a cause
    /// </summary>
    /// <param name="deathLink">DeathLink object to get relevant info from</param>
    /// <returns>The DeathLink cause as a string.</returns>
    private string GetDeathLinkCause(DeathLink deathLink)
    {
        return $"Received death from {deathLink.Source}";
    }

    /// <summary>
    ///     Attempts to send a DeathLink from running out of steps.
    /// </summary>
    public void SendStepsDeathLink()
    {
        // if DeathLink is not enabled, prevent it.
        if (!deathLinkEnabled) return;
        
        // if the DeathLink is not based on steps, prevent it.
        if (deathLinkType != DeathLinkType.option_steps) return;

        // if the DeathLink would be caused by entering Room 46 for the first time, prevent it.
        if (room46Entered) {
            Logging.Log($"Steps DeathLink prevented due to Room 46 being entered.", "DeathLink");
            room46Entered = false;
            return;
        }

        // if there is already a DeathLink in progress, prevent it.
        if (processingDeathLink)
        {
            Logging.Log($"Steps DeathLink prevented due to local death in progress.", "DeathLink");
            return;
        }

        SendDeathLink();
    }

    /// <summary>
    ///     Sends a DeathLink resulting from ending the day.
    /// </summary>
    public void SendEndOfDayDeathLink()
    {
        // if DeathLink is not enabled, prevent it.
        if (!deathLinkEnabled) return;
        
        // if DeathLink is based on steps, prevent it.
        if (deathLinkType == DeathLinkType.option_steps) return;

        Logging.Log("End of Day: Checking for DeathLink send.", "DeathLink");

        // if there is already a DeathLink in progress, prevent a sending a DeathLink.
        if (processingDeathLink)
        {
            Logging.Log($"End of Day: DeathLink prevented due to local death in progress.", "DeathLink");
            return;
        }

        SendDeathLink();
    }
    
    private static readonly string[] _bedroomStrings = ["Nurse's Station", "Nursery", "Dormitory", "Quest Bedroom", "Bedroom", "Aquarium", "Boudoir", "Bunk Room", "Master Bedroom", "Hovel", "Maid's Chamber", "Spare Bedroom",
                                                        "Spare Master Bedroom", "Starfish Aquarium", "Electric Eel Aquarium", "Goldfish Aquarium", "Servant's Spare Quarters", "Servant's Quarters", "Campsite", "Geist Bedroom",
                                                        "Guess Bedroom", "Guest Bedroom", "Her Ladyship's Chamber", "Her Ladyship's Spare Room", "Break Room", "Planetarium"];

    /// <summary>
    ///     Called to send a DeathLink to the multiworld
    /// </summary>
    public void SendDeathLink()
    {
        try
        {
            if (!deathLinkEnabled) return;

            if (room46Entered)
            {
                room46Entered = false;
                // if the DeathLink would be caused by goaling Room 46, prevent it.
                if (ArchipelagoOptions.GoalType == GoalType.option_room46)
                {
                    Logging.Log($"DeathLink prevented due to goaling Room 46.", "DeathLink");
                    return;
                }
            }

            string currentRoom = CurrentRoom();
            if (_bedroomStrings.Contains(currentRoom) && deathLinkType == DeathLinkType.option_bedroom)
            {
                if (currentRoom.Substring(0, 3) != "Her")
                {
                    currentRoom = $"the {currentRoom}";
                }
                Logging.Log($"DeathLink was prevented by sleeping in {currentRoom}.", "DeathLink");
                return;
            }

            if (ArchipelagoOptions.DeathLinkMonkException && ModInstance.GlobalPersistentManager.GetStringVariable("Blessing").Value == "Monk")
            {
                ArchipelagoConsole.LogMessage("DeathLink send was prevented by having the Blessing of the Monk.", "DeathLink");
                return;
            }

            if (ArchipelagoOptions.DeathLinkGrace > DeathLinkCount)
            {
                DeathLinkCount++;
                ArchipelagoConsole.LogMessage($"DeathLink grace is active. {ArchipelagoOptions.DeathLinkGrace - DeathLinkCount} deaths until the next DeathLink will be sent.", "DeathLink");
                return;
            }

            string cause = GetDeathLinkSendMsg();
            ArchipelagoConsole.LogMessage($"{cause}", "DeathLink");

            var linkToSend = new DeathLink(slotName, cause);

            service.SendDeathLink(linkToSend);
            DeathLinkCount = 0;
            TotalDeathLinksSent += 1;
            State.UpdateDeathLinkData();
        }
        catch (Exception e)
        {
            Logging.LogError(e, "DeathLink");
        }
    }

    /// <summary>
    ///     Returns the current room the player is in, or an empty string if it cannot be found.
    /// </summary>
    private string CurrentRoom()
    {
        Transform fallItADay = GameObject.Find("UI OVERLAY CAM")?.transform.Find("ZERO STEP ENDING/FADE IN Text/fall text");
        if (fallItADay != null && fallItADay.gameObject.activeInHierarchy) return "Fall It A Day";
        
        GameObject roomTextObj = GameObject.Find("__SYSTEM/HUD/Room Text");
        if (roomTextObj?.GetComponent<TextMeshPro>()?.text == "") return "Entrance Hall"; //Assumes that the only case where this would be empty (not null) is upon first start while in the Entrance Hall
        return roomTextObj?.GetComponent<TextMeshPro>()?.text ?? "";
    }

    /// <summary>
    ///     Returns the DeathLink send message for the current room if available, otherwise returns a default message.
    /// </summary>
    private string GetDeathLinkSendMsg()
    {
        string currentRoom = CurrentRoom();
        
        if (string.IsNullOrWhiteSpace(currentRoom)) return $"[DeathLink] {slotName} ended the day.";

        if (DeathLinkMessages.DeathLinkMsgDict.ContainsKey(currentRoom)){
            string[] messages = DeathLinkMessages.DeathLinkMsgDict[currentRoom];
            return string.Format("[DeathLink] " + messages[System.Random.Shared.Next(messages.Length)], slotName, GetAdditionalDeathLinkMsgArg());
        }

        return $"[DeathLink] {slotName} ended the day in {currentRoom}";
    }

    /// <summary>
    ///     Returns the DeathLink receive message for the current room if available, otherwise returns a default message.
    /// </summary>
    public (string, string) GetDeathLinkReceiveMsg()
    {
        string currentRoom = CurrentRoom();
        
        if (string.IsNullOrWhiteSpace(currentRoom)) return ("You were forced to", "CALL IT A DAY");
        
        if (DeathLinkMessages._DeathLinkReceivedMessageDict.ContainsKey(currentRoom)){
            (string, string)[] messages = DeathLinkMessages._DeathLinkReceivedMessageDict[currentRoom];
            return messages[System.Random.Shared.Next(messages.Length)];
        }

        return ($"From {currentRoom} you must now", "CALL IT A DAY");
    }

    /// <summary>
    ///     Returns a custom argument for specific rooms if available, otherwise returns an empty string.
    /// </summary>
    public string GetAdditionalDeathLinkMsgArg()
    {
        string currentRoom = CurrentRoom();
        
        if (string.IsNullOrWhiteSpace(currentRoom)) return "";
        
        if (currentRoom == "Classroom")
        {
            int gradeNum = 5; //sets a default grade number

            Transform simonCam = GameObject.Find("__SYSTEM")?.transform.Find("FPS Home/FPSController - Prince");
            if (simonCam != null)
            {
                Vector3 simonPos = simonCam.position;
                for (int grade = 1; grade < 10; grade++)
                {
                    Transform classroomNum = GameObject.Find("__SYSTEM")?.transform.Find($"Room Spawn Pools/Classroom(Clone)00{grade}");
                    if (classroomNum != null)
                    {
                        Vector3 classroomPos = classroomNum.position;
                        if (Math.Abs(simonPos.x - classroomPos.x)<= 5 && Math.Abs(simonPos.z - classroomPos.z)<= 5)
                        {
                            gradeNum = grade;
                            break;
                        }
                    }
                }
            }

            return (gradeNum) switch {1 => $" 1st grader", 2 => $" 2nd grader", 3 => $" 3rd grader", 8 => $"n 8th grader", 9 => $" Final Exam acer", _ => $" {gradeNum}th grader"};
        }

        if (currentRoom == "The Precipice")
        {
            var roomList = GetSpawnedRooms();
            
            List<string> missingPieces = [];
            if (!_pawnStrings.Intersect(roomList).Any()) missingPieces.Add("Pawn");
            if (!_knightStrings.Intersect(roomList).Any()) missingPieces.Add("Knight");
            if (!_bishopStrings.Intersect(roomList).Any()) missingPieces.Add("Bishop");
            if (!_rookStrings.Intersect(roomList).Any()) missingPieces.Add("Rook");
            if (!_queenStrings.Intersect(roomList).Any()) missingPieces.Add("Queen");
            if (!_kingStrings.Intersect(roomList).Any()) missingPieces.Add("King");

            return missingPieces.Count switch
            {
                0 => "how to play chess",
                1 => $"a {missingPieces[0]}",
                2 => $"a {missingPieces[0]} and {missingPieces[1]}",
                _ => $"a {string.Join(", ", missingPieces.SkipLast(1))}, and {missingPieces[^1]}"
            };
        }

        return "";
    }

    /// <summary>
    ///     Returns a list of spawned rooms on the estate.
    /// </summary>
    List<string> GetSpawnedRooms()
    {
        List<string> rooms = [];

        Transform spawnedRooms = GameObject.Find("__SYSTEM")?.transform.Find("Room Spawn Pools");
        if (spawnedRooms != null)
        {
            for (int room = 0; room < spawnedRooms.childCount; room++)
            {
                Transform child = spawnedRooms.GetChild(room);
                rooms.Add(child.name.Split("(Clone)")[0]);
            }
        }

        return rooms;
    }

    private static readonly string[] _pawnStrings = ["Storeroom", "Den", "Drawing Room", "Dining Room", "Bedroom", "Guest Bedroom", "Nursery", "Freezer", "Parlor", "Walk-In Closet", "Drafting Studio", "Bunk Room", 
                                                        "Secret Passage", "Solarium", "Dormitory", "Lost & Found", "Nurses Station", "Indoor Nursery", "Guess Bedroom", "Quest Bedroom", "Geist Bedroom", "Funeral Parlor"];

    private static readonly string[] _knightStrings = ["Security", "Observatory", "The Armory", "Treasure Trove"];

    private static readonly string[] _bishopStrings = ["Attic", "Chapel", "Rumpus Room", "Bookshop"];

    private static readonly string[] _rookStrings = ["Nook", "Vault", "Clock Tower", "Conservatory", "Breakfast Nook", "Reading Nook"];

    private static readonly string[] _queenStrings = ["Her Ladyships Chamber", "Study"];

    private static readonly string[] _kingStrings = ["Office", "Throne Room", "Throne of the Blue Prince"];

}
