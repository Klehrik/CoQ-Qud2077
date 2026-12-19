using System;
using System.Collections.Generic;
using HarmonyLib;
using XRL.World;
using XRL.World.Parts;
using XRL.World.Capabilities;

namespace XRL.World.Parts
{
    [Serializable]
    public class Qud2077_CyberneticsMicrorotors : IPart
    {
        public int Chance;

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
            E.Actor.RegisterEvent(this, GetWeaponMeleeAttacksEvent.ID);
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(UnimplantedEvent E)
        {
            E.Actor.UnregisterEvent(this, GetWeaponMeleeAttacksEvent.ID);
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(GetShortDescriptionEvent E)
        {
            E.Postfix.AppendRules("Compute power on the local lattice increases this item's effectiveness.");
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(GetWeaponMeleeAttacksEvent E)
        {
            if (E.Intrinsic && E.Actor == ParentObject.Implantee)
            {
                var compute = GetAvailableComputePowerEvent.GetFor(E.Actor);
                var chance = (int)(Chance * (100f + compute) / 100f);
                E.AddAttack(chance, 0, 0, Primary: true, Source: typeof(Qud2077_CyberneticsMicrorotors), Type: "Qud2077_CyberneticsMicrorotors");
            }
            return base.HandleEvent(E);
        }

        public override void Register(GameObject Object, IEventRegistrar Registrar)
        {
            var actor = ParentObject?.Implantee;
            if (actor != null)
            {
                actor.RegisterEvent(this, GetWeaponMeleeAttacksEvent.ID);
            }
        }

        public override bool AllowStaticRegistration()
        {
            return true;
        }
    }
}