using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using AbilityUser;
using Verse;


namespace TorannMagic
{
    public class Verb_DismissEarthSprites : ClassProgression.Verb_SpiritTargetable
    {
        protected override bool ApplyHostedEffect()
        {
            var owner = ClassProgression.SpiritRebirthCasting.SkillOwner(CasterPawn, Ability);
            var comp = owner?.GetCompAbilityUserMagic();
            if (comp == null || comp.earthSpriteType == 0) return false;
            Map spriteMap = comp.earthSpriteMap;
            IntVec3 spriteCell = comp.earthSprites;
            string mastery = ClassProgression.SpellMastery.ActiveIdForDefName(owner, "TM_DismissEarthSprites");
            comp.ClearEarthSprites();
            if (mastery == "dismiss_sprites_refund" && comp.Mana != null)
                comp.Mana.CurLevel = UnityEngine.Mathf.Min(comp.Mana.MaxLevel, comp.Mana.CurLevel + 0.25f);
            else if (mastery == "dismiss_sprites_swift" && owner.needs?.rest != null)
                owner.needs.rest.CurLevel += 0.08f;
            else if (mastery == "dismiss_sprites_ley" && spriteMap != null && spriteCell.IsValid && spriteCell.InBounds(spriteMap))
                AetherFlow.MapComponent_AetherFlow.For(spriteMap)?.InjectAetherAt(
                    spriteCell, 0.55f, AetherFlow.TMAetherImpurityRegistry.SlotAnimaGrace, 0.65f);
            return true;
        }

        protected override bool TryCastShot()
        {
            if (!ApplyHostedEffect())
                Messages.Message("TM_NoSpritesToDismiss".Translate(CasterPawn.LabelShort), MessageTypeDefOf.RejectInput);
            PostCastShot(false, out bool fired);
            return fired;
        }
    }
}
