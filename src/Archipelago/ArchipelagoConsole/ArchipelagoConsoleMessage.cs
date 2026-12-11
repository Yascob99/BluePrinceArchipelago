using System.Collections.Generic;

namespace BluePrinceArchipelago.Archipelago;

/// <summary>
///     A message for display in the AP console.
/// </summary>
public class ArchipelagoConsoleMessage
{

    public static int count = 0;
    private static List<string> _filterTags = [];
    public static string message = "";
    public ArchipelagoConsoleMessage(string mes, List<string> filters, int lines = 1) { 
        count = lines;
        _filterTags = filters;
        message = mes;
    }
}