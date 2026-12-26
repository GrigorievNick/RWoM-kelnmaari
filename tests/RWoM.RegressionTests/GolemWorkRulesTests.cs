using System.Runtime.CompilerServices;
using System.Xml.Linq;
using RimWorld;
using TorannMagic.Golems;
using TorannMagic.Golems.Extended;
using TorannMagic.TMDefs;
using Verse;

namespace RWoM.RegressionTests;

// PR #51 coverage: Complex Jobs mapping, skill inheritance, blocked work givers, rescue giver, and pylon crab restriction
internal static class GolemWorkRulesTests
{
    public static IEnumerable<TestCase> Cases()
    {
        yield return new("GolemWorkRules.XmlRulesAndRescueGiver", XmlRulesAndRescueGiver);
        yield return new("GolemWorkRules.ComplexJobsMapsChildrenWithSkills", ComplexJobsMapsChildrenWithSkills);
        yield return new("GolemWorkRules.BlockedGiversFilterOutTameTrainAndExtras", BlockedGiversFilterOutExtras);
        yield return new("GolemWorkRules.RescueGiverOnlyForGolems", RescueGiverOnlyForGolems);
        yield return new("GolemWorkRules.PylonCrabKeepsBasicAndCleaningOnly", PylonCrabKeepsBasicAndCleaningOnly);
        yield return new("GolemWorkRules.AbilityWorkEmptyTickMemo", AbilityWorkEmptyTickMemo);
    }

    private static void XmlRulesAndRescueGiver(RuntimeFixture f)
    {
        var givers = XDocument.Load(Path.Combine(f.Repository, "v1.7/Defs/GolemDefs/TM_GolemWorkGivers.xml")).Root!
            .Elements("WorkGiverDef").Where(e => e.Element("defName") != null).ToDictionary(e => e.Element("defName")!.Value);
        Check.Equal(true, givers.TryGetValue("TM_GolemRescueDowned", out var rescue), "TM_GolemRescueDowned exists");
        Check.Equal("TorannMagic.Golems.Extended.WorkGiver_GolemRescueDowned", rescue!.Element("giverClass")?.Value, "rescue giver class");
        Check.Equal("BasicWorker", rescue.Element("workType")?.Value, "rescue runs under BasicWorker");
        Check.Equal("true", rescue.Element("emergency")?.Value, "rescue is emergency");

        var main = XDocument.Load(Path.Combine(f.Repository, "v1.7/Defs/GolemDefs/TM_GolemDef.xml"));
        var mecha = main.Root!.Elements("TorannMagic.TMDefs.TM_GolemDef").Single(e => e.Element("defName")?.Value == "TM_Golem_Mecha");
        var mechaAllow = mecha.Element("modExtensions")?.Descendants("complexJobsAllowed").Elements("li").Select(e => e.Value).ToHashSet() ?? [];
        Check.Equal(true, mechaAllow.Contains("FSFDrilling"), "Mecha explicitly allows FSFDrilling");

        var crab = XDocument.Load(Path.Combine(f.Repository, "v1.7/Defs/GolemsExtended/TM_CrabHauler.xml"));
        var crabDef = crab.Root!.Elements("TorannMagic.TMDefs.TM_GolemDef").Single(e => e.Element("defName")?.Value == "TM_Golem_CrabHauler");
        var crabRemoved = crabDef.Element("modExtensions")?.Descendants("complexJobsRemoved").Elements("li").Select(e => e.Value).ToHashSet() ?? [];
        Check.Equal(true, crabRemoved.Contains("Construction"), "Crab drops Construction under Complex Jobs");
    }

    private static void ComplexJobsMapsChildrenWithSkills(RuntimeFixture f)
    {
        WorkTypeDef EnsureWork(string name)
        {
            var wt = DefDatabase<WorkTypeDef>.GetNamedSilentFail(name);
            if (wt == null) { wt = new WorkTypeDef { defName = name }; DefDatabase<WorkTypeDef>.Add(wt); }
            return wt;
        }
        var warden = EnsureWork("Warden");
        var nurse = EnsureWork("FSFNurse");
        var mining = EnsureWork("Mining");
        var drilling = EnsureWork("FSFDrilling");
        var construction = EnsureWork("Construction");
        var repair = EnsureWork("FSFRepair");
        var hauling = EnsureWork("Hauling");
        var deliver = EnsureWork("FSFDeliver");
        var social = DefDatabase<SkillDef>.GetNamedSilentFail("Social") ?? new SkillDef { defName = "Social" };
        var miningSkill = DefDatabase<SkillDef>.GetNamedSilentFail("Mining") ?? new SkillDef { defName = "Mining" };
        var laser = new TM_GolemUpgradeDef { defName = "TM_Test_Laser" };
        var silkSkills = new TM_GolemUpgradeDef { defName = "TM_Test_SilkSkills" };
        var unlockTool = new TM_GolemUpgradeDef
        {
            defName = "TM_Test_ToolUnlock",
            modExtensions = [new GolemWorkUnlockExtension { workTypes = [hauling] }]
        };

        var def = Blank<TM_GolemDef>();
        def.defName = "TM_Test_ComplexJobsGolem";
        def.upgrades = [unlockTool];
        def.golemWorkTypes =
        [
            new TM_GolemDef.GolemWorkTypes
            {
                workTypeDef = warden, priority = 1, golemUpgradeDef = silkSkills,
                upgradedSkill = social, initialSkillLevel = 7, skillBonusPerUpgrade = 1
            },
            new TM_GolemDef.GolemWorkTypes
            {
                workTypeDef = mining, priority = 3, golemUpgradeDef = laser,
                requiresUpgrade = true, abilityWork = true,
                upgradedSkill = miningSkill, initialSkillLevel = 6, skillBonusPerUpgrade = 2
            },
            new TM_GolemDef.GolemWorkTypes { workTypeDef = construction, priority = 2 },
            new TM_GolemDef.GolemWorkTypes { workTypeDef = hauling, priority = 3 },
        ];
        def.modExtensions =
        [
            new GolemWorkRulesExtension
            {
                complexJobsAllowed = ["FSFDrilling"],
                complexJobsRemoved = ["Construction"],
            }
        ];

        GolemComplexJobs.ApplyTo(def);

        var nurseEntry = def.golemWorkTypes.SingleOrDefault(g => g.workTypeDef == nurse);
        Check.Equal(true, nurseEntry != null, "FSFNurse inherited from Warden");
        Check.Equal(1, nurseEntry!.priority, "FSFNurse keeps Warden priority");
        Check.Equal(silkSkills, nurseEntry.golemUpgradeDef, "FSFNurse keeps upgrade def");
        Check.Equal(social, nurseEntry.upgradedSkill, "FSFNurse inherits upgradedSkill");
        Check.Equal(7, nurseEntry.initialSkillLevel, "FSFNurse inherits initialSkillLevel");
        Check.Equal(1, nurseEntry.skillBonusPerUpgrade, "FSFNurse inherits skillBonusPerUpgrade");

        var drillEntry = def.golemWorkTypes.SingleOrDefault(g => g.workTypeDef == drilling);
        Check.Equal(true, drillEntry != null, "explicitly allowed FSFDrilling mapped from abilityWork Mining");
        Check.Equal(false, drillEntry!.abilityWork, "FSFDrilling must not drop vanilla deep-drill giver");
        Check.Equal(true, drillEntry.requiresUpgrade, "FSFDrilling keeps Mining upgrade gate");
        Check.Equal(laser, drillEntry.golemUpgradeDef, "FSFDrilling keeps laser upgrade def");
        Check.Equal(miningSkill, drillEntry.upgradedSkill, "FSFDrilling inherits Mining skill");
        Check.Equal(6, drillEntry.initialSkillLevel, "FSFDrilling inherits Mining initial level");
        Check.Equal(2, drillEntry.skillBonusPerUpgrade, "FSFDrilling inherits Mining bonus per upgrade");

        Check.Equal(false, def.golemWorkTypes.Any(g => g.workTypeDef == construction), "complexJobsRemoved drops Construction");
        Check.Equal(false, def.golemWorkTypes.Any(g => g.workTypeDef == repair), "removed Construction does not spawn FSFRepair");
        Check.Equal(true, def.golemWorkTypes.Any(g => g.workTypeDef == deliver), "FSFDeliver still maps from Hauling");
        var unlockList = unlockTool.GetModExtension<GolemWorkUnlockExtension>()!.workTypes;
        Check.Equal(true, unlockList.Contains(deliver), "parent work unlock also locks split-off FSFDeliver");

        // Idempotent: re-applying does not duplicate entries
        int count = def.golemWorkTypes.Count;
        GolemComplexJobs.ApplyTo(def);
        Check.Equal(count, def.golemWorkTypes.Count, "GolemComplexJobs.ApplyTo is idempotent");
    }

    private static void BlockedGiversFilterOutExtras(RuntimeFixture f)
    {
        WorkGiverDef EnsureGiver(string name)
        {
            var d = DefDatabase<WorkGiverDef>.GetNamedSilentFail(name);
            if (d == null) { d = new WorkGiverDef { defName = name }; DefDatabase<WorkGiverDef>.Add(d); }
            return d;
        }
        var tame = EnsureGiver("Tame");
        var train = EnsureGiver("Train");
        var slaughter = EnsureGiver("Slaughter");
        var haul = EnsureGiver("HaulGeneral");

        var def = Blank<TM_GolemDef>();
        def.modExtensions = [new GolemWorkRulesExtension { blockedWorkGivers = ["Slaughter"] }];
        GolemWorkRules.ResetCache();
        try
        {
            WorkGiver W(WorkGiverDef d) => new WorkGiver_Miner { def = d };
            var list = new List<WorkGiver> { W(tame), W(train), W(slaughter), W(haul) };
            GolemWorkRules.RemoveBlockedGivers(def, list);
            Check.Equal(1, list.Count, "Tame, Train, and Slaughter dropped");
            Check.Equal(haul, list[0].def, "Unblocked giver stays");
        }
        finally
        {
            GolemWorkRules.ResetCache();
        }
    }

    private static void RescueGiverOnlyForGolems(RuntimeFixture f)
    {
        var giver = new WorkGiver_GolemRescueDowned { def = new WorkGiverDef { defName = "TM_GolemRescueDowned" } };
        var human = Blank<Pawn>();
        Check.Equal(true, giver.ShouldSkip(human), "Non-golem pawn skips golem rescue giver");
    }

    private static void PylonCrabKeepsBasicAndCleaningOnly(RuntimeFixture f)
    {
        WorkTypeDef EnsureWork(string name)
        {
            var wt = DefDatabase<WorkTypeDef>.GetNamedSilentFail(name);
            if (wt == null) { wt = new WorkTypeDef { defName = name }; DefDatabase<WorkTypeDef>.Add(wt); }
            return wt;
        }
        var basic = EnsureWork("BasicWorker");
        var cleaning = EnsureWork("Cleaning");
        var hauling = EnsureWork("Hauling");
        var construction = EnsureWork("Construction");
        var snow = EnsureWork("FSFSnow");

        var race = Blank<ThingDef>();
        race.race = new RaceProperties();
        var crab = new TMPawnGolem { def = race };
        crab.workSettings = new Pawn_WorkSettings(crab);
        var priorities = new DefMap<WorkTypeDef, int>();
        FleshStatTests.Set(crab.workSettings, "priorities", priorities);
        priorities[basic] = 3;
        priorities[cleaning] = 3;
        priorities[hauling] = 1;
        priorities[construction] = 2;
        priorities[snow] = 3;

        var pylonDef = new TM_GolemUpgradeDef { defName = "TM_Test_CrabPylon" };
        var compGolem = new CompGolem { parent = crab, Golem = new TM_Golem { upgrades = [new TM_GolemUpgrade(pylonDef) { currentLevel = 1 }] } };
        var pylon = new CompCrabPylon { parent = crab };
        FleshStatTests.Set(pylon, "pylonDef", pylonDef);
        FleshStatTests.Set(pylon, "pylonDefResolved", true);
        FleshStatTests.Set(crab, "comps", new List<ThingComp> { compGolem, pylon });
        FleshStatTests.Set(crab, "cachedCompGolem", compGolem);

        GolemWorkRules.RestrictPylonCrab(crab);
        Check.Equal(3, crab.workSettings.GetPriority(basic), "Pylon crab keeps BasicWorker");
        Check.Equal(3, crab.workSettings.GetPriority(cleaning), "Pylon crab keeps Cleaning");
        Check.Equal(3, crab.workSettings.GetPriority(snow), "Pylon crab keeps FSFSnow");
        Check.Equal(0, crab.workSettings.GetPriority(hauling), "Pylon crab drops Hauling");
        Check.Equal(0, crab.workSettings.GetPriority(construction), "Pylon crab drops Construction");
    }

    private static void AbilityWorkEmptyTickMemo(RuntimeFixture f)
    {
        var tm = Blank<TickManager>();
        FleshStatTests.Set(tm, "ticksGameInt", 100);
        var oldGame = Current.Game;
        var game = oldGame ?? Blank<Game>();
        if (oldGame == null)
        {
            FleshStatTests.Set(game, "questManager", new QuestManager());
            Current.Game = game;
        }
        var oldGameTm = game.tickManager;
        FleshStatTests.Set(game, "tickManager", tm);
        try
        {
            var pawn = Blank<Pawn>();
            var job = new JobDef { defName = "TM_Test_EmptyMemoJob" };
            Check.Equal(false, GolemAbilityWork.WasEmptyThisTick(pawn, job), "not marked initially");
            GolemAbilityWork.MarkEmptyThisTick(pawn, job);
            Check.Equal(true, GolemAbilityWork.WasEmptyThisTick(pawn, job), "marked on same tick");
            FleshStatTests.Set(tm, "ticksGameInt", 101);
            Check.Equal(false, GolemAbilityWork.WasEmptyThisTick(pawn, job), "expires on next tick");
        }
        finally
        {
            FleshStatTests.Set(game, "tickManager", oldGameTm!);
            if (oldGame == null) Current.Game = null;
        }
    }

    private static T Blank<T>() => (T)RuntimeHelpers.GetUninitializedObject(typeof(T));
}
