using System;
using System.Collections.Generic;
using XRL.World;
using XRL.World.Parts;

namespace XRL.World.Parts
{
    [Serializable]
    public class Qud2077_CyberneticsCyberdeck : IPart
    {
        public const string RangePropertyKey = "Qud2077_CyberdeckRange";
        private const int baseRange = 12;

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
            E.Actor.SetIntProperty(RangePropertyKey, baseRange);
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(UnimplantedEvent E)
        {
            E.Actor.RemoveIntProperty(RangePropertyKey);
            return base.HandleEvent(E);
        }
    }
}