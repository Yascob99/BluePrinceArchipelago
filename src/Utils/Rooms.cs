
using System.Collections.Generic;

namespace BluePrinceArchipelago
{
    public class ROOM
    {
        public const string ABANDONED_MINE = "Abandoned Mine";
        public const string ANTECHAMBER = "Antechamber";
        public const string APPLE_ORCHARD = "Apple Orchard";
        public const string AQUARIUM = "Aquarium";
        public const string ARCHIVES = "Archives";
        public const string ATELIER = "Atelier";
        public const string ATTIC = "Attic";
        public const string BALLROOM = "Ballroom";
        public const string BASEMENT = "Basement";
        public const string BEDROOM = "Bedroom";
        public const string BEDROOM_CLOSET = "Bedroom Closet";
        public const string BILLIARD_ROOM = "Billiard Room";
        public const string BLACKBRIDGE_GROTTO = "Blackbridge Grotto";
        public const string BOILER_ROOM = "Boiler Room";
        public const string BOOK_SHOP = "Book Shop";
        public const string BOUDOIR = "Boudoir";
        public const string BREAK_ROOM = "Break Room";
        public const string BREAKFAST_NOOK = "Breakfast Nook";
        public const string BUNK_ROOM = "Bunk Room";
        public const string CAMPSITE = "Campsite";
        public const string CASINO = "Casino";
        public const string CATACOMBS = "Catacombs";
        public const string CHAMBER_OF_MIRRORS = "Chamber of Mirrors";
        public const string CHAPEL = "Chapel";
        public const string CLASSROOM = "Classroom";
        public const string CLOCK_TOWER = "Clock Tower";
        public const string CLOISTER = "Cloister";
        public const string CLOISTER_OF_DAUJA = "Cloister of Dauja";
        public const string CLOISTER_OF_DRAXUS = "Cloister of Draxus";
        public const string CLOISTER_OF_JOYA = "Cloister of Joya";
        public const string CLOISTER_OF_LYDIA = "Cloister of Lydia";
        public const string CLOISTER_OF_MILA = "Cloister of Mila";
        public const string CLOISTER_OF_ORINDA = "Cloister of Orinda";
        public const string CLOISTER_OF_RYNNA = "Cloister of Rynna";
        public const string CLOISTER_OF_VEIA = "Cloister of Veia";
        public const string CLOSED_EXHIBIT = "Closed Exhibit";
        public const string CLOSET = "Closet";
        public const string COAT_CHECK = "Coat Check";
        public const string COMMISSARY = "Commissary";
        public const string CONFERENCE_ROOM = "Conference Room";
        public const string CONSERVATORY = "Conservatory";
        public const string CORRIDOR = "Corridor";
        public const string CORRIYARD = "Corriyard";
        public const string COURTYARD = "Courtyard";
        public const string DARKROOM = "Darkroom";
        public const string DEN = "Den";
        public const string DINING_ROOM = "Dining Room";
        public const string DORMITORY = "Dormitory";
        public const string DOVECOTE = "Dovecote";
        public const string DRAFTING_STUDIO = "Drafting Studio";
        public const string DRAWING_ROOM = "Drawing Room";
        public const string EAST_WING_HALL = "East Wing Hall";
        public const string ELECTRIC_EEL_AQUARIUM = "Electric Eel Aquarium";
        public const string EMPTY_CLOSET = "Empty Closet";
        public const string ENTRANCE_HALL = "Entrance Hall";
        public const string FOUNDATION = "Foundation";
        public const string FOYER = "Foyer";
        public const string FREEZER = "Freezer";
        public const string FUNERAL_PARLOR = "Funeral Parlor";
        public const string FURNACE = "Furnace";
        public const string GALLERY = "Gallery";
        public const string GARAGE = "Garage";
        public const string GEIST_BEDROOM = "Geist Bedroom";
        public const string GEMSTONE_CAVERNS = "Gemstone Caverns";
        public const string GOLDFISH_AQUARIUM = "Goldfish Aquarium";
        public const string GREAT_HALL = "Great Hall";
        public const string GREENHOUSE = "Greenhouse";
        public const string GUESS_BEDROOM = "Guess Bedroom";
        public const string GUEST_BEDROOM = "Guest Bedroom";
        public const string GYMNASIUM = "Gymnasium";
        public const string HALLWAY = "Hallway";
        public const string HALLWAY_CLOSET = "Hallway Closet";
        public const string HER_LADYSHIPS_CHAMBER = "Her Ladyship's Chamber";
        public const string HER_LADYSHIPS_SPARE_ROOM = "Her Ladyship's Spare Room";
        public const string HOVEL = "Hovel";
        public const string INDOOR_NURSERY = "Indoor Nursery";
        public const string INNER_SANCTUM = "Inner Sanctum";
        public const string KITCHEN = "Kitchen";
        public const string LABORATORY = "Laboratory";
        public const string LAUNDRY_ROOM = "Laundry Room";
        public const string LAVATORY = "Lavatory";
        public const string LIBRARY = "Library";
        public const string LOCKER_ROOM = "Locker Room";
        public const string LOCKSMITH = "Locksmith";
        public const string LOST_AND_FOUND = "Lost & Found";
        public const string MAIDS_CHAMBER = "Maid's Chamber";
        public const string MAIL_ROOM = "Mail Room";
        public const string MASTER_BEDROOM = "Master Bedroom";
        public const string MECHANARIUM = "Mechanarium";
        public const string MORNING_ROOM = "Morning Room";
        public const string MOUNT_HOLLY_GIFTSHOP = "Mount Holly Giftshop";
        public const string MUSIC_ROOM = "Music Room";
        public const string NOOK = "Nook";
        public const string NURSES_STATION = "Nurse's Station";
        public const string NURSERY = "Nursery";
        public const string OBSERVATORY = "Observatory";
        public const string OFFICE = "Office";
        public const string ORINDIAN_RUINS = "Orindian Ruins";
        public const string PANTRY = "Pantry";
        public const string PARLOR = "Parlor";
        public const string PASSAGEWAY = "Passageway";
        public const string PATIO = "Patio";
        public const string PLANETARIUM = "Planetarium";
        public const string POOL_HALL = "Pool Hall";
        public const string PRECIPICE = "Precipice";
        public const string PRIVATE_DRIVE = "Private Drive";
        public const string PUMP_ROOM = "Pump Room";
        public const string QUEST_BEDROOM = "Quest Bedroom";
        public const string READING_NOOK = "Reading Nook";
        public const string RESERVOIR = "Reservoir";
        public const string ROOM_46 = "Room 46";
        public const string ROOM_8 = "Room 8";
        public const string ROOT_CELLAR = "Root Cellar";
        public const string ROTUNDA = "Rotunda";
        public const string ROUGH_DRAFTS = "Rough Drafts";
        public const string RUMPUS_ROOM = "Rumpus Room";
        public const string SAFEHOUSE = "Safehouse";
        public const string SANCTUM = "Sanctum";
        public const string SAUNA = "Sauna";
        public const string SCHOOLHOUSE = "Schoolhouse";
        public const string SEALED_ENTRANCE = "Sealed Entrance";
        public const string SECRET_GARDEN = "Secret Garden";
        public const string SECRET_PASSAGE = "Secret Passage";
        public const string SECURITY = "Security";
        public const string SERVANTS_QUARTERS = "Servant's Quarter";
        public const string SHELTER = "Shelter";
        public const string SHOWROOM = "Showroom";
        public const string SHRINE = "Shrine";
        public const string SOLARIUM = "Solarium";
        public const string SPARE_BEDROOM = "Spare Bedroom";
        public const string SPARE_FOYER = "Spare Foyer";
        public const string SPARE_GREAT_HALL = "Spare Great Hall";
        public const string SPARE_GREENROOM = "Spare Greenroom";
        public const string SPARE_HALL = "Spare Hall";
        public const string SPARE_MASTER_BEDROOM = "Spare Master Bedroom";
        public const string SPARE_PATIO = "Spare Patio";
        public const string SPARE_ROOM = "Spare Room";
        public const string SPARE_SECRET_PASSAGE = "Spare Secret Passage";
        public const string SPARE_SERVANTS_QUARTERS = "Spare Servant's Quarters";
        public const string SPARE_TERRACE = "Spare Terrace";
        public const string SPARE_VERANDA = "Spare Veranda";
        public const string SPEAKEASY = "Speakeasy";
        public const string STARFISH_AQUARIUM = "Starfish Aquarium";
        public const string STOREROOM = "Storeroom";
        public const string STUDY = "Study";
        public const string TERRACE = "Terrace";
        public const string THE_ARMORY = "The Armory";
        public const string THE_FOUNDATION = "The Foundation";
        public const string THE_GROUNDS = "The Grounds";
        public const string THE_KENNEL = "The Kennel";
        public const string THE_POOL = "The Pool";
        public const string THE_PRECIPICE = "The Precipice";
        public const string THE_UNDERPASS = "The Underpass";
        public const string THRONE_ROOM = "Throne Room";
        public const string TOMB = "Tomb";
        public const string TOOLSHED = "Tool Shed";
        public const string TRADING_POST = "Trading Post";
        public const string TREASURE_TROVE = "Treasure Trove";
        public const string TROPHY_ROOM = "Trophy Room";
        public const string TUNNEL = "Tunnel";
        public const string UNKNOWN = "Unknown";
        public const string UTILITY_CLOSET = "Utility Closet";
        public const string VAULT = "Vault";
        public const string VERANDA = "Veranda";
        public const string VESTIBULE = "Vestibule";
        public const string WALK_IN_CLOSET = "Walk-In Closet";
        public const string WEIGHT_ROOM = "Weight Room";
        public const string WELL = "Well";
        public const string WEST_PATH = "West Path";
        public const string WEST_WING_HALL = "West Wing Hall";
        public const string WINE_CELLAR = "Wine Cellar";
        public const string WORKSHOP = "Workshop";

        public static readonly Dictionary<string, List<string>> ROOM_UPGRADES = new()
        {
            {AQUARIUM, [GOLDFISH_AQUARIUM, STARFISH_AQUARIUM, ELECTRIC_EEL_AQUARIUM]},
            {BILLIARD_ROOM, [SPEAKEASY, BREAK_ROOM, POOL_HALL]},
            {CLOISTER, [CLOISTER_OF_DAUJA, CLOISTER_OF_DRAXUS, CLOISTER_OF_JOYA, CLOISTER_OF_LYDIA, CLOISTER_OF_MILA, CLOISTER_OF_ORINDA, CLOISTER_OF_RYNNA, CLOISTER_OF_VEIA]},
            {CLOSET, [HALLWAY_CLOSET, BEDROOM_CLOSET, EMPTY_CLOSET]},
            {COURTYARD, [CORRIYARD]},
            {GUEST_BEDROOM, [GUESS_BEDROOM, QUEST_BEDROOM, GEIST_BEDROOM]},
            {NOOK, [BREAKFAST_NOOK, READING_NOOK]},
            {NURSERY, [NURSES_STATION, INDOOR_NURSERY]},
            {PARLOR, [FUNERAL_PARLOR]},
            {SPARE_ROOM, [SPARE_BEDROOM, SPARE_GREENROOM, SPARE_HALL]},
            {SPARE_BEDROOM, [SPARE_SERVANTS_QUARTERS, HER_LADYSHIPS_SPARE_ROOM, HER_LADYSHIPS_SPARE_ROOM]},
            {SPARE_HALL, [SPARE_FOYER, SPARE_SECRET_PASSAGE, SPARE_GREAT_HALL]},
            {SPARE_GREENROOM, [SPARE_VERANDA, SPARE_TERRACE, SPARE_PATIO]},
        };

        /* This method is probably slow compared to a switch. But it was faster to write. */
        public static string GetDowngradedRoomName(string roomName)
        {
            foreach (KeyValuePair<string, List<string>> roomAndUpgrades in ROOM_UPGRADES)
            {
                foreach (string upgradedRoom in roomAndUpgrades.Value)
                {
                    if (roomName == upgradedRoom)
                    {
                        return roomAndUpgrades.Key;
                    }
                }
            }
            return roomName;
        } 
    }
}