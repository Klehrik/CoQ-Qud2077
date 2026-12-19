using System;
using System.Collections.Generic;
using HarmonyLib;
using XRL.World;
using XRL.World.Parts;

namespace Qud2077.Cyberdeck
{
    [HarmonyPatch(typeof(ForceProjector))]
    public class ForceProjectorPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch(nameof(ForceProjector.HandleEvent), new[] { typeof(GetInventoryActionsEvent) })]
        public static void HandleEvent_GetInventoryActionsEvent(Door __instance, GetInventoryActionsEvent E)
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
                foreach (var key in new[] { "ActivateForceProjector", "DeactivateForceProjector" })
                {
                    if (E.Actions.ContainsKey(key))
                    {
                        E.Actions[key].WorksAtDistance = true;
                    }
                }
            }
        }
    }
}