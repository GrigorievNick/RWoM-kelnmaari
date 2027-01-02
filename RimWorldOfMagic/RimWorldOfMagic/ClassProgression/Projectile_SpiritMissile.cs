using System.Collections.Generic;
using Verse;

namespace TorannMagic.ClassProgression
{
    public sealed class Projectile_SpiritMissile : Projectile_SpiritImpact
    {
        protected override List<MagicPowerSkill> Skills(MagicData data) => data.MagicPowerSkill_MagicMissile;
        protected override string SkillStem => "TM_MagicMissile";

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            var target = hitThing as Pawn;
            bool eligible = !blockedByShield && InfiniteOpponent(target);
            float before = eligible ? target.health.summaryHealth.SummaryHealthPercent : 0;
            var source = extraDamages;
            float dmgMult = 1f + infinitePower;
            string mm = SpellMastery.ActiveIdForDefName(SpellInstigator as Pawn, "TM_MagicMissile");
            if (mm == "arcane_lance") dmgMult *= 1.30f;
            else if (mm == "leyline_barrage") dmgMult *= 1.12f;
            if (dmgMult > 1f && source != null)
                extraDamages = source.ConvertAll(d => d == null ? null : new AbilityUser.ExtraDamage {
                    damageDef = d.damageDef, chance = d.chance, damage = UnityEngine.Mathf.RoundToInt(d.damage * dmgMult)
                });
            try
            {
                base.Impact(hitThing, blockedByShield);
                if (dmgMult > 1f && target != null && !blockedByShield && !target.Dead)
                {
                    int bonus = UnityEngine.Mathf.RoundToInt(def.projectile.GetDamageAmount(1, null) * (dmgMult - 1f - infinitePower));
                    if (bonus > 0) target.TakeDamage(new DamageInfo(def.projectile.damageDef, bonus, 0f, -1f, SpellInstigator, null, equipmentDef));
                }
            }
            finally { extraDamages = source; }
            if (eligible && (target.Dead || target.health.summaryHealth.SummaryHealthPercent < before)) ConfirmInfiniteHit();
        }
    }

    public sealed class Projectile_SpiritAmp : Projectile_SpiritImpact
    {
        protected override List<MagicPowerSkill> Skills(MagicData data) => data.MagicPowerSkill_AMP;
        protected override string SkillStem => "TM_AMP";

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            base.Impact(hitThing, blockedByShield);
            Pawn caster = SpellInstigator as Pawn;
            if (caster != null && SpellMastery.ActiveIdForDefName(caster, "TM_AMP") == "amp_surge")
            {
                if (caster.needs?.rest != null) caster.needs.rest.CurLevel += 0.15f;
                caster.GetCompAbilityUserMight()?.Stamina?.GainNeed(0.15f);
            }
        }
    }

    public abstract class Projectile_SpiritImpact : Projectile_SpiritBolt
    {
        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            if (!projected) { base.Impact(hitThing, blockedByShield); return; }
            // The flight originates at the host, but Jecs uses launcher as the
            // instigator for every native damage packet during impact.
            var host = launcher;
            launcher = SpellInstigator;
            try { base.Impact(hitThing, blockedByShield); }
            finally { launcher = host; }
        }
    }
}
