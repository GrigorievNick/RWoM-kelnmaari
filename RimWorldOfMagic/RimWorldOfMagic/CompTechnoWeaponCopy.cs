using System.Collections.Generic;
using System.Linq;
using System.Text;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace TorannMagic
{
    // ThingDef.SpecialDisplayStats emits the placeholder TM_TechnoWeapon_Base*
    // projectile/range entries (Bullet_ChargeRifle, Range 1) independently of
    // Thing.SpecialDisplayStats. Filter only those ranged rows for live copies.
    [HarmonyPatch(typeof(ThingDef), nameof(ThingDef.SpecialDisplayStats), new[] { typeof(StatRequest) })]
    internal static class TechnoWeaponCopyDefDisplayStatsPatch
    {
        private static IEnumerable<StatDrawEntry> Postfix(IEnumerable<StatDrawEntry> __result, StatRequest req)
        {
            bool hideRanged = req.Thing is Thing_TechnoWeaponCopy copy && copy.TryGetComp<CompTechnoWeaponCopy>()?.Template != null;
            foreach (var entry in __result)
            {
                if (hideRanged && entry?.category == StatCategoryDefOf.Weapon_Ranged) continue;
                yield return entry;
            }
        }
    }

    public class Thing_TechnoWeaponCopy : ThingWithComps
    {
        private ThingDef Template => this.TryGetComp<CompTechnoWeaponCopy>()?.Template;
        public override Graphic Graphic => Template?.graphicData?.GraphicColoredFor(this) ?? base.Graphic;
        public override string DescriptionFlavor => Template == null ? base.DescriptionFlavor : Template.description + "\n\n" + def.description;

        public override IEnumerable<StatDrawEntry> SpecialDisplayStats()
        {
            var copy = this.TryGetComp<CompTechnoWeaponCopy>();
            var verb = this.TryGetComp<CompEquippable>()?.PrimaryVerb?.verbProps;
            if (copy?.Template == null || verb == null)
            {
                foreach (var entry in base.SpecialDisplayStats()) yield return entry;
                yield break;
            }

            foreach (var entry in base.SpecialDisplayStats())
            {
                if (entry?.category == StatCategoryDefOf.Weapon_Ranged) continue;
                yield return entry;
            }

            var proj = verb.defaultProjectile?.projectile;
            if (proj != null)
            {
                var dmgSb = new StringBuilder();
                int dmg = proj.GetDamageAmount(this, dmgSb);
                yield return new StatDrawEntry(StatCategoryDefOf.Weapon_Ranged, "Damage".Translate(), dmg.ToString(),
                    "Stat_Thing_Damage_Desc".Translate() + (dmgSb.Length > 0 ? "\n\n" + dmgSb.ToString().TrimEnd() : ""), 5500);
                if (proj.stoppingPower > 0f)
                {
                    yield return new StatDrawEntry(StatCategoryDefOf.Weapon_Ranged, "StoppingPower".Translate(),
                        proj.stoppingPower.ToString("F1"), "StoppingPowerExplanation".Translate(), 5402);
                }
                var apSb = new StringBuilder();
                float ap = proj.GetArmorPenetration(this, apSb);
                yield return new StatDrawEntry(StatCategoryDefOf.Weapon_Ranged, "ArmorPenetration".Translate(),
                    ap.ToStringPercent(),
                    "ArmorPenetrationExplanation".Translate() + (apSb.Length > 0 ? "\n\n" + apSb.ToString().TrimEnd() : ""), 5400);
            }

            if (verb.burstShotCount > 1 && verb.ticksBetweenBurstShots > 0)
            {
                float rpm = 60f / (verb.ticksBetweenBurstShots / 60f);
                yield return new StatDrawEntry(StatCategoryDefOf.Weapon_Ranged, "BurstShotFireRate".Translate(),
                    Mathf.RoundToInt(rpm) + " rpm", "Stat_Thing_Weapon_BurstShotFireRate_Desc".Translate(), 5391);
                yield return new StatDrawEntry(StatCategoryDefOf.Weapon_Ranged, "BurstShotCount".Translate(),
                    verb.burstShotCount.ToString(), "Stat_Thing_Weapon_BurstShotCount_Desc".Translate(), 5390);
            }

            yield return new StatDrawEntry(StatCategoryDefOf.Weapon_Ranged, "Range".Translate(),
                verb.range.ToString("F0"), "Stat_Thing_Weapon_Range_Desc".Translate(), 5380);
            yield return new StatDrawEntry(StatCategoryDefOf.Weapon_Ranged, "RangedWarmupTime".Translate(),
                verb.warmupTime.ToString("F2") + " s", "Stat_Thing_Weapon_RangedWarmupTime_Desc".Translate(), 3550);

            var req = StatRequest.For(this);
            foreach (var stat in new[]
            {
                StatDefOf.AccuracyTouch,
                StatDefOf.AccuracyShort,
                StatDefOf.AccuracyMedium,
                StatDefOf.AccuracyLong,
                StatDefOf.RangedWeapon_Cooldown
            })
            {
                if (stat == null || stat.Worker.IsDisabledFor(this)) continue;
                yield return new StatDrawEntry(StatCategoryDefOf.Weapon_Ranged, stat, this.GetStatValue(stat), req);
            }
        }
    }

    public class CompProperties_TechnoWeaponCopy : CompProperties
    {
        public CompProperties_TechnoWeaponCopy() => compClass = typeof(CompTechnoWeaponCopy);
    }

    public class CompTechnoWeaponCopy : ThingComp
    {
        private ThingDef template;
        private int power;
        private float cooldown, touch, near, medium, far;
        internal ThingDef Template => template;

        internal void Capture(Thing source, int rank)
        {
            template = source.def;
            power = Mathf.Clamp(rank, 0, 8);
            cooldown = source.GetStatValue(StatDefOf.RangedWeapon_Cooldown) * (1 - .04f * power);
            float aim = 1 + .02f * power;
            touch = source.GetStatValue(StatDefOf.AccuracyTouch) * aim;
            near = source.GetStatValue(StatDefOf.AccuracyShort) * aim;
            medium = source.GetStatValue(StatDefOf.AccuracyMedium) * aim;
            far = source.GetStatValue(StatDefOf.AccuracyLong) * aim;
            SetVerb();
        }

        private void SetVerb()
        {
            var model = template?.Verbs.FirstOrDefault();
            var verb = parent.TryGetComp<CompEquippable>()?.PrimaryVerb;
            if (model == null || verb == null) return;
            int clampedPower = Mathf.Clamp(power, 0, 8);
            var copy = parent.def.Verbs[0].MemberwiseClone();
            copy.defaultProjectile = model.defaultProjectile;
            copy.range = model.range * (1 + .04f * clampedPower);
            copy.warmupTime = model.warmupTime * (1 - .04f * clampedPower);
            copy.burstShotCount = Mathf.Max(1, Mathf.RoundToInt(model.burstShotCount * (1 + .04f * clampedPower)));
            copy.ticksBetweenBurstShots = Mathf.Max(1, Mathf.RoundToInt(model.ticksBetweenBurstShots * (1 - .04f * clampedPower)));
            copy.soundCast = model.soundCast;
            verb.verbProps = copy;
        }

        public override float GetStatOffset(StatDef stat)
        {
            if (template == null) return 0f;
            float value;
            if (stat == StatDefOf.RangedWeapon_DamageMultiplier) value = 1 + .04f * Mathf.Clamp(power, 0, 8);
            else if (stat == StatDefOf.RangedWeapon_Cooldown) value = cooldown;
            else if (stat == StatDefOf.AccuracyTouch) value = touch;
            else if (stat == StatDefOf.AccuracyShort) value = near;
            else if (stat == StatDefOf.AccuracyMedium) value = medium;
            else if (stat == StatDefOf.AccuracyLong) value = far;
            else return 0f;
            return value - stat.Worker.GetBaseValueFor(StatRequest.For(parent));
        }

        public override string TransformLabel(string label) => template == null ? label : template.LabelCap + " (" + label + ")";

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Defs.Look(ref template,"TM_weaponTemplate");
            Scribe_Values.Look(ref power,"TM_copyPower");
            Scribe_Values.Look(ref cooldown,"TM_copyCooldown");
            Scribe_Values.Look(ref touch,"TM_copyTouch");
            Scribe_Values.Look(ref near,"TM_copyShort");
            Scribe_Values.Look(ref medium,"TM_copyMedium");
            Scribe_Values.Look(ref far,"TM_copyLong");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
                LongEventHandler.ExecuteWhenFinished(Restore);
        }

        private void Restore()
        {
            if (template != null) SetVerb();
            else if (parent.ParentHolder is Pawn_EquipmentTracker equipment)
                equipment.pawn.GetCompAbilityUserMagic()?.RestoreTechnoWeapon(parent);
        }
    }
}
