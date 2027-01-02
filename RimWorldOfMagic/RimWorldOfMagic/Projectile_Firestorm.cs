using RimWorld;
using Verse;
using System.Collections.Generic;


namespace TorannMagic
{
	public class Projectile_Firestorm : ClassProgression.Projectile_SpiritStormField
	{
        protected override string SkillStem => "TM_Firestorm";
        protected override List<MagicPowerSkill> Skills(MagicData data) => data.MagicPowerSkill_Firestorm;
        public Projectile_Firestorm() : base(420) { }
        protected override int ScaledDuration()
        {
            string m = ClassProgression.SpellMastery.ActiveIdForDefName(SpellInstigator as Pawn, "TM_Firestorm");
            float durMult = m == "firestorm_prolonged" ? 1.35f : (m == "firestorm_wild" ? 1.15f : 1f);
            return (int)((BaseDuration + 60 * verVal) * arcaneDmg * durMult);
        }
        protected override string SavePrefix => "TM_firestormShrapnel";
        protected override void ApplyCellEffect(IntVec3 cell, Map map)
        {
            string m = ClassProgression.SpellMastery.ActiveIdForDefName(SpellInstigator as Pawn, "TM_Firestorm");
            float dmgMult = m == "firestorm_cataclysm" ? 1.30f : 1f;
            GenExplosion.DoExplosion(cell, map, .4f, TMDamageDefOf.DamageDefOf.TM_Firestorm_Small, SpellInstigator,
                UnityEngine.Mathf.RoundToInt(Rand.Range(5, def.projectile.GetDamageAmount(1, null)) * dmgMult), 0, SoundDefOf.BulletImpact_Ground, def, equipmentDef,
                null, null, 0f, 1, null, null, 0, false, null, 0f, 1, 0.2f, false);
        }

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            Map map = base.Map;
            base.Impact(hitThing);
            IntVec3 impactPos;
            if (!initialized)
            {
                Initialize(map);
            }
            string m = ClassProgression.SpellMastery.ActiveIdForDefName(SpellInstigator as Pawn, "TM_Firestorm");
            float largeCd = m == "firestorm_cataclysm" ? 0.70f : 1f;
            float smallCd = m == "firestorm_wild" ? 0.75f : 1f;

            impactPos = cellRect.RandomCell;
            if (this.age > lastStrikeLarge + Rand.Range(((200/(1+pwrVal))+20) * largeCd, ((duration/(1+pwrVal))+40) * largeCd) && impactPos.InBoundsWithNullCheck(map) && impactPos.Standable(map))
            {
                this.lastStrikeLarge = this.age;
                SpawnStrike(TorannMagicDefOf.TM_Firestorm_Large, impactPos, map);
                CellRect cellRectSec = CellRect.CenteredOn(impactPos, (int)(TorannMagicDefOf.TM_Firestorm_Large.skyfaller.explosionRadius + 2));
                for (int j = 0; j < (int)Rand.Range(1 + verVal, 5 + verVal); j++)
                {
                    ScheduleCell(cellRectSec.RandomCell, TorannMagicDefOf.TM_Firestorm_Large.skyfaller.ticksToImpactRange.RandomInRange + 8);
                }                
            }
            impactPos = cellRect.RandomCell;
            if (this.age > lastStrikeTiny + Rand.Range((7-pwrVal) * smallCd, (20-pwrVal) * smallCd) && impactPos.InBoundsWithNullCheck(map) && impactPos.Standable(map))
            {
                this.lastStrikeTiny = this.age;
                SpawnStrike(TorannMagicDefOf.TM_Firestorm_Tiny, impactPos, map);
            }
            impactPos = cellRect.RandomCell;
            if (this.age > lastStrikeSmall + Rand.Range((18-(2*pwrVal)) * smallCd, (42-(2*pwrVal)) * smallCd) && impactPos.InBoundsWithNullCheck(map) && impactPos.Standable(map))
            {
                this.lastStrikeSmall = this.age;
                SpawnStrike(TorannMagicDefOf.TM_Firestorm_Small, impactPos, map);
            }

            ApplyDueEffects(map);
        }
    }
}
