using System;
using System.Collections.Generic;
using XRL.World;
using XRL.World.Parts;
using XRL.World.Capabilities;
using XRL.Templates;

namespace XRL.World.Parts
{
    [Serializable]
    public class Qud2077_CyberneticsCyberdeck : IPart
    {
        public const string RangePropertyKey = "Qud2077_CyberdeckRange";
        public Guid ActivatedAbilityID = Guid.Empty;
        public string commandId = "";

        public int Range = 12;
        public string Damage = "4d4";
        public string Pulse = "4d2";

        public float RangeComputeScaling;
        public float DamageComputeScaling;
        public float PulseComputeScaling;

        public Qud2077_CyberneticsCyberdeck()
        {
            RangeComputeScaling  = 100.01f / 20 / Range;  // +1 every 20 compute
            DamageComputeScaling = 100.01f / 15;          // +1 every 15 compute
            PulseComputeScaling  = 100.01f / 20;          // +1 every 20 compute
        }

        public override bool SameAs(IPart p)
        {
            return base.SameAs(p);
        }

        public override bool WantEvent(int ID, int cascade)
        {
            return base.WantEvent(ID, cascade)
                || ID == ImplantedEvent.ID
                || ID == UnimplantedEvent.ID
                || ID == GetShortDescriptionEvent.ID
                || ID == EndTurnEvent.ID
                || ID == BeforeAbilityManagerOpenEvent.ID;
        }

        public override bool HandleEvent(ImplantedEvent E)
        {
            SetRangeProperty(E.Actor);
            ActivatedAbilityID = E.Actor.AddDynamicCommand(out commandId, "Qud2077_CommandShortCircuit", "Short Circuit", "Cybernetics");
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(UnimplantedEvent E)
        {
            E.Actor.RemoveIntProperty(RangePropertyKey);
            E.Actor.RemoveActivatedAbility(ref ActivatedAbilityID);
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(GetShortDescriptionEvent E)
        {
            ComputePower.CompoundComputePowerRulesLine(E.Postfix, ParentObject);
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(EndTurnEvent E)
        {
            var actor = ParentObject?.Implantee;
            if (actor != null)
            {
                SetRangeProperty(actor);
            }
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(BeforeAbilityManagerOpenEvent E)
        {
            DescribeMyActivatedAbility(ActivatedAbilityID, CollectStats, ParentObject?.Implantee);
            return base.HandleEvent(E);
        }

        public void SetRangeProperty(GameObject actor)
        {
            int compute = GetAvailableComputePowerEvent.GetFor(actor);
            int range = (int)(Range * (100f + compute * RangeComputeScaling) / 100f);
            actor.SetIntProperty(RangePropertyKey, range);
        }

        public void CollectStats(StatCollector stats)
        {
            ActivatedAbilityEntry ability = MyActivatedAbility(ActivatedAbilityID, ParentObject?.Implantee);
            int range = stats.CollectComputePowerAdjustUp(ability, "Range", Range, RangeComputeScaling);
            int damageBonus = stats.CollectComputePowerAdjustUp(ability, "Damage", 1, DamageComputeScaling) - 1;
            int pulseBonus = stats.CollectComputePowerAdjustUp(ability, "Pulse duration", 1, PulseComputeScaling) - 1;
            stats.Set("Range", range, range != Range, range - Range);
            stats.Set("Damage", Damage + (damageBonus != 0 ? $"+{damageBonus}" : ""), damageBonus != 0, damageBonus);
            stats.Set("Pulse", Pulse + (pulseBonus != 0 ? $"+{pulseBonus}" : ""), pulseBonus != 0, pulseBonus);
            stats.CollectCooldownTurns(ability, 40);
        }
    }
}