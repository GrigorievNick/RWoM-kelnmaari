using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Verse;

namespace RWoM.RegressionTests;

internal static class Stage3AppliancesTests
{
    public static IEnumerable<TestCase> Cases()
    {
        yield return new("Stage3.AetherAppliances11DefsTexturesRecipesAndRussianL10n", AetherAppliances11DefsTexturesRecipesAndRussianL10n);
        yield return new("Stage3.AetherAppliancesRuntimeRecipeMirror", AetherAppliancesRuntimeRecipeMirror);
    }

    private static void AetherAppliances11DefsTexturesRecipesAndRussianL10n(RuntimeFixture fixture)
    {
        string aaRoot = Path.Combine(fixture.Repository, "RWOM-Aether-Appliance/v1.7");
        var defsDoc = XDocument.Load(Path.Combine(aaRoot, "Defs/TM_AetherAppliances_Defs.xml"));
        var byName = (defsDoc.Root?.Elements("ThingDef") ?? [])
            .Where(e => e.Element("defName") != null)
            .ToDictionary(e => e.Element("defName")!.Value.Trim(), e => e, StringComparer.Ordinal);

        var expected = new Dictionary<string, (string? dropdown, string texRel, bool multi)>
        {
            ["TM_AA_FabricationBench"] = (null, "AetherFabricationBench", true), // inherits TM_AA_DD_Workbenches from TM_AA_WorkTableBase
            ["TM_AA_HiTechResearchBench"] = ("TM_AA_DD_Workbenches", "AetherHiTechResearchBench", true),
            ["TM_AA_MultiAnalyzer"] = ("TM_AA_DD_Workbenches", "AetherMultiAnalyzer", false),
            ["TM_AA_ShipLandingBeacon"] = ("TM_AA_DD_Lights", "AetherShipLandingBeacon", false),
            ["TM_AA_PonderingOrb"] = (null, "AetherPonderingOrb", false),
            ["TM_AA_GroundPenetratingScanner"] = ("TM_AA_DD_Scanners", "AetherGroundPenetratingScanner", false),
            ["TM_AA_LongRangeMineralScanner"] = ("TM_AA_DD_Scanners", "AetherLongRangeMineralScanner", false),
            ["TM_AA_DeepDrill"] = ("TM_AA_DD_Scanners", "AetherDeepDrill", false),
        };

        string texDir = Path.Combine(aaRoot, "Textures/Buildings/AetherAppliances");
        var ruDoc = XDocument.Load(Path.Combine(aaRoot, "Languages/Russian/DefInjected/ThingDef/TM_AetherAppliances_V11.xml"));
        var ruKeys = (ruDoc.Root?.Elements() ?? []).Select(e => e.Name.LocalName).ToHashSet(StringComparer.Ordinal);

        foreach (var (defName, spec) in expected)
        {
            if (!byName.TryGetValue(defName, out var el))
                throw new InvalidOperationException($"Missing Stage 3 ThingDef: {defName}");
            if (spec.dropdown != null)
                Check.Equal(spec.dropdown, el.Element("designatorDropdown")?.Value?.Trim(), $"Dropdown for {defName}");

            if (spec.multi)
            {
                foreach (string dir in new[] { "south", "north", "east", "west" })
                {
                    string p = Path.Combine(texDir, $"{spec.texRel}_{dir}.png");
                    if (!File.Exists(p))
                        throw new FileNotFoundException($"Missing multi-dir texture for {defName}: {p}");
                }
            }
            else
            {
                string p = Path.Combine(texDir, $"{spec.texRel}.png");
                if (!File.Exists(p))
                    throw new FileNotFoundException($"Missing texture for {defName}: {p}");
            }

            if (!ruKeys.Contains($"{defName}.label") || !ruKeys.Contains($"{defName}.description"))
                throw new InvalidOperationException($"Missing Russian label/description for {defName}");
        }

        // Verify recipe mirroring & MultiAnalyzer link patch
        string patchText = XDocument.Load(Path.Combine(aaRoot, "Patches/TM_AetherAppliances_Recipes.xml")).ToString();
        Check.Equal(true, patchText.Contains("TM_AA_FabricationBench", StringComparison.Ordinal), "FabricationBench recipe mirror patch");
        Check.Equal(true, patchText.Contains("TM_AA_MultiAnalyzer", StringComparison.Ordinal), "HiTechResearchBench MultiAnalyzer link patch");

        // Verify ShipLandingBeacon is Royalty-gated
        Check.Equal("Ludeon.RimWorld.Royalty", byName["TM_AA_ShipLandingBeacon"].Attribute("MayRequire")?.Value, "ShipLandingBeacon Royalty gate");

        // Verify PlaceWorker_ShowFacilitiesConnections is NOT on abstract TM_AA_WorkTableBase (avoids NRE on stove/smelter/crematorium/refinery)
        var workTableBase = (defsDoc.Root?.Elements("ThingDef") ?? []).FirstOrDefault(e => e.Attribute("Name")?.Value == "TM_AA_WorkTableBase");
        bool baseHasShowFacilities = workTableBase?.Element("placeWorkers")?.Elements("li").Any(x => x.Value.Trim() == "PlaceWorker_ShowFacilitiesConnections") == true;
        Check.Equal(false, baseHasShowFacilities, "TM_AA_WorkTableBase must not carry PlaceWorker_ShowFacilitiesConnections");

        foreach (string noFacDef in new[] { "TM_AA_Stove", "TM_AA_Smelter", "TM_AA_Crematorium", "TM_AA_Refinery" })
        {
            var el = byName[noFacDef];
            bool hasShow = el.Element("placeWorkers")?.Elements("li").Any(x => x.Value.Trim() == "PlaceWorker_ShowFacilitiesConnections") == true;
            Check.Equal(false, hasShow, $"{noFacDef} must not have PlaceWorker_ShowFacilitiesConnections without CompProperties_AffectedByFacilities");
        }
        foreach (string facDef in new[] { "TM_AA_Smithy", "TM_AA_MachiningTable", "TM_AA_FabricationBench" })
        {
            var el = byName[facDef];
            bool hasShow = el.Element("placeWorkers")?.Elements("li").Any(x => x.Value.Trim() == "PlaceWorker_ShowFacilitiesConnections") == true;
            bool hasComp = el.Element("comps")?.Elements("li").Any(x => x.Attribute("Class")?.Value == "CompProperties_AffectedByFacilities") == true;
            Check.Equal(true, hasShow && hasComp, $"{facDef} must have both PlaceWorker_ShowFacilitiesConnections and CompProperties_AffectedByFacilities");
        }

        // Verify all 7 Aether workbenches are registered in vanilla WorkGiver fixedBillGiverDefs
        foreach (var (wg, wb) in new[]
        {
            ("DoBillsMakeWeapons", "TM_AA_Smithy"),
            ("DoBillsCook", "TM_AA_Stove"),
            ("DoBillsSmelter", "TM_AA_Smelter"),
            ("DoBillsMachiningTable", "TM_AA_MachiningTable"),
            ("DoBillsCremate", "TM_AA_Crematorium"),
            ("DoBillsRefinery", "TM_AA_Refinery"),
            ("DoBillsFabricationBench", "TM_AA_FabricationBench"),
        })
        {
            Check.Equal(true, patchText.Contains($"defName='{wg}'", StringComparison.Ordinal) && patchText.Contains($"<li>{wb}</li>", StringComparison.Ordinal),
                $"WorkGiver {wg} registers {wb} in fixedBillGiverDefs");
        }
    }

    private static void AetherAppliancesRuntimeRecipeMirror(RuntimeFixture fixture)
    {
        string? aaDll = Environment.GetEnvironmentVariable("RWOM_AETHER_APPLIANCES_ASSEMBLY");
        if (string.IsNullOrEmpty(aaDll) || !File.Exists(aaDll))
            aaDll = Path.Combine(fixture.Repository, "RWOM-Aether-Appliance/v1.7/Assemblies/TorannMagic.AetherAppliances.dll");
        Check.Equal(true, File.Exists(aaDll), "TorannMagic.AetherAppliances.dll exists");

        var asm = Assembly.LoadFrom(aaDll);
        Type mirrorType = asm.GetType("TorannMagic.AetherAppliances.AetherRecipeMirror", throwOnError: true)!;
        MethodInfo mirrorMethod = mirrorType.GetMethod("MirrorRecipes", BindingFlags.Public | BindingFlags.Static)!;
        Check.NotNull(mirrorMethod, "AetherRecipeMirror.MirrorRecipes exists");

        ThingDef MakeBench(string name)
        {
            var td = (ThingDef)RuntimeHelpers.GetUninitializedObject(typeof(ThingDef));
            td.defName = name;
            return td;
        }

        var electricSmithy = MakeBench("ElectricSmithy");
        var fueledSmithy = MakeBench("FueledSmithy");
        var machining = MakeBench("TableMachining");
        var fab = MakeBench("FabricationBench");
        var aaSmithy = MakeBench("TM_AA_Smithy");
        var aaMachining = MakeBench("TM_AA_MachiningTable");
        var aaFab = MakeBench("TM_AA_FabricationBench");

        var directRecipe = new RecipeDef { defName = "TM_TestDirectMachiningRecipe" };
        machining.recipes = new List<RecipeDef> { directRecipe };

        FieldInfo cacheField = typeof(ThingDef).GetField("allRecipesCached", BindingFlags.Instance | BindingFlags.NonPublic)!;
        cacheField.SetValue(aaSmithy, new List<RecipeDef>());
        cacheField.SetValue(aaMachining, new List<RecipeDef>());
        cacheField.SetValue(aaFab, new List<RecipeDef>());

        var rElectric = new RecipeDef { defName = "TM_TestLateElectricWeapon", recipeUsers = new List<ThingDef> { electricSmithy } };
        var rFueledOnly = new RecipeDef { defName = "TM_TestFueledOnlyWeapon", recipeUsers = new List<ThingDef> { fueledSmithy } };
        var rBothSmithies = new RecipeDef { defName = "TM_TestBothSmithiesWeapon", recipeUsers = new List<ThingDef> { electricSmithy, fueledSmithy } };
        var rMachining = new RecipeDef { defName = "TM_TestLateGun", recipeUsers = new List<ThingDef> { machining } };
        var rFab = new RecipeDef { defName = "TM_TestLateSpacerGun", recipeUsers = new List<ThingDef> { fab } };

        var allThings = new[] { electricSmithy, fueledSmithy, machining, fab, aaSmithy, aaMachining, aaFab };
        var allRecipes = new[] { rElectric, rFueledOnly, rBothSmithies, rMachining, rFab };

        object?[] args1 = [allThings, allRecipes, 0];
        int added1 = (int)mirrorMethod.Invoke(null, args1)!;
        int addedBuildings1 = (int)args1[2]!;

        Check.Equal(5, added1, "all 5 late recipes mirror onto matching Aether benches without duplicates");
        Check.Equal(1, addedBuildings1, "direct ThingDef.recipes entry mirrors from TableMachining to TM_AA_MachiningTable");
        Check.Equal(true, rElectric.recipeUsers.Contains(aaSmithy), "ElectricSmithy recipe mirrored to TM_AA_Smithy");
        Check.Equal(true, rFueledOnly.recipeUsers.Contains(aaSmithy), "FueledSmithy-only recipe mirrored to TM_AA_Smithy");
        Check.Equal(1, rBothSmithies.recipeUsers.Count(u => u == aaSmithy), "combined smithy recipe adds TM_AA_Smithy once");
        Check.Equal(true, rMachining.recipeUsers.Contains(aaMachining), "TableMachining recipe mirrored to TM_AA_MachiningTable");
        Check.Equal(true, rFab.recipeUsers.Contains(aaFab), "FabricationBench recipe mirrored to TM_AA_FabricationBench");
        Check.Equal(true, aaMachining.recipes != null && aaMachining.recipes.Contains(directRecipe), "TM_AA_MachiningTable.recipes contains direct recipe");
        Check.Equal(null, cacheField.GetValue(aaSmithy), "allRecipesCached cleared on dirty TM_AA_Smithy");
        Check.Equal(null, cacheField.GetValue(aaMachining), "allRecipesCached cleared on dirty TM_AA_MachiningTable");
        Check.Equal(null, cacheField.GetValue(aaFab), "allRecipesCached cleared on dirty TM_AA_FabricationBench");

        // Second pass must be idempotent
        object?[] args2 = [allThings, allRecipes, 0];
        int added2 = (int)mirrorMethod.Invoke(null, args2)!;
        int addedBuildings2 = (int)args2[2]!;
        Check.Equal(0, added2, "second MirrorRecipes pass adds no duplicate recipeUsers");
        Check.Equal(0, addedBuildings2, "second MirrorRecipes pass adds no duplicate building recipes");
    }
}
