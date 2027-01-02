namespace TorannMagic
{
    public class Verb_DismissGuardianSpirit : ClassProgression.Verb_SpiritTargetable
    {
        protected override bool TryCastShot()
        {
            burstShotsLeft = 0;
            var body = CasterPawn;
            var owner = ClassProgression.SpiritRebirthCasting.SkillOwner(body,Ability);
            var comp = owner?.GetCompAbilityUserMagic();
            bool ok = body?.Spawned == true && currentTarget.Pawn == body &&
                ClassProgression.ShamanLifecycle.ReleaseGuardian(comp);
            if (ok && comp != null)
            {
                string dm = ClassProgression.SpellMastery.ActiveIdForDefName(owner, "TM_DismissGuardianSpirit");
                if (dm == "dismiss_guard_refund" && comp.Mana != null)
                    comp.Mana.CurLevel = UnityEngine.Mathf.Min(comp.Mana.MaxLevel, comp.Mana.CurLevel + 0.20f);
                else if (dm == "dismiss_guard_swift" && owner.needs?.rest != null)
                    owner.needs.rest.CurLevel += 0.10f;
            }
            return ok;
        }
    }
}
