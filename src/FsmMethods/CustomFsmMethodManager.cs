using BluePrinceArchipelago.FsmMethods.CustomMethods;
using BluePrinceArchipelago.Utils;
using BluePrinceArchipelago.Items;
#if Bep
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
#endif
#if ML
using Il2Cpp;
using HutongGames = Il2CppHutongGames;
using Il2CppHutongGames.PlayMaker;
using Il2CppHutongGames.PlayMaker.Actions;
#endif
using Il2CppInterop.Runtime;
using System.Collections.Generic;
using BluePrinceArchipelago.Rooms;
using System;


namespace BluePrinceArchipelago.FsmMethods
{
    public static class CustomFsmMethodManager
    {

        public static Dictionary<string, RegisteredCustomFsmMethod> RegisteredCustomFsmMethods = new Dictionary<string, RegisteredCustomFsmMethod>() {
            { "AppleOrchardUnlock", new AppleOrchardUnlock() },
            { "BlackbridgeGrottoUnlock", new BlackBridgeGrottoUnlock() },
            { "WestGatePathUnlock", new WestGatePathUnlock() },
            { "GemstoneCavernsUnlock", new GemstoneCavernsUnlock() },
            { "SatelliteRaised", new SatelliteRaised() },
            { "OuterDraftReroll", new OuterDraftReroll() },
            { "ItemTraded", new ItemTraded()},
            { "SundialScorched", new SundialScorched()},
            { "GarageOpened", new GarageOpened() },
            { "ShowroomMenuOpened", new ShowroomMenuOpened() },
            { "BeforeDraftStart", new BeforeDraftStart()},
            { "EntranceHallVaseBrokenEast", new EntranceHallVaseBroken("East")},
            { "EntranceHallVaseBrokenWest", new EntranceHallVaseBroken("West")},
            { "OuterEntranceHallVaseBrokenEast", new EntranceHallVaseBroken("East", true)},
            { "OuterEntranceHallVaseBrokenWest", new EntranceHallVaseBroken("West", true)},
            { "ZeroStepEnding", new ZeroStepEnding()},
            { "AllowanceEnvelopePickedUp", new AllowanceEnvelopePickedUp()},
            { "MainMenuLoaded", new MainMenuLoaded()},
            { "AddTrackerUI", new AddTrackerUI()},
        };


        /// <summary>
        ///     Runs the on Register for all methods the Manager is tracking
        /// </summary>
        public static void RegisterMethods() {
            foreach (RegisteredCustomFsmMethod Method in RegisteredCustomFsmMethods.Values) {
                Method.OnRegister();
            }
        }


        /// <summary>
        ///     Adds a hook to be used by rooms for tracking that the Item Code is complete.
        /// </summary>
        /// <param name="room">The ModRoom to associate the hook with.</param>
        /// <returns>The RegisteredCustomFsmMethod for the room</returns>
        public static RegisteredCustomFsmMethod AddItemCodeComplete(ModRoom room) {
            RegisteredCustomFsmMethod Method = new ItemCodeComplete(room);
            string MethodName = room.Name.ToTitleCase() + "ItemCodeComplete";
            RegisteredCustomFsmMethods[MethodName] = Method;
            Logging.Log($"Registered New Method: {MethodName}", "CustomFsmMethods");
            Method.OnRegister();
            return Method;
        }


        /// <summary>
        ///     Adds an FSM event related to a Unique Item pickup.
        /// </summary>
        /// <param name="item">The Unique Item that is picked up.</param>
        /// <returns></returns>
        public static RegisteredCustomFsmMethod AddItemPickedUpMethod(GameUniqueItem item)
        {
            string pickedUpName = GetItemPickedUpMethodName(item.Name);
            RegisteredCustomFsmMethod Method = new ItemPickedUp(item.Name);
            RegisteredCustomFsmMethods[pickedUpName] = Method;
            Logging.Log($"Registered New Method: {pickedUpName}", "CustomFsmMethods");
            Method.OnRegister();
            return Method;
        }
        public static string GetItemPickedUpMethodName(string itemName) {
            return itemName.ToTitleCase().Replace(" ", "") + "ItemPickedUp";
        }

        /// <summary>
        ///     Adds an Custom Fsm Method related to a Unique Item pickup.
        /// </summary>
        /// <param name="item">The Unique Item that is picked up.</param>
        /// <returns></returns>
        public static RegisteredCustomFsmMethod AddItemBoughtMethod(GameUniqueItem item)
        {
            string boughtName = GetItemBoughtMethodName(item.Name);
            RegisteredCustomFsmMethod Method = new ItemBought(item.Name);
            RegisteredCustomFsmMethods[boughtName] = Method;
            Logging.Log($"Registered New Method: {boughtName}", "CustomFsmMethods");
            Method.OnRegister();
            return Method;
        }
        public static string GetItemBoughtMethodName(string itemName)
        {
            return itemName.ToTitleCase().Replace(" ", "") + "ItemBought";
        }

        /// <summary>
        ///     Adds an FSM event related to a Unique Item being dug up.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static RegisteredCustomFsmMethod AddItemDugUpMethod(GameUniqueItem item)
        {
            string dugUpName = GetItemDugUpMethodName(item.Name);
            RegisteredCustomFsmMethod Method = new ItemDugUp(item.Name);
            RegisteredCustomFsmMethods[dugUpName] = Method;
            Logging.Log($"Registered New Method: {dugUpName}", "CustomFsmMethods");
            Method.OnRegister();
            return Method;
        }
        public static string GetItemDugUpMethodName(string itemName)
        {
            return itemName.ToTitleCase().Replace(" ", "") + "ItemDugUp";
        }

        /// <summary>
        ///     Adds an FSM event whenever attempting to craft a workshop item.
        /// </summary>
        /// <param name="item">Workshop item.</param>
        /// <param name="currentInstance">Instance number of the workshop room.</param>
        /// <returns></returns>
        public static RegisteredCustomFsmMethod AddItemOnCraftMethod(GameUniqueItem item, int currentInstance)
        {
            string CraftedMethodName = GetItemOnCraftMethodName(item.Name, currentInstance);
            RegisteredCustomFsmMethod Method = new LockContraption(item.Name, currentInstance);
            RegisteredCustomFsmMethods[CraftedMethodName] = Method;
            Logging.Log($"Registered New Method: {CraftedMethodName}", "CustomFsmMethods");
            Method.OnRegister();
            return Method;
        }
        public static string GetItemOnCraftMethodName(string itemName, int currentInstance)
        {
            return itemName.ToTitleCase().Replace(" ", "") + "ItemCraft" + currentInstance.ToString();
        }

        public static RegisteredCustomFsmMethod RegisterCustomFsmMethod(string methodname, RegisteredCustomFsmMethod method)
        {
            RegisteredCustomFsmMethods[methodname] = method;
            Logging.Log($"Registered New Method: {methodname}", "CustomFsmMethods");
            method.OnRegister();
            return method;
        }

        public static CallMethod DeferInvocation(Action onCallMethod)
        {
            RegisteredCustomFsmMethod customMethodDeferedInvocation = new DeferInvocation(onCallMethod);
            string methodName = GetDeferedInvocationMethodName(onCallMethod);
            RegisterCustomFsmMethod(methodName, customMethodDeferedInvocation);
            return GetCallMethod(methodName);
        }

        public static string GetDeferedInvocationMethodName(Action onCallMethod)
        {
            return "DeferInvocation" + onCallMethod.GetHashCode().ToString();
        }

        public static CallMethod GetCallMethod(string methodname)
        {
            if (RegisteredCustomFsmMethods.ContainsKey(methodname))
            {
                FsmVar method = new FsmVar(Il2CppType.Of<string>());
                method.Init(new FsmString("methodname") { value = methodname });
                FsmObject modInstance = new FsmObject() { value = CustomFsmMethods.Instance };
                return new CallMethod() { behaviour = modInstance, methodName = "RunCustomMethod", parameters = new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<FsmVar>([method]), everyFrame = false };
            }
            Logging.LogError($"Failed to find {methodname}", "CustomFsmMethods");
            return null;
        }
    }
}
