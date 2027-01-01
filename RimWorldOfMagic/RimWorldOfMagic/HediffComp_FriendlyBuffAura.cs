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
        private int nextXpTick;

        public HediffCompProperties_FriendlyBuffAura Props => (HediffCompProperties_FriendlyBuffAura)props;

        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_Values.Look(ref nextApplyTick, "nextApplyTick", 0);
            Scribe_Values.Look(ref nextXpTick, "nextXpTick", 0);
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

            int rank = Mathf.Clamp(Mathf.RoundToInt(parent.Severity - 0.5f), 0, 3);
            float applySeverity = Props.baseSeverity + rank * Props.severityPerRank;
            bool appliedAny = false;

            // Include a carried pawn (e.g., an infant being fed or carried by the caster).
            if (emitter.carryTracker?.CarriedThing is Pawn carried
                && carried.Faction == emitter.Faction
                && TryApplyToPawn(emitter, carried, applySeverity))
            {
                appliedAny = true;
            }

            // Buff all eligible allies (and self) within radius on this pulse so the caster
            // never hogs the aura cooldown and locks out nearby colonists.
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn target = pawns[i];
                if (target == null) continue;
                if ((target.Position - emitter.Position).LengthHorizontalSquared > radiusSq) continue;
                if (TryApplyToPawn(emitter, target, applySeverity))
                    appliedAny = true;
            }

            if (appliedAny && Props.grantXp > 0 && now >= nextXpTick)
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
                nextXpTick = now + Mathf.Max(interval, Props.cooldownPerApplyTicks);
            }
        }

        private bool TryApplyToPawn(Pawn emitter, Pawn target, float applySeverity)
        {
            if (target == null || target.Dead || target.Destroyed || target.health?.hediffSet == null) return false;
            if (Props.skipAnimals && target.RaceProps?.Animal == true) return false;
            if (Props.skipUndead && TM_Calc.IsUndead(target)) return false;
            if (target.health.hediffSet.HasHediff(Props.hediffDef, mustBeVisible: false)) return false;

            Hediff added = HediffMaker.MakeHediff(Props.hediffDef, target);
            added.Severity = applySeverity;
            target.health.AddHediff(added);

            if (Props.secondaryHediffDef != null && Props.secondarySeverity > 0f)
            {
                HealthUtility.AdjustSeverity(target, Props.secondaryHediffDef, Props.secondarySeverity);
            }

            Map fxMap = target.Map ?? emitter.Map;
            if (fxMap != null)
            {
                Vector3 fxPos = target.Spawned ? target.DrawPos : emitter.DrawPos;
                FleckMaker.ThrowMicroSparks(fxPos, fxMap);
            }

            return true;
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

            ClearLegacyAutocastFlag(caster, def);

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
            if (caster.Map != null)
                FleckMaker.ThrowMicroSparks(caster.DrawPos, caster.Map);
            return true;
        }

        private static void ClearLegacyAutocastFlag(Pawn caster, TMAbilityDef def)
        {
            var knowledge = AbilityKnowledgeComp.FromPawn(caster);
            var might = caster.GetCompAbilityUserMight();
            if (might != null && might.IsMightUser && might.MightData != null)
            {
                MightPower mp = might.MightData.ReturnMatchingMightPower(def);
                if (mp != null)
                {
                    mp.autocast = false;
                    var entry = knowledge?.Find(SpellIds.Of(mp.abilityDef ?? def));
                    if (entry != null) entry.autocast = false;
                }
            }
            var magic = caster.GetCompAbilityUserMagic();
            if (magic != null && magic.IsMagicUser && magic.MagicData != null)
            {
                MagicPower mp = magic.MagicData.ReturnMatchingMagicPower(def);
                if (mp != null)
                {
                    mp.autocast = false;
                    var entry = knowledge?.Find(SpellIds.Of(mp.abilityDef ?? def));
                    if (entry != null) entry.autocast = false;
                }
            }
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
