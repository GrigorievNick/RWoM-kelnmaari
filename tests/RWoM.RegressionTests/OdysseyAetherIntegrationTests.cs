using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using RimWorld;
using RimWorld.Planet;
using TorannMagic;
using TorannMagic.AetherFlow;
using TorannMagic.ModOptions;
using TorannMagic.Odyssey;
using Verse;

namespace RWoM.RegressionTests;

internal static class OdysseyAetherIntegrationTests
{
    public static IEnumerable<TestCase> Cases()
    {
        yield return new("Odyssey.Aether.SiphonSourceModeScribeAndLegacyFallback", SiphonSourceModeAndLegacy);
        yield return new("Odyssey.Aether.SiphonAmbientHarvestAndDrain", SiphonAmbientHarvest);
        yield return new("Odyssey.Aether.SiphonPipeConsumerAndNetwork", SiphonPipeConsumer);
        yield return new("Odyssey.Aether.ReservoirPureAetherSynthesisAndLegacy", ReservoirPureAetherSynthesis);
        yield return new("Odyssey.Aether.ReservoirPipeConsumerAndIsolation", ReservoirPipeConsumer);
    }

    static void Set(object obj, string name, object? value)
    {
        for (Type? t = obj.GetType(); t != null; t = t.BaseType)
        {
            var field = t.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field != null) { field.SetValue(obj, value); return; }
        }
        throw new InvalidOperationException($"Field '{name}' not found on {obj.GetType().FullName}");
    }

    static void Near(float expected, float actual, string why, float tol = 0.001f)
    {
        if (Math.Abs(expected - actual) > tol)
            throw new InvalidOperationException($"{why}: expected {expected}, got {actual}");
    }

    sealed class Sandbox : IDisposable
    {
        private readonly Game? prevGame = Current.Game;
        private readonly LoadedLanguage? prevActiveLang = LanguageDatabase.activeLanguage;
        private readonly LoadedLanguage? prevDefaultLang = LanguageDatabase.defaultLanguage;
        private readonly bool prevEnable;
        private readonly bool prevHardcore;
        private readonly float prevViscosity;
        private readonly CultureInfo prevCulture = CultureInfo.CurrentCulture;

        public readonly Game Game;
        public readonly Map Map;
        public readonly Faction Player;
        public readonly MapComponent_ManaNetwork Net;
        public readonly MapComponent_AetherFlow Flow;

        public Sandbox(bool enableAetherFlow = true)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            var lang = (LoadedLanguage)RuntimeHelpers.GetUninitializedObject(typeof(LoadedLanguage));
            lang.folderName = "English";
            Set(lang, "dataIsLoaded", true);
            Set(lang, "workerInt", new LanguageWorker_English());
            Set(lang, "keyedReplacements", new Dictionary<string, LoadedLanguage.KeyedReplacement>());
            LanguageDatabase.activeLanguage = LanguageDatabase.defaultLanguage = lang;

            Settings.Instance ??= new Settings();
            prevEnable = Settings.Instance.enableAetherFlow;
            prevHardcore = Settings.Instance.hardcoreAetherConservation;
            prevViscosity = Settings.Instance.aetherViscosity;

            Settings.Instance.enableAetherFlow = enableAetherFlow;
            Settings.Instance.hardcoreAetherConservation = false;
            Settings.Instance.aetherViscosity = 1.0f;

            Game = (Game)RuntimeHelpers.GetUninitializedObject(typeof(Game));
            Set(Game, "tickManager", new TickManager());
            Set(Game, "uniqueIDsManager", new UniqueIDsManager());
            Set(Game, "maps", new List<Map>());
            Set(Game.tickManager, "ticksGameInt", 600);
            Game.tickManager.gameStartAbsTick = 600;

            var world = (World)RuntimeHelpers.GetUninitializedObject(typeof(World));
            world.info = new WorldInfo { seedString = "odyssey-aether-test" };
            world.worldPawns = new WorldPawns();
            world.factionManager = new FactionManager();
            Player = new Faction { def = new FactionDef { isPlayer = true } };
            world.factionManager.AllFactionsListForReading.Add(Player);
            Set(world.factionManager, "ofPlayer", Player);
            world.components = new List<WorldComponent> { new WorldComponent_AetherCurrents(world) };
            Set(Game, "worldInt", world);
            Current.Game = Game;

            Map = (Map)RuntimeHelpers.GetUninitializedObject(typeof(Map));
            Map.uniqueID = 91;
            Map.info = new MapInfo { Size = new IntVec3(30, 1, 30) };
            Map.cellIndices = new CellIndices(Map);
            Map.thingGrid = new ThingGrid(Map);
            Map.roofGrid = new RoofGrid(Map);
            Map.fogGrid = new FogGrid(Map);
            Map.edificeGrid = new EdificeGrid(Map);
            Map.coverGrid = new CoverGrid(Map);
            Map.listerThings = new ListerThings(ListerThingsUse.Region);
            Map.listerBuildings = new ListerBuildings();
            Map.mapPawns = new MapPawns(Map);
            Map.gameConditionManager = new GameConditionManager(Map);
            Net = new MapComponent_ManaNetwork(Map);
            Flow = new MapComponent_AetherFlow(Map);
            Map.components = new List<MapComponent> { Net, Flow };
            Game.Maps.Add(Map);
            Flow.FinalizeInit();
        }

        public (Building Building, CompMagofuelReservoir Bank, CompRefuelable Fuel, CompManaNetworkEndpoint Endpoint)
            AddReservoir(int x, int z, string defName = "TM_MagofuelReservoir", float initialMana = 0f, float initialFuel = 0f)
        {
            var def = (ThingDef)RuntimeHelpers.GetUninitializedObject(typeof(ThingDef));
            def.defName = defName;
            def.size = defName == "TM_MagofuelReservoir" ? new IntVec2(2, 2) : IntVec2.One;
            def.rotatable = true;
            var building = new Building { def = def, thingIDNumber = Game.uniqueIDsManager.GetNextThingID() };
            Set(building, "positionInt", new IntVec3(x, 0, z));
            Set(building, "mapIndexOrState", (sbyte)0);
            Set(building, "factionInt", Player);
            Set(building, "comps", new List<ThingComp>());

            var fuelProps = new CompProperties_Refuelable
            {
                fuelCapacity = 500f,
                initialConfigurableTargetFuelLevel = 500f,
                targetFuelLevelConfigurable = true
            };
            var savedMods = LoadedModManager.RunningModsListForReading.ToArray();
            CompRefuelable fuel;
            try
            {
                LoadedModManager.RunningModsListForReading.Clear();
                fuel = new CompRefuelable { parent = building, props = fuelProps };
                Set(fuel, "fuel", initialFuel);
                Set(fuel, "configuredTargetFuelLevel", 500f);
            }
            finally
            {
                LoadedModManager.RunningModsListForReading.Clear();
                LoadedModManager.RunningModsListForReading.AddRange(savedMods);
            }

            var bankProps = new CompProperties_MagofuelReservoir
            {
                manaCapacity = 1000f,
                manaPerFuel = 10f,
                maxTransfer = 10f
            };
            var bank = (CompMagofuelReservoir)(defName == "TM_MagofuelReservoir"
                ? new CompMagofuelReservoir()
                : new CompOxygenManaBuffer());
            bank.parent = building;
            bank.props = bankProps;
            Set(bank, "storedMana", initialMana);

            var epProps = new CompProperties_ManaNetworkEndpoint
            {
                supportsMana = true,
                supportsFuel = false,
                defaultManaMode = ManaNetworkMode.Receive,
                defaultFuelMode = ManaNetworkMode.Off
            };
            var ep = new CompManaNetworkEndpoint { parent = building, props = epProps };
            ep.ManaMode = ManaNetworkMode.Receive;
            ep.FuelMode = ManaNetworkMode.Off;

            building.AllComps.Add(fuel);
            building.AllComps.Add(bank);
            building.AllComps.Add(ep);
            ep.PostSpawnSetup(false);
            return (building, bank, fuel, ep);
        }

        public (Building Building, CompManaSiphon Siphon, CompManaNetworkEndpoint Endpoint, CompFlickable Flick)
            AddSiphon(int x, int z)
        {
            var def = (ThingDef)RuntimeHelpers.GetUninitializedObject(typeof(ThingDef));
            def.defName = "TM_ManaSiphon";
            def.size = IntVec2.One;
            var building = new Building { def = def, thingIDNumber = 0 };
            Set(building, "positionInt", new IntVec3(x, 0, z));
            Set(building, "mapIndexOrState", (sbyte)0);
            Set(building, "factionInt", Player);
            Set(building, "comps", new List<ThingComp>());

            var siphon = new CompManaSiphon { parent = building, props = new CompProperties_ManaSiphon() };
            var ep = new CompManaNetworkEndpoint
            {
                parent = building,
                props = new CompProperties_ManaNetworkEndpoint { supportsMana = false, supportsFuel = false }
            };
            var flick = new CompFlickable { parent = building, props = new CompProperties_Flickable() };
            Set(flick, "switchOnInt", true);

            building.AllComps.Add(siphon);
            building.AllComps.Add(ep);
            building.AllComps.Add(flick);
            ep.PostSpawnSetup(false);
            return (building, siphon, ep, flick);
        }

        public CompManaBeacon AddBeacon(int x, int z)
        {
            var def = (ThingDef)RuntimeHelpers.GetUninitializedObject(typeof(ThingDef));
            def.defName = "TM_ManaBeacon";
            def.size = IntVec2.One;
            var building = new Building { def = def, thingIDNumber = Game.uniqueIDsManager.GetNextThingID() };
            Set(building, "positionInt", new IntVec3(x, 0, z));
            Set(building, "mapIndexOrState", (sbyte)0);
            Set(building, "factionInt", Player);
            Set(building, "comps", new List<ThingComp>());
            var beacon = new CompManaBeacon { parent = building, props = new CompProperties_ManaBeacon() };
            building.AllComps.Add(beacon);
            beacon.PostSpawnSetup(false);
            return beacon;
        }

        public void Dispose()
        {
            if (Settings.Instance != null)
            {
                Settings.Instance.enableAetherFlow = prevEnable;
                Settings.Instance.hardcoreAetherConservation = prevHardcore;
                Settings.Instance.aetherViscosity = prevViscosity;
            }
            LanguageDatabase.activeLanguage = prevActiveLang;
            LanguageDatabase.defaultLanguage = prevDefaultLang;
            Current.Game = prevGame;
            CultureInfo.CurrentCulture = prevCulture;
        }
    }

    sealed class SiphonSave : IExposable
    {
        public CompManaSiphon Siphon = new() { props = new CompProperties_ManaSiphon() };
        public void ExposeData() => Siphon.PostExposeData();
    }

    sealed class ReservoirSave : IExposable
    {
        public CompMagofuelReservoir Bank = new() { props = new CompProperties_MagofuelReservoir() };
        public void ExposeData() => Bank.PostExposeData();
    }

    static bool ReturnFalse(ref bool __result) { __result = false; return false; }
    static bool ReturnTrue(ref bool __result) { __result = true; return false; }

    static void ClearExpectedHeadlessResourceLogs()
    {
        var problems = (List<string>)typeof(RuntimeLog).GetField("Problems", BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null)!;
        problems.RemoveAll(p =>
            p.Contains("Tried to get a resource \"UI/", StringComparison.Ordinal) ||
            p.Contains("Tried to create a material from a different thread", StringComparison.Ordinal) ||
            p.Contains("from a different thread. All resources must be loaded in the main thread", StringComparison.Ordinal));
    }

    static void SiphonSourceModeAndLegacy(RuntimeFixture f)
    {
        using var sb = new Sandbox(enableAetherFlow: true);
        sb.AddBeacon(11, 10);
        var (_, siphon, _, _) = sb.AddSiphon(10, 10);
        sb.AddReservoir(12, 10);

        Check.Equal(SiphonSourceMode.Both, siphon.SourceMode, "default source mode is Both");
        Check.Equal(true, siphon.AetherModeAvailable, "Aether mode available when enabled");
        Check.Equal(true, siphon.AetherHarvestAllowed, "Both allows Aether harvest");
        Check.Equal(true, siphon.MageDonationAllowed, "Both allows mage donation");
        Check.Equal(3, siphon.CompGetGizmosExtra().Count(), "Both exposes source mode + reserve + donation gizmos");

        siphon.SourceMode = SiphonSourceMode.AetherOnly;
        Check.Equal(true, siphon.AetherHarvestAllowed, "AetherOnly allows Aether");
        Check.Equal(false, siphon.MageDonationAllowed, "AetherOnly disables mage donation");
        Check.Equal(1, siphon.CompGetGizmosExtra().Count(), "AetherOnly hides mage limit gizmos");
        Check.Equal(true, siphon.CompInspectStringExtra().Contains("TM_SiphonAetherInspect"), "AetherOnly inspect shows Aether");
        Check.Equal(false, siphon.CompInspectStringExtra().Contains("TM_SiphonInspect"), "AetherOnly inspect hides mage limits");

        siphon.SourceMode = SiphonSourceMode.MagesOnly;
        Check.Equal(false, siphon.AetherHarvestAllowed, "MagesOnly disables Aether harvest");
        Check.Equal(true, siphon.MageDonationAllowed, "MagesOnly enables mage donation");
        Check.Equal(false, siphon.CanAcceptFromPipe, "MagesOnly rejects Aether pipes");

        // Real Scribe round-trip
        var save = new SiphonSave();
        save.Siphon.SourceMode = SiphonSourceMode.AetherOnly;
        string path = Path.Combine(f.WorkingDirectory, "siphon-mode.xml");
        try { Scribe.saver.InitSaving(path, "regression"); Scribe_Deep.Look(ref save, "s"); Scribe.saver.FinalizeSaving(); }
        finally { Scribe.ForceStop(); }
        SiphonSave loaded = null!;
        try { Scribe.loader.InitLoading(path); Scribe_Deep.Look(ref loaded, "s"); Scribe.loader.FinalizeLoading(); }
        finally { Scribe.ForceStop(); }
        Check.Equal(SiphonSourceMode.AetherOnly, loaded.Siphon.SourceMode, "TM_siphonSourceMode survives Scribe");

        // Legacy fallback when Aether Flow is disabled — even if saved as AetherOnly!
        siphon.SourceMode = SiphonSourceMode.AetherOnly;
        Settings.Instance.enableAetherFlow = false;
        Check.Equal(false, siphon.AetherModeAvailable, "Aether mode unavailable when disabled");
        Check.Equal(false, siphon.AetherHarvestAllowed, "disabled Aether blocks ambient harvest");
        Check.Equal(true, siphon.MageDonationAllowed, "disabled Aether restores mage donation even when saved AetherOnly");
        Check.Equal(false, siphon.CanAcceptFromPipe, "disabled Aether rejects pipe intake");
        Check.Equal(2, siphon.CompGetGizmosExtra().Count(), "disabled Aether exposes only legacy 2 gizmos");
        string legacyInspect = siphon.CompInspectStringExtra();
        Check.Equal(true, legacyInspect.Contains("TM_SiphonInspect"), "disabled Aether shows legacy inspect");
        Check.Equal(false, legacyInspect.Contains("TM_SiphonSourceModeLabel"), "disabled Aether hides source mode line");
        Check.Equal(false, legacyInspect.Contains("TM_SiphonAetherInspect"), "disabled Aether hides Aether line");
        ClearExpectedHeadlessResourceLogs();
    }

    static void SiphonAmbientHarvest(RuntimeFixture f)
    {
        using var sb = new Sandbox(enableAetherFlow: true);
        sb.AddBeacon(11, 10);
        var (siphonB, siphon, _, flick) = sb.AddSiphon(10, 10);
        var (_, bank, _, _) = sb.AddReservoir(12, 10);
        var solver = sb.Flow.Solver;
        int idx = solver.CellToIndex(10, 10);
        void PulseAt(int startTick)
        {
            for (int t = startTick; t < startTick + 60; t++)
            {
                Set(sb.Game.tickManager, "ticksGameInt", t);
                siphon.CompTick();
            }
        }

        // Below threshold (0.10 < 0.15) -> no harvest, no drain
        solver.SetDensityImmediate(idx, 0.10f);
        PulseAt(600);
        Near(0f, bank.StoredMana, "below threshold harvests nothing");
        Near(0.10f, solver.SampleIndex(idx).Density, "below threshold drains nothing");

        // Active ambient field (0.50 >= 0.15) -> harvests 1.0 mana, drains 0.02 leaving 0.48
        solver.SetDensityImmediate(idx, 0.50f);
        PulseAt(660);
        Near(1.0f, bank.StoredMana, "ambient Aether harvests density*2 mana into connected tank");
        Near(0.48f, solver.SampleIndex(idx).Density, "ambient Aether drains 0.02*stored conservatively");

        // Flicked off -> no harvest, no drain
        Set(flick, "switchOnInt", false);
        PulseAt(720);
        Near(1.0f, bank.StoredMana, "switched off siphon harvests nothing");
        Near(0.48f, solver.SampleIndex(idx).Density, "switched off siphon drains nothing");
        Set(flick, "switchOnInt", true);

        // Disabled Aether Flow -> no harvest, no drain
        Settings.Instance.enableAetherFlow = false;
        PulseAt(780);
        Near(1.0f, bank.StoredMana, "disabled Aether harvests nothing");
        Near(0.48f, solver.SampleIndex(idx).Density, "disabled Aether drains nothing");
        Settings.Instance.enableAetherFlow = true;

        // Full tank -> no harvest, no drain
        Set(bank, "storedMana", 1000f);
        PulseAt(840);
        Near(1000f, bank.StoredMana, "full tank cannot overflow");
        Near(0.48f, solver.SampleIndex(idx).Density, "full tank drains no ambient Aether");
        ClearExpectedHeadlessResourceLogs();
    }

    static void SiphonPipeConsumer(RuntimeFixture f)
    {
        using var sb = new Sandbox(enableAetherFlow: true);
        sb.AddBeacon(11, 10);
        var (siphonB, siphon, _, flick) = sb.AddSiphon(10, 10);
        var (_, bank, _, _) = sb.AddReservoir(12, 10, initialMana: 998f);

        Check.Equal(true, siphon.CanAcceptFromPipe, "siphon accepts pipe when connected tank has room");
        Near(0f, siphon.AcceptFluidFromPipe(0, 5f), "siphon rejects necrotic impurity");
        Near(0f, siphon.AcceptFluidFromPipe(1, 5f), "siphon rejects wild surge impurity");

        // Push via real AetherPipeNetwork
        var net = new AetherPipeNetwork { NetworkId = 1 };
        net.ExternalConsumers.Add(siphon);
        Check.Equal(true, net.HasDownstreamConsumers(null), "pipe network sees siphon as downstream consumer");
        Near(0f, net.PushFluid(sb.Flow.Solver, 0, 5f, null, allowReservoirs: false, allowOutlets: false), "pipe network does not push impurity into siphon");
        float taken = net.PushFluid(sb.Flow.Solver, -1, 5f, null, allowReservoirs: false, allowOutlets: false);
        Near(2f, taken, "siphon accepts only remaining room in connected tank");
        Near(1000f, bank.StoredMana, "connected tank receives exact piped pure mana");
        Check.Equal(false, siphon.CanAcceptFromPipe, "siphon stops accepting when connected tanks are full");
        Check.Equal(true, siphon.CompInspectStringExtra().Contains("TM_SiphonPipeInspect"), "inspect shows recent pipe intake");

        // Re-open room and check MagesOnly / flicked off / foreign faction / disabled Aether
        Set(bank, "storedMana", 900f);
        siphon.SourceMode = SiphonSourceMode.MagesOnly;
        Near(0f, siphon.AcceptFluidFromPipe(-1, 5f), "MagesOnly rejects pipe fluid");
        siphon.SourceMode = SiphonSourceMode.Both;
        Set(flick, "switchOnInt", false);
        Near(0f, siphon.AcceptFluidFromPipe(-1, 5f), "switched-off siphon rejects pipe fluid");
        Set(flick, "switchOnInt", true);
        Set(siphonB, "factionInt", new Faction { def = new FactionDef() });
        Near(0f, siphon.AcceptFluidFromPipe(-1, 5f), "non-player siphon rejects pipe fluid");
        Set(siphonB, "factionInt", sb.Player);
        Settings.Instance.enableAetherFlow = false;
        Near(0f, siphon.AcceptFluidFromPipe(-1, 5f), "disabled Aether rejects pipe fluid");
    }

    static void ReservoirPureAetherSynthesis(RuntimeFixture f)
    {
        using var sb = new Sandbox(enableAetherFlow: true);
        var (resB, bank, fuel, _) = sb.AddReservoir(10, 10, initialMana: 35f, initialFuel: 0f);
        var wg = new WorkGiver_LoadSynthChemfuel();

        Check.Equal(false, bank.PureAetherSynthesis, "default synthesis is classic chemfuel mode");
        Check.Equal(false, bank.UsePureAetherSynthesis, "classic mode does not use pure Aether synthesis");
        Check.Equal(true, bank.CompGetGizmosExtra().Any(g => g is Command_Toggle t && t.defaultLabel.Contains("TM_SynthPureAetherLabel")), "pure Aether toggle shown when Aether Flow enabled");
        Check.Equal(true, bank.CompGetGizmosExtra().Any(g => g is Command_Action a && a.defaultLabel.Contains("TM_SynthLoad")), "chemfuel load gizmo shown in classic mode");

        // Enable pure Aether synthesis
        bank.PureAetherSynthesis = true;
        Check.Equal(true, bank.UsePureAetherSynthesis, "pure Aether synthesis active");
        Check.Equal(false, bank.CompGetGizmosExtra().Any(g => g is Command_Action a && a.defaultLabel.Contains("TM_SynthLoad")), "chemfuel load gizmo hidden in pure Aether mode");
        Check.Equal(true, bank.CompInspectStringExtra().Contains("TM_SynthInspectPureAether"), "inspect shows pure Aether synthesis");
        var harmonyType = Assembly.Load("0Harmony").GetType("HarmonyLib.Harmony")!;
        var hmType = Assembly.Load("0Harmony").GetType("HarmonyLib.HarmonyMethod")!;
        const string patchId = "rwom.odyssey.aether.workgiver-test";
        var harmony = Activator.CreateInstance(harmonyType, patchId)!;
        try
        {
            var retFalse = Activator.CreateInstance(hmType, typeof(OdysseyAetherIntegrationTests).GetMethod(nameof(ReturnFalse), BindingFlags.Static | BindingFlags.NonPublic)!)!;
            var retTrue = Activator.CreateInstance(hmType, typeof(OdysseyAetherIntegrationTests).GetMethod(nameof(ReturnTrue), BindingFlags.Static | BindingFlags.NonPublic)!)!;
            harmonyType.GetMethod("Patch")!.Invoke(harmony,
                [typeof(ForbidUtility).GetMethod(nameof(ForbidUtility.IsForbidden), [typeof(Thing), typeof(Pawn)]), retFalse, null, null, null]);
            harmonyType.GetMethod("Patch")!.Invoke(harmony,
                [typeof(Verse.AI.ReservationUtility).GetMethod(nameof(Verse.AI.ReservationUtility.CanReserve), [typeof(Pawn), typeof(LocalTargetInfo), typeof(int), typeof(int), typeof(ReservationLayerDef), typeof(bool)]), retTrue, null, null, null]);
            var worker = (Pawn)RuntimeHelpers.GetUninitializedObject(typeof(Pawn));
            Set(worker, "factionInt", sb.Player);
            Set(worker, "mapIndexOrState", (sbyte)0);
            Check.Equal(false, wg.HasJobOnThing(worker, resB, forced: true), "WorkGiver skips pure Aether reservoir");
        }
        finally
        {
            harmonyType.GetMethod("UnpatchAll")!.Invoke(harmony, [patchId]);
        }

        // Synthesize 1 fuel with 0 chemfuel using 30 mana (35 -> 5)
        bank.CompTickInterval(1200);
        Near(5f, bank.StoredMana, "pure Aether synthesis debits 30 mana");
        Near(1f, fuel.Fuel, "pure Aether synthesis produces 1 magofuel without chemfuel");

        // Insufficient mana (5 < 30) -> no production, no debit
        bank.CompTickInterval(1200);
        Near(5f, bank.StoredMana, "insufficient mana never partially debits");
        Near(1f, fuel.Fuel, "insufficient mana produces nothing");

        // Scribe round-trip
        var save = new ReservoirSave();
        save.Bank.PureAetherSynthesis = true;
        string path = Path.Combine(f.WorkingDirectory, "reservoir-pure-aether.xml");
        try { Scribe.saver.InitSaving(path, "regression"); Scribe_Deep.Look(ref save, "r"); Scribe.saver.FinalizeSaving(); }
        finally { Scribe.ForceStop(); }
        ReservoirSave loaded = null!;
        try { Scribe.loader.InitLoading(path); Scribe_Deep.Look(ref loaded, "r"); Scribe.loader.FinalizeLoading(); }
        finally { Scribe.ForceStop(); }
        Check.Equal(true, loaded.Bank.PureAetherSynthesis, "TM_synthPureAether survives Scribe");

        // Disabled Aether Flow -> even with pureAetherSynthesis=true, falls back to classic chemfuel mode!
        Settings.Instance.enableAetherFlow = false;
        Set(bank, "storedMana", 35f);
        Check.Equal(false, bank.UsePureAetherSynthesis, "disabled Aether forces classic synthesis");
        Check.Equal(false, bank.CompGetGizmosExtra().Any(g => g is Command_Toggle t && t.defaultLabel.Contains("TM_SynthPureAetherLabel")), "pure Aether toggle hidden when disabled");
        Check.Equal(true, bank.CompGetGizmosExtra().Any(g => g is Command_Action a && a.defaultLabel.Contains("TM_SynthLoad")), "chemfuel load gizmo restored when disabled");
        Check.Equal(true, bank.CompInspectStringExtra().Contains("TM_SynthInspect"), "classic inspect restored when disabled");
        Check.Equal(false, bank.CompInspectStringExtra().Contains("TM_SynthInspectPureAether"), "pure Aether inspect hidden when disabled");

        // With 0 chemfuel in disabled mode -> does NOT synthesize even with 35 mana
        bank.CompTickInterval(1200);
        Near(35f, bank.StoredMana, "classic fallback requires chemfuel");
        Near(1f, fuel.Fuel, "classic fallback produces nothing without chemfuel");
        // With chemfuel -> synthesizes using classic 10 mana!
        bank.AddChemfuelToHopper(1);
        bank.CompTickInterval(1200);
        Near(25f, bank.StoredMana, "classic fallback debits 10 mana");
        Near(0f, bank.ChemfuelHopper, "classic fallback debits 1 chemfuel");
        Near(2f, fuel.Fuel, "classic fallback produces 1 magofuel");
        ClearExpectedHeadlessResourceLogs();
    }

    static void ReservoirPipeConsumer(RuntimeFixture f)
    {
        using var sb = new Sandbox(enableAetherFlow: true);
        var (_, bank, _, _) = sb.AddReservoir(10, 10, initialMana: 997f);
        var (_, buffer, _, _) = sb.AddReservoir(15, 10, defName: "TM_MagicalOxygen", initialMana: 0f);

        Check.Equal(true, bank.CanAcceptFromPipe, "magofuel reservoir accepts pipe mana");
        Check.Equal(false, buffer.CanAcceptFromPipe, "internal oxygen buffer rejects pipe network");
        Near(0f, buffer.AcceptFluidFromPipe(-1, 5f), "internal buffer never accepts piped Aether");

        var net = new AetherPipeNetwork { NetworkId = 2 };
        net.ExternalConsumers.Add(bank);
        net.ExternalConsumers.Add(buffer);
        Near(0f, net.PushFluid(sb.Flow.Solver, 2, 5f, null, allowReservoirs: false, allowOutlets: false), "reservoir rejects impurity from pipe network");
        float taken = net.PushFluid(sb.Flow.Solver, -1, 5f, null, allowReservoirs: false, allowOutlets: false);
        Near(3f, taken, "reservoir accepts exact free capacity 1:1");
        Near(1000f, bank.StoredMana, "reservoir reaches capacity without overflow");
        Check.Equal(false, bank.CanAcceptFromPipe, "full reservoir stops accepting pipe mana");

        Set(bank, "storedMana", 500f);
        Settings.Instance.enableAetherFlow = false;
        Check.Equal(false, bank.CanAcceptFromPipe, "disabled Aether stops pipe intake on reservoir");
        Near(0f, bank.AcceptFluidFromPipe(-1, 5f), "disabled Aether rejects pipe mana on reservoir");
    }
}
