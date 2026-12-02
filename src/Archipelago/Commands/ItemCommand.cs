using BluePrinceArchipelago.Items;
using BluePrinceArchipelago.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
#if ML
using Il2Cpp;
#endif

namespace BluePrinceArchipelago.Archipelago.Commands
{
    /// <summary>
    ///     A command for manipulating items in the inventory.
    /// </summary>
    /// <param name="name">The name of the command.</param>
    public class ItemCommand(string name) : Command(name)
    {
        private string _Description = "Adds or Removes Items from the inventory.";
        public override string Description
        {
            get { return _Description; }
        }
        private string _Syntax = "Usage\n/Item Add <Item>\n/Item Remove <Item>\n/Item List <prespawn|estateitems|pickedup|coatcheck|useditems>";
        public override string Syntax
        {
            get { return _Syntax; }
        }
        public override void Run(List<string> Args)
        {
            if (!ModInstance.IsInRun)
            {
                ArchipelagoConsole.LogMessage("You are not currently in a run, you can only run this command during a run.");
                return;
            }
            if (Args.Count > 1)
            {
                string subcommand = Args[0];
                if (subcommand.ToLower() == "list")
                {
                    ArchipelagoConsole.LogMessage($"Item List\n{GameItemManager.ListItems(Args[1])}");
                    return;
                }
                else if (subcommand.ToLower() == "add")
                {
                    string itemName = Args[1];
                    for (int i = 2; i < Args.Count; i++)
                    {
                        itemName += " " + Args[i];
                    }
                    ArchipelagoConsole.LogMessage($"Attemping to add item {itemName}");
                    if (itemName.ToUpper().StartsWith("UPGRADE DISK"))
                    {
                        try
                        {
                            UpgradeDisk item = UpgradeDiskManager.GetUpgradeDisk(itemName.ToUpper());
                            item.AddToWorld();
                        }
                        catch (Exception e)
                        {
                            Logging.LogError($"Error receiving upgrade disk: {itemName}.\n{e}");
                        }
                        return;
                    }
                    if (itemName.ToUpper() == "PRISM KEY")
                    {
                        itemName = ITEM.PRISM_KEY;
                    }
                    try
                    {
                        GameUniqueItem item = GameItemManager.GetInstance().GetGameUniqueItem(itemName.ToUpper());
                        item.AddToWorld();
                    }
                    catch (Exception e)
                    {
                        Logging.LogError($"Error receiving {itemName}.\n{e}");
                    }
                    return;
                }
                else if (subcommand.ToLower() == "remove")
                {
                    string itemName = Args[1];
                    for (int i = 2; i < Args.Count; i++)
                    {
                        itemName += " " + Args[i];
                    }
                    ArchipelagoConsole.LogMessage($"Attemping to remove item {itemName}");
                    GameObject item = GameItemManager.GetPickedUpItem(itemName);
                    if (item == null)
                    {
                        ArchipelagoConsole.LogMessage($"Error Running Command {Name} {subcommand}: {itemName} is not a valid Item Name or is not in your Inventory");
                        return;
                    }
                    GameObject InventoryGO = GameObject.Find("UI OVERLAY CAM/MENU/Blue Print /Inventory");
                    PlayMakerArrayListProxy InventoryIcons = InventoryGO.GetArrayListProxy("Inventory Icons");
                    GameObject icon = GameItemManager.GetIconGameObject(item.name);

                    if (icon != null && InventoryIcons != null)
                    {
                        if (GameItemManager.PickedUp.Contains(item.name))
                        {
                            GameItemManager.PickedUp.Remove(item, "GameObject");
                        }
                        InventoryIcons.Remove(icon, "GameObject");

                        if (itemName == ITEM.RUNNING_SHOES)
                        {
                            ModInstance.RunningEngine.SendEvent("Update");
                        }
                        return;
                    }
                    ArchipelagoConsole.LogMessage($"Error Running Command {Name} {subcommand}: {itemName} can't be removed from inventory.");
                    return;
                }
                ArchipelagoConsole.LogMessage($"Error Running Command {Name}: invalid subcommand {subcommand}");
                return;
            }
            else
                ArchipelagoConsole.LogMessage($"Error Running Command {Name}: no parameters provided.");
        }
    }
}
