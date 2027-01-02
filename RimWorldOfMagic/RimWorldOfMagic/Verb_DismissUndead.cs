using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using AbilityUser;
using Verse;
using UnityEngine;


namespace TorannMagic
{
    public class Verb_DismissUndead : Verb_UseAbility
    {
        bool validTarg;
        //Used for non-unique abilities that can be used with shieldbelt
        public override bool CanHitTargetFrom(IntVec3 root, LocalTargetInfo targ)
        {
            if (targ.Thing != null && targ.Thing == this.caster)
            {
                return this.verbProps.targetParams.canTargetSelf;
            }
            if (targ.IsValid && targ.CenterVector3.InBoundsWithNullCheck(base.CasterPawn.Map) && !targ.Cell.Fogged(base.CasterPawn.Map) && targ.Cell.Walkable(base.CasterPawn.Map))
            {
                if ((root - targ.Cell).LengthHorizontal < this.verbProps.range)
                {
                    ShootLine shootLine;
                    validTarg = this.TryFindShootLineFromTo(root, targ, out shootLine);
                }
                else
                {
                    validTarg = false;
                }
            }
            else
            {
                validTarg = false;
            }
            return validTarg;
        }

        protected override bool TryCastShot()
        {
            Pawn caster = base.CasterPawn;
            
            
            CompAbilityUserMagic comp = caster.GetCompAbilityUserMagic();
            if (comp.IsMagicUser)
            {
                string m = ClassProgression.SpellMastery.ActiveIdForDefName(caster, "TM_DismissUndead");
                var targets = new List<Thing>();
                if (m == "dismiss_swift" && currentTarget.IsValid)
                {
                    TM_Calc.CollectThingsInRadius(caster.Map, currentTarget.Cell, 4.5f, targets, x => x is Pawn);
                }
                else
                {
                    this.TargetsAoE.Clear();
                    this.UpdateTargets();
                    foreach (LocalTargetInfo t in TargetsAoE)
                        if (t.Thing is Pawn) targets.Add(t.Thing);
                }
                var flow = m == "dismiss_miasma" ? AetherFlow.MapComponent_AetherFlow.For(caster.Map) : null;
                foreach (Thing th in targets)
                {
                    Pawn target = th as Pawn;
                    if (target != null && target != caster)
                    {
                        bool dismissed = false;
                        if (target.RaceProps.Humanlike)
                        {
                            if (target.health.hediffSet.HasHediff(TorannMagicDefOf.TM_UndeadHD) && target.Faction == caster.Faction)
                            {
                                IntVec3 pos = target.Position;
                                target.Kill(null, null);
                                dismissed = true;
                                if (flow != null) flow.InjectAetherAt(pos, 0.45f, AetherFlow.TMAetherImpurityRegistry.SlotNecrotic, 0.65f);
                            }
                        }
                        else if (target.RaceProps.Animal)
                        {
                            if (target.health.hediffSet.HasHediff(TorannMagicDefOf.TM_UndeadAnimalHD) && target.Faction == caster.Faction)
                            {
                                IntVec3 pos = target.Position;
                                target.Kill(null, null);
                                dismissed = true;
                                if (flow != null) flow.InjectAetherAt(pos, 0.35f, AetherFlow.TMAetherImpurityRegistry.SlotNecrotic, 0.55f);
                            }
                        }

                        if (!target.Dead && target.story != null && target.story.traits != null && target.story.traits.HasTrait(TorannMagicDefOf.Undead) && target.Faction == caster.Faction)
                        {
                            IntVec3 pos = target.Position;
                            target.Kill(null, null);
                            dismissed = true;
                            if (flow != null) flow.InjectAetherAt(pos, 0.45f, AetherFlow.TMAetherImpurityRegistry.SlotNecrotic, 0.65f);
                        }
                        if (dismissed)
                        {
                            if (m == "dismiss_reclaim") comp.Mana?.GainNeed(0.12f);
                            else if (m == "dismiss_miasma") comp.Mana?.GainNeed(0.08f);
                        }
                    }
                }
            }
            return true;
        }
    }
}
