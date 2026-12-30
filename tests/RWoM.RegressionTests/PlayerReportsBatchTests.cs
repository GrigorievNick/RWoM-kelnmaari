using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using RimWorld;
using TorannMagic;
using TorannMagic.ClassProgression;
using TorannMagic.Ideology;
using TorannMagic.Thoughts;
using Verse;
using Verse.AI;

namespace RWoM.RegressionTests;

// Player reports batch: Leyline mana-heart Arcane Weakness purge, Super Soldier
// specialty weapon indicator + modded weapon detection, Witchfinder / Drillmaster
// officiant roles for the Witch Hunters / Martial Creed memes, warrior opinion
// precepts, themed faction ideologies and the readable Brightmage light bar.
internal static class PlayerReportsBatchTests
{
    private static readonly string[] Languages = ["English", "Russian", "Ukrainian", "ChineseSimplified", "Japanese", "Spanish", "Portuguese", "PortugueseBrazilian"];

    public static IEnumerable<TestCase> Cases()
    {
        yield return new("PlayerReports.LeylineHeartPurgesArcaneWeaknessSeparately", LeylineHeartPurgesArcaneWeaknessSeparately);
        yield return new("PlayerReports.SuperSoldierModdedWeaponDetectionAndIndicator", SuperSoldierModdedWeaponDetectionAndIndicator);
        yield return new("PlayerReports.WitchHunterAndMartialCreedOfficiantRolesRitualsAndFactions", WitchHunterAndMartialCreedOfficiantRolesRitualsAndFactions);
        yield return new("PlayerReports.BrightmageLightTooltipPotencyAndCosts", BrightmageLightTooltipPotencyAndCosts);
        yield return new("PlayerReports.FlyingSummonJobTrackerTickIntervalGuard", FlyingSummonJobTrackerTickIntervalGuard);
        yield return new("PlayerReports.VoidseekerArcanePathwayInspiration", VoidseekerArcanePathwayInspiration);
        yield return new("PlayerReports.ManaweaveExcludedFromNonMagicDefaultBillFilters", ManaweaveExcludedFromNonMagicDefaultBillFilters);
        yield return new("PlayerReports.AxlabenFeedbackBatch", AxlabenFeedbackBatch);
        yield return new("PlayerReports.BookReadingLoopGuard", BookReadingLoopGuard);
        yield return new("PlayerReports.AltarMageManaBarGizmo", AltarMageManaBarGizmo);
        yield return new("PlayerReports.CommanderPerAllyAndWandererGizmo", CommanderPerAllyAndWandererGizmo);
        yield return new("PlayerReports.HealingTotemHealsAllies", HealingTotemHealsAllies);
        yield return new("PlayerReports.FullHeadApparelExplicitBodyPartGroups", FullHeadApparelExplicitBodyPartGroups);
        yield return new("PlayerReports.ArcanePathwayBestowCustomClass", ArcanePathwayBestowCustomClass);
        yield return new("PlayerReports.AnimaBiomesLandmarksAndModdedFlora", AnimaBiomesLandmarksAndModdedFlora);
        yield return new("PlayerReports.CoolerPlanterAndModdedWeapons", CoolerPlanterAndModdedWeapons);
        yield return new("PlayerReports.NewYear2027Gift", NewYear2027Gift);
        yield return new("PlayerReports.EightLanguageParity", EightLanguageParity);
    }

    private static T Uninit<T>() where T : class => (T)RuntimeHelpers.GetUninitializedObject(typeof(T));

    private static XElement DefNamed(XDocument doc, string type, string defName)
        => doc.Root!.Elements(type).First(e => e.Element("defName")?.Value == defName);

    private static void LeylineHeartPurgesArcaneWeaknessSeparately(RuntimeFixture f)
    {
        var doc = XDocument.Load(Path.Combine(f.Repository, "v1.7/Defs/HediffDefs/Hediffs_MagicalImplants.xml"));
        XElement Props(string def) => DefNamed(doc, "HediffDef", def).Element("comps")!.Elements("li")
            .First(li => li.Attribute("Class")?.Value == "TorannMagic.Implants.HediffCompProperties_ArcaneImplant");
        var heart = Props("TM_LeylineHeartHD");
        Check.Equal("12.0", heart.Element("arcaneWeaknessClearPerDay")?.Value, "Leyline mana-heart purges 12 Arcane Weakness/day (natural decay is 12/day)");
        Check.Equal(null, Props("TM_AlchemicalLiverHD").Element("arcaneWeaknessClearPerDay"), "Alchemical liver only clears Mana Sickness");

        var field = typeof(TorannMagic.Implants.HediffCompProperties_ArcaneImplant).GetField("arcaneWeaknessClearPerDay");
        Check.NotNull(field, "HediffCompProperties_ArcaneImplant exposes arcaneWeaknessClearPerDay");

        // Mana Sickness clearing must no longer double as (negligible) Arcane Weakness clearing.
        string src = File.ReadAllText(Path.Combine(f.Repository, "RimWorldOfMagic/RimWorldOfMagic/Implants/HediffComp_ArcaneImplant.cs"));
        int sick = src.IndexOf("pr.manaSicknessClearPerDay * mult", StringComparison.Ordinal);
        int weak = src.IndexOf("pr.arcaneWeaknessClearPerDay * mult", StringComparison.Ordinal);
        Check.Equal(true, sick > 0 && weak > sick, "Separate purge steps for Mana Sickness and Arcane Weakness");
        string sickBlock = src.Substring(sick, weak - sick);
        Check.Equal(false, sickBlock.Contains("TM_ArcaneWeakness"), "Mana Sickness step no longer reduces Arcane Weakness");
    }

    private static ThingDef Gun(string defName, string label)
    {
        var def = Uninit<ThingDef>();
        def.defName = defName;
        def.label = label;
        def.category = ThingCategory.Item;
        def.equipmentType = EquipmentType.Primary;
        typeof(ThingDef).GetField("verbs", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)!
            .SetValue(def, new List<VerbProperties> { new VerbProperties { verbClass = typeof(Verb_Shoot) } });
        return def;
    }

    private static void SuperSoldierModdedWeaponDetectionAndIndicator(RuntimeFixture f)
    {
        var rows = new (string defName, string label, string? school)[]
        {
            ("Gun_AK47", "assault rifle", "TM_RifleSpec"),
            ("Gun_M249", "light machine gun", "TM_RifleSpec"),
            ("Gun_Glock", "pistol", "TM_PistolSpec"),
            ("Gun_Uzi", "machine pistol", "TM_PistolSpec"),
            ("Gun_Spas12", "combat shotgun", "TM_ShotgunSpec"),
            ("Gun_Dragunov", "sniper rifle", null),
            ("Gun_Vintorez", "снайперская винтовка", null),
            ("Gun_PP19", "пистолет-пулемёт", "TM_PistolSpec"),
            ("Gun_SVT40", "самозарядная винтовка", "TM_RifleSpec"),
            ("Gun_Assault", "assault rifle", "TM_RifleSpec"),
            ("Gun_Autopistol", null!, "TM_PistolSpec"),
        };
        foreach (var (defName, label, school) in rows)
        {
            var def = Gun(defName, label);
            foreach (string s in new[] { "TM_PistolSpec", "TM_RifleSpec", "TM_ShotgunSpec" })
                Check.Equal(s == school, SuperSoldierWeapons.Matches(def, s), $"{defName} ({label}) matches {s}");
        }

        Type indicator = typeof(CompClassProgression).Assembly.GetType("TorannMagic.ClassProgression.SuperSoldierWeaponIndicator", true)!;
        Check.Equal(" \u2605", (string)indicator.GetField("ActiveMarker", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)!.GetValue(null)!,
            "Active specialty weapons get a star marker on their label");
        Type labelPatch = typeof(CompClassProgression).Assembly.GetType("TorannMagic.ClassProgression.SuperSoldierWeaponLabelPatch")!;
        Type inspectPatch = typeof(CompClassProgression).Assembly.GetType("TorannMagic.ClassProgression.SuperSoldierWeaponInspectPatch")!;
        Check.NotNull(labelPatch, "Label patch exists");
        Check.NotNull(inspectPatch, "Inspect patch exists");
        var labelAttr = labelPatch.GetCustomAttributesData()
            .FirstOrDefault(a => a.AttributeType.FullName == "HarmonyLib.HarmonyPatch");
        Check.NotNull(labelAttr, "Label patch carries HarmonyPatch attribute");
        Check.Equal(typeof(ThingWithComps), (Type?)labelAttr!.ConstructorArguments[0].Value, "Label patch targets ThingWithComps.LabelNoCount");
        string harmonySrc = File.ReadAllText(Path.Combine(f.Repository, "RimWorldOfMagic/RimWorldOfMagic/HarmonyPatches.cs"));
        Check.Equal(true, harmonySrc.Contains("SuperSoldierWeaponLabelPatch"), "Classic allowlist retains SuperSoldierWeaponLabelPatch");
        Check.Equal(true, harmonySrc.Contains("SuperSoldierWeaponInspectPatch"), "Classic allowlist retains SuperSoldierWeaponInspectPatch");
    }

    private static void WitchHunterAndMartialCreedOfficiantRolesRitualsAndFactions(RuntimeFixture f)
    {
        string ideo = Path.Combine(f.Repository, "v1.7/Defs/Ideology");
        var roles = XDocument.Load(Path.Combine(ideo, "Roles/TM_Precepts_Role_Officiants.xml"));
        foreach (var (role, meme, abilities) in new[]
        {
            ("TM_IdeoRole_Witchfinder", "TM_WitchHunters", new[] { "TM_Witchfinder_Brand", "TM_Witchfinder_Ward" }),
            ("TM_IdeoRole_Drillmaster", "TM_MartialCreed", new[] { "TM_Drillmaster_Rally", "TM_Drillmaster_Discipline" }),
        })
        {
            var def = DefNamed(roles, "PreceptDef", role);
            Check.Equal(meme, def.Element("requiredMemes")?.Element("li")?.Value, $"{role} belongs to {meme}");
            Check.Equal("TorannMagic.Ideology.TM_Precept_RoleVoidSeeker", def.Element("preceptClass")?.Value, $"{role} is a single-holder officiant role");
            var granted = def.Element("grantedAbilities")!.Elements("li").Select(e => e.Value).ToList();
            Check.Equal(true, abilities.All(granted.Contains), $"{role} grants its two abilities");
            foreach (string a in abilities)
            {
                var ability = DefNamed(roles, "AbilityDef", a);
                Check.NotNull(ability.Element("iconPath"), $"{a} has an icon");
                string icon = ability.Element("iconPath")!.Value + ".png";
                Check.Equal(true, File.Exists(Path.Combine(f.Repository, "Textures", icon)) || File.Exists(Path.Combine(f.Repository, "v1.7/Textures", icon)), $"{a} icon exists on disk");
                string? hediff = ability.Element("comps")!.Elements("li").First().Element("hediffDef")?.Value;
                Check.NotNull(roles.Root!.Elements("HediffDef").FirstOrDefault(h => h.Element("defName")?.Value == hediff), $"{a} hediff {hediff} defined");
            }
        }

        // Required rituals of both memes now accept their own officiant.
        var rituals = XDocument.Load(Path.Combine(ideo, "Rituals/TM_Rituals.xml"));
        List<string> Allowed(string behavior) => DefNamed(rituals, "RitualBehaviorDef", behavior).Element("roles")!.Elements("li")
            .First(li => li.Attribute("Class")?.Value == "TorannMagic.Ideology.TM_RitualRoleVoidseeker")
            .Element("allowedRoles")!.Elements("li").Select(e => e.Value).ToList();
        Check.Equal(true, Allowed("TM_SeverMagic").SequenceEqual(new[] { "TM_IdeoRole_VoidSeeker", "TM_IdeoRole_Witchfinder" }), "Sever magic: void seeker or witchfinder");
        Check.Equal(true, Allowed("TM_BestowMight").SequenceEqual(new[] { "TM_IdeoRole_VoidSeeker", "TM_IdeoRole_Drillmaster" }), "Bestow might: void seeker or drillmaster");

        var magePrecepts = XDocument.Load(Path.Combine(ideo, "PreceptDefs/TM_Precepts_MageOpinion.xml"));
        var severDef = DefNamed(magePrecepts, "PreceptDef", "TM_SeverenceRitual");
        var mightDef = DefNamed(magePrecepts, "PreceptDef", "TM_BestowMightRitual");
        Check.Equal(true, severDef.Element("requiredMemes")!.Elements("li").Select(e => e.Value).SequenceEqual(new[] { "TM_Transcendent", "TM_WitchHunters" }),
            "Sever magic requires Transcendent OR Witch Hunters");
        Check.Equal(true, mightDef.Element("requiredMemes")!.Elements("li").Select(e => e.Value).SequenceEqual(new[] { "TM_Transcendent", "TM_MartialCreed" }),
            "Bestow might requires Transcendent OR Martial Creed");
        Check.Equal(true, severDef.Element("description")!.Value.Contains("witchfinder", StringComparison.OrdinalIgnoreCase),
            "Sever magic description mentions witchfinder");
        Check.Equal(true, mightDef.Element("description")!.Value.Contains("drillmaster", StringComparison.OrdinalIgnoreCase),
            "Bestow might description mentions drillmaster");

        // Runtime role gate.
        var voidSeeker = new PreceptDef { defName = "TM_IdeoRole_VoidSeeker" };
        var witchfinder = new PreceptDef { defName = "TM_IdeoRole_Witchfinder" };
        var prev = TorannMagicDefOf.TM_IdeoRole_VoidSeeker;
        try
        {
            TorannMagicDefOf.TM_IdeoRole_VoidSeeker = voidSeeker;
            var classic = new TM_RitualRoleVoidseeker();
            var roleAllowed = typeof(TM_RitualRoleVoidseeker).GetMethod("RoleAllowed", BindingFlags.Instance | BindingFlags.NonPublic)!;
            Check.Equal(true, (bool)roleAllowed.Invoke(classic, [voidSeeker])!, "Classic ritual role accepts the void seeker");
            Check.Equal(false, (bool)roleAllowed.Invoke(classic, [witchfinder])!, "Classic ritual role rejects other roles");
            var sever = new TM_RitualRoleVoidseeker { allowedRoles = [voidSeeker, witchfinder] };
            Check.Equal(true, (bool)roleAllowed.Invoke(sever, [witchfinder])!, "Sever magic role accepts the witchfinder");
        }
        finally { TorannMagicDefOf.TM_IdeoRole_VoidSeeker = prev; }

        // Warrior opinion precepts and Martial Creed requirement.
        var warriors = XDocument.Load(Path.Combine(ideo, "PreceptDefs/TM_Precepts_WarriorOpinion.xml"));
        foreach (string p in new[] { "TM_Warriors_Disdained", "TM_Warriors_Respected", "TM_Warriors_Venerated" })
            Check.Equal("TM_WarriorOpinion", DefNamed(warriors, "PreceptDef", p).Element("issue")?.Value, $"{p} uses the warrior opinion issue");
        var memes = XDocument.Load(Path.Combine(ideo, "MemeDefs/TM_Memes.xml"));
        var creedReq = DefNamed(memes, "MemeDef", "TM_MartialCreed").Element("requireOne")!.Element("li")!.Elements("li").Select(e => e.Value).ToList();
        Check.Equal(true, creedReq.SequenceEqual(new[] { "TM_Warriors_Respected", "TM_Warriors_Venerated" }), "Martial Creed requires respecting or venerating warriors");

        // Themed faction ideologies.
        string factions = Path.Combine(f.Repository, "v1.7/Defs/FactionDefs");
        string? Meme(string file, string faction) => DefNamed(XDocument.Load(Path.Combine(factions, file)), "FactionDef", faction)
            .Element("requiredMemes")?.Element("li")?.Value;
        Check.Equal("TM_WitchHunters", Meme("Faction_MageHunters.xml", "TM_MageHunters"), "Mage hunters are witch hunters");
        Check.Equal("TM_MartialCreed", Meme("Factions_Reclaimed.xml", "TM_WarriorOrder"), "Warrior order follows the martial creed");
        Check.Equal("TM_Transcendent", Meme("Factions_Reclaimed.xml", "TM_DarkCoven"), "Dark coven is transcendent");
        Check.Equal("TM_Transcendent", Meme("Factions_Arcane.xml", "Seers"), "Arcane fold is transcendent");

        // Existing saves / regenerated ideologies get missing roles & rituals added.
        Check.NotNull(typeof(TM_IdeoMemeSync).GetMethod("SyncAll"), "Meme sync entry point exists");
    }

    private static void BrightmageLightTooltipPotencyAndCosts(RuntimeFixture f)
    {
        var light = new HediffComp_LightCapacitance();
        typeof(HediffComp_LightCapacitance).GetField("lightEnergy", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(light, 50f);
        Type metrics = typeof(HediffComp_LightCapacitance).Assembly.GetType("TorannMagic.EnergyStatusMetrics", true)!;
        string tip = (string)metrics.GetMethod("LightTooltip", BindingFlags.Static | BindingFlags.Public)!.Invoke(null, [light])!;
        Check.Equal(true, tip.Contains("50 / 100"), "Tooltip shows stored light: " + tip);
        Check.Equal(true, tip.Contains("x1.00") || tip.Contains("x1,00"), "50 light = x1.00 spell power");
        foreach (string cost in new[] { "3 / pulse", "5-10", "20", "25" })
            Check.Equal(true, tip.Contains(cost), "Tooltip lists light cost " + cost);
        Check.NotNull(metrics.GetMethod("OutlinedLabel", BindingFlags.Static | BindingFlags.Public), "Outlined bar label helper exists");
        string gizmo = File.ReadAllText(Path.Combine(f.Repository, "RimWorldOfMagic/RimWorldOfMagic/Gizmo_EnergyStatus.cs"));
        Check.Equal(false, System.Text.RegularExpressions.Regex.IsMatch(gizmo, @"Widgets\.Label\(rect2, (?!"")"), "Every resource bar number uses the outlined label");
    }

    private static void FlyingSummonJobTrackerTickIntervalGuard(RuntimeFixture f)
    {
        var patchType = typeof(TorannMagicMod.Demon_NoJobWhileInFlight);
        var targetMethods = ((IEnumerable<MethodBase>)patchType
            .GetMethod("TargetMethods", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)!
            .Invoke(null, null)!).ToList();
        Check.Equal(true, targetMethods.Contains(typeof(Pawn_JobTracker).GetMethod(nameof(Pawn_JobTracker.JobTrackerTick))!), "Patches Pawn_JobTracker.JobTrackerTick");
        Check.Equal(true, targetMethods.Contains(typeof(Pawn_JobTracker).GetMethod(nameof(Pawn_JobTracker.JobTrackerTickInterval))!), "Patches Pawn_JobTracker.JobTrackerTickInterval");

        var prevPoppi = TorannMagicDefOf.TM_Poppi;
        var prevDemon = TorannMagicDefOf.TM_DemonR;
        var prevLesser = TorannMagicDefOf.TM_LesserDemonR;
        try
        {
            TorannMagicDefOf.TM_Poppi = Uninit<ThingDef>();
            TorannMagicDefOf.TM_DemonR = Uninit<ThingDef>();
            TorannMagicDefOf.TM_LesserDemonR = Uninit<ThingDef>();
            var otherDef = Uninit<ThingDef>();
            var map = Uninit<Map>();

            Pawn MakePawn(ThingDef def, Map? m, bool spawned)
            {
                var p = Uninit<Pawn>();
                p.def = def;
                typeof(Thing).GetField("mapIndexOrState", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .SetValue(p, spawned ? (sbyte)0 : (sbyte)-1);
                if (m != null)
                {
                    var maps = Current.Game.Maps;
                    if (!maps.Contains(m)) maps.Add(m);
                    typeof(Thing).GetField("mapIndexOrState", BindingFlags.Instance | BindingFlags.NonPublic)!
                        .SetValue(p, spawned ? (sbyte)maps.IndexOf(m) : (sbyte)-1);
                }
                return p;
            }

            var oldGame = Current.Game;
            var game = Uninit<Game>();
            typeof(Game).GetField("maps", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(game, new List<Map> { map });
            Current.Game = game;
            try
            {
                Check.Equal(true, TorannMagicMod.Demon_NoJobWhileInFlight.Prefix(null!), "Null pawn passes through");
                Check.Equal(false, TorannMagicMod.Demon_NoJobWhileInFlight.Prefix(MakePawn(TorannMagicDefOf.TM_Poppi, null, false)), "Despawned TM_Poppi skips job tracker tick");
                Check.Equal(false, TorannMagicMod.Demon_NoJobWhileInFlight.Prefix(MakePawn(TorannMagicDefOf.TM_DemonR, null, false)), "Despawned TM_DemonR skips job tracker tick");
                Check.Equal(false, TorannMagicMod.Demon_NoJobWhileInFlight.Prefix(MakePawn(TorannMagicDefOf.TM_LesserDemonR, null, false)), "Despawned TM_LesserDemonR skips job tracker tick");
                Check.Equal(true, TorannMagicMod.Demon_NoJobWhileInFlight.Prefix(MakePawn(TorannMagicDefOf.TM_Poppi, map, true)), "Spawned TM_Poppi runs job tracker tick");
                Check.Equal(true, TorannMagicMod.Demon_NoJobWhileInFlight.Prefix(MakePawn(otherDef, null, false)), "Unrelated despawned pawn is not blocked");
            }
            finally { Current.Game = oldGame; }
        }
        finally
        {
            TorannMagicDefOf.TM_Poppi = prevPoppi;
            TorannMagicDefOf.TM_DemonR = prevDemon;
            TorannMagicDefOf.TM_LesserDemonR = prevLesser;
        }
    }

    private static void VoidseekerArcanePathwayInspiration(RuntimeFixture f)
    {
        var ideologyField = typeof(ModsConfig).GetField("ideologyActive", BindingFlags.Static | BindingFlags.NonPublic)!;
        var mainThreadField = typeof(UnityData).GetField("mainThreadId", BindingFlags.Static | BindingFlags.NonPublic)!;
        bool oldIdeology = (bool)ideologyField.GetValue(null)!;
        int oldMainThread = (int)mainThreadField.GetValue(null)!;
        var oldGame = Current.Game;
        var oldGifted = TorannMagicDefOf.TM_Gifted;
        var oldVoidSeeker = TorannMagicDefOf.TM_IdeoRole_VoidSeeker;
        try
        {
            ideologyField.SetValue(null, true);
            mainThreadField.SetValue(null, Environment.CurrentManagedThreadId);
            var gifted = new TraitDef { defName = "TM_Gifted", degreeDatas = [new TraitDegreeData { degree = 0, label = "gifted" }] };
            var voidRoleDef = new PreceptDef { defName = "TM_IdeoRole_VoidSeeker" };
            TorannMagicDefOf.TM_Gifted = gifted;
            TorannMagicDefOf.TM_IdeoRole_VoidSeeker = voidRoleDef;

            var playerFaction = Uninit<Faction>();
            playerFaction.def = new FactionDef { isPlayer = true };
            var factionMgr = Uninit<FactionManager>();
            typeof(FactionManager).GetField("ofPlayer", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(factionMgr, playerFaction);
            var world = Uninit<RimWorld.Planet.World>();
            world.factionManager = factionMgr;
            var map = Uninit<Map>();
            map.listerThings = new ListerThings(ListerThingsUse.Global);
            map.passingShipManager = new PassingShipManager(map);
            map.components = [];
            var mapPawns = new MapPawns(map);
            var spawnedList = (List<Pawn>)mapPawns.AllPawnsSpawned;
            map.mapPawns = mapPawns;

            var game = Uninit<Game>();
            typeof(Game).GetField("worldInt", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(game, world);
            typeof(Game).GetField("maps", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(game, new List<Map> { map });
            Current.Game = game;

            Ideo MakeVoidseekerIdeo(Pawn assignee)
            {
                var role = Uninit<Precept_RoleSingle>();
                role.def = voidRoleDef;
                role.chosenPawn = new IdeoRoleInstance(role) { pawn = assignee };
                var ideo = Uninit<Ideo>();
                typeof(Ideo).GetField("precepts", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(ideo, new List<Precept> { role });
                ideo.cachedPossibleRoles = new List<Precept_Role> { role };
                return ideo;
            }

            Pawn MakeColonist(bool isGifted, bool spawned)
            {
                var p = Uninit<Pawn>();
                var raceDef = Uninit<ThingDef>();
                raceDef.race = new RaceProperties { intelligence = Intelligence.Humanlike };
                p.def = raceDef;
                p.kindDef = new PawnKindDef { race = raceDef };
                typeof(Thing).GetField("factionInt", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(p, playerFaction);
                typeof(Thing).GetField("mapIndexOrState", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(p, spawned ? (sbyte)0 : (sbyte)-1);
                var traits = new TraitSet(p);
                if (isGifted) traits.allTraits.Add(new Trait(gifted, 0, true));
                p.story = Uninit<Pawn_StoryTracker>();
                p.story.traits = traits;
                p.ageTracker = Uninit<Pawn_AgeTracker>();
                typeof(Pawn_AgeTracker).GetField("ageBiologicalTicksInt", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(p.ageTracker, 20L * 3600000L);
                p.health = Uninit<Pawn_HealthTracker>();
                typeof(Pawn_HealthTracker).GetField("healthState", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(p.health, PawnHealthState.Mobile);
                p.health.hediffSet = new HediffSet(p);
                p.mindState = Uninit<Pawn_MindState>();
                p.mindState.mentalStateHandler = new MentalStateHandler(p);
                p.ideo = Uninit<Pawn_IdeoTracker>();
                return p;
            }

            var worker = new InspirationWorker_ArcanePathway
            {
                def = new InspirationDef
                {
                    defName = "ID_ArcanePathways",
                    allowedOnAnimals = false,
                    allowedOnNonColonists = false,
                    allowedOnDownedPawns = false,
                    requiredNonDisabledStats = [],
                    requiredSkills = []
                }
            };

            var offMap = MakeColonist(true, false);
            Check.Equal(false, worker.InspirationCanOccur(offMap), "Off-map pawn returns false instead of throwing NRE");

            var soleVoidseeker = MakeColonist(true, true);
            typeof(Pawn_IdeoTracker).GetField("ideo", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(soleVoidseeker.ideo, MakeVoidseekerIdeo(soleVoidseeker));
            Check.Equal(voidRoleDef, soleVoidseeker.Ideo.GetRole(soleVoidseeker)?.def, "Test fixture assigns Voidseeker role to soleVoidseeker");
            spawnedList.Add(soleVoidseeker);
            Check.Equal(false, worker.InspirationCanOccur(soleVoidseeker), "Sole Voidseeker cannot satisfy their own Arcane Path inspiration");

            var otherVoidseeker = MakeColonist(false, true);
            typeof(Pawn_IdeoTracker).GetField("ideo", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(otherVoidseeker.ideo, MakeVoidseekerIdeo(otherVoidseeker));
            Check.Equal(voidRoleDef, otherVoidseeker.Ideo.GetRole(otherVoidseeker)?.def, "Test fixture assigns Voidseeker role to otherVoidseeker");
            spawnedList.Add(otherVoidseeker);
            Check.Equal(true, worker.InspirationCanOccur(soleVoidseeker), "Gifted Voidseeker can receive Arcane Path inspiration when another Voidseeker is on the map");
        }
        finally
        {
            ideologyField.SetValue(null, oldIdeology);
            mainThreadField.SetValue(null, oldMainThread);
            Current.Game = oldGame;
            TorannMagicDefOf.TM_Gifted = oldGifted;
            TorannMagicDefOf.TM_IdeoRole_VoidSeeker = oldVoidSeeker;
        }
    }

    private static void ManaweaveExcludedFromNonMagicDefaultBillFilters(RuntimeFixture f)
    {
        ThingDef MakeDef(string name) { var d = Uninit<ThingDef>(); d.defName = name; d.virtualDefs = []; return d; }
        var manaweave = MakeDef("TM_Manaweave");
        var cloth = MakeDef("Cloth");
        var wool = MakeDef("WoolSheep");

        RecipeDef MakeTailorRecipe(string defName, string? producedDefName = null, bool fixedManaweave = false)
        {
            var r = new RecipeDef
            {
                defName = defName,
                fixedIngredientFilter = new ThingFilter(),
                defaultIngredientFilter = new ThingFilter(),
                ingredients = [],
                products = producedDefName != null ? [new ThingDefCountClass(MakeDef(producedDefName), 1)] : []
            };
            r.fixedIngredientFilter.SetAllow(cloth, true);
            r.fixedIngredientFilter.SetAllow(wool, true);
            r.fixedIngredientFilter.SetAllow(manaweave, true);
            r.defaultIngredientFilter.CopyAllowancesFrom(r.fixedIngredientFilter);
            if (fixedManaweave)
            {
                var ing = new IngredientCount();
                ing.filter.SetAllow(manaweave, true);
                r.ingredients.Add(ing);
            }
            return r;
        }

        var vanillaTuque = MakeTailorRecipe("Make_Apparel_Tuque", "Apparel_Tuque");
        Check.Equal(true, ManaweaveBillDefaultFilter.ApplyToRecipe(vanillaTuque, manaweave), "Vanilla tuque recipe updated");
        Check.Equal(false, vanillaTuque.defaultIngredientFilter.Allows(manaweave), "TM_Manaweave disabled by default on vanilla tailoring bill");
        Check.Equal(true, vanillaTuque.fixedIngredientFilter.Allows(manaweave), "TM_Manaweave remains selectable manually in fixedIngredientFilter");
        Check.Equal(true, vanillaTuque.defaultIngredientFilter.Allows(cloth) && vanillaTuque.defaultIngredientFilter.Allows(wool), "Normal textiles remain enabled by default");

        var rwomRobe = MakeTailorRecipe("TM_MakeRobe", "TM_Robe");
        Check.Equal(false, ManaweaveBillDefaultFilter.ApplyToRecipe(rwomRobe, manaweave), "RWoM TM_ recipe untouched");
        Check.Equal(true, rwomRobe.defaultIngredientFilter.Allows(manaweave), "TM_Manaweave remains default-enabled on RWoM recipes");

        var fixedRecipe = MakeTailorRecipe("Mod_ArcaneCloak", "Mod_ArcaneCloak", fixedManaweave: true);
        Check.Equal(false, ManaweaveBillDefaultFilter.ApplyToRecipe(fixedRecipe, manaweave), "Recipe requiring TM_Manaweave as fixed ingredient untouched");
        Check.Equal(true, fixedRecipe.defaultIngredientFilter.Allows(manaweave), "TM_Manaweave remains enabled when required");
    }

    private static void AxlabenFeedbackBatch(RuntimeFixture f)
    {
        // 1. Chain Lightning cooldown raised to 30s in both main XML and Bridge XML.
        var shamanDoc = XDocument.Load(Path.Combine(f.Repository, "v1.7/Defs/AbilityDefs/Abilities_TMagic_Shaman.xml"));
        var chainDef = DefNamed(shamanDoc, "TorannMagic.TMAbilityDef", "TM_ChainLightning");
        Check.Equal("30", chainDef.Element("MainVerb")?.Element("SecondsToRecharge")?.Value, "TM_ChainLightning cooldown is 30s");

        var bridgeDoc = XDocument.Load(Path.Combine(f.Repository, "v1.7/Defs/AbilityDefs/Bridge/Bridge_Abilities_TMagic_Shaman.xml"));
        var bridgeCd = bridgeDoc.Root!.Descendants("abilityDef")
            .First(e => e.Value == "TM_ChainLightning").Parent!.Element("SecondsToRecharge")?.Value;
        Check.Equal("30", bridgeCd, "Bridge TM_ChainLightning cooldown is 30s");

        // 2. Area_TMChargeBattery contract + AutocastPolicy registration.
        var chargeArea = new Area_TMChargeBattery();
        Check.Equal("charge battery", chargeArea.Label, "Area_TMChargeBattery label matches transmutate/earth sprites pattern");
        Check.Equal(true, chargeArea.GetUniqueLoadID().EndsWith("_TMChargeBattery"), "Area_TMChargeBattery unique load ID");
        var cbDef = Uninit<TMAbilityDef>();
        cbDef.defName = "TM_ChargeBattery";
        Check.Equal(true, TorannMagic.AutoCast.AutocastPolicy.UsesLegacyEvaluator(cbDef, might: false, drafted: false, hunting: false),
            "TM_ChargeBattery registered in AutocastPolicy.MagicUndrafted");

        // 3. Context-aware AUTO tooltip keys.
        Check.Equal("TM_Autocast_Desc_ChargeBattery", TorannMagic.Hud.TMAbilityBarOverlay.GetAutocastBehaviorKey(cbDef), "AUTO tooltip key for TM_ChargeBattery");
        var transDef = Uninit<TMAbilityDef>(); transDef.defName = "TM_Transmutate";
        Check.Equal("TM_Autocast_Desc_Transmutate", TorannMagic.Hud.TMAbilityBarOverlay.GetAutocastBehaviorKey(transDef), "AUTO tooltip key for TM_Transmutate");
        var healDef = Uninit<TMAbilityDef>(); healDef.defName = "TM_Heal";
        Check.Equal("TM_Autocast_Desc_Heal", TorannMagic.Hud.TMAbilityBarOverlay.GetAutocastBehaviorKey(healDef), "AUTO tooltip key for TM_Heal");
        var fireDef = Uninit<TMAbilityDef>(); fireDef.defName = "TM_Firebolt"; fireDef.MainVerb = new AbilityUser.VerbProperties_Ability { isViolent = true };
        Check.Equal("TM_Autocast_Desc_Combat", TorannMagic.Hud.TMAbilityBarOverlay.GetAutocastBehaviorKey(fireDef), "AUTO tooltip key for combat spell");

        // 4. 9-language parity for TM_MegaUpdateUX.xml (including all 9 TM_Autocast_Desc_* keys).
        string langRoot = Path.Combine(f.Repository, "v1.7/Languages");
        var uxDirs = Directory.GetDirectories(langRoot)
            .Where(d => File.Exists(Path.Combine(d, "Keyed/TM_MegaUpdateUX.xml")))
            .OrderBy(d => d).ToList();
        Check.Equal(true, uxDirs.Count >= 9, $"Found all 9 TM_MegaUpdateUX.xml files ({uxDirs.Count})");
        var enKeys = XDocument.Load(Path.Combine(langRoot, "English/Keyed/TM_MegaUpdateUX.xml")).Root!.Elements().Select(e => e.Name.LocalName).ToList();
        Check.Equal(true, enKeys.Contains("TM_Autocast_Desc_ChargeBattery") && enKeys.Contains("TM_Autocast_Desc_Combat"), "English contains new AUTO desc keys");
        foreach (string dir in uxDirs)
        {
            var keys = XDocument.Load(Path.Combine(dir, "Keyed/TM_MegaUpdateUX.xml")).Root!.Elements().Select(e => e.Name.LocalName).ToList();
            Check.Equal(true, keys.SequenceEqual(enKeys), $"{Path.GetFileName(dir)} TM_MegaUpdateUX.xml key parity");
        }
    }

    private static void BookReadingLoopGuard(RuntimeFixture f)
    {
        var tmAsm = typeof(CompClassProgression).Assembly;
        var patchType = tmAsm.GetType("TorannMagic.Patch_BookUtility_TryGetRandomBookToRead", true)!;
        var attr = patchType.GetCustomAttributesData()
            .FirstOrDefault(a => a.AttributeType.FullName == "HarmonyLib.HarmonyPatch");
        Check.NotNull(attr, "Patch_BookUtility_TryGetRandomBookToRead carries HarmonyPatch attribute");
        Check.Equal(typeof(BookUtility), (Type?)attr!.ConstructorArguments[0].Value, "Patch targets Verse.BookUtility");
        Check.Equal(nameof(BookUtility.TryGetRandomBookToRead), (string?)attr.ConstructorArguments[1].Value, "Patch targets TryGetRandomBookToRead");
        Check.Equal("TorannMagic", patchType.Namespace, "Patch lives in TorannMagic namespace (active in both Classic and Progression modes)");

        // Verify Harmony actually binds the prefix to BookUtility.TryGetRandomBookToRead cleanly.
        var target = typeof(BookUtility).GetMethod(nameof(BookUtility.TryGetRandomBookToRead), BindingFlags.Static | BindingFlags.Public)!;
        Check.NotNull(target, "Target BookUtility.TryGetRandomBookToRead resolves");
        var harmonyType = AppDomain.CurrentDomain.GetAssemblies()
            .Select(a => a.GetType("HarmonyLib.Harmony", false))
            .First(t => t != null)!;
        var harmony = Activator.CreateInstance(harmonyType, "rwom.test.bookreadingloopguard")!;
        try
        {
            var processor = harmonyType.GetMethod("CreateClassProcessor", [typeof(Type)])!.Invoke(harmony, [patchType])!;
            var patched = (System.Collections.IList)processor.GetType().GetMethod("Patch")!.Invoke(processor, null)!;
            Check.Equal(1, patched.Count, "Harmony binds prefix cleanly");
            var info = harmonyType.GetMethod("GetPatchInfo")!.Invoke(null, [target])!;
            var prefixes = (System.Collections.IEnumerable)info.GetType().GetField("Prefixes")!.GetValue(info)!;
            bool registered = prefixes.Cast<object>().Any(p => (string?)p.GetType().GetField("owner")!.GetValue(p) == "rwom.test.bookreadingloopguard");
            Check.Equal(true, registered, "Prefix registered on BookUtility.TryGetRandomBookToRead");

            // Null-map pawn safely returns false with book == null and __result == false.
            var pawn = Uninit<Pawn>();
            object?[] args = [pawn, null, true];
            bool runOriginal = (bool)patchType.GetMethod("Prefix", BindingFlags.Static | BindingFlags.Public)!.Invoke(null, args)!;
            Check.Equal(false, runOriginal, "Null-map pawn skips original method");
            Check.Equal(true, args[1] == null, "Null-map pawn leaves out book null");
            Check.Equal(false, (bool)args[2]!, "Null-map pawn sets __result false");
        }
        finally
        {
            harmonyType.GetMethod("UnpatchAll", [typeof(string)])!.Invoke(harmony, ["rwom.test.bookreadingloopguard"]);
        }

        // Verify IsRWoMClassBook classification.
        var isClassBook = patchType.GetMethod("IsRWoMClassBook", BindingFlags.Static | BindingFlags.NonPublic)!;
        var grimoire = Uninit<Book>(); grimoire.def = Uninit<ThingDef>(); grimoire.def.defName = "TM_Grimoire";
        var manual = Uninit<Book>(); manual.def = Uninit<ThingDef>(); manual.def.defName = "TM_CombatManual";
        var plain = Uninit<Book>(); plain.def = Uninit<ThingDef>(); plain.def.defName = "TextBook";
        Check.Equal(true, (bool)isClassBook.Invoke(null, [grimoire])!, "TM_Grimoire identified as RWoM class book");
        Check.Equal(true, (bool)isClassBook.Invoke(null, [manual])!, "TM_CombatManual identified as RWoM class book");
        Check.Equal(false, (bool)isClassBook.Invoke(null, [plain])!, "Vanilla textbook is not an RWoM class book");

        var doersField = typeof(CompReadable).GetField("doers", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var magicDoerBook = Uninit<Book>(); magicDoerBook.def = Uninit<ThingDef>(); magicDoerBook.def.defName = "CustomMagicBook";
        var magicComp = Uninit<CompBook>();
        doersField.SetValue(magicComp, new List<ReadingOutcomeDoer> { Uninit<ReadingOutcomeDoerGainMagicExp>() });
        typeof(ThingWithComps).GetField("comps", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(magicDoerBook, new List<ThingComp> { magicComp });
        Check.Equal(true, (bool)isClassBook.Invoke(null, [magicDoerBook])!, "Book with ReadingOutcomeDoerGainMagicExp identified as RWoM class book");
        var mightComp = Uninit<CompBook>();
        var mightDoerBook = Uninit<Book>(); mightDoerBook.def = Uninit<ThingDef>(); mightDoerBook.def.defName = "CustomMightBook";
        doersField.SetValue(mightComp, new List<ReadingOutcomeDoer> { Uninit<ReadingOutcomeDoerGainMightExp>() });
        typeof(ThingWithComps).GetField("comps", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(mightDoerBook, new List<ThingComp> { mightComp });
        Check.Equal(true, (bool)isClassBook.Invoke(null, [mightDoerBook])!, "Book with ReadingOutcomeDoerGainMightExp identified as RWoM class book");

        // Verify source guards both CanReadBook and class-book ProvidesOutcome.
        string src = File.ReadAllText(Path.Combine(f.Repository, "RimWorldOfMagic/RimWorldOfMagic/ReadingOutcomeDoerGainMagicExp.cs"));
        Check.Equal(true, src.Contains("if (!BookUtility.CanReadBook(book, pawn, out _)) return false;"), "Autonomous picker rejects books failing CanReadBook");
        Check.Equal(true, src.Contains("if (IsRWoMClassBook(book) && !book.ProvidesOutcome(pawn)) return false;"), "Autonomous picker rejects RWoM class books without outcome for pawn");
    }

    private static void AltarMageManaBarGizmo(RuntimeFixture f)
    {
        string harmonySrc = File.ReadAllText(Path.Combine(f.Repository, "RimWorldOfMagic/RimWorldOfMagic/HarmonyPatches.cs"));
        int wIdx = harmonySrc.IndexOf("bool canPromoteWanderer =", StringComparison.Ordinal);
        int fIdx = harmonySrc.IndexOf("bool canPromoteWayfarer =", StringComparison.Ordinal);
        int gIdx = harmonySrc.IndexOf("bool hasActiveClassResource =", StringComparison.Ordinal);
        Check.Equal(true, wIdx > 0 && fIdx > wIdx && gIdx > fIdx, "Located Wanderer/Wayfarer/Gizmo_EnergyStatus blocks");

        string wandererBlock = harmonySrc.Substring(wIdx, fIdx - wIdx);
        string wayfarerBlock = harmonySrc.Substring(fIdx, gIdx - fIdx);
        string gizmoBlock = harmonySrc.Substring(gIdx, Math.Min(1200, harmonySrc.Length - gIdx));

        Check.Equal(true, wandererBlock.Contains("betaGizmoState.Vocation == ClassProgression.Vocation.None &&"),
            "canPromoteWanderer first branch requires Vocation.None (already-enrolled Mage is not offered Wanderer)");
        Check.Equal(true, wayfarerBlock.Contains("betaGizmoState.Vocation == ClassProgression.Vocation.None &&"),
            "canPromoteWayfarer first branch requires Vocation.None (already-enrolled Warrior is not offered Wayfarer)");
        Check.Equal(true, gizmoBlock.Contains("if (!canBecomeClassless || hasActiveClassResource)"),
            "Active class resource (magic/might/item) always renders Gizmo_EnergyStatus even when Wanderer/Wayfarer promotion is also available");
    }

    private static void CommanderPerAllyAndWandererGizmo(RuntimeFixture f)
    {
        string ordersSrc = File.ReadAllText(Path.Combine(f.Repository, "RimWorldOfMagic/RimWorldOfMagic/ClassProgression/CommanderOrders.cs"));
        Check.Equal(true, ordersSrc.Contains("if(order==CommanderOrder.Crew && accepted>0)"), "Work Crew assigns a distinct receipt serial per accepted ally");
        Check.Equal(true, ordersSrc.Contains("assignmentSerial=System.Math.Max(serial,data.Serial)+1;"), "Distinct receipt serials avoid collision with caller serial");

        string receiptsSrc = File.ReadAllText(Path.Combine(f.Repository, "RimWorldOfMagic/RimWorldOfMagic/ClassProgression/CommanderWorkReceipts.cs"));
        Check.Equal(true, receiptsSrc.Contains("TM_CommanderSupplyCredited"), "Credited haul displays positive feedback");
        Check.Equal(true, receiptsSrc.Contains("TM_CommanderHaulNotCredited"), "Uncredited Work Crew haul explains why it did not count");

        string harmonySrc = File.ReadAllText(Path.Combine(f.Repository, "RimWorldOfMagic/RimWorldOfMagic/HarmonyPatches.cs"));
        Check.Equal(true, harmonySrc.Contains("ClassProgression.JobDriver_WandererSurvey.Eligible(__instance)"), "Direct Wanderer survey gizmo gated by Eligible");
        Check.Equal(true, harmonySrc.Contains("ClassProgression.JobDriver_WandererSurvey.SelectSite(surveyPawn)"), "Direct Wanderer survey gizmo opens site targeter");
    }

    private static void HealingTotemHealsAllies(RuntimeFixture f)
    {
        var map = Uninit<Map>();
        var mapPawns = Uninit<MapPawns>();
        typeof(Map).GetField("mapPawns", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.SetValue(map, mapPawns);

        var playerFac = new Faction { def = new FactionDef() };
        var allyFac = new Faction { def = new FactionDef() };
        var neutralFac = new Faction { def = new FactionDef() };
        var hostileFac = new Faction { def = new FactionDef() };
        typeof(Faction).GetField("relations", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(allyFac, new List<FactionRelation> { new() { other = playerFac, kind = FactionRelationKind.Ally } });
        typeof(Faction).GetField("relations", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(neutralFac, new List<FactionRelation> { new() { other = playerFac, kind = FactionRelationKind.Neutral } });
        typeof(Faction).GetField("relations", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(hostileFac, new List<FactionRelation> { new() { other = playerFac, kind = FactionRelationKind.Hostile } });

        Pawn Injured(Faction fac, bool prisoner = false)
        {
            var p = Uninit<Pawn>();
            typeof(Thing).GetField("factionInt", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(p, fac);
            typeof(Thing).GetField("positionInt", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(p, new IntVec3(5, 0, 5));
            var td = Uninit<ThingDef>();
            var rp = Uninit<RaceProperties>();
            typeof(RaceProperties).GetField("intelligence", BindingFlags.Instance | BindingFlags.Public)!.SetValue(rp, Intelligence.Humanlike);
            typeof(ThingDef).GetField("race", BindingFlags.Instance | BindingFlags.Public)!.SetValue(td, rp);
            p.def = td;
            var health = Uninit<Pawn_HealthTracker>();
            typeof(Pawn_HealthTracker).GetField("healthState", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(health, PawnHealthState.Mobile);
            var hset = Uninit<HediffSet>();
            var injury = new Hediff_Injury { def = new HediffDef { defName = "Cut" }, pawn = p };
            typeof(Hediff).GetField("severityInt", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(injury, 5f);
            hset.hediffs = [injury];
            health.hediffSet = hset;
            p.health = health;
            var guest = new Pawn_GuestTracker(p);
            if (prisoner) guest.guestStatusInt = GuestStatus.Prisoner;
            p.guest = guest;
            return p;
        }

        var ally = Injured(allyFac);
        var allyPrisoner = Injured(allyFac, prisoner: true);
        var neutral = Injured(neutralFac);
        var hostile = Injured(hostileFac);

        void SetSpawned(List<Pawn> pawns)
            => typeof(MapPawns).GetField("pawnsSpawned", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(mapPawns, pawns);

        // Default 6-arg overload excludes allies (preserves existing behavior).
        SetSpawned([ally]);
        Check.Equal(true, TM_Calc.FindNearbyInjuredPawn(new IntVec3(5, 0, 5), map, playerFac, 20, 0f, true) == null,
            "6-arg FindNearbyInjuredPawn excludes allied faction by default");

        // 7-arg overload with includeAllies=true heals allies...
        Check.Same(ally, TM_Calc.FindNearbyInjuredPawn(new IntVec3(5, 0, 5), map, playerFac, 20, 0f, true, true)!,
            "includeAllies=true selects injured ally");

        // ...and excludes allied prisoners, neutrals, and hostiles.
        SetSpawned([allyPrisoner, neutral, hostile]);
        Check.Equal(true, TM_Calc.FindNearbyInjuredPawn(new IntVec3(5, 0, 5), map, playerFac, 20, 0f, true, true) == null,
            "includeAllies=true excludes allied prisoners, neutrals, and hostiles");

        string totemSrc = File.ReadAllText(Path.Combine(f.Repository, "RimWorldOfMagic/RimWorldOfMagic/Building_TMTotem_Healing.cs"));
        Check.Equal(true, totemSrc.Contains("FindNearbyInjuredPawn(this.Position, this.Map, this.Faction, (int)range, 0f, true, true)"),
            "Healing totem calls FindNearbyInjuredPawn with includeAllies=true");
    }

    private static void FullHeadApparelExplicitBodyPartGroups(RuntimeFixture f)
    {
        var doc = XDocument.Load(Path.Combine(f.Repository, "v1.7/Defs/ThingDefs/TM_Apparel.xml"));
        string[] expected = ["FullHead", "UpperHead", "Eyes", "Teeth", "Mouth"];
        string[] fullHeadItems =
        [
            "TM_HoodOfProtection",
            "TM_DiscipleHood",
            "ArcaneHood",
            "HoodOfMadness",
            "TM_SagesMask",
            "RoyalHelm",
            "ParagonHelm",
            "TM_Necromancer_Hood",
            "TM_DreamcatcherCoronet",
        ];
        foreach (string defName in fullHeadItems)
        {
            var groups = DefNamed(doc, "ThingDef", defName).Element("apparel")!.Element("bodyPartGroups")!
                .Elements("li").Select(e => e.Value).ToList();
            Check.Equal(true, expected.SequenceEqual(groups), $"{defName} lists FullHead/UpperHead/Eyes/Teeth/Mouth explicitly");
        }

        // Partial headgear keeps its narrow coverage.
        var wizardHatGroups = DefNamed(doc, "ThingDef", "TM_WizardHat").Element("apparel")!.Element("bodyPartGroups")!
            .Elements("li").Select(e => e.Value).ToList();
        Check.Equal(true, wizardHatGroups.SequenceEqual(["UpperHead"]), "TM_WizardHat keeps UpperHead only");
        var necroMaskGroups = DefNamed(doc, "ThingDef", "TM_Necromancer_Mask").Element("apparel")!.Element("bodyPartGroups")!
            .Elements("li").Select(e => e.Value).ToList();
        Check.Equal(true, necroMaskGroups.SequenceEqual(["Eyes", "Teeth", "Mouth"]), "TM_Necromancer_Mask keeps face-only groups");
    }

    private static void ArcanePathwayBestowCustomClass(RuntimeFixture f)
    {
        var oldCustomClasses = TorannMagic.TM_ClassUtility.CustomClasses;
        var oldGifted = TorannMagicDefOf.TM_Gifted;
        var oldArcanePathways = TorannMagicDefOf.ID_ArcanePathways;
        var oldSettings = TorannMagic.ModOptions.Settings.Instance;
        var oldMagicTraits = typeof(TM_Data).GetField("_EnabledMagicTraits", BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null);
        try
        {
            var gifted = new TraitDef { defName = "TM_Gifted", degreeDatas = [new TraitDegreeData { degree = 0, label = "gifted" }] };
            var explorerTrait = new TraitDef
            {
                defName = "TM_Explorer",
                degreeDatas = [new TraitDegreeData { degree = 4, label = "Explorer" }]
            };
            var arcanistTrait = new TraitDef
            {
                defName = "Arcanist",
                degreeDatas = [new TraitDegreeData { degree = 0, label = "Arcanist" }]
            };
            var pathwayDef = new InspirationDef { defName = "ID_ArcanePathways", label = "arcane path", baseDurationDays = 2f };
            TorannMagicDefOf.TM_Gifted = gifted;
            TorannMagicDefOf.ID_ArcanePathways = pathwayDef;

            var explorerCc = new TorannMagic.TMDefs.TM_CustomClass
            {
                classTrait = explorerTrait,
                traitDegree = 4,
                isMage = true,
                isFighter = true,
                isAdvancedClass = false,
                classMageAbilities = [],
                classFighterAbilities = []
            };
            TorannMagic.TM_ClassUtility.CustomClasses = [explorerCc];

            // Deliberately omit TM_Explorer from Settings.CustomClass to ensure EnabledMagicTraits does not throw KeyNotFoundException.
            var settings = new TorannMagic.ModOptions.Settings();
            settings.CustomClass = new Dictionary<string, bool>();
            TorannMagic.ModOptions.Settings.Instance = settings;
            typeof(TM_Data).GetField("_EnabledMagicTraits", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, null);

            var enabled = TM_Data.EnabledMagicTraits;
            Check.Equal(true, enabled.Contains(explorerTrait), "EnabledMagicTraits includes custom mage class even when absent from Settings.CustomClass dictionary");

            // Inspiration must resolve by traitDefName even when mageIndex is stale / out of bounds.
            var insp = new TM_Inspiration_ArcanePathway
            {
                def = pathwayDef,
                traitDefName = "TM_Explorer",
                mageIndex = 999
            };
            Check.Equal(explorerTrait, insp.ResolveTargetTrait(), "ResolveTargetTrait resolves TM_Explorer by traitDefName when mageIndex is out of bounds");

            // Granting TM_Explorer (traitDegree = 4, dual mage+fighter) via BestowClass removes TM_Gifted, grants degree 4, and ends inspiration.
            var pawn = Uninit<Pawn>();
            var raceDef = Uninit<ThingDef>();
            raceDef.race = new RaceProperties { intelligence = Intelligence.Humanlike };
            pawn.def = raceDef;
            pawn.kindDef = new PawnKindDef { race = raceDef };
            var traits = new TraitSet(pawn);
            traits.allTraits.Add(new Trait(gifted, 0, true));
            pawn.story = Uninit<Pawn_StoryTracker>();
            pawn.story.traits = traits;
            pawn.health = Uninit<Pawn_HealthTracker>();
            typeof(Pawn_HealthTracker).GetField("healthState", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(pawn.health, PawnHealthState.Mobile);
            pawn.health.hediffSet = new HediffSet(pawn);
            pawn.workSettings = Uninit<Pawn_WorkSettings>();
            typeof(Pawn_WorkSettings).GetField("pawn", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(pawn.workSettings, pawn);
            pawn.skills = Uninit<Pawn_SkillTracker>();
            pawn.skills.skills = new List<SkillRecord>();
            typeof(Pawn_SkillTracker).GetField("pawn", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(pawn.skills, pawn);
            pawn.needs = Uninit<Pawn_NeedsTracker>();
            typeof(Pawn_NeedsTracker).GetField("pawn", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(pawn.needs, pawn);
            typeof(Pawn_NeedsTracker).GetField("needs", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(pawn.needs, new List<Need>());
            var mind = Uninit<Pawn_MindState>();
            var ih = new InspirationHandler(pawn);
            typeof(InspirationHandler).GetField("curState", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(ih, insp);
            mind.inspirationHandler = ih;
            pawn.mindState = mind;
            insp.pawn = pawn;
            typeof(Thing).GetField("mapIndexOrState", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(pawn, (sbyte)0);
            typeof(ThingWithComps).GetField("comps", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(pawn, new List<ThingComp>());

            JobDriver_BestowClass.BestowClass(pawn, null);
            var granted = pawn.story.traits.GetTrait(explorerTrait);
            if (granted == null)
            {
                bool chosen = (bool)typeof(ClassEnrollment).GetMethod("HasChosenClass", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [pawn])!;
                string diag = $"inspired={pawn.Inspired} inspType={pawn.Inspiration?.GetType().Name} allergy={ManaAllergy.HasManaAllergy(pawn)} chosen={chosen} resolved={insp.ResolveTargetTrait()?.defName} traits=[{string.Join(",", pawn.story.traits.allTraits.Select(t => t.def?.defName + ":" + t.Degree))}]";
                throw new InvalidOperationException("BestowClass did not grant TM_Explorer: " + diag);
            }
            Check.Equal(true, granted != null, "BestowClass granted TM_Explorer trait");
            Check.Equal(4, granted!.Degree, "BestowClass granted custom class traitDegree 4");
            Check.Equal(false, pawn.story.traits.HasTrait(gifted), "BestowClass consumed TM_Gifted");
            Check.Equal(false, pawn.Inspired, "BestowClass ended Arcane Pathway inspiration");

            // Verify fallback to bounds-checked mageIndex for legacy saves without traitDefName.
            typeof(TM_Data).GetField("_EnabledMagicTraits", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, new List<TraitDef> { arcanistTrait, explorerTrait });
            var legacyInsp = new TM_Inspiration_ArcanePathway { def = pathwayDef, mageIndex = 1, traitDefName = null };
            Check.Equal(explorerTrait, legacyInsp.ResolveTargetTrait(), "Legacy inspiration without traitDefName still falls back to bounds-checked mageIndex");
            var badLegacy = new TM_Inspiration_ArcanePathway { def = pathwayDef, mageIndex = -5, traitDefName = null };
            Check.Equal(true, badLegacy.ResolveTargetTrait() == null, "Out-of-bounds legacy mageIndex returns null instead of throwing");

            // Verify TM_RitualRoleGiftedInspired rejects Mana Allergy pawns upfront.
            var allergyTraitDef = new TraitDef { defName = ManaAllergy.TraitDefName, degreeDatas = [new TraitDegreeData { degree = 0, label = "mana allergy" }] };
            var allergyPawn = Uninit<Pawn>();
            allergyPawn.def = raceDef;
            var playerFaction = Uninit<Faction>();
            playerFaction.def = new FactionDef { isPlayer = true };
            typeof(Thing).GetField("factionInt", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(allergyPawn, playerFaction);
            allergyPawn.story = Uninit<Pawn_StoryTracker>();
            var allergyTraits = new TraitSet(allergyPawn);
            allergyTraits.allTraits.Add(new Trait(gifted, 0, true));
            allergyTraits.allTraits.Add(new Trait(allergyTraitDef, 0, true));
            allergyPawn.story.traits = allergyTraits;
            allergyPawn.ideo = Uninit<Pawn_IdeoTracker>();
            typeof(Pawn_IdeoTracker).GetField("ideo", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(allergyPawn.ideo, Uninit<Ideo>());
            allergyPawn.health = Uninit<Pawn_HealthTracker>();
            typeof(Pawn_HealthTracker).GetField("healthState", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(allergyPawn.health, PawnHealthState.Mobile);
            allergyPawn.health.hediffSet = new HediffSet(allergyPawn);
            var allergyMind = Uninit<Pawn_MindState>();
            var allergyIh = new InspirationHandler(allergyPawn);
            typeof(InspirationHandler).GetField("curState", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(allergyIh, new TM_Inspiration_ArcanePathway { def = pathwayDef, pawn = allergyPawn });
            allergyMind.inspirationHandler = allergyIh;
            allergyPawn.mindState = allergyMind;
            Check.Equal(true, ManaAllergy.HasManaAllergy(allergyPawn), "Test fixture pawn has Mana Allergy");
            var role = new TM_RitualRoleGiftedInspired();
            bool allowed = role.AppliesToPawn(allergyPawn, out _, TargetInfo.Invalid, null, null, null, true);
            Check.Equal(false, allowed, "TM_RitualRoleGiftedInspired rejects Mana Allergy pawn upfront");
        }
        finally
        {
            TorannMagic.TM_ClassUtility.CustomClasses = oldCustomClasses;
            TorannMagicDefOf.TM_Gifted = oldGifted;
            TorannMagicDefOf.ID_ArcanePathways = oldArcanePathways;
            TorannMagic.ModOptions.Settings.Instance = oldSettings;
            typeof(TM_Data).GetField("_EnabledMagicTraits", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, oldMagicTraits);
        }
    }

    private static void AnimaBiomesLandmarksAndModdedFlora(RuntimeFixture f)
    {
        // World-level Anima biome / mutator / exclusion checks
        var animaBiome = new BiomeDef { defName = "AnimaForest", inVacuum = false };
        var tempBiome = new BiomeDef { defName = "TemperateForest", inVacuum = false };
        var vacBiome = new BiomeDef { defName = "OuterSpaceBiome", inVacuum = true };

        var tile = Uninit<RimWorld.Planet.Tile>();
        tile.PrimaryBiome = animaBiome;
        tile.mutatorsNullable = [new TileMutatorDef { defName = "VEE_AnimaSoils" }, new TileMutatorDef { defName = "VEE_AnimaFlora" }];
        Check.Equal(true, TorannMagic.AetherFlow.WorldComponent_AetherCurrents.EvaluateAnimaTileBonus(tile, out float dens, out float grace), "AnimaForest + VLE mutators detected");
        Check.Equal(true, dens > 0.10f && dens <= 0.22f, $"Anima tile density bonus bounded ({dens:F3})");
        Check.Equal(true, grace >= 0.50f && grace <= 0.65f, $"Anima tile grace strength bounded ({grace:F3})");

        var vacTile = Uninit<RimWorld.Planet.Tile>();
        vacTile.PrimaryBiome = vacBiome;
        Check.Equal(false, TorannMagic.AetherFlow.WorldComponent_AetherCurrents.EvaluateAnimaTileBonus(vacTile, out _, out _), "Vacuum tile gets no Anima Grace bonus");

        var plainTile = Uninit<RimWorld.Planet.Tile>();
        plainTile.PrimaryBiome = tempBiome;
        plainTile.mutatorsNullable = [new TileMutatorDef { defName = "VEE_FakeAnimaLandmark" }];
        Check.Equal(false, TorannMagic.AetherFlow.WorldComponent_AetherCurrents.EvaluateAnimaTileBonus(plainTile, out _, out _), "Fake/non-anima tiles get no Anima Grace bonus");

        // WorldComponent SampleDirection surfaces Anima Grace when no stronger front overrides it
        var wc = Uninit<TorannMagic.AetherFlow.WorldComponent_AetherCurrents>();
        var beltsField = typeof(TorannMagic.AetherFlow.WorldComponent_AetherCurrents).GetField("cachedBelts", BindingFlags.Instance | BindingFlags.NonPublic)!;
        typeof(TorannMagic.AetherFlow.WorldComponent_AetherCurrents).GetField("activeFronts", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(wc, new List<TorannMagic.AetherFlow.AetherFrontSystem>());
        beltsField.SetValue(wc, Array.CreateInstance(beltsField.FieldType.GetElementType()!, 0));
        typeof(TorannMagic.AetherFlow.WorldComponent_AetherCurrents).GetField("cachedBeltSeed", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(wc, 0);
        var s = wc.SampleDirection(UnityEngine.Vector3.up, 0, dens, grace);
        Check.Equal(TorannMagic.AetherFlow.TMAetherImpurityRegistry.SlotAnimaGrace, s.DominantImpuritySlot, "World sample surfaces SlotAnimaGrace on Anima tile");
        Check.Equal(true, s.DominantImpurityStrength >= 0.50f, "World sample keeps Anima Grace strength");

        // Map-level plant classification checks
        Check.Equal(true, TorannMagic.AetherFlow.MapComponent_AetherFlow.IsFullAnimaTreeDefName("Plant_TreeAnima"), "Vanilla Plant_TreeAnima is full Anima tree");
        Check.Equal(true, TorannMagic.AetherFlow.MapComponent_AetherFlow.IsFullAnimaTreeDefName("VEE_Plant_GrandAnimaTree"), "VLE Grand Anima Tree is full Anima tree");
        Check.Equal(true, TorannMagic.AetherFlow.MapComponent_AetherFlow.IsFullAnimaTreeDefName("VEE_Plant_TreeAnima_Ancient"), "VLE Ancient Anima Tree is full Anima tree");
        Check.Equal(true, TorannMagic.AetherFlow.MapComponent_AetherFlow.IsFullAnimaTreeDefName("Plant_TreeAnimaBig"), "Anima Forest Big Anima Tree is full Anima tree");
        Check.Equal(false, TorannMagic.AetherFlow.MapComponent_AetherFlow.IsFullAnimaTreeDefName("VEE_Plant_FakeAnimaTree"), "VLE Fake Anima Tree excluded");

        ThingDef MkPlant(string dn, bool asPlant = true)
        {
            var td = Uninit<ThingDef>();
            td.defName = dn;
            td.category = asPlant ? ThingCategory.Plant : ThingCategory.Item;
            if (asPlant) td.plant = new PlantProperties();
            return td;
        }

        Check.Equal(true, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("VEE_Plant_YoungAnimaTree"), out float ya, out float yg, out _, out float ym) && ya > 0.02f && yg > 0.02f && ym > 0f, "Young Anima Tree classified as medium emitter");
        Check.Equal(true, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("VEE_Plant_AnimaHeartBlossom"), out float fa, out float fg, out _, out _) && fa == TorannMagic.AetherFlow.MapComponent_AetherFlow.AnimaFloraMaxAetherPerStep && fg == TorannMagic.AetherFlow.MapComponent_AetherFlow.AnimaFloraMaxGracePerStep, "VLE Anima Heart Blossom classified as flora emitter");
        Check.Equal(true, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("Romy_AnimaWoodstalk"), out _, out _, out _, out _), "Anima Expansion Woodstalk classified");
        Check.Equal(true, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("Plant_AnimaFruit"), out _, out _, out _, out _), "Anima Fruit plant classified");
        Check.Equal(true, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("TM_AE_AnimaFrond"), out _, out _, out _, out _), "Aether Ecology Anima Frond classified");
        Check.Equal(true, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("Plant_GrassAnima"), out float ga, out float gg, out _, out _) && ga == TorannMagic.AetherFlow.MapComponent_AetherFlow.AnimaGrassMaxAetherPerStep && gg == TorannMagic.AetherFlow.MapComponent_AetherFlow.AnimaGrassMaxGracePerStep, "Vanilla Plant_GrassAnima classified as subtle grass emitter");
        Check.Equal(true, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("Plant_DomesticatedAnimaGrass"), out _, out _, out _, out _), "Domesticated growable Anima Grass classified");
        Check.Equal(true, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("MyMod_GrowableAnimaGrass"), out _, out _, out _, out _), "Generic modded growable Anima Grass classified");

        Check.Equal(false, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("VEE_Plant_FakeAnimaTree"), out _, out _, out _, out _), "Fake Anima Tree excluded from secondary emitters");
        Check.Equal(false, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("VEE_Plant_AnimaHusk"), out _, out _, out _, out _), "Anima Husk excluded");
        Check.Equal(false, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("TM_Plant_Pomanasyrrium"), out _, out _, out _, out _), "Pomana stays on its dedicated Pomana list");
        Check.Equal(false, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("DV_Seed_AnimaSprout", asPlant: false), out _, out _, out _, out _), "Seed item excluded");
        Check.Equal(false, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("VEE_AnimaPearls", asPlant: false), out _, out _, out _, out _), "Non-plant Anima item excluded");
        Check.Equal(false, TorannMagic.AetherFlow.MapComponent_AetherFlow.TryClassifySecondaryAnimaPlant(MkPlant("ChoppedStump_Anima"), out _, out _, out _, out _), "Anima stump excluded");
    }

    private static void CoolerPlanterAndModdedWeapons(RuntimeFixture f)
    {
        // 1. TM_Cooler power scaling lowers heatPushMinTemperature and scales cooling output.
        var coolerDef = Uninit<ThingDef>();
        coolerDef.defName = "TM_Cooler";
        coolerDef.comps = [new CompProperties_HeatPusher { heatPerSecond = -25f, heatPushMinTemperature = -4f, heatPushMaxTemperature = 9999f }];
        var cooler = Uninit<Building_TMCooler>();
        cooler.def = coolerDef;
        var heatComp = new CompHeatPusher { parent = cooler, props = coolerDef.comps[0] };
        typeof(ThingWithComps).GetField("comps", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(cooler, new List<ThingComp> { heatComp });
        cooler.SetPowerLevel(0);
        Check.Equal(-25f, heatComp.Props.heatPerSecond, "Cooler lvl 0 heatPerSecond");
        Check.Equal(-4f, heatComp.Props.heatPushMinTemperature, "Cooler lvl 0 min temp");
        cooler.SetPowerLevel(3);
        Check.Equal(-40f, heatComp.Props.heatPerSecond, "Cooler lvl 3 heatPerSecond");
        Check.Equal(-22f, heatComp.Props.heatPushMinTemperature, "Cooler lvl 3 min temp lowered to -22C");

        // 2. TM_KnowledgePlanter must NOT declare wipesPlants=true (otherwise GenSpawn.SpawningWipes deletes
        //    planted Trees of Knowledge on save load!). Wild ground clutter is cleared only on fresh placement.
        //    Also verify the AllowSow toggle defaults true and gates IPlantToGrowSettable.CanAcceptSowNow().
        var atlasDoc = XDocument.Load(Path.Combine(f.Repository, "v1.7/Defs/ColonyAtlas/ColonyAtlas_Defs.xml"));
        var planterEl = DefNamed(atlasDoc, "ThingDef", "TM_KnowledgePlanter");
        Check.Equal(true, planterEl.Element("wipesPlants")?.Value != "true", "TM_KnowledgePlanter must not set wipesPlants=true");

        var planterDef = Uninit<ThingDef>();
        planterDef.defName = "TM_KnowledgePlanter";
        planterDef.category = ThingCategory.Building;
        planterDef.building = new BuildingProperties { sowTag = "TM_KnowledgePlanter" };
        planterDef.comps = [];
        var treeDef = Uninit<ThingDef>();
        treeDef.defName = "TM_TreeOfKnowledge";
        treeDef.category = ThingCategory.Plant;
        Check.Equal(false, GenSpawn.SpawningWipes(planterDef, treeDef), "GenSpawn.SpawningWipes must preserve Tree of Knowledge inside Knowledge Planter on load");

        var planter = new TorannMagic.ColonyAtlas.Building_KnowledgePlanter { def = planterDef };
        var settable = (IPlantToGrowSettable)planter;
        Check.Equal(true, planter.AllowSow, "Knowledge Planter AllowSow defaults true");
        Check.Equal(true, settable.CanAcceptSowNow(), "Knowledge Planter accepts sowing when AllowSow=true");
        planter.AllowSow = false;
        Check.Equal(false, settable.CanAcceptSowNow(), "Knowledge Planter blocks sowing when AllowSow=false");

        string planterXml = Path.Combine(f.WorkingDirectory, "knowledge-planter-scribe.xml");
        var addedPlanterDef = DefDatabase<ThingDef>.GetNamedSilentFail("TM_KnowledgePlanter") == null;
        if (addedPlanterDef) DefDatabase<ThingDef>.Add(planterDef);
        try
        {
            planter.def = DefDatabase<ThingDef>.GetNamed("TM_KnowledgePlanter");
            Scribe.saver.InitSaving(planterXml, "Planter");
            try { planter.ExposeData(); } finally { Scribe.saver.FinalizeSaving(); }
            var loadedPlanter = new TorannMagic.ColonyAtlas.Building_KnowledgePlanter();
            Scribe.loader.InitLoading(planterXml);
            try { loadedPlanter.ExposeData(); } finally { Scribe.loader.FinalizeLoading(); }
            Check.Equal(false, loadedPlanter.AllowSow, "Knowledge Planter AllowSow persists across save/load");
        }
        finally
        {
            if (addedPlanterDef)
                DefDatabase<ThingDef>.AllDefsListForReading.Remove(planterDef);
        }

        // 3. SuperSoldierWeapons matches Revia shard cannon (Shot_Shotgun), *_Unique base weapons, and weaponTags while excluding snipers.
        var existingRifles = DefDatabase<WeaponCategoryList>.GetNamedSilentFail("TM_Category_Rifles");
        var oldRifleNames = existingRifles?.weaponDefNames?.ToList();
        WeaponCategoryList? addedRifles = null;
        try
        {
            if (existingRifles != null)
            {
                existingRifles.weaponDefNames ??= [];
                if (!existingRifles.weaponDefNames.Contains("Gun_ChargeLance"))
                    existingRifles.weaponDefNames.Add("Gun_ChargeLance");
            }
            else
            {
                addedRifles = new WeaponCategoryList
                {
                    defName = "TM_Category_Rifles",
                    weaponDefNames = ["Gun_ChargeLance"]
                };
                DefDatabase<WeaponCategoryList>.Add(addedRifles);
            }

            ThingDef MkGun(string defName, string label, string? soundDef = null, List<string>? tags = null)
            {
                var td = Uninit<ThingDef>();
                td.defName = defName;
                td.label = label;
                td.category = ThingCategory.Item;
                td.equipmentType = EquipmentType.Primary;
                td.weaponTags = tags ?? [];
                typeof(ThingDef).GetField("verbs", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .SetValue(td, new List<VerbProperties>
                    {
                        new VerbProperties
                        {
                            verbClass = typeof(Verb_Shoot),
                            range = 15f,
                            soundCast = soundDef != null ? new SoundDef { defName = soundDef } : null
                        }
                    });
                return td;
            }

            var shardCannon = MkGun("ReviaFlechetteCannon", "shard cannon", "Shot_Shotgun", ["ReviaRangedAdvanced"]);
            Check.Equal(true, SuperSoldierWeapons.Matches(shardCannon, "TM_ShotgunSpec"), "ReviaFlechetteCannon matches TM_ShotgunSpec via Shot_Shotgun");
            Check.Equal(false, SuperSoldierWeapons.Matches(shardCannon, "TM_RifleSpec"), "ReviaFlechetteCannon does not match TM_RifleSpec");
            Check.Equal(false, SuperSoldierWeapons.Matches(shardCannon, "TM_PistolSpec"), "ReviaFlechetteCannon does not match TM_PistolSpec");

            var uniqueLance = MkGun("Gun_ChargeLance_Unique", "unique charge lance", "Shot_ChargeLance");
            Check.Equal(true, SuperSoldierWeapons.Matches(uniqueLance, "TM_RifleSpec"), "Gun_ChargeLance_Unique inherits Gun_ChargeLance category");

            var moddedPistol = MkGun("Mod_PlasmaSidearm", "plasma sidearm", "Shot_Autopistol");
            Check.Equal(true, SuperSoldierWeapons.Matches(moddedPistol, "TM_PistolSpec"), "Modded pistol matched by Shot_Autopistol");

            var moddedRifleByTag = MkGun("Mod_PulseBlaster", "pulse blaster", "Mod_CustomSound", ["AssaultRifle"]);
            Check.Equal(true, SuperSoldierWeapons.Matches(moddedRifleByTag, "TM_RifleSpec"), "Modded rifle matched by weaponTags");

            var moddedSniper = MkGun("Mod_LongRail", "long rail", "Shot_SniperRifle", ["SniperRifle"]);
            Check.Equal(false, SuperSoldierWeapons.Matches(moddedSniper, "TM_RifleSpec"), "Modded sniper excluded from TM_RifleSpec");
        }
        finally
        {
            if (existingRifles != null)
                existingRifles.weaponDefNames = oldRifleNames;
            else if (addedRifles != null)
                typeof(DefDatabase<WeaponCategoryList>).GetMethod("Remove", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)?.Invoke(null, [addedRifles]);
        }
    }

    private static void NewYear2027Gift(RuntimeFixture f)
    {
        // Holiday window bounds
        Check.Equal(false, TorannMagic.Campaign.GameComponent_NewYear2027Gift.IsInHolidayWindow(new DateTime(2026, 12, 24, 23, 59, 0)), "Dec 24 is before window");
        Check.Equal(true, TorannMagic.Campaign.GameComponent_NewYear2027Gift.IsInHolidayWindow(new DateTime(2026, 12, 25, 0, 0, 0)), "Dec 25 starts window");
        Check.Equal(true, TorannMagic.Campaign.GameComponent_NewYear2027Gift.IsInHolidayWindow(new DateTime(2026, 12, 30, 12, 0, 0)), "Dec 30 is inside window");
        Check.Equal(true, TorannMagic.Campaign.GameComponent_NewYear2027Gift.IsInHolidayWindow(new DateTime(2027, 1, 3, 23, 59, 0)), "Jan 3 ends window");
        Check.Equal(false, TorannMagic.Campaign.GameComponent_NewYear2027Gift.IsInHolidayWindow(new DateTime(2027, 1, 4, 0, 0, 0)), "Jan 4 is after window");

        // All 33 configured class books exist in main mod XML defs (and BookOfQuestion is excluded).
        var learnDoc = XDocument.Load(Path.Combine(f.Repository, "v1.7/Defs/ThingDefs/LearnAbility_Item.xml"));
        var empathDoc = XDocument.Load(Path.Combine(f.Repository, "v1.7/Defs/ThingDefs/TM_EmpathBooks.xml"));
        var allBooks = learnDoc.Root!.Elements("ThingDef").Concat(empathDoc.Root!.Elements("ThingDef"))
            .Select(e => e.Element("defName")?.Value)
            .Where(n => n != null)
            .ToHashSet()!;
        var configured = TorannMagic.Campaign.GameComponent_NewYear2027Gift.MainModClassBookDefNames;
        Check.Equal(33, configured.Length, "33 main-mod class books configured");
        Check.Equal(false, configured.Contains("BookOfQuestion"), "BookOfQuestion excluded");
        foreach (string bn in configured)
            Check.Equal(true, allBooks.Contains(bn), $"Class book exists in XML: {bn}");

        // 9-language Keyed files exist and preserve {0} placeholder.
        string[] all9 = ["ChineseSimplified", "English", "Japanese", "Portuguese", "PortugueseBrazilian", "Russian", "Spanish", "Turkish", "Ukrainian"];
        foreach (string lang in all9)
        {
            var doc = XDocument.Load(Path.Combine(f.Repository, "v1.7/Languages", lang, "Keyed/TM_NewYear2027.xml"));
            string title = doc.Root!.Element("TM_NewYear2027_Title")?.Value ?? "";
            string body = doc.Root!.Element("TM_NewYear2027_Body")?.Value ?? "";
            Check.Equal(true, title.Length > 0, $"{lang} title non-empty");
            Check.Equal(true, body.Contains("{0}"), $"{lang} body contains {{0}} placeholder");
        }
        var ruDoc = XDocument.Load(Path.Combine(f.Repository, "v1.7/Languages/Russian/Keyed/TM_NewYear2027.xml"));
        string ruBody = ruDoc.Root!.Element("TM_NewYear2027_Body")!.Value;
        Check.Equal(true, ruBody.Contains("Я всех поздравляю с наступающим Новым годом!"), "Russian greeting matches author text");
        Check.Equal(true, ruBody.Contains("2027 год принесёт только положительные эмоции"), "Russian greeting mentions 2027");
    }

    private static void EightLanguageParity(RuntimeFixture f)
    {
        string root = Path.Combine(f.Repository, "v1.7/Languages");
        var englishKeys = XDocument.Load(Path.Combine(root, "English/Keyed/TM_PlayerReportsBatch.xml")).Root!.Elements().Select(e => e.Name.LocalName).ToList();
        Check.Equal(true, englishKeys.Count >= 15, "English keyed entries present");
        foreach (string lang in Languages)
        {
            var keys = XDocument.Load(Path.Combine(root, lang, "Keyed/TM_PlayerReportsBatch.xml")).Root!.Elements().Select(e => e.Name.LocalName).ToList();
            Check.Equal(true, keys.SequenceEqual(englishKeys), $"{lang} keyed parity");
            if (lang == "English") continue;
            foreach (string type in new[] { "AbilityDef", "HediffDef", "PreceptDef", "IssueDef", "ThoughtDef", "RulePackDef" })
                Check.Equal(true, File.Exists(Path.Combine(root, lang, "DefInjected", type, "TM_PlayerReportsBatch.xml")), $"{lang} DefInjected/{type}");
        }
    }
}
