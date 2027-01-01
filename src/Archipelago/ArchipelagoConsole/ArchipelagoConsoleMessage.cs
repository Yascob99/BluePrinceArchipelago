using System.Collections.Generic;
using System.Linq;

namespace BluePrinceArchipelago.Archipelago;

/// <summary>
///     A message for display in the AP console.
/// </summary>
public class ArchipelagoConsoleMessage(string message, IEnumerable<string> filters, int lines = 1)
{
    public int count = lines;
    private List<string> _filters = [.. filters];
    public string message = message;
    public bool ApplyFilters(IEnumerable<string> appliedFilters) {
        foreach (string filter in appliedFilters) {
            if (!_filters.Contains(filter)) {
                return false;
            }
        }
        return true;
    }
}