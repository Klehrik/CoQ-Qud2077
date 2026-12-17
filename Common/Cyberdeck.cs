using System;
using System.Collections.Generic;
using HarmonyLib;
using XRL.World;
using XRL.World.Parts;
//using XRL.World.Anatomy;
//using Qud.API;

namespace XRL.World.Parts
{
    [Serializable]
    public class Qud2077_CyberneticsCyberdeck : IPart
    {
        private const int baseRange = 8;

        public override bool SameAs(IPart p)
        {
            return base.SameAs(p);
        }

        public override bool WantEvent(int ID, int cascade)
        {
            return base.WantEvent(ID, cascade)
                || ID == ImplantedEvent.ID
                || ID == UnimplantedEvent.ID;
        }

        public override bool HandleEvent(ImplantedEvent E)
        {
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(UnimplantedEvent E)
        {
            return base.HandleEvent(E);
        }
    }
}

namespace Klehrik_Qud2077
{
    [HarmonyPatch(typeof(PowerSwitch))]
    public class PowerSwitchPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch(nameof(PowerSwitch.HandleEvent), new[] { typeof(GetInventoryActionsAlwaysEvent) })]
        public static void HandleEvent_GetInventoryActionsAlwaysEvent(PowerSwitch __instance, GetInventoryActionsAlwaysEvent E)
        {
            XRL.Messages.MessageQueue.AddPlayerMessage("PowerSwitch.HandleEvent postfix");
            XRL.Messages.MessageQueue.AddPlayerMessage($"E.Actor:{E.Actor} E.Object:{E.Object} Distance:{E.Actor.DistanceTo(E.Object)}");

            // TODO check E.Actor flag for implant (and check distance here too)

            if (__instance.Flippable
                && (__instance.FlippableWithoutUnderstanding || __instance.ParentObject.Understood())
                && __instance.IsReady(UseCharge: false, IgnoreCharge: false, IgnoreLiquid: false, IgnoreBootSequence: false, IgnoreBreakage: false, IgnoreRust: false, IgnoreEMP: false, IgnoreRealityStabilization: false, IgnoreSubject: false, IgnoreLocallyDefinedFailure: false, 1, null, UseChargeIfUnpowered: false, 0L))
            {
                if (__instance.Active)
                {
                    InventoryAction action = E.AddXMLAction("PowerSwitchOff");
                    action.Default = __instance.DeactivateActionPriority;
                    action.WorksTelekinetically = __instance.FlippableKinetically;
                    action.WorksAtDistance = true;
                }
                else
                {
                    InventoryAction action = E.AddXMLAction("PowerSwitchOn");
                    action.Default = __instance.DeactivateActionPriority;
                    action.WorksTelekinetically = __instance.FlippableKinetically;
                    action.WorksAtDistance = true;
                }
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch(nameof(PowerSwitch.TryPowerSwitchOff))]
        public static void TryPowerSwitchOff_Prefix(PowerSwitch __instance, GameObject Actor)
        {
            
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(PowerSwitch.TryPowerSwitchOff))]
        public static void TryPowerSwitchOff_Postfix(PowerSwitch __instance, GameObject Actor)
        {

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