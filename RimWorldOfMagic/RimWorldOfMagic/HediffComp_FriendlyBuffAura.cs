using System;
using AbilityUser;
using RimWorld;
using UnityEngine;
using Verse;

namespace TorannMagic
{
    public class HediffCompProperties_FriendlyBuffAura : HediffCompProperties
    {
        public HediffDef hediffDef;
        public HediffDef secondaryHediffDef;
        public float baseSeverity = 0.5f;
        public float severityPerRank = 0.05f;
        public float secondarySeverity = 0.1f;
        public float radius = 7.0f;
        public int checkIntervalTicks = 120;
        public int cooldownPerApplyTicks = 1200;
        public int grantXp = 2;
        public bool skipAnimals = true;
        public bool skipUndead = true;

        public HediffCompProperties_FriendlyBuffAura()
        {
            compClass = typeof(HediffComp_FriendlyBuffAura);
        }
    }

    /// <summary>
    /// Reusable Soothing-Breeze-style passive aura hediff comp for Might or Magic classes.
    /// Periodically refreshes a lingering buff on nearby allies without interrupting the caster's work.
    /// </summary>
    public class HediffComp_FriendlyBuffAura : HediffComp
    {
        private int nextApplyTick;

        public HediffCompProperties_FriendlyBuffAura Props => (HediffCompProperties_FriendlyBuffAura)props;

        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_Values.Look(ref nextApplyTick, "nextApplyTick", 0);
        }

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            Pawn emitter = Pawn;
            if (emitter == null || !emitter.Spawned || emitter.Dead || emitter.Map == null || emitter.Faction == null)
                return;

            int now = Find.TickManager.TicksGame;
            if (now < nextApplyTick) return;
            if (Props?.hediffDef == null) return;

            int interval = Mathf.Max(60, Props.checkIntervalTicks);
            nextApplyTick = now + interval;

            float radiusSq = Props.radius * Props.radius;
            var pawns = emitter.Map.mapPawns.SpawnedPawnsInFaction(emitter.Faction);
            if (pawns == null) return;

            int rank = Mathf.Clamp(Mathf.FloorToInt(parent.Severity - 0.5f), 0, 3);
            float applySeverity = Props.baseSeverity + rank * Props.severityPerRank;

            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn target = pawns[i];
                if (target == null || target.Dead || target.Destroyed || target.health?.hediffSet == null) continue;
                if (Props.skipAnimals && target.RaceProps?.Animal == true) continue;
                if (Props.skipUndead && TM_Calc.IsUndead(target)) continue;
                if (target.health.hediffSet.HasHediff(Props.hediffDef, mustBeVisible: false)) continue;
                if ((target.Position - emitter.Position).LengthHorizontalSquared > radiusSq) continue;

                Hediff existing = target.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef);
                if (existing == null)
                {
                    Hediff added = HediffMaker.MakeHediff(Props.hediffDef, target);
                    added.Severity = applySeverity;
                    target.health.AddHediff(added);
                }
                if (Props.secondaryHediffDef != null && Props.secondarySeverity > 0f)
                {
                    HealthUtility.AdjustSeverity(target, Props.secondaryHediffDef, Props.secondarySeverity);
                }
                FleckMaker.ThrowMicroSparks(target.DrawPos, target.Map);

                if (Props.grantXp > 0)
                {
                    var might = emitter.GetCompAbilityUserMight();
                    if (might != null && might.IsMightUser)
                        might.MightUserXP += Props.grantXp;
                    else
                    {
                        var magic = emitter.GetCompAbilityUserMagic();
                        if (magic != null && magic.IsMagicUser)
                            magic.MagicUserXP += Props.grantXp;
                    }
                }

                nextApplyTick = now + Mathf.Max(interval, Props.cooldownPerApplyTicks);
                break;
            }
        }
    }

    /// <summary>
    /// Generic self-toggle verb for persistent aura abilities using abilityHediff.
    /// Does not remove unrelated auras on the caster; stores rank in hediff severity (0.5 + rank).
    /// </summary>
    public class Verb_ToggleFriendlyAura : Verb_UseAbility
    {
        protected override bool TryCastShot()
        {
            Pawn caster = CasterPawn;
            TMAbilityDef def = Ability?.Def as TMAbilityDef;
            if (caster?.health?.hediffSet == null || def?.abilityHediff == null)
                return false;

            Hediff existing = caster.health.hediffSet.GetFirstHediffOfDef(def.abilityHediff);
            if (existing != null)
            {
                caster.health.RemoveHediff(existing);
                return true;
            }

            int rank = GetAbilityRank(def.defName);
            Hediff aura = HediffMaker.MakeHediff(def.abilityHediff, caster);
            aura.Severity = 0.5f + rank;
            caster.health.AddHediff(aura);
            FleckMaker.ThrowMicroSparks(caster.DrawPos, caster.Map);
            return true;
        }

        private static int GetAbilityRank(string defName)
        {
            if (string.IsNullOrEmpty(defName)) return 0;
            if (defName.EndsWith("_III", StringComparison.Ordinal)) return 3;
            if (defName.EndsWith("_II", StringComparison.Ordinal)) return 2;
            if (defName.EndsWith("_I", StringComparison.Ordinal)) return 1;
            return 0;
        }
    }
}
