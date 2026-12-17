using BluePrinceArchipelago.Archipelago;
using BluePrinceArchipelago.Items;
using BluePrinceArchipelago.Models;
using BluePrinceArchipelago.Utils;
#if Bep
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
#endif
#if ML
using Il2Cpp;
using Il2CppHutongGames.PlayMaker;
using Il2CppHutongGames.PlayMaker.Actions;
#endif
using System;
using System.Collections.Generic;
using UnityEngine;
using BluePrinceArchipelago.FsmMethods;
using BluePrinceArchipelago.Patches;

namespace BluePrinceArchipelago.Rooms.RoomHandlers;

public class Commissary : RoomHandler
{
    private const string COMMISSARY_LOG_TAG = ROOM.COMMISSARY;

    public static Dictionary<string, Models.ShopItem> LocationMap { get; set; } = [];
    
    private static GameObject _ItemsForSaleGameObject;
    private PlayMakerFSM _ItemsForSaleFsm;
    private static readonly string[] ItemsWithAP = ["Shovel", "Magnifying Glasses", "Saltshakers", "Hammers", "Compasses", "Shoes", "Metal Detectors", "Sleeping Mask", "Upgrade Disk"];
    public static Dictionary<string, string> CommissaryStates = new Dictionary<string, string>(){
            {"MAGNIFYING GLASS", "Mag Glass" },
            {"SHOVEL", "Shovel Purchase"},
            {"SALT SHAKER", "Salt Shaker Purchase"},
            {"COMPASS", "Compass Purchase"},
            {"SLEDGE HAMMER", "Sledge Hammer Purchase"},
            {"SLEEPING MASK", "Sleep Mask Purchase"},
            {"RUNNING SHOES", "Running Shoes Purchase"},
            {"METAL DETECTOR", "MEtal Detector Purchase"}
         };

    public static List<string> CanStock = new();

    public Commissary()
    {
        Logging.Log("Initializing Commissary.", COMMISSARY_LOG_TAG);
    }

    private bool SetupItemForSalesInstances()
    {
        RoomGameObject = ModRoomManager.GetRoomInstance("Commissary");
        _ItemsForSaleGameObject = RoomGameObject.transform.Find("_GAMEPLAY/ITEMS FOR SALE")?.gameObject;
        if (_ItemsForSaleGameObject == null)
        {
            Logging.LogError("_ItemsForSaleGameObject is null", COMMISSARY_LOG_TAG);
            return false;
        }
        _ItemsForSaleFsm = _ItemsForSaleGameObject.GetComponent<PlayMakerFSM>();
        if (_ItemsForSaleFsm == null)
        {
            Logging.LogError("_ItemsForSaleFsm is null", COMMISSARY_LOG_TAG);
            return false;
        }
        return true;
    }

    public override void OnItemCodeComplete()
    {
        bool flowControl = SetupItemForSalesInstances();
        if (!flowControl)
        {
            return;
        }
        SetupItemsForSale();
        CommissaryDiskAdjustment();
        ReplaceModelsWithAP();
    }

    private static void SetupBuyingHook(GameUniqueItem item)
    {
        string itemName = item.Name;
        PlayMakerFSM commissaryMenuFsm = GameObjectExtensions.FindInHierarchy("UI OVERLAY CAM/Commissary Menu")?.GetComponent<PlayMakerFSM>();
        if (commissaryMenuFsm == null)
        {
            Logging.LogError("Could not reach Commissary Menu FSM", COMMISSARY_LOG_TAG);
        }
        FsmState purchaseState = commissaryMenuFsm.GetState(CommissaryStates[itemName.ToUpper()]);
        if (purchaseState == null)
        {
            Logging.LogError($"Could not reach FsmState : '{CommissaryStates[itemName.ToUpper()]}' ", COMMISSARY_LOG_TAG);
        }
        if (!item.IsUnlocked)
        {
            DisableAddingItemToInventory(purchaseState);
        }
        if (!item.Found)
        {
            RegisterNewOnBoughtMethod(item, itemName, purchaseState);
        }
    }

    private static void DisableAddingItemToInventory(FsmState purchaseState)
    {
        purchaseState.DisableActionsOfType<ArrayListAdd>();
    }

    private static void RegisterNewOnBoughtMethod(GameUniqueItem item, string itemName, FsmState purchaseState)
    {
        CustomFsmMethodManager.AddItemBoughtMethod(item);
        string customMethodName = CustomFsmMethodManager.GetItemBoughtMethodName(itemName);
        purchaseState.AddAction(CustomFsmMethodManager.GetCallMethod(customMethodName));
    }

    private void CommissaryDiskAdjustment()
    {
        if (ArchipelagoOptions.UpgradeDiskSanity)
        {
            // Changes makes it check if the location has been found instead of a different check.
            UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_COMMISSARY).ChangeItemDropFSM(ROOM.COMMISSARY, "UPRADE CHECK", "skip", "Spawn Sanctum Key");
        }
    }

    private void ReplaceModelsWithAP() {
        Transform itemPoolTransform = GetItemPoolTranform();
        if (itemPoolTransform == null)
        {
            Logging.LogError($"Error, could not find object corresponding to the item pool", COMMISSARY_LOG_TAG);
            return;
        }
        for (int i = 0; i < itemPoolTransform.childCount; ++i)
        {
            Transform itemType = itemPoolTransform.GetChild(i);
            if (!HasApItemReplacement(itemType))
            {
                continue;
            }
            
            for (int j = 0; j < itemType.childCount; j++)
            {
                GameObject model = itemType.GetChild(j).gameObject;
                string itemName = GetItemNameFromCommissaryModelName(model.name);
                try
                {
                    if (itemName.Contains("COLOR BOX") || itemName.Contains("FLOPPY")) 
                    {
                        continue;
                    }
                    else if (itemName.Contains("DISK"))
                    {
                        UpgradeDisk item = UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_COMMISSARY);
                        if (!item.Found)
                        {
                            AddDiskSwirly(_ItemsForSaleGameObject.gameObject.transform.Find("Items I/Upgrade Disk/Floppy Disk").gameObject);
                            AddDiskSwirly(_ItemsForSaleGameObject.gameObject.transform.Find("Items I/Upgrade Disk/Upgrade Disk (1)/Floppy Disk").gameObject);
                        }
                    }
                    else
                    {
                        GameUniqueItem item = GameItemManager.GetInstance().GetGameUniqueItem(itemName);
                        if (!item.Found)
                        {
                            item.AddSwirly(model);
                        }
                    }
                }
                catch
                {
                    Logging.LogError($"Error Getting item {itemName}. No such Unique Item", COMMISSARY_LOG_TAG);
                    continue;
                }
            }
        }
    }

    private void AddDiskSwirly(GameObject model)
    {
        GameObject prefab = ModInstance.Prefabs.GetChild("UPGRADE DISK");
        if (prefab == null)
        {
            return;   
        }
        
        GameObject APDiskGameObject = GameObject.Instantiate(prefab, model.transform.position, model.transform.rotation);
        GameObject APswirly = APDiskGameObject.transform.GetChild(0).gameObject;

        APswirly.transform.parent = model.transform;
        APswirly.transform.localPosition = new Vector3(0f, 0.085f, 0.02f);
        APswirly.transform.localRotation = Quaternion.Euler(0f, 90f, 90f);
        APswirly.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        GameObject.Destroy(APDiskGameObject);
    }

    public static void RemoveDiskSwirly()
    {
        _ItemsForSaleGameObject.gameObject.transform.Find("Items I/Upgrade Disk/Floppy Disk/AP Swirlie").gameObject.SetActive(false);
        _ItemsForSaleGameObject.gameObject.transform.Find("Items I/Upgrade Disk/Upgrade Disk (1)").gameObject.SetActive(false);
    }
    private static string GetItemNameFromCommissaryModelName(string modelName)
    {
        string itemName = modelName.Trim();
        for (int i = 1; i <= 5; ++i)
        {
            itemName = itemName.Replace($" ({i})", "");
        }
        return itemName.ToUpper();
    }

    private static bool HasApItemReplacement(Transform itemType)
    {
        return ItemsWithAP.Contains(itemType.gameObject.name.Trim());
    }

    private Transform GetItemPoolTranform()
    {
        char poolLetter = _ItemsForSaleFsm.ActiveStateName[0];
        string poolName = "Items " + poolLetter;
        Transform itemPoolTransform = _ItemsForSaleGameObject.transform.Find(poolName);
        if (itemPoolTransform == null)
        {
            Logging.LogError($"Error, could not find object corresponding to the item pool : '{poolName}'", COMMISSARY_LOG_TAG);
        }
        return itemPoolTransform;
    }

    private void SetupItemsForSale()
    {
        FsmState itemsForSaleState = _ItemsForSaleFsm.Fsm.ActiveState;
        SetFsmString[] actions = itemsForSaleState.GetActionsOfType<SetFsmString>();
        
        for (int actionNum = 0; actionNum < 8; actionNum += 2)
        {
            string itemName = actions[actionNum].setValue.Value;
            if (!FSMPatches._commItemPriceDict.ContainsKey(itemName))
            {
                continue;   
            }
            
            actions[actionNum+1].setValue.Value = FSMPatches._commItemPriceDict[itemName].ToString();

            if (itemName == "UPGRADE DISK")
            {
                if (!UpgradeDiskManager.GetUpgradeDisk(ITEM.UPGRADE_DISK_COMMISSARY).Found)
                {
                    actions[actionNum].setValue.Value = new ShopItem {Name = "Upgrade Disk - Commissary"}.GetScoutHint();
                }
            }
            else
            {
                GameUniqueItem item = GameItemManager.GetInstance().GetGameUniqueItem(itemName);
                SetupBuyingHook(item);
                if (!item.Found)
                {
                    actions[actionNum].setValue.Value = new ShopItem {Name = itemName}.GetScoutHint();
                }
            }
        }
        _ItemsForSaleFsm.SetState(itemsForSaleState.name);
    }
}