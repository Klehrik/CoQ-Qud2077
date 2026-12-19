using System;
using System.Collections.Generic;
using HarmonyLib;
using XRL.World;
using XRL.World.Parts;

namespace XRL.World.Parts
{
    [Serializable]
    public class Qud2077_CyberneticsMantisBlade : IPart
    {
        public string BladeObject;
        public int ArmID = -1;

        public override bool SameAs(IPart p)
        {
            return base.SameAs(p);
        }

        public override bool WantEvent(int ID, int cascade)
        {
            return base.WantEvent(ID, cascade)
                || ID == ImplantedEvent.ID
                || ID == UnimplantedEvent.ID
                || ID == RegenerateDefaultEquipmentEvent.ID;
        }

        public override bool HandleEvent(ImplantedEvent E)
        {
            ArmID = E.Part.ID;
            ApplyBlade(E.Actor);
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(UnimplantedEvent E)
        {
            ArmID = -1;
            E.Part?.ParentBody?.UpdateBodyParts();
            return base.HandleEvent(E);
        }

        public override bool HandleEvent(RegenerateDefaultEquipmentEvent E)
        {
            ApplyBlade(E.Object);
            return base.HandleEvent(E);
        }

        public override bool AllowStaticRegistration()
        {
            return true;
        }

        public void ApplyBlade(GameObject actor)
        {
            var part = actor.GetBodyPartByID(ArmID);
            if (part == null)
            {
                return;
            }
            var obj = GameObject.Create(BladeObject);
            part.DefaultBehavior = obj;
            part.DefaultBehavior.SetStringProperty("TemporaryDefaultBehavior", "Qud2077_CyberneticsMantisBlade");
        }
    }
}