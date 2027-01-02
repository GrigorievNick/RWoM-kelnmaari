using System;
using System.Collections.Generic;
using HarmonyLib;
using System.Linq;
using AbilityUser;
using Verse;
using RimWorld;
using TorannMagic.Utils;

namespace TorannMagic
{
    class Verb_AdvancedHeal : ClassProgression.Verb_SpiritTargetable
    {

        bool validTarg;
        private int verVal;
        private int pwrVal;
        //Used for non-unique abilities that can be used with shieldbelt
        public override bool CanHitTargetFrom(IntVec3 root, LocalTargetInfo targ)
        {
            if (targ.IsValid && targ.CenterVector3.InBoundsWithNullCheck(base.CasterPawn.Map) && !targ.Cell.Fogged(base.CasterPawn.Map) && targ.Cell.Walkable(base.CasterPawn.Map))
            {
                if ((root - targ.Cell).LengthHorizontal < this.verbProps.range)
                {
                    validTarg = true;
                }
                else
                {
                    //out of range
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

            Pawn caster = ClassProgression.SpiritRebirthCasting.SkillOwner(CasterPawn, Ability);
            if (caster == null) return false;
            CompAbilityUserMagic comp = caster.GetCompAbilityUserMagic();
            pwrVal = TM_Calc.GetSkillPowerLevel(caster, this.Ability.Def as TMAbilityDef);
            verVal = TM_Calc.GetSkillVersatilityLevel(caster, this.Ability.Def as TMAbilityDef);

            Pawn pawn = (Pawn)currentTarget;
            if (pawn == null) return true;
            if (pawn.Dead) return true;

            string ahM = ClassProgression.SpellMastery.ActiveIdForDefName(caster, "TM_AdvancedHeal");
            if (!TM_Calc.IsUndead(pawn))
            {
                int injuriesToHeal = 3 + verVal + (ahM == "advheal_triage" ? 2 : 0);
                
                int injuriesPerBodyPart = !caster.IsColonist && ModOptions.Settings.Instance.AIHardMode ? 5 : 1 + verVal;

                IEnumerable<Hediff_Injury> injuries = pawn.health.hediffSet.hediffs
                    .OfType<Hediff_Injury>()
                    .Where(injury => injury.CanHealNaturally())
                    .DistinctBy(injury => injury.Part, injuriesPerBodyPart).ToList();

                int timesHealed = 0;
                float baseHealAmount = caster.IsColonist ? 30.0f : 14.0f;
                float healAmount = (baseHealAmount + pwrVal * 3f) * (ahM == "advheal_potency" ? 1.35f : 1f);
                if (injuries.Any()) healAmount = HardModeHealing.AdjustHealAmount(pawn, healAmount, 0.30f);

                // First go through any naturally healing injuries
                foreach (Hediff_Injury injury in injuries)
                {
                    injury.Heal(healAmount);
                    TM_MoteMaker.ThrowRegenMote(pawn.Position.ToVector3Shifted(), pawn.Map, 1f + .2f * pwrVal);
                    TM_MoteMaker.ThrowRegenMote(pawn.Position.ToVector3Shifted(), pawn.Map, .8f + .1f * pwrVal);
                    timesHealed++;
                    if (timesHealed >= injuriesToHeal)
                    {
                        if (ahM == "advheal_anima" && AetherFlow.MapComponent_AetherFlow.For(pawn.Map)?.SampleCell(pawn.Position).Density >= 0.85f && pawn.needs?.rest != null)
                            pawn.needs.rest.CurLevel += 0.08f;
                        return true;
                    }
                }

                // Stop bleeding of missing parts next
                IEnumerable<Hediff_MissingPart> missingParts = pawn.health.hediffSet.hediffs
                    .OfType<Hediff_MissingPart>()
                    .Where(missingPart => missingPart.IsFresh);
                foreach (Hediff_MissingPart missingPart in missingParts)
                {
                    missingPart.IsFresh = false;
                    timesHealed++;
                    if (timesHealed >= injuriesToHeal) return true;
                }
                if (ahM == "advheal_anima" && AetherFlow.MapComponent_AetherFlow.For(pawn.Map)?.SampleCell(pawn.Position).Density >= 0.85f && pawn.needs?.rest != null)
                    pawn.needs.rest.CurLevel += 0.08f;
            }
            else //damage undead
            {
                for (int i = 0; i < 2 + verVal; i++)
                {
                    TM_Action.DamageUndead(pawn, (8.0f + pwrVal * 5f) * comp.arcaneDmg * (ahM == "advheal_potency" ? 1.30f : 1f), CasterPawn);
                }
            }
            return true;
        }        
    }
}
