using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;
using UnityEngine;

namespace TorannMagic
{
    public class ReadingOutcomeDoerGainMagicExp : BookOutcomeDoer
    {

        public override bool DoesProvidesOutcome(Pawn reader)
        {
            if(TM_Calc.IsMagicUser(reader) && reader.health.hediffSet != null)
            {
                if (!Need_Mana.IsArcaneWeaknessEnabled) return true;
                Hediff hd = reader.health.hediffSet.GetFirstHediffOfDef(TorannMagicDefOf.TM_ArcaneWeakness);
                if (hd == null) return true;
                else if (hd.Severity < 5) return true;
            }
            return false;
        }

        private int tickRate = 120;
        private float xpRate = 10f;

        public static readonly SimpleCurve QualityMaxLevel = new SimpleCurve
        {
            new CurvePoint(0f, 8f),
            new CurvePoint(1f, 12f),
            new CurvePoint(2f, 15f),
            new CurvePoint(3f, 20f),
            new CurvePoint(4f, 30f),
            new CurvePoint(5f, 50f),
            new CurvePoint(6f, 100f)
        };

        public static readonly SimpleCurve QualityLearnRate = new SimpleCurve
        {
            new CurvePoint(0f, .3f),
            new CurvePoint(1f, .35f),
            new CurvePoint(2f, .45f),
            new CurvePoint(3f, .5f),
            new CurvePoint(4f, .55f),
            new CurvePoint(5f, .625f),
            new CurvePoint(6f, .75f)
        };

        public override void OnReadingTick(Pawn reader, float factor)
        {
            base.OnReadingTick(reader, factor);
            if (Find.TickManager.TicksGame % tickRate == 0)
            {
                CompAbilityUserMagic comp = reader.GetCompAbilityUserMagic();
                if (comp?.MagicData != null && CanProgress(reader, comp, base.Quality))
                {
                    comp.MagicData.MagicUserXP += Mathf.RoundToInt(10f * (float)comp.xpGain * factor * QualityLearnRate.Evaluate((float)(int)base.Quality));
                    if (Need_Mana.IsArcaneWeaknessEnabled)
                    {
                        float strainAmount = 0.015f / Mathf.Max(0.25f, factor);
                        if (comp.Mana != null)
                        {
                            comp.Mana.RecordManaStrain(strainAmount);
                        }
                    }
                }
            }
        }

        private static bool CanProgress(Pawn pawn, CompAbilityUserMagic comp, QualityCategory quality)
        {
            return comp.MagicUserLevel < GetMaxSkillLevel(quality);
        }

        private static int GetMaxSkillLevel(QualityCategory quality)
        {
            return Mathf.RoundToInt(QualityMaxLevel.Evaluate((float)(int)quality));
        }

        public override string GetBenefitsString(Pawn reader = null)
        {
            StringBuilder stringBuilder = new StringBuilder();

            float num = ((xpRate * 2500f) / tickRate) * QualityLearnRate.Evaluate((float)(int)base.Quality);

            string text = string.Format("{0}: {1}", "TM_BookExperienceGrimoire".Translate(), "PerHour".Translate(num.ToStringDecimalIfSmall()));
            stringBuilder.AppendLine(" - " + text + "\n");
            string text2 = "TM_BookCausesWeakness".Translate();
            stringBuilder.AppendLine(text2);

            return stringBuilder.ToString();
        }
    }

    [HarmonyLib.HarmonyPatch(typeof(BookUtility), nameof(BookUtility.TryGetRandomBookToRead))]
    internal static class Patch_BookUtility_TryGetRandomBookToRead
    {
        private static bool IsRWoMClassBook(Book book)
        {
            if (book?.def == null) return false;
            if (book.def.defName == "TM_Grimoire" || book.def.defName == "TM_CombatManual") return true;
            var doers = book.BookComp?.Doers;
            if (doers == null) return false;
            foreach (var doer in doers)
            {
                if (doer is ReadingOutcomeDoerGainMagicExp || doer is ReadingOutcomeDoerGainMightExp)
                    return true;
            }
            return false;
        }

        private static bool IsAutoReadable(Thing thing, Pawn pawn)
        {
            if (thing is not Book book || pawn?.reading?.CurrentPolicy == null) return false;
            if (thing.IsForbiddenHeld(pawn)) return false;
            if (!pawn.reading.CurrentPolicy.defFilter.Allows(thing)) return false;
            if (!pawn.reading.CurrentPolicy.effectFilter.Allows(thing)) return false;
            if (!Verse.AI.ReservationUtility.CanReserveAndReach(pawn, thing, Verse.AI.PathEndMode.Touch, Danger.None)) return false;
            if (thing.Fogged() || !thing.IsPoliticallyProper(pawn) || thing.VacuumConcernTo(pawn)) return false;
            // Prevent JobGiver_Learn / autonomous reading loops when a book fails CanReadBook
            // (JobDriver_Reading immediately aborts on CanReadBook == false -> started 10 jobs in one tick),
            // and never auto-pick RWoM class books for pawns who cannot benefit from them.
            if (!BookUtility.CanReadBook(book, pawn, out _)) return false;
            if (IsRWoMClassBook(book) && !book.ProvidesOutcome(pawn)) return false;
            return true;
        }

        public static bool Prefix(Pawn pawn, out Book book, ref bool __result)
        {
            book = null;
            if (pawn?.Map?.listerThings == null)
            {
                __result = false;
                return false;
            }
            var candidates = new List<Book>();
            var outcomeCandidates = new List<Book>();
            var looseBooks = pawn.Map.listerThings.ThingsInGroup(ThingRequestGroup.Book);
            for (int i = 0; i < looseBooks.Count; i++)
            {
                if (IsAutoReadable(looseBooks[i], pawn))
                    candidates.Add((Book)looseBooks[i]);
            }
            var bookcases = pawn.Map.listerThings.GetThingsOfType<Building_Bookcase>();
            foreach (var shelf in bookcases)
            {
                var held = shelf?.HeldBooks;
                if (held == null) continue;
                for (int i = 0; i < held.Count; i++)
                {
                    if (IsAutoReadable(held[i], pawn))
                        candidates.Add(held[i]);
                }
            }
            if (candidates.Count == 0)
            {
                __result = false;
                return false;
            }
            for (int i = 0; i < candidates.Count; i++)
            {
                if (candidates[i].ProvidesOutcome(pawn))
                    outcomeCandidates.Add(candidates[i]);
            }
            book = (outcomeCandidates.Count > 0 ? outcomeCandidates : candidates).RandomElement();
            __result = true;
            return false;
        }
    }
}
