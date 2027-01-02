using System.Linq;
using TorannMagic.ClassProgression;
using Verse;

namespace TorannMagic
{
    public class Verb_DispelStoneskin : Verb_SpiritTargetable
    {
        protected override bool ApplyHostedEffect()
        {
            var owner = SpiritRebirthCasting.SkillOwner(CasterPawn,Ability);
            var comp = owner?.GetCompAbilityUserMagic();
            if (comp == null) return false;
            var recipients = comp.StoneskinPawns;
            string mastery = SpellMastery.ActiveIdForDefName(owner, "TM_DispelStoneskin");
            bool dispelled = false;
            foreach (var recipient in recipients.ToArray())
            {
                var ward = recipient.health.hediffSet.GetFirstHediffOfDef(TorannMagicDefOf.TM_StoneskinHD);
                var actualOwner = ward?.TryGetComp<HediffComp_Stoneskin>()?.Owner;
                if (ward != null && (actualOwner == null || actualOwner == owner))
                {
                    recipient.health.RemoveHediff(ward);
                    dispelled = true;
                    if (mastery == "dispel_ward_refund" && comp.Mana != null)
                        comp.Mana.CurLevel = UnityEngine.Mathf.Min(comp.Mana.MaxLevel, comp.Mana.CurLevel + 0.10f);
                    else if (mastery == "dispel_ward_swift")
                    {
                        var inj = recipient.health?.hediffSet?.hediffs.OfType<Hediff_Injury>().FirstOrDefault(h => h.CanHealNaturally());
                        inj?.Heal(6f);
                    }
                    else if (mastery == "dispel_ward_ley" && recipient.Spawned && recipient.Map != null)
                    {
                        AetherFlow.MapComponent_AetherFlow.For(recipient.Map)?.InjectAetherAt(
                            recipient.Position, 0.40f, AetherFlow.TMAetherImpurityRegistry.SlotAnimaGrace, 0.60f);
                    }
                }
                recipients.RemoveAll(p => p == recipient);
            }
            return dispelled;
        }

        protected override bool TryCastShot()
        {
            ApplyHostedEffect();
            PostCastShot(false,out bool fired);
            return fired;
        }
    }
}
