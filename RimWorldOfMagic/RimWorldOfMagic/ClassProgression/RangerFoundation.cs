using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace TorannMagic.ClassProgression
{
    internal static class RangerFoundation
    {
        private static int Training(Pawn pawn)
        {
            var skills = pawn.GetCompAbilityUserMight()?.ExistingMightData?.MightPowerSkill_RangerTraining;
            if (skills == null) return 0;
            for (int i = 0; i < skills.Count; i++)
                if (skills[i]?.label == "TM_RangerTraining_pwr") return skills[i].level;
            return 0;
        }

        internal static float Offset(Pawn pawn, StatDef stat)
        {
            if (stat==null) return 0f;
            var path = RangerCareer.ActivePath(pawn,out var owner);
            if (DisciplineTraitEffects.HasNativeSource(pawn,TorannMagicDefOf.Ranger)) return 0f;
            if (path == null)
            {
                if (!PortableClassPassives.Has(pawn, TorannMagicDefOf.TM_RangerTraining)) return 0f;
                owner = pawn;
            }
            int rank=DisciplineTraitEffects.TrainingDegree(owner,TorannMagicDefOf.Ranger,Training(owner));
            return ClassPassiveEffects.DegreeStatOffset(TorannMagicDefOf.Ranger, rank, stat);
        }

        internal static float Factor(Pawn pawn, StatDef stat)
        {
            if (stat == null || stat != StatDefOf.MoveSpeed || pawn?.Spawned!=true || pawn.Dead || pawn.Downed ||
                pawn.Drafted || pawn.carryTracker?.CarriedThing is not Thing cargo || cargo is Pawn ||
                !(pawn.jobs?.curDriver is JobDriver_HaulToCell || pawn.jobs?.curDriver is JobDriver_HaulToContainer) ||
                RangerCareer.ActivePath(pawn,out var owner)?.RangerTrailLore!=true ||
                pawn.story?.traits?.HasTrait(TorannMagicDefOf.Ranger)==true || pawn.Position.Roofed(pawn.Map)) return 1f;
            return 1f + .02f * UnityEngine.Mathf.Clamp(Training(owner) + 1, 1, 5);
        }
    }
}
