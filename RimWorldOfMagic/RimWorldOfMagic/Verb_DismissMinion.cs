using System.Linq;
using RimWorld;
using Verse;

namespace TorannMagic
{
    public class Verb_DismissMinion : ClassProgression.Verb_SpiritTargetable
    {
        internal static TMPawnSummoned OldestOwned(CompAbilityUserMagic owner, bool allowMissingOwner = false)
            => owner?.summonedMinions?.OfType<TMPawnSummoned>().FirstOrDefault(p => !p.Dead && !p.Destroyed &&
                p.Temporary && p.TicksLeft > 1 && (p.Spawner == owner.Pawn || (allowMissingOwner && p.Spawner == null)));

        protected override bool TryCastShot()
        {
            var owner = CasterPawn?.GetCompAbilityUserMagic();
            if (currentTarget.Pawn == CasterPawn && owner?.IsMagicUser == true && !Dismiss(owner, true))
                Messages.Message("TM_NoMinionToDismiss".Translate(CasterPawn.LabelShort), MessageTypeDefOf.RejectInput);
            return true;
        }

        protected override bool ApplyHostedEffect()
        {
            if (currentTarget.Pawn != CasterPawn || !(Ability is MagicAbility power)) return false;
            return Dismiss(power.MagicUser, false);
        }

        private static bool Dismiss(CompAbilityUserMagic owner, bool allowMissingOwner)
        {
            string mastery = ClassProgression.SpellMastery.ActiveIdForDefName(owner?.Pawn, "TM_DismissMinion");
            if (mastery == "dismiss_minion_purge")
            {
                var all = owner?.summonedMinions?.OfType<TMPawnSummoned>().Where(p => !p.Dead && !p.Destroyed &&
                    p.Temporary && p.TicksLeft > 1 && (p.Spawner == owner.Pawn || (allowMissingOwner && p.Spawner == null))).ToList();
                if (all == null || all.Count == 0) return false;
                foreach (var m in all) m.TicksLeft = 1;
                return true;
            }
            var minion = OldestOwned(owner, allowMissingOwner);
            if (minion == null) return false;
            if (mastery == "dismiss_minion_void" && minion.Spawned && minion.Map != null)
                AetherFlow.MapComponent_AetherFlow.For(minion.Map)?.InjectAetherAt(
                    minion.Position, 0.45f, AetherFlow.TMAetherImpurityRegistry.SlotVoidHaze, 0.62f);
            minion.TicksLeft = 1;
            if (mastery == "dismiss_minion_reclaim" && owner.Mana != null)
                owner.Mana.CurLevel = UnityEngine.Mathf.Min(owner.Mana.MaxLevel, owner.Mana.CurLevel + 0.15f);
            return true;
        }
    }
}
