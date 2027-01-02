using RimWorld;
using Verse;

namespace TorannMagic
{
    public class Verb_SummonTotemHealing : Verb_SummonTotem
    {
        protected override ThingDef TotemDef => TorannMagicDefOf.TM_HealingTotem;
        protected override ThingDef Material => ThingDefOf.WoodLog;

        protected override void Configure(Building totem, Pawn owner, int power, int versatility)
        {
            var structure = (Building_TMTotem_Healing)totem;
            bool bloom = ClassProgression.SpellMastery.ActiveIdForDefName(owner, "TM_SummonTotemHealing") == "totemh_bloom";
            structure.pwrVal = power + (bloom ? 1 : 0);
            structure.verVal = versatility;
            structure.arcanePwr = owner.GetCompAbilityUserMagic().arcaneDmg * (bloom ? 1.25f : 1f);
            var trial = ClassProgression.ShamanTrials.CaptureSpawn(Ability);
            ClassProgression.ShamanTrials.CompleteSpawn(trial,structure);
        }
    }
}
