using System.Linq;
using RimWorld;
using Verse;

namespace TorannMagic.ClassProgression
{
    internal static class SniperFoundation
    {
        internal const string Id = "rwom.sniper";

        internal static float Offset(Pawn pawn, StatDef stat)
        {
            if (stat == null || !ClassIdentity.TryGetState(pawn, out var state) ||
                state.Find(Id) is not DisciplineProgress path || path.Domain != DisciplineDomain.Might ||
                DisciplineTraitEffects.HasNativeSource(pawn,TorannMagicDefOf.TM_Sniper)) return 0f;
            int rank = 0;
            var skills = pawn.GetCompAbilityUserMight()?.ExistingMightData?.MightPowerSkill_SniperFocus;
            if (skills != null)
            {
                for (int i = 0; i < skills.Count; i++)
                {
                    if (skills[i]?.label == "TM_SniperFocus_pwr")
                    {
                        rank = skills[i].level;
                        break;
                    }
                }
            }
            int grade = DisciplineTraitEffects.TrainingDegree(pawn,TorannMagicDefOf.TM_Sniper,rank);
            float offset = ClassPassiveEffects.DegreeStatOffset(TorannMagicDefOf.TM_Sniper, grade, stat);
            if (path.SniperPatientAim && stat == StatDefOf.AimingDelayFactor && pawn.Spawned && !pawn.Downed &&
                pawn.pather != null && !pawn.pather.Moving && Find.TickManager.TicksGame - pawn.pather.LastMovedTick >= 180)
                offset -= .02f * UnityEngine.Mathf.Clamp(rank + 1, 1, 5);
            return offset;
        }
    }
}
