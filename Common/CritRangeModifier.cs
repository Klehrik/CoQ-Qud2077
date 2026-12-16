using System;
using System.Collections.Generic;
using XRL.World;
using XRL.World.Parts;
using XRL.World.Parts.Skill;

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
            E.Actor.AddSkill<Qud2077_CritRangeModifierSkill>().Value = Value;
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(UnimplantedEvent E)
        {
            E.Actor.RemoveSkill<Qud2077_CritRangeModifierSkill>();
            return base.HandleEvent(E);
        }

        public override bool AllowStaticRegistration()
        {
            return true;
        }
    }
}

namespace XRL.World.Parts.Skill
{
    [Serializable]
    public class Qud2077_CritRangeModifierSkill : BaseSkill
    {
        public int Value;

        public override bool WantEvent(int ID, int cascade)
        {
            return base.WantEvent(ID, cascade)
                || ID == PooledEvent<GetCriticalThresholdEvent>.ID;
        }

        public override bool HandleEvent(GetCriticalThresholdEvent E)
        {
            if (E.Attacker == ParentObject)
            {
                E.Threshold -= Value;
            }
            return base.HandleEvent(E);
        }
    }
}