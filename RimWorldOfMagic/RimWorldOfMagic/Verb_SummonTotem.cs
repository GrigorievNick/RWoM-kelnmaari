using AbilityUser;
using RimWorld;
using UnityEngine;
using Verse;

namespace TorannMagic
{
    public abstract class Verb_SummonTotem : ClassProgression.Verb_SpiritTargetable
    {
        protected abstract ThingDef TotemDef { get; }
        protected virtual ThingDef Material => null;
        protected virtual FleckDef SummonFleck => FleckDefOf.DustPuffThick;

        internal bool HasValidLandingCell(IntVec3 target, Map map) => LandingCell(target, map).IsValid;

        private IntVec3 LandingCell(IntVec3 target, Map map)
        {
            if (map == null || TotemDef == null) return IntVec3.Invalid;
            foreach (var cell in GenRadial.RadialCellsAround(target, 2f, true))
            {
                if (!Compatibility.AbilityTargeting.CanDeployStructure(map, cell, TotemDef) || cell.GetItemCount(map) != 0)
                    continue;
                return cell;
            }
            return IntVec3.Invalid;
        }

        public override bool ValidateTarget(LocalTargetInfo target, bool showMessages = true)
        {
            var map = CasterPawn?.Map;
            if (!target.IsValid || target.HasThing || map == null || !LandingCell(target.Cell, map).IsValid)
            {
                if (showMessages)
                    Messages.Message("InvalidSummon".Translate(), MessageTypeDefOf.RejectInput, historical: false);
                return false;
            }
            return base.ValidateTarget(target, showMessages);
        }

        public override bool CanHitTargetFrom(IntVec3 root, LocalTargetInfo target)
        {
            var map = CasterPawn?.Map;
            return map != null && !target.HasThing && target.IsValid && target.Cell.InBounds(map) &&
                !target.Cell.Fogged(map) && (root - target.Cell).LengthHorizontal < Compatibility.AbilityTargeting.EffectiveRange(this) &&
                (!Compatibility.AbilityTargeting.RequiresLineOfSight(this) || TryFindShootLineFromTo(root, target, out _)) &&
                LandingCell(target.Cell, map).IsValid;
        }

        protected override bool TryCastShot()
        {
            burstShotsLeft = 0;
            var body = CasterPawn;
            var owner = ClassProgression.SpiritRebirthCasting.SkillOwner(body, Ability);
            if (body?.Spawned != true || owner == null || !CanHitTargetFrom(body.Position, currentTarget)) return false;
            var map = body.Map;
            var cell = LandingCell(currentTarget.Cell, map);
            int power = Mathf.Clamp(TM_Calc.GetSkillPowerLevel(owner, TorannMagicDefOf.TM_Totems), 0, 5);
            int versatility = Mathf.Clamp(TM_Calc.GetSkillVersatilityLevel(owner, TorannMagicDefOf.TM_Totems), 0, 5);
            string baseMastery = ClassProgression.SpellMastery.ActiveIdForDefName(owner, "TM_Totems");
            string specificMastery = ClassProgression.SpellMastery.ActiveIdForDefName(owner, (Ability?.Def as TMAbilityDef)?.defName);
            if (baseMastery == "totems_master") power += 1;
            float durMult = 1f;
            if (baseMastery == "totems_artisan") durMult *= 1.35f;
            else if (baseMastery == "totems_ley") durMult *= 1.15f;
            if (specificMastery == "toteml_endure" || specificMastery == "toteme_endure" || specificMastery == "totemh_endure") durMult *= 1.40f;
            else if (specificMastery == "toteml_wild" || specificMastery == "toteme_wild" || specificMastery == "totemh_anima") durMult *= 1.25f;
            var spawned = TM_Action.SingleSpawnLoop(body, new SpawnThings { def = TotemDef, spawnCount = 1 }, cell, map,
                Mathf.RoundToInt((2500 + 375 * versatility) * durMult), true, false, body.Faction, false, Material);
            if (!(spawned is Building totem) || !totem.Spawned) return false;
            if (baseMastery == "totems_ley")
                AetherFlow.MapComponent_AetherFlow.For(map)?.InjectAetherAt(cell, 0.50f, AetherFlow.TMAetherImpurityRegistry.SlotAnimaGrace, 0.65f);
            Configure(totem, owner, power, versatility);
            for (int i = 0; i < 3; i++)
            {
                var pos = totem.DrawPos;
                pos.x += Rand.Range(-.5f, .5f);
                pos.z += Rand.Range(-.5f, .5f);
                TM_MoteMaker.ThrowGenericFleck(SummonFleck, pos, map, Rand.Range(.6f, SummonFleck == FleckDefOf.DustPuffThick ? 1f : .8f), .1f, .05f, .05f, 0, 0, 0, Rand.Range(0, 360));
                FleckMaker.ThrowSmoke(pos, map, Rand.Range(.8f, 1.2f));
            }
            return true;
        }

        protected abstract void Configure(Building totem, Pawn owner, int power, int versatility);
    }
}
