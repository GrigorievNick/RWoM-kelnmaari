using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace TorannMagic.Odyssey
{
    public enum SiphonSourceMode
    {
        Both,
        AetherOnly,
        MagesOnly
    }

    public class CompProperties_ManaSiphon : CompProperties
    {
        public CompProperties_ManaSiphon() { compClass = typeof(CompManaSiphon); }
    }

    // Hidden overflow holds only the paid remainder of an already-started donation.
    public class CompManaSiphon : ThingComp, AetherFlow.IAetherPipeConsumer
    {
        public const float BufferCapacity = 100f;
        public const float AetherHarvestThreshold = 0.15f;
        public const float AetherMinDensityAfterDrain = 0.05f;
        public const int AetherHarvestInterval = 60;
        private float personalReserve = .2f, maximumDonation = .8f;
        private float bufferedMana;
        private int nextDonationTick = -1;
        private int nextDrainTick = -1;
        private bool donating;
        private SiphonSourceMode sourceMode = SiphonSourceMode.Both;
        private float lastAetherDensity;
        private float lastAetherHarvested;
        private float lastPipeAetherReceived;
        private int lastPipeAetherTick = -9999;
        public float BufferedMana => bufferedMana;
        public float PersonalReserve { get => personalReserve; set => personalReserve = Fraction(value, 0f, 1f, .2f); }
        public float MaximumDonation { get => maximumDonation; set => maximumDonation = Fraction(value, 0f, 1f, .8f); }
        public SiphonSourceMode SourceMode { get => sourceMode; set => sourceMode = Enum.IsDefined(typeof(SiphonSourceMode), value) ? value : SiphonSourceMode.Both; }
        public bool AetherModeAvailable => AetherFlow.AetherFlowToggleUtility.IsEnabled;
        public bool AetherHarvestAllowed => AetherModeAvailable && SourceMode != SiphonSourceMode.MagesOnly;
        public bool MageDonationAllowed => !AetherModeAvailable || SourceMode != SiphonSourceMode.AetherOnly;
        public bool CanAcceptFromPipe =>
            AetherHarvestAllowed
            && !donating
            && parent != null
            && parent.Spawned
            && !parent.Destroyed
            && parent.Faction?.IsPlayer == true
            && parent.GetComp<CompFlickable>()?.SwitchIsOn != false
            && parent.Map?.GetComponent<MapComponent_ManaNetwork>() != null
            && Tanks.Any(t => Room(t) > .0001f);

        public float AcceptFluidFromPipe(int impuritySlot, float offeredPipeUnits)
        {
            if (impuritySlot >= 0 || !AetherHarvestAllowed || donating || !CompMagofuelReservoir.PositiveFinite(offeredPipeUnits))
                return 0f;
            if (parent == null || !parent.Spawned || parent.Destroyed || parent.Faction?.IsPlayer != true ||
                parent.GetComp<CompFlickable>()?.SwitchIsOn == false || parent.Map?.GetComponent<MapComponent_ManaNetwork>() == null)
                return 0f;
            var tanks = Tanks;
            if (tanks == null || tanks.Count == 0) return 0f;
            float remaining = offeredPipeUnits;
            float stored = 0f;
            for (int i = 0; i < tanks.Count && remaining > .0001f; i++)
            {
                var tank = tanks[i].parent.GetComp<CompMagofuelReservoir>();
                if (tank == null) continue;
                float amt = Math.Min(remaining, Room(tanks[i]));
                if (amt <= .0001f || !tank.CanReceiveSiphonMana(amt)) continue;
                tank.ReceiveSiphonMana(amt);
                stored += amt;
                remaining -= amt;
            }
            if (stored > .0001f)
            {
                int now = Find.TickManager?.TicksGame ?? 0;
                lastPipeAetherReceived = stored;
                lastPipeAetherTick = now;
                parent.GetComp<CompCrystalGlow>()?.NotifyTransfer(stored, now);
                NotifyRelayTransfer(stored, now);
            }
            return stored;
        }
        static float Fraction(float value, float min, float max, float fallback) => float.IsNaN(value) || float.IsInfinity(value) ? fallback : Math.Max(min, Math.Min(max, value));
        CompManaNetworkEndpoint Endpoint => parent.GetComp<CompManaNetworkEndpoint>();
        List<CompManaNetworkEndpoint> Tanks => parent.Map.GetComponent<MapComponent_ManaNetwork>().SiphonTanks(Endpoint);
        static float Room(CompManaNetworkEndpoint endpoint)
        {
            var tank = endpoint.parent.GetComp<CompMagofuelReservoir>();
            float target = endpoint.ManaMode == ManaNetworkMode.Receive ? endpoint.ManaTarget : 1f;
            return Math.Min(tank.SiphonRoom, Math.Max(0f, tank.Props.manaCapacity * target - tank.StoredMana));
        }
        public Need_Mana DonationNeed(Pawn pawn, bool requirePosition = false)
        {
            if (!MageDonationAllowed ||
                parent == null || !parent.Spawned || parent.Destroyed || parent.Faction == null || !parent.Faction.IsPlayer ||
                parent.GetComp<CompFlickable>()?.SwitchIsOn == false || pawn == null || !pawn.Spawned || pawn.Map != parent.Map ||
                pawn.Faction != parent.Faction || pawn.Dead || pawn.Downed || pawn.Drafted || pawn.InMentalState || !pawn.Awake() ||
                pawn.GetPosture() != PawnPosture.Standing || pawn.needs == null ||
                (requirePosition && pawn.Position != parent.InteractionCell)) return null;
            var work = DefDatabase<WorkTypeDef>.GetNamedSilentFail("TM_Magic");
            if (work == null || pawn.workSettings == null || !pawn.workSettings.EverWork || pawn.workSettings.GetPriority(work) <= 0) return null;
            var magic = pawn.GetCompAbilityUserMagic();
            if (magic == null || !magic.SetIsMagicUser() || !magic.IsMagicUser) return null;
            var need = magic.Mana;
            return need != null && need.GetType() == typeof(Need_Mana) && CompMagofuelReservoir.PositiveFinite(need.MaxLevel) &&
                CompMagofuelReservoir.PositiveFinite(need.CurLevel) && need.CurLevel <= UnityEngine.Mathf.Max(2f * magic.maxMP, need.MaxLevel) ? need : null;
        }
        public bool CanBeginDonation(Pawn pawn, bool requirePosition = false)
        {
            var need = DonationNeed(pawn, requirePosition);
            return need != null && need.CurLevel + .000001f >= need.MaxLevel &&
                CanContinueDonation(pawn, need.MaxLevel, 0f, requirePosition);
        }
        float Allowance(Need_Mana need, float startCapacity, float paidThisVisit) =>
            Math.Min(.01f, Math.Min(need.CurLevel - need.MaxLevel * PersonalReserve, startCapacity * MaximumDonation - paidThisVisit));
        public bool CanContinueDonation(Pawn pawn, float startCapacity, float paidThisVisit, bool requirePosition = true)
        {
            var need = DonationNeed(pawn, requirePosition);
            return need != null && PersonalReserve < 1f && CompMagofuelReservoir.PositiveFinite(startCapacity) && paidThisVisit >= 0f &&
                !float.IsInfinity(paidThisVisit) && Allowance(need, startCapacity, paidThisVisit) > .000001f && Tanks.Any(t => Room(t) > .0001f);
        }
        // Returns actual personal mana paid. Tanks receive first; the paid remainder
        // of the pulse may enter the hidden buffer, never a new pulse into full tanks.
        public float Donate(Pawn pawn, float startCapacity, float paidThisVisit)
        {
            int now = Find.TickManager.TicksGame;
            if (donating || now < 0 || now < nextDonationTick) return 0f;
            if (bufferedMana > 0f) DrainBuffer();
            if (bufferedMana > 0f || !CanContinueDonation(pawn, startCapacity, paidThisVisit)) return 0f;
            nextDonationTick = now + 60;
            donating = true;
            try
            {
                var need = DonationNeed(pawn, true);
                float debit = Allowance(need, startCapacity, paidThisVisit);
                float remaining = debit * 100f;
                var allocations = new List<KeyValuePair<CompMagofuelReservoir, float>>();
                foreach (var endpoint in Tanks)
                {
                    var tank = endpoint.parent.GetComp<CompMagofuelReservoir>();
                    float amount = Math.Min(remaining, Room(endpoint));
                    if (!tank.CanReceiveSiphonMana(amount)) continue;
                    allocations.Add(new KeyValuePair<CompMagofuelReservoir, float>(tank, amount));
                    remaining -= amount;
                    if (remaining <= 0f) break;
                }
                if (allocations.Count == 0 || remaining > BufferCapacity - bufferedMana ||
                    !CompMagofuelReservoir.TryPayPersonalMana(pawn, need, debit)) return 0f;
                // Native need setter and native tank credits have no callbacks. The whole
                // allocation is committed on the game thread without topology interleaving.
                foreach (var allocation in allocations) allocation.Key.ReceiveSiphonMana(allocation.Value);
                bufferedMana += remaining;
                parent.GetComp<CompCrystalGlow>()?.NotifyTransfer(debit * 100f, now);
                parent.GetComp<CompCrystalGlow>()?.NotifyService(now, 60);
                NotifyRelayTransfer(debit * 100f - remaining, now);
                return debit;
            }
            finally { donating = false; }
        }
        public override void CompTick()
        {
            base.CompTick();
            if (bufferedMana > 0f) DrainBuffer();
            if (AetherHarvestAllowed && parent != null && parent.Spawned && parent.IsHashIntervalTick(AetherHarvestInterval))
            {
                TryHarvestAmbientAether();
            }
        }

        private void TryHarvestAmbientAether()
        {
            if (donating || parent.Destroyed || parent.Faction?.IsPlayer != true ||
                parent.GetComp<CompFlickable>()?.SwitchIsOn == false || parent.Map == null)
            {
                lastAetherHarvested = 0f;
                return;
            }
            var flow = AetherFlow.MapComponent_AetherFlow.For(parent.Map);
            var solver = flow?.Solver;
            if (solver == null || !solver.InBounds(parent.Position.x, parent.Position.z))
            {
                lastAetherDensity = 0f;
                lastAetherHarvested = 0f;
                return;
            }
            int idx = solver.CellToIndex(parent.Position.x, parent.Position.z);
            float density = solver.SampleIndex(idx).Density;
            lastAetherDensity = density;
            if (density < AetherHarvestThreshold)
            {
                lastAetherHarvested = 0f;
                return;
            }
            var net = parent.Map.GetComponent<MapComponent_ManaNetwork>();
            if (net == null) return;
            var tanks = net.SiphonTanks(Endpoint);
            if (tanks == null || tanks.Count == 0)
            {
                lastAetherHarvested = 0f;
                return;
            }

            float want = Mathf.Clamp(density * 2.0f, 0.25f, 3.0f);
            float stored = 0f;
            for (int i = 0; i < tanks.Count && want > 0.001f; i++)
            {
                var tank = tanks[i].parent.GetComp<CompMagofuelReservoir>();
                if (tank == null) continue;
                float amt = Math.Min(want, Room(tanks[i]));
                if (amt <= 0.001f || !tank.CanReceiveSiphonMana(amt)) continue;
                tank.ReceiveSiphonMana(amt);
                stored += amt;
                want -= amt;
            }
            lastAetherHarvested = stored;
            if (stored > 0.001f)
            {
                float drain = Math.Min(Math.Max(0f, density - AetherMinDensityAfterDrain), 0.02f * stored);
                if (drain > 0.0001f)
                    solver.ConsumeDensityImmediate(idx, drain);
                int now = Find.TickManager?.TicksGame ?? 0;
                parent.GetComp<CompCrystalGlow>()?.NotifyTransfer(stored, now);
                NotifyRelayTransfer(stored, now);
            }
        }
        public float DrainBuffer()
        {
            int now = Find.TickManager.TicksGame;
            // Check the saved deadline before any topology work. A load never catches up.
            if (donating || now < 0 || now < nextDrainTick || bufferedMana <= 0f) return 0f;
            nextDrainTick = now + 60;
            if (!parent.Spawned || parent.Destroyed || parent.Faction?.IsPlayer != true ||
                parent.GetComp<CompFlickable>()?.SwitchIsOn == false) return 0f;
            donating = true;
            try
            {
                float transferred = 0f;
                foreach (var endpoint in Tanks)
                {
                    var tank = endpoint.parent.GetComp<CompMagofuelReservoir>();
                    float amount = Math.Min(Math.Min(bufferedMana, MapComponent_ManaNetwork.ManaBudget - transferred), Room(endpoint));
                    if (!tank.CanReceiveSiphonMana(amount) || !(bufferedMana - amount < bufferedMana)) continue;
                    bufferedMana -= amount;
                    tank.ReceiveSiphonMana(amount);
                    transferred += amount;
                    if (bufferedMana <= 0f || transferred >= MapComponent_ManaNetwork.ManaBudget) break;
                }
                if (transferred > 0f)
                {
                    parent.GetComp<CompCrystalGlow>()?.NotifyTransfer(transferred, now);
                    parent.GetComp<CompCrystalGlow>()?.NotifyService(now, 60);
                    NotifyRelayTransfer(transferred, now);
                }
                return transferred;
            }
            finally { donating = false; }
        }
        void NotifyRelayTransfer(float amount, int now)
        {
            if (!CompMagofuelReservoir.PositiveFinite(amount)) return;
            // One transaction-time graph query, never a render/tick polling query.
            foreach (var beacon in parent.Map.GetComponent<MapComponent_ManaNetwork>().GetConnectedBeacons(Endpoint))
                beacon.parent.GetComp<CompCrystalGlow>()?.NotifyTransfer(amount, now);
        }
        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref personalReserve, "TM_siphonPersonalReserve", .2f);
            Scribe_Values.Look(ref maximumDonation, "TM_siphonMaximumDonation", .8f);
            Scribe_Values.Look(ref nextDonationTick, "TM_siphonNextDonationTick", -1);
            Scribe_Values.Look(ref bufferedMana, "TM_siphonBufferedMana", 0f);
            Scribe_Values.Look(ref nextDrainTick, "TM_siphonNextDrainTick", -1);
            Scribe_Values.Look(ref sourceMode, "TM_siphonSourceMode", SiphonSourceMode.Both);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                PersonalReserve = personalReserve; MaximumDonation = maximumDonation; SourceMode = sourceMode; donating = false;
                // Preserve legitimate paid overflow if a future balance patch lowers capacity.
                if (bufferedMana < 0f || float.IsNaN(bufferedMana) || float.IsInfinity(bufferedMana)) bufferedMana = 0f;
            }
        }
        static string SourceModeLabel(SiphonSourceMode mode) => ("TM_SiphonSourceMode" + mode).Translate();
        public override string CompInspectStringExtra()
        {
            if (!AetherModeAvailable)
            {
                string legacy = "TM_SiphonInspect".Translate(PersonalReserve.ToString("P0"), MaximumDonation.ToString("P0"));
                legacy += "\n" + "TM_SiphonNeedsFullMana".Translate();
                if (parent.Spawned && !Tanks.Any(t => Room(t) > .0001f)) legacy += "\n" + "TM_SiphonNoTanks".Translate();
                return legacy;
            }

            string text = "TM_SiphonSourceModeLabel".Translate(SourceModeLabel(SourceMode));
            if (AetherHarvestAllowed)
            {
                text += "\n" + "TM_SiphonAetherInspect".Translate(lastAetherDensity.ToString("0.00"), lastAetherHarvested.ToString("0.##"));
                if (Find.TickManager != null && Find.TickManager.TicksGame - lastPipeAetherTick <= 300)
                    text += "\n" + "TM_SiphonPipeInspect".Translate(lastPipeAetherReceived.ToString("0.##"));
            }
            if (MageDonationAllowed)
            {
                text += "\n" + "TM_SiphonInspect".Translate(PersonalReserve.ToString("P0"), MaximumDonation.ToString("P0"));
                text += "\n" + "TM_SiphonNeedsFullMana".Translate();
            }
            if (parent.Spawned && !Tanks.Any(t => Room(t) > .0001f)) text += "\n" + "TM_SiphonNoTanks".Translate();
            return text;
        }
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (parent.Faction?.IsPlayer != true) yield break;
            if (AetherModeAvailable)
            {
                yield return new Command_Action
                {
                    defaultLabel = "TM_SiphonSourceModeLabel".Translate(SourceModeLabel(SourceMode)),
                    defaultDesc = "TM_SiphonSourceModeDesc".Translate(),
                    icon = ContentFinder<Texture2D>.Get("UI/transfermana"),
                    action = () =>
                    {
                        var options = new List<FloatMenuOption>();
                        foreach (SiphonSourceMode mode in Enum.GetValues(typeof(SiphonSourceMode)))
                        {
                            var selected = mode;
                            options.Add(new FloatMenuOption(SourceModeLabel(mode), () => SourceMode = selected));
                        }
                        Find.WindowStack.Add(new FloatMenu(options));
                    }
                };
            }
            if (MageDonationAllowed)
            {
                yield return Setting("TM_SiphonReserve", PersonalReserve, 0, 10, value => PersonalReserve = value);
                yield return Setting("TM_SiphonDonation", MaximumDonation, 0, 10, value => MaximumDonation = value);
            }
        }
        static Command_Action Setting(string key, float current, int min, int max, Action<float> set) => new Command_Action
        {
            defaultLabel = (key + "Label").Translate(current.ToString("P0")),
            defaultDesc = (key + "Desc").Translate(),
            icon = ContentFinder<Texture2D>.Get("UI/transfermana"),
            action = () =>
            {
                var options = new List<FloatMenuOption>();
                for (int i = min; i <= max; i++) { float value = i / 10f; options.Add(new FloatMenuOption(value.ToString("P0"), () => set(value))); }
                Find.WindowStack.Add(new FloatMenu(options));
            }
        };
    }
}
