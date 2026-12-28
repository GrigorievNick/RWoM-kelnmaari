using RimWorld;
using Verse;
using System.Collections.Generic;
using System;
using System.Linq;

namespace TorannMagic
{
    [StaticConstructorOnStartup]
    class HediffComp_Cursed : HediffComp
    {
        internal const float LeylineStabilizedWeaknessFloor = 0.20f;
        internal const float LeylineStabilizedCurseSeverity = 0.10f;

        private bool initialized = false;
        private bool shouldRemove = false;

        internal static bool HasLeylineHeartStabilization(Pawn pawn)
        {
            var hediffs = pawn?.health?.hediffSet?.hediffs;
            if (hediffs == null) return false;
            for (int i = 0; i < hediffs.Count; i++)
            {
                Hediff h = hediffs[i];
                if (h == null) continue;
                if (h.def?.defName == "TM_LeylineHeartHD") return true;
                if (h is HediffWithComps hwc && hwc.comps != null)
                {
                    for (int j = 0; j < hwc.comps.Count; j++)
                    {
                        if (hwc.comps[j] is Implants.HediffComp_ArcaneImplant imp &&
                            imp.Props != null && imp.Props.arcaneWeaknessClearPerDay >= 12f)
                            return true;
                    }
                }
            }
            return false;
        }

        internal static bool IsCurseStabilized(Pawn pawn)
        {
            if (pawn?.health?.hediffSet == null) return false;
            bool cursed = (TorannMagicDefOf.TM_CursedTD != null && pawn.story?.traits?.HasTrait(TorannMagicDefOf.TM_CursedTD) == true)
                || (TorannMagicDefOf.TM_CursedHD != null && pawn.health.hediffSet.HasHediff(TorannMagicDefOf.TM_CursedHD));
            return cursed && HasLeylineHeartStabilization(pawn);
        }

        public void Initialize()
        {
            if (this.Pawn.health != null && this.Pawn.health.hediffSet != null)
            {
                bool stabilized = HasLeylineHeartStabilization(this.Pawn);
                float initial = stabilized ? LeylineStabilizedWeaknessFloor : .1f;
                Hediff hd = this.Pawn.health.hediffSet.GetFirstHediffOfDef(TorannMagicDefOf.TM_ArcaneWeakness);
                if (hd == null)
                {
                    HealthUtility.AdjustSeverity(this.Pawn, TorannMagicDefOf.TM_ArcaneWeakness, initial);
                }
                else if (stabilized && hd.Severity < LeylineStabilizedWeaknessFloor)
                {
                    hd.Severity = LeylineStabilizedWeaknessFloor;
                }
                if (stabilized && this.parent != null)
                {
                    this.parent.Severity = LeylineStabilizedCurseSeverity;
                }
            }
            else
            {
                shouldRemove = true;
            }
        }

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            bool flag = base.Pawn != null;
            if (flag)
            {
                if(!initialized)
                {
                    initialized = true;
                    Initialize();
                }
                if (Find.TickManager.TicksGame % 240 == 0)  //arcane weakness drops by -12 sev per day => .0002 per tick => .048 per 240 ticks
                {
                    Hediff hd = this.Pawn.health.hediffSet.GetFirstHediffOfDef(TorannMagicDefOf.TM_ArcaneWeakness);
                    if (HasLeylineHeartStabilization(this.Pawn))
                    {
                        // Leyline Mana-Heart stabilizes the curse in its faded stage and maintains a steady
                        // Arcane Weakness floor (0.20 >= 0.10 + 0.048 natural decay per 240t) so Consciousness
                        // never oscillates across the surgery downing threshold.
                        if (hd == null)
                        {
                            HealthUtility.AdjustSeverity(this.Pawn, TorannMagicDefOf.TM_ArcaneWeakness, LeylineStabilizedWeaknessFloor);
                        }
                        else if (hd.Severity < LeylineStabilizedWeaknessFloor)
                        {
                            hd.Severity = LeylineStabilizedWeaknessFloor;
                        }
                        this.parent.Severity = LeylineStabilizedCurseSeverity;
                        return;
                    }
                    if(hd == null)
                    {
                        HealthUtility.AdjustSeverity(this.Pawn, TorannMagicDefOf.TM_ArcaneWeakness, .1f);
                        this.parent.Severity = .1f;
                    }
                    else
                    {
                        if (hd.Severity < 19.95f)   
                        {
                            hd.Severity += .056f;    //250 events per day, 10 days to reach 20 severity
                        }
                        else if(hd.Severity < 20.5f && Rand.Chance(.001f))
                        {
                            hd.Severity += Rand.Range(4f, 8f);
                        }
                        this.parent.Severity = hd.Severity;
                    }
                    
                }
            }            
        }

        public override bool CompShouldRemove => base.CompShouldRemove || this.shouldRemove;

    }
}
