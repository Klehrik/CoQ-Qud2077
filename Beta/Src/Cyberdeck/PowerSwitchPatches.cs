using System;
using System.Collections.Generic;
using HarmonyLib;
using XRL.World;
using XRL.World.Parts;
//using XRL.World.Anatomy;
//using Qud.API;

namespace Qud2077.Cyberdeck
{
    [HarmonyPatch(typeof(PowerSwitch))]
    public class PowerSwitchPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch(nameof(PowerSwitch.HandleEvent), new[] { typeof(GetInventoryActionsAlwaysEvent) })]
        public static void HandleEvent_GetInventoryActionsAlwaysEvent(PowerSwitch __instance, GetInventoryActionsAlwaysEvent E)
        {
            // Check if object is adjacent or out of range
            var range = E.Actor.GetIntProperty(Qud2077_CyberneticsCyberdeck.RangePropertyKey);
            if (range <= 0)
            {
                return;
            }
            var dist = E.Actor.DistanceTo(E.Object);
            if (dist <= 1 || dist > range)
            {
                return;
            }

            // Enable `WorksAtDistance` for all actions
            if (E.Actions != null)
            {
                foreach (var key in new[] { "PowerSwitchOff", "PowerSwitchOn" })
                {
                    if (E.Actions.ContainsKey(key))
                    {
                        E.Actions[key].WorksAtDistance = true;
                    }
                }
            }
        }

        private static bool modifiedWords = false;
        private static string OGVerb = "";
        private static string OGPreposition = "";
        private const string NewVerb = "send";
        private const string NewPreposition = "a signal to";

        [HarmonyPrefix]
        [HarmonyPatch(nameof(PowerSwitch.TryPowerSwitchOff))]
        public static void TryPowerSwitchOff_Prefix(PowerSwitch __instance, GameObject Actor)
        {
            if (!Actor.HasIntProperty(Qud2077_CyberneticsCyberdeck.RangePropertyKey))
            {
                return;
            }
            if (Actor.DistanceTo(__instance.ParentObject) > 1)
            {
                modifiedWords = true;
                OGVerb = __instance.DeactivateVerb;
                OGPreposition = __instance.DeactivatePreposition;
                __instance.DeactivateVerb = NewVerb;
                __instance.DeactivatePreposition = NewPreposition;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(PowerSwitch.TryPowerSwitchOff))]
        public static void TryPowerSwitchOff_Postfix(PowerSwitch __instance, GameObject Actor)
        {
            if (modifiedWords)
            {
                modifiedWords = false;
                __instance.DeactivateVerb = OGVerb;
                __instance.DeactivatePreposition = OGPreposition;
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch(nameof(PowerSwitch.TryPowerSwitchOn))]
        public static void TryPowerSwitchOn_Prefix(PowerSwitch __instance, GameObject Actor)
        {
            if (!Actor.HasIntProperty(Qud2077_CyberneticsCyberdeck.RangePropertyKey))
            {
                return;
            }
            if (Actor.DistanceTo(__instance.ParentObject) > 1)
            {
                modifiedWords = true;
                OGVerb = __instance.ActivateVerb;
                OGPreposition = __instance.ActivatePreposition;
                __instance.ActivateVerb = NewVerb;
                __instance.ActivatePreposition = NewPreposition;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(PowerSwitch.TryPowerSwitchOn))]
        public static void TryPowerSwitchOn_Postfix(PowerSwitch __instance, GameObject Actor)
        {
            if (modifiedWords)
            {
                modifiedWords = false;
                __instance.ActivateVerb = OGVerb;
                __instance.ActivatePreposition = OGPreposition;
            }
        }
    }

    //[HarmonyPatch(typeof(EquipmentAPI))]
    //public class EquipmentAPIPatch
    //{
    //    [HarmonyPatch(nameof(EquipmentAPI.TwiddleObject),
    //        new[] { typeof(GameObject), typeof(GameObject), typeof(bool), typeof(InventoryAction), typeof(bool), typeof(bool), typeof(bool), typeof(BodyPart) },
    //        new[] { ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Ref, ArgumentType.Out, ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Normal, ArgumentType.Normal }
    //    )]
    //    public static void Prefix(ref GameObject Owner, ref GameObject GO, ref bool Distant, ref bool TelekineticOnly)
    //    {
    //        // NOTES
    //        // `GetInventoryActionsAlwaysEvent.Send` always collects all `InventoryActions` regardless of distance
    //        // Whether an action is valid is processed in here afterwards
    //        XRL.Messages.MessageQueue.AddPlayerMessage("EquipmentAPI.TwiddleObject prefix");
    //        XRL.Messages.MessageQueue.AddPlayerMessage($"Owner:{Owner} GO:{GO} Distant:{Distant} TelekineticOnly:{TelekineticOnly}");
    //        Distant = false;
    //    }
    //}
}