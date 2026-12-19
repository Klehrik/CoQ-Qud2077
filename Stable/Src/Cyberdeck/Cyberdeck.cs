using System;
using System.Collections.Generic;
using XRL.World;
using XRL.World.Parts;
using XRL.World.Parts.Mutation;
using XRL.World.Capabilities;
using XRL.World.Effects;
using XRL;
using XRL.UI;
using XRL.Rules;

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
        public string Daze = "2d2";
        public string Pulse = "4d2";
        public int Cooldown = 40;

        public float RangeComputeScaling;
        public float DamageComputeScaling;
        public float DazeComputeScaling;
        public float PulseComputeScaling;

        public Qud2077_CyberneticsCyberdeck()
        {
            RangeComputeScaling = 100.01f / 20 / Range;  // +1 per 20 compute
            DamageComputeScaling = 100.01f / 20;          // +1 per 20 compute
            DazeComputeScaling = 100.01f / 30;          // +1 per 30 compute
            PulseComputeScaling = 100.01f / 20;          // +1 per 20 compute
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
                || ID == BeforeAbilityManagerOpenEvent.ID
                || ID == CommandEvent.ID;
        }

        public override bool HandleEvent(ImplantedEvent E)
        {
            SetRangeProperty(E.Actor);
            ActivatedAbilityID = E.Actor.AddDynamicCommand(out commandId, "Qud2077_CommandShortCircuit", "Short Circuit", "Cybernetics", IsAttack: true);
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
            E.Postfix.AppendRules("Compute power on the local lattice increases this item's effectiveness.");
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

        public override bool HandleEvent(CommandEvent E)
        {
            if (E.Actor == ParentObject?.Implantee)
            {
                if (E.Command == commandId)
                {
                    if (!ShortCircuit(E.Actor))
                    {
                        return false;
                    }
                }
            }
            return base.HandleEvent(E);
        }

        public void SetRangeProperty(GameObject actor)
        {
            var compute = GetAvailableComputePowerEvent.GetFor(actor);
            int range = (int)(Range * (100f + compute * RangeComputeScaling) / 100f);
            actor.SetIntProperty(RangePropertyKey, range);
        }

        public void CollectStats(Templates.StatCollector stats)
        {
            ActivatedAbilityEntry ability = MyActivatedAbility(ActivatedAbilityID, ParentObject?.Implantee);
            var range = stats.CollectComputePowerAdjustUp(ability, "Range", Range, RangeComputeScaling);
            var damageBonus = stats.CollectComputePowerAdjustUp(ability, "Damage", 1, DamageComputeScaling) - 1;
            var dazeBonus = stats.CollectComputePowerAdjustUp(ability, "Daze duration", 1, DazeComputeScaling) - 1;
            var pulseBonus = stats.CollectComputePowerAdjustUp(ability, "Pulse duration", 1, PulseComputeScaling) - 1;
            stats.Set("Range", range, range != Range, range - Range);
            stats.Set("Damage", Damage + (damageBonus != 0 ? $"+{damageBonus}" : ""), damageBonus != 0, damageBonus);
            stats.Set("Daze", Daze + (dazeBonus != 0 ? $"+{dazeBonus}" : ""), dazeBonus != 0, dazeBonus);
            stats.Set("Pulse", Pulse + (pulseBonus != 0 ? $"+{pulseBonus}" : ""), pulseBonus != 0, pulseBonus);
            stats.CollectCooldownTurns(ability, Cooldown);
        }

        public bool ShortCircuit(GameObject actor)
        {
            // Referenced from `SunderMind` and `CyberneticsHighFidelityMatterRecompositer`
            var cell = new Teleportation
            {
                ParentObject = actor,
                Level = 10
            }.PickDestinationCell(80, IgnoreLOS: true, RequireCombat: true, Label: "Short Circuit", Snap: true);
            if (cell == null)
            {
                return false;
            }

            // Get valid target from objects in cell
            var gameObject = cell.GetCombatTarget(ParentObject, IgnoreFlight: true, IgnoreAttackable: false, IgnorePhase: false, 5);
            if (gameObject == null
                || gameObject.Brain == null)
            {
                gameObject = cell.GetFirstObjectWithPart("Brain");
            }

            // Check if final target is valid (robot or implanted creature)
            if (gameObject == null
                || (gameObject.GetTag("Robot") != "true" && gameObject.GetInstalledCybernetics().Count <= 0))
            {
                if (actor.IsPlayer())
                {
                    Popup.ShowFail("There's no shortable target there.");
                }
                return false;
            }

            // Confirm prompt for player
            if (gameObject == actor
                && gameObject.IsPlayer()
                && Popup.ShowYesNo("Are you sure you want to short yourself?") == DialogResult.No)
            {
                return false;
            }

            var compute = GetAvailableComputePowerEvent.GetFor(actor);
            int damage = Stat.Roll(Damage) + (int)((100f + compute * DamageComputeScaling) / 100f) - 1;
            int daze = Stat.Roll(Daze) + (int)((100f + compute * DazeComputeScaling) / 100f) - 1;
            int pulse = Stat.Roll(Pulse) + (int)((100f + compute * PulseComputeScaling) / 100f) - 1;

            gameObject.TakeDamage(ref damage, Attributes: "Electric", Attacker: actor, Message: null);

            if (gameObject.IsPlayer())
            {
                if (actor.IsPlayer())
                {
                    EmitMessage($"{{{{G|You short-circuit yourself for {damage} electric damage!}}}}");
                }
                else
                {
                    EmitMessage($"{{{{G|{actor.T()} short-circuits you for {damage} electric damage!}}}}");
                }
            }
            else
            {
                if (actor.IsPlayer())
                {
                    EmitMessage($"{{{{G|You short-circuit {gameObject.t()} for {damage} electric damage!}}}}");
                }
                else
                {
                    EmitMessage($"{{{{G|{actor.T()} short-circuits {gameObject.t()} for {damage} electric damage!}}}}");
                }
            }

            gameObject.ApplyEffect(new Dazed(daze));
            gameObject.ApplyEffect(new ElectromagneticPulsed(pulse));

            gameObject.ParticleBlip("&W*");
            gameObject.Sparksplatter();

            actor.CooldownActivatedAbility(ActivatedAbilityID, Cooldown);
            ParentObject.ModIntProperty("ActivatedAbilityCommandsProcessed", 1);
            return true;
        }
    }
}