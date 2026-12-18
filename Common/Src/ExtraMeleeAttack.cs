using System;
using System.Collections.Generic;
using HarmonyLib;
using XRL.World;
using XRL.World.Parts;

namespace XRL.World.Parts
{
    [Serializable]
    public class Qud2077_CyberneticsExtraMeleeAttack : IPart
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
                || ID == UnimplantedEvent.ID;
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

        public override bool HandleEvent(GetWeaponMeleeAttacksEvent E)
        {
            if (E.Intrinsic && E.Actor == ParentObject.Implantee)
            {
                E.AddAttack(Chance, 0, 0, Primary: true, Source: typeof(Qud2077_CyberneticsExtraMeleeAttack), Type: "Qud2077_CyberneticsExtraMeleeAttack");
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