using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;

namespace BluePrinceArchipelago.Archipelago;

public class ArchipelagoMessage {

    public string[] messageLines = [];
    public int length = 0;
    public List<string> filters = [];

    public ArchipelagoMessage(string message, IEnumerable<string> initialFilters = null) {
        filters = (List<string>)initialFilters ?? [];
        
    }

}