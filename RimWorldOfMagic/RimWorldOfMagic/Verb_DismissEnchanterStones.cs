using System.Linq;
using TorannMagic.ClassProgression;
using Verse;

namespace TorannMagic
{
    public class Verb_DismissEnchanterStones : Verb_SpiritTargetable
    {
        protected override bool TryCastShot()
        {
            burstShotsLeft = 0;
            var body = CasterPawn;
            var magic = SpiritRebirthCasting.SkillOwner(body, Ability)?.GetCompAbilityUserMagic();
            if (currentTarget.Pawn != body || magic == null) return false;
            var oldest = magic.enchanterStones?.FirstOrDefault(s => !s.DestroyedOrNull());
            if (oldest == null) return false;
            oldest.Destroy(DestroyMode.Vanish);
            magic.SyncEnchanterStoneControl();
            if (SpellMastery.ActiveIdForDefName(magic.Pawn, "TM_DismissEnchanterStones") == "disstone_refund" && magic.Mana != null)
                magic.Mana.CurLevel = UnityEngine.Mathf.Min(magic.Mana.MaxLevel, magic.Mana.CurLevel + 0.15f);
            return true;
        }
    }
}
