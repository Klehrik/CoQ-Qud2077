using System;
using System.Collections.Generic;
using XRL.World;
using XRL.World.Parts;

namespace XRL.World.Parts
{
    [Serializable]
    public class Qud2077_CyberneticsCritRangeModifier : IPart
    {
        public int Value;

        public override bool SameAs(IPart p)
        {
            if ((p as Qud2077_CyberneticsCritRangeModifier).Value != Value)
            {
                return false;
            }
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
            E.Actor.RegisterEvent(this, GetCriticalThresholdEvent.ID);
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(UnimplantedEvent E)
        {
            E.Actor.UnregisterEvent(this, GetCriticalThresholdEvent.ID);
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(GetCriticalThresholdEvent E)
        {
            if (E.Attacker == ParentObject.Implantee)
            {
                E.Threshold -= Value;
            }
            return base.HandleEvent(E);
        }

        public override void Register(GameObject Object, IEventRegistrar Registrar)
        {
            var actor = ParentObject?.Implantee;
            if (actor != null)
            {
                actor.RegisterEvent(this, GetCriticalThresholdEvent.ID);
            }
        }

        public override bool AllowStaticRegistration()
        {
            return true;
        }
    }
}