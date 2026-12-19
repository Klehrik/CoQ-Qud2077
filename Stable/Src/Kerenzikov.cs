using System;
using System.Collections.Generic;
using HarmonyLib;
using XRL.World;
using XRL.World.Parts;
using XRL.World.Effects;
using XRL.World.Capabilities;
using XRL.Rules;

namespace XRL.World.Parts
{
    [Serializable]
    public class Qud2077_CyberneticsKerenzikov : IPart
    {
        public int CritBonus;
        public float CritBonusComputeScaling = 100.01f / 2;  // +1% per 2 compute

        internal bool EnableCritEvent = false;

        public override bool SameAs(IPart p)
        {
            return base.SameAs(p);
        }

        public override bool WantEvent(int ID, int cascade)
        {
            return base.WantEvent(ID, cascade)
                || ID == ImplantedEvent.ID
                || ID == UnimplantedEvent.ID
                || ID == GetShortDescriptionEvent.ID;
        }

        public override bool HandleEvent(ImplantedEvent E)
        {
            E.Actor.RegisterEvent(this, GetCriticalThresholdEvent.ID);
            E.Actor.RegisterPartEvent(this, "Juked");
            E.Actor.RegisterPartEvent(this, "FiringMissile");
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(UnimplantedEvent E)
        {
            E.Actor.UnregisterEvent(this, GetCriticalThresholdEvent.ID);
            E.Actor.UnregisterPartEvent(this, "Juked");
            E.Actor.UnregisterPartEvent(this, "FiringMissile");
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(GetShortDescriptionEvent E)
        {
            E.Postfix.AppendRules("Compute power on the local lattice increases this item's effectiveness.");
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(GetCriticalThresholdEvent E)
        {
            if (EnableCritEvent)
            {
                if (E.Attacker == ParentObject.Implantee)
                {
                    var modifier = GetCritRangeModifier(E.Attacker);
                    E.Threshold -= modifier;
                }
            }
            return base.HandleEvent(E);
        }

        public override bool FireEvent(Event E)
        {
            var actor = ParentObject?.Implantee;
            if (actor != null)
            {
                switch (E.ID)
                {
                    case "Juked":
                        actor.ApplyEffect(new Qud2077_Kerenzikov(GetCritBonus(actor)));
                        break;

                    case "FiringMissile":
                        if (actor.HasEffect<Qud2077_Kerenzikov>())
                        {
                            actor.RemoveEffect<Qud2077_Kerenzikov>();
                            EnableCritEvent = true;
                        }
                        break;
                }
            }
            return base.FireEvent(E);
        }

        public override void Register(GameObject Object, IEventRegistrar Registrar)
        {
            var actor = ParentObject?.Implantee;
            if (actor != null)
            {
                actor.RegisterEvent(this, GetCriticalThresholdEvent.ID);
                actor.RegisterPartEvent(this, "Juked");
                actor.RegisterPartEvent(this, "FiringMissile");
            }
        }

        public override bool AllowStaticRegistration()
        {
            return true;
        }

        public int GetCritBonus(GameObject actor)
        {
            var compute = GetAvailableComputePowerEvent.GetFor(actor);
            return CritBonus + (int)((100f + compute * CritBonusComputeScaling) / 100f) - 1;
        }

        public int GetCritRangeModifier(GameObject actor)
        {
            var bonus = GetCritBonus(actor);
            var remainder = bonus % 5;
            return (bonus / 5) + (Stat.Roll(0, 4) < remainder ? 1 : 0);
        }
    }
}

namespace XRL.World.Effects
{
    public class Qud2077_Kerenzikov : Effect, ITierInitialized
    {
        public int CritBonus;

        public Qud2077_Kerenzikov()
        {
            DisplayName = "{{C|kerenzikov}}";
            Duration = 1;
        }

        public Qud2077_Kerenzikov(int CritBonus) : this()
        {
            this.CritBonus = CritBonus;
        }

        public override string GetDetails()
        {
            return $"The next missile weapon you fire has no action cost and is {CritBonus}% more likely to score a critical hit (applies to all missile weapons fired with Akimbo).";
        }

        public override bool UseStandardDurationCountdown()
        {
            return true;
        }
    }
}

namespace Qud2077.Kerenzikov
{
    [HarmonyPatch(typeof(Combat))]
    public class CombatPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch(nameof(Combat.FireMissileWeapon))]
        public static void FireMissileWeapon_Prefix(GameObject Attacker, ref float? EnergyMultiplier)
        {
            if (Attacker.HasEffect<Qud2077_Kerenzikov>())
            {
                EnergyMultiplier = 0f;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(Combat.FireMissileWeapon))]
        public static void FireMissileWeapon_Postfix(GameObject Attacker)
        {
            var implants = Attacker.GetInstalledCybernetics();
            if (implants.Count <= 0)
            {
                return;
            }
            var gameObject = implants.Find(i => i.HasPart<Qud2077_CyberneticsKerenzikov>());
            if (gameObject != null)
            {
                var p = gameObject.GetPart<Qud2077_CyberneticsKerenzikov>();
                p.EnableCritEvent = false;
            }
        }
    }
}