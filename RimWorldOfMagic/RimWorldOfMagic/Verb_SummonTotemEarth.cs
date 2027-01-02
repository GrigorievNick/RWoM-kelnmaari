using RimWorld;
using Verse;

namespace TorannMagic
{
    public class Verb_SummonTotemEarth : Verb_SummonTotem
    {
        protected override ThingDef TotemDef => TorannMagicDefOf.TM_EarthTotem;
        protected override ThingDef Material => ThingDefOf.BlocksGranite;

        protected override void Configure(Building totem, Pawn owner, int power, int versatility)
        {
            var structure = (Building_TMTotem_Earth)totem;
            bool quake = ClassProgression.SpellMastery.ActiveIdForDefName(owner, "TM_SummonTotemEarth") == "toteme_quake";
            structure.pwrVal = power + (quake ? 1 : 0);
            structure.verVal = versatility;
            if (quake) structure.bonusRange = 1.5f;
        }
    }
}
