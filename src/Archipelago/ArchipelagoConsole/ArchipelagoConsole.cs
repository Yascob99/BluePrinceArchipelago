#if Bep
using BepInEx;
using BepInEx.Unity.IL2CPP.UnityEngine;
#endif
#if ML
using Rewired = Il2CppRewired;
#endif
using BluePrinceArchipelago.Archipelago.Commands;
using BluePrinceArchipelago.Models;
using BluePrinceArchipelago.Utils;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BluePrinceArchipelago.Archipelago;

/// <summary>
///     Shamelessly stolen from oc2-modding https://github.com/toasterparty/oc2-modding/blob/main/OC2Modding/GameLog.cs with modifications for Blue Prince.
/// </summary>
public static class ArchipelagoConsole
{
    public static bool isApplyingFilters;
    private static bool _hidden = true;
    private static bool _hideall = true;
    private static bool _showOnlyRelevantMessages = true;
    public static List<ArchipelagoConsoleMessage> messages;
    public static List<string> logLines = new();
    public static int consoleLines = 0;
    private static Vector2 _scrollView;
    private static Rect _window;
    private static Rect _scroll;
    private static Rect _text;
    private static Rect _hideShowButton;

    private static GUIStyle _textStyle = new();
    private static string _scrollText = "";
    private static string _previousScrollText = "";
    private static int _previousStart = 0;
    private static int _previousEnd = 0;
    private static float _lastUpdateTime = Time.time;
    private const float _hideTimeout = 15f;
    public const int maxLogLines = 5000;
    private static List<string> filters = new List<string>();
    private static string _commandText = "/help";
    private static Rect _commandTextRect;
    private static Rect _sendCommandButton;
    private static List<string> _previousCommands = [];

    /// <summary>
    ///     Possible filters:
    ///     One of Local, Server, or All
    ///     Relevant - Apply to show only messages related to the player and other important server messages.
    ///     Deathlink - Whether to show Deathlink messages.
    /// </summary>
    public static string[] appliedFilters = [];
    private static List<ArchipelagoConsoleMessage> _messages = [];
    private static int _previousCommandPointer = -1;
    private static List<string> _textFieldNames = ["URI", "SlotName", "Password", "CommandText"];
    private static bool _areYouSure = false;

    /// <summary>
    ///     Unity Monobehaviour Awake()
    /// </summary>
    public static void Awake()
    {
        UpdateWindow();
        Logging.LogWarning("Waking Up Console");
    }

    /// <summary>
    ///     Logs a Message in the in Game Console.
    /// </summary>
    /// <param name="message">The Message to log.</param>
    /// <param name="logTag">The Tag of the message. Defaults to "ArchipelagoConsole"</param>
    /// <param name="isServerMessage">Whether the message is from the server.</param>
    public static void LogMessage(string message, string logTag = "ArchipelagoConsole", bool isServerMessage = false)
    {
        if (string.IsNullOrWhiteSpace(message)) return;

        List<string> filters = [];
        if (message.Contains(ArchipelagoClient.ServerData.SlotName)){
            Logging.Log(message, logTag);
            filters.Add("Player");
        }
        if (isServerMessage)
        {
            filters.Add("Server");
        }
        else {
            filters.Add("Local");
        }
        // Log any relevant messages to the archipelago console;
        if (IsRelevantMessage(message))
        {
            Logging.Log(message, logTag);
        }
        string[] submessages = message.Split("\n");

        // Add all messages to the filter list
        ArchipelagoConsoleMessage msg = new ArchipelagoConsoleMessage(message, filters, submessages.Length);
        _messages.Add(msg);

        // 
        if (!ApplyFilters(filters)) return;

        if (message.Contains('\n'))
        {
            foreach (string submessage in submessages)
            {
                logLines.Add(submessage);
            }
            _lastUpdateTime = Time.time;
            UpdateWindow();
            return;
        }
        logLines.Add(message);
        _lastUpdateTime = Time.time;
        UpdateWindow();
    }

    private static bool ApplyFilters(List<string> filters) {
        foreach (string filter in filters)
        {
            if (_appliedFilters.Contains(filter))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    ///     If the message should be logged to the bepinex console.
    /// </summary>
    /// <param name="message">The string message.</param>
    /// <returns>Returns true if the message should be logged. False Otherwise.</returns>
    private static bool IsRelevantMessage(string message)
    {
        if (!_showOnlyRelevantMessages) return true;
        if (message.Contains("[Server]") || message.Contains("You can't afford the hint")) return true;
        return false;
    }

    /// <summary>
    ///     To be run on a Unity OnGUI update.
    /// </summary>
    public static void OnGUI()
    {
        Event e = Event.current;
        //Shows the Input Window
#if Bep
        if (_hidden && Input.GetKeyInt(BepInEx.Unity.IL2CPP.UnityEngine.KeyCode.Slash))
        {
            _hidden = !_hidden;
            UpdateWindow();
        }
        if (!_hidden && Input.GetKeyInt(BepInEx.Unity.IL2CPP.UnityEngine.KeyCode.Escape))
        {
            _hidden = !_hidden;
            UpdateWindow();
        }
        if (Input.GetKeyInt(BepInEx.Unity.IL2CPP.UnityEngine.KeyCode.F7)) {
            _hideall = !_hideall;
            UpdateWindow();
        }
#endif
#if ML
    if (_hidden && Input.GetKeyInt(UnityEngine.KeyCode.Slash))
        {
            _hidden = !_hidden;
            UpdateWindow();
        }
        if (!_hidden && Input.GetKeyInt(UnityEngine.KeyCode.Escape))
        {
            _hidden = !_hidden;
            UpdateWindow();
        }
        if (Input.GetKeyInt(UnityEngine.KeyCode.F7))
        {
            _hideall = !_hideall;
            UpdateWindow();
        }
#endif
        if (!_hidden && e.type == EventType.KeyDown)
        {
            if (e.keyCode == UnityEngine.KeyCode.UpArrow)
            {
                if (_previousCommandPointer > 0)
                {
                    _commandText = _previousCommands[_previousCommandPointer];
                    _previousCommandPointer--;
                }
                else
                {
                    _previousCommandPointer = _previousCommands.Count - 1;

                }
            }
        }
        // Don't draw anything if hideall is on.
        if (_hideall) return;
        if (!_hidden || Time.time - _lastUpdateTime < _hideTimeout)
        {
            _scrollView = GUI.BeginScrollView(_window, _scrollView, _scroll);
            GUI.Box(_text, "");
            GUI.Box(_text, _scrollText, _textStyle);
            GUI.EndScrollView();
        }
        if (GUI.Button(_hideShowButton, _hidden ? "Show" : "Hide"))
        {
            _hidden = !_hidden;
            //PreviousCursorLockstate = Cursor.lockState;
            UpdateWindow();
        }

        // draw client/server commands entry if not hidden.
        if (_hidden) {
            //When the console is hidden make sure keyboard controls are selectable.
            ToggleKeyboardInput(false);
            return;
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        // show the mod is currently loaded in the corner
        GUI.Label(new Rect(16, 116, 300, 20), Plugin.ModDisplayInfo);

        // Prevents tabbing from affecting the GUI fields (Was getting really annoying with alt-tabbing)
        if (Event.current.type == EventType.KeyDown && (Event.current.keyCode == UnityEngine.KeyCode.Tab || Event.current.character == '\t'))
        {
            Event.current.Use(); // Marks the event as used, stopping propagation
        }

        string statusMessage;
        // show the Archipelago Version and whether we're connected or not
        if (ArchipelagoClient.Authenticated)
        {
            // if your game doesn't usually show the cursor this line may be necessary

            statusMessage = " Status: Connected";
            GUI.Label(new Rect(16, 150, 300, 20), Plugin.APDisplayInfo + statusMessage);
        }
        else
        {
            // if your game doesn't usually show the cursor this line may be necessary

            statusMessage = " Status: Disconnected";
            GUI.Label(new Rect(16, 150, 300, 20), Plugin.APDisplayInfo + statusMessage);
            GUI.Label(new Rect(16, 170, 150, 20), "Host: ");
            GUI.Label(new Rect(16, 190, 150, 20), "Player Name: ");
            GUI.Label(new Rect(16, 210, 150, 20), "Password: ");

            GUI.SetNextControlName("URI");
            ArchipelagoClient.ServerData.Uri = GUI.TextField(new Rect(150, 170, 150, 20),
                ArchipelagoClient.ServerData.Uri);
            GUI.SetNextControlName("SlotName");
            ArchipelagoClient.ServerData.SlotName = GUI.TextField(new Rect(150, 190, 150, 20),
                ArchipelagoClient.ServerData.SlotName);
            GUI.SetNextControlName("Password");
            ArchipelagoClient.ServerData.Password = GUI.PasswordField(new Rect(150, 210, 150, 20),
                ArchipelagoClient.ServerData.Password, '*');
            // requires that the player at least puts *something* in the slot name
            if (GUI.Button(new Rect(16, 240, 100, 20), "Connect") &&
                !string.IsNullOrWhiteSpace(ArchipelagoClient.ServerData.SlotName))
            {
                ConnectionData connData = new ConnectionData();
                connData.Uri = ArchipelagoClient.ServerData.Uri;
                connData.SlotName = ArchipelagoClient.ServerData.SlotName;
                connData.Password = ArchipelagoClient.ServerData.Password;
                State.UpdateServerDetails(connData);
                Plugin.ArchipelagoClient.Connect();
            }
            if (_areYouSure)
            {
                if (GUI.Button(new Rect(150, 240, 80, 20), "Yes"))
                {
                    _areYouSure = false;
                    State.Reset();
                    State.Initialize();
                    ArchipelagoConsole.LogMessage("Local Session Data Reset, you are good to connect to a new multiworld!");
                }
                if (GUI.Button(new Rect(235, 240, 80, 20), "No"))
                {
                    _areYouSure = false;
                    ArchipelagoConsole.LogMessage("Local Session Data was not reset, please load into an existing run, or reset your data to connect to a new run.");
                }

            }
            else
            {
                if (GUI.Button(new Rect(150, 240, 170, 20), "New Run Data Reset"))
                {
                    _areYouSure = true;
                    ArchipelagoConsole.LogMessage("Are You sure you want to reset your Local Session Data to start a new run?");
                }
            }
        }
        GUI.SetNextControlName("CommandText");
        _commandText = GUI.TextField(_commandTextRect, _commandText);
        if (!string.IsNullOrWhiteSpace(_commandText) && (GUI.Button(_sendCommandButton, "Send") || e.type == EventType.KeyDown && (e.keyCode == UnityEngine.KeyCode.Return || e.character == '\n')))
        {
            //local command
            if (_commandText.Trim()[0] == '/')
            {
                CommandManager.RunLocalCommand(_commandText);
                _previousCommands.Add(_commandText);
                _commandText = "";
                _previousCommandPointer = -1;
            }
            else if (ArchipelagoClient.Authenticated)
            {
                Plugin.ArchipelagoClient.SendMessage(_commandText);
                _previousCommands.Add(_commandText);
                _commandText = "";
                _previousCommandPointer = -1;
            }
        }
        ToggleKeyboardInput(_textFieldNames.Contains(GUI.GetNameOfFocusedControl()));
    }

    /// <summary>
    ///     Whether to allow keyboard input to move the player charcter.
    /// </summary>
    /// <param name="focused">Whether the textfields are currently focused.</param>
    private static void ToggleKeyboardInput(bool focused) {
        var keyboard = Rewired.ReInput.controllers.Keyboard;
        
         if (focused)
         {
            if (keyboard.enabled)
            {
                keyboard.enabled = false;
            }
         }
         else
         {
            keyboard.enabled = true;
         }
    }

    /// <summary>
    ///     Performs the redraw and update of the console window UI.
    /// </summary>
    public static void UpdateWindow()
    {
        _scrollText = "";
        int currentLogLines = logLines.Count;
        // Create a behind the scenes text form of the log that is cached;
        int start = Math.Max(0, currentLogLines - maxLogLines);
        // If the scrolltext has not been initialized.
        if (_previousScrollText == "")
        {
            for (var i = start; i < currentLogLines; i++)
            {
                _previousScrollText += logLines[i];
                _previousScrollText += "\n";
            }
            _previousStart = start;
            _previousEnd = currentLogLines;
        }
        // Otherwise use the previously cached string as a basis;
        else
        {
            string newLines = _previousScrollText;
            // If the starting line has shifted, delete that many lines.
            if (start > _previousStart)
            {
                int linesToDelete = start - _previousStart;
                int index = 0;
                // Iterate through characters until the next newline is found, or the end is reached.
                while (linesToDelete > 0 && index < newLines.Length)
                {
                    char current = newLines[index];
                    if (current == '\n')
                    {
                        linesToDelete--;
                    }
                    index++;
                }
                // Update the new data;
                newLines = _previousScrollText.Substring(index - 1);
                // Update the start to be the new start;
                _previousStart = start;
            }
            // If a new line(s) got added, add them to the end of the cached scrolltext;
            // Cache the length in case extra lines get added while updating.
            int lengthDiff = currentLogLines - _previousEnd;
            if (lengthDiff > 0)
            {
                for (int i = 0; i < lengthDiff; i++)
                {
                    newLines += logLines[_previousEnd + i];
                    newLines += '\n';
                }
                _previousEnd += lengthDiff;
            }
            // Finally set the scrollText to the new data;
            _previousScrollText = newLines;
        }
        if (_hidden)
        {
            if (currentLogLines > 0)
            {
                _scrollText = logLines[^1];
            }
        }
        else
        {
            _scrollText = _previousScrollText.TrimEnd('\n');
        }
        // Set the defaults and base values
        int height = (int)(Screen.height * 0.3f);
        int scrollDepth = height;
        var width = (int)(Screen.width * 0.4f);
        var scrollWidth = width * 0.9f;
        var xPadding = (int)(Screen.width * 0.01f);
        var yPadding = (int)(Screen.height * 0.01f);

        // Set the styling
        _textStyle.alignment = TextAnchor.LowerLeft;
        _textStyle.fontSize = (int)(Screen.height * 0.0165f);
        _textStyle.normal.textColor = Color.white;
        _textStyle.wordWrap = !_hidden;
        _textStyle.padding = _hidden
            ? new RectOffset(xPadding / 2, xPadding / 2, yPadding / 2, yPadding / 2)
            : new RectOffset(xPadding, xPadding, yPadding, yPadding);

        _textStyle.padding = _hidden
            ? new RectOffset(xPadding / 2, xPadding / 2, yPadding / 2, yPadding / 2)
            : new RectOffset(xPadding, xPadding, yPadding, yPadding);

        // If the UI is hidden, full hide it.
        if (!_hidden)
        {
            float calculatedHeight = _textStyle.CalcHeight(new GUIContent(_scrollText), scrollWidth);

            scrollDepth = Mathf.Max(height, Mathf.CeilToInt(calculatedHeight));
        }
        _window = new Rect(Screen.width / 2 - width / 2, 0, width, height);
        _scroll = new Rect(0, 0, scrollWidth, scrollDepth);
        _text = new Rect(0, 0, scrollWidth, scrollDepth);
        _scrollView = new Vector2(0, Mathf.Max(0, scrollDepth - height));

        var buttonWidth = (int)(Screen.width * 0.12f);
        var buttonHeight = (int)(Screen.height * 0.03f);
        _hideShowButton = new Rect(Screen.width / 2 + width / 2 + buttonWidth / 3, Screen.height * 0.004f, buttonWidth, buttonHeight);

        var xPos = (int)(Screen.width / 2.0f - width / 2.0f);
        var yPos = (int)(Screen.height * 0.307f);
        var cmdHeight = (int)(Screen.height * 0.022f);

        _commandTextRect = new Rect(xPos, yPos, width, cmdHeight);

        var sendWidth = (int)(Screen.width * 0.035f);
        yPos += (int)(Screen.height * 0.03f);
        _sendCommandButton = new Rect(xPos, yPos, sendWidth, cmdHeight);
    }
}

