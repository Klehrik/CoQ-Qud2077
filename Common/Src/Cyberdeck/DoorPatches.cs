using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using XRL.World;
using XRL.World.Parts;

namespace Qud2077.Cyberdeck
{
    [HarmonyPatch(typeof(Door))]
    public class DoorPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch(nameof(Door.HandleEvent), new[] { typeof(GetInventoryActionsEvent) })]
        public static void HandleEvent_GetInventoryActionsEvent(Door __instance, GetInventoryActionsEvent E)
        {
            // Check if door has a lock
            if (__instance.Locked == false && __instance.WasLocked == false)
            {
                return;
            }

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
                foreach (var key in new[] { "Close", "Open" })
                {
                    if (E.Actions.ContainsKey(key))
                    {
                        E.Actions[key].WorksAtDistance = true;
                    }
                }
            }
        }
    }

    // Transpiler patch to remove the random `DistanceTo > 1`
    // check in `AttemptOpen` (why does this even exist?)
    [HarmonyPatch]
    public class DoorTranspilerPatch
    {
        private static MethodInfo targetCall = typeof(GameObject).GetMethod(nameof(GameObject.DistanceTo), new[] { typeof(GameObject) });
        
        public static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(Door), nameof(Door.AttemptOpen));
        }

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            CodeMatcher codeMatcher = new CodeMatcher(instructions)
                .MatchStartForward(new CodeMatch(OpCodes.Callvirt, targetCall))
                .ThrowIfInvalid("Could not find call to DistanceTo")

                // Remove the call and args and replace with `0`
                .Advance(-4)
                .RemoveInstructions(5)
                .Insert(new CodeInstruction(OpCodes.Ldc_I4_0, null));

            return codeMatcher.Instructions();
        }
    }
}