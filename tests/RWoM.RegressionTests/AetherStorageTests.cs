using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using TorannMagic.AetherFlow;
using Verse;

namespace RWoM.RegressionTests;

internal static class AetherStorageTests
{
    private static readonly int[] Tiers = [32, 64, 128, 256, 512];
    private static readonly string[] Dirs = ["south", "north", "east", "west"];
    private static readonly string[] Languages =
    [
        "ChineseSimplified",
        "English",
        "Japanese",
        "Portuguese",
        "PortugueseBrazilian",
        "Russian",
        "Spanish",
        "Turkish",
        "Ukrainian",
    ];

    public static IEnumerable<TestCase> Cases()
    {
        yield return new("AetherStorage.DefsTexturesPreviewAndNineLangL10n", DefsTexturesPreviewAndNineLangL10n);
        yield return new("AetherStorage.RuntimeCompImpurityAndDepressurization", RuntimeCompImpurityAndDepressurization);
        yield return new("AetherStorage.IntegrationsPatchesAndOverflowSafeCapacity", IntegrationsPatchesAndOverflowSafeCapacity);
        yield return new("AetherStorage.VaultThingIdSaveLoadSafety", VaultThingIdSaveLoadSafety);
    }

    private static void DefsTexturesPreviewAndNineLangL10n(RuntimeFixture fixture)
    {
        string addonRoot = Path.Combine(fixture.Repository, "RWOM-Aether-Storage");
        string v17 = Path.Combine(addonRoot, "v1.7");

        // Preview image present & non-empty
        string preview = Path.Combine(addonRoot, "About", "Preview.png");
        Check.Equal(true, File.Exists(preview) && new FileInfo(preview).Length > 1024, "About/Preview.png exists and is non-empty");

        // About.xml metadata
        var about = XDocument.Load(Path.Combine(addonRoot, "About", "About.xml"));
        Check.Equal("huginn.rwom.aetherstorage", about.Root?.Element("packageId")?.Value.Trim(), "Addon packageId");

        // Defs check for all 5 tiers
        var defsDoc = XDocument.Load(Path.Combine(v17, "Defs", "TM_AetherStorage_Defs.xml"));
        var byName = (defsDoc.Root?.Elements("ThingDef") ?? [])
            .Where(e => e.Element("defName") != null)
            .ToDictionary(e => e.Element("defName")!.Value.Trim(), e => e, StringComparer.Ordinal);

        string texDir = Path.Combine(v17, "Textures", "Buildings", "AetherStorage");
        foreach (int tier in Tiers)
        {
            string defName = $"TM_AS_Vault_{tier}";
            Check.Equal(true, byName.TryGetValue(defName, out var el), $"Missing ThingDef {defName}");
            Check.Equal(tier.ToString(), el!.Element("building")?.Element("maxItemsInCell")?.Value.Trim(), $"maxItemsInCell for {defName}");

            var comp = el.Element("comps")?.Elements("li")
                .FirstOrDefault(x => x.Attribute("Class")?.Value == "TorannMagic.AetherStorage.CompProperties_AetherStorage");
            Check.NotNull(comp, $"CompProperties_AetherStorage on {defName}");
            Check.Equal(tier.ToString(), comp!.Element("baseMaxStacks")?.Value.Trim(), $"baseMaxStacks for {defName}");
            Check.Equal("3", comp.Element("unpoweredMaxStacks")?.Value.Trim(), $"unpoweredMaxStacks for {defName}");

            foreach (string dir in Dirs)
            {
                string tp = Path.Combine(texDir, $"AetherVault_{tier}_{dir}.png");
                Check.Equal(true, File.Exists(tp) && new FileInfo(tp).Length > 512, $"Texture exists for {defName} ({dir})");
            }
        }

        // All 9 languages present with Keyed + DefInjected entries
        foreach (string lang in Languages)
        {
            var keyed = XDocument.Load(Path.Combine(v17, "Languages", lang, "Keyed", "TM_AetherStorage.xml"));
            var keyedNames = (keyed.Root?.Elements() ?? []).Select(e => e.Name.LocalName).ToHashSet(StringComparer.Ordinal);
            Check.Equal(true, keyedNames.Contains("TM_AS_Inspect_Stacks") && keyedNames.Contains("TM_AS_Inspect_Aether") && keyedNames.Contains("TM_AS_Depressurized_Holding"),
                $"Keyed entries present in {lang}");

            var things = XDocument.Load(Path.Combine(v17, "Languages", lang, "DefInjected", "ThingDef", "TM_AetherStorage_Defs.xml"));
            var thingNames = (things.Root?.Elements() ?? []).Select(e => e.Name.LocalName).ToHashSet(StringComparer.Ordinal);
            foreach (int tier in Tiers)
            {
                Check.Equal(true, thingNames.Contains($"TM_AS_Vault_{tier}.label") && thingNames.Contains($"TM_AS_Vault_{tier}.description"),
                    $"DefInjected TM_AS_Vault_{tier} present in {lang}");
            }
        }
    }

    private static void RuntimeCompImpurityAndDepressurization(RuntimeFixture fixture)
    {
        string? dll = Environment.GetEnvironmentVariable("RWOM_AETHER_STORAGE_ASSEMBLY");
        if (string.IsNullOrEmpty(dll) || !File.Exists(dll))
            dll = Path.Combine(fixture.Repository, "RWOM-Aether-Storage", "v1.7", "Assemblies", "TorannMagic.AetherStorage.dll");
        Check.Equal(true, File.Exists(dll), "TorannMagic.AetherStorage.dll exists");

        var asm = Assembly.LoadFrom(dll);
        Type profileType = asm.GetType("TorannMagic.AetherStorage.AetherStorageImpurityProfile", throwOnError: true)!;
        MethodInfo getProfile = profileType.GetMethod("Get", BindingFlags.Public | BindingFlags.Static)!;

        // Verify impurity profile contracts
        object pure = getProfile.Invoke(null, [-1])!;
        Check.Equal(1.00f, (float)pure.GetType().GetField("CapacityMult")!.GetValue(pure)!, "Pure capacity mult");
        Check.Equal(1.00f, (float)pure.GetType().GetField("DrainMult")!.GetValue(pure)!, "Pure drain mult");

        object voidEff = getProfile.Invoke(null, [TMAetherImpurityRegistry.SlotVoidHaze])!;
        Check.Equal(1.15f, (float)voidEff.GetType().GetField("CapacityMult")!.GetValue(voidEff)!, "Void Haze +15% capacity mult");
        Check.Equal(1.25f, (float)voidEff.GetType().GetField("DrainMult")!.GetValue(voidEff)!, "Void Haze drain mult");

        object animaEff = getProfile.Invoke(null, [TMAetherImpurityRegistry.SlotAnimaGrace])!;
        Check.Equal(0.80f, (float)animaEff.GetType().GetField("DrainMult")!.GetValue(animaEff)!, "Anima Grace -20% drain");

        object necroticEff = getProfile.Invoke(null, [TMAetherImpurityRegistry.SlotNecrotic])!;
        Check.Equal(0f, (float)necroticEff.GetType().GetField("RotRateMult")!.GetValue(necroticEff)!, "Pressurized stasis gives 0x rot rate (food & corpses)");
        Check.Equal(0f, (float)pure.GetType().GetField("RotRateMult")!.GetValue(pure)!, "Pure Mana stasis gives 0x rot rate");
        Check.Equal(0f, (float)voidEff.GetType().GetField("RotRateMult")!.GetValue(voidEff)!, "Void Haze stasis gives 0x rot rate");

        // Verify all Harmony patches in AetherStorageStartup resolve cleanly against RimWorld 1.7 Assembly-CSharp
        var harmonyType = Assembly.Load("0Harmony").GetType("HarmonyLib.Harmony")!;
        var harmony = Activator.CreateInstance(harmonyType, "rwom.test.aetherstorage.stasis")!;
        var createProc = harmonyType.GetMethod("CreateClassProcessor", [typeof(Type)])!;
        string[] patchTypes =
        [
            "TorannMagic.AetherStorage.Patch_SteadyEnv_ProtectedByAetherVault",
            "TorannMagic.AetherStorage.Patch_SteadyEnv_FinalDeteriorationRateShort",
            "TorannMagic.AetherStorage.Patch_SteadyEnv_FinalDeteriorationRateFull",
            "TorannMagic.AetherStorage.Patch_CompRottable_AetherVaultStasisTick",
            "TorannMagic.AetherStorage.Patch_CompRottable_AetherVaultNoRotDamage",
            "TorannMagic.AetherStorage.Patch_CompRottable_AetherVaultFrozenEstimate",
            "TorannMagic.AetherStorage.Patch_CompHatcher_AetherVaultStasisTick",
            "TorannMagic.AetherStorage.Patch_CompHatcher_AetherVaultBlockHatch",
            "TorannMagic.AetherStorage.Patch_CompTempRuinable_AetherVaultTick",
            "TorannMagic.AetherStorage.Patch_CompTempRuinable_AetherVaultTickRare",
            "TorannMagic.AetherStorage.Patch_BuildingStorage_AetherVaultAccepts",
            "TorannMagic.AetherStorage.Patch_Thing_DrawGUIOverlayHideInAetherVault",
            "TorannMagic.AetherStorage.Patch_WorkGiver_DoBill_AetherVaultPull",
        ];
        try
        {
            foreach (string ptName in patchTypes)
            {
                Type pt = asm.GetType(ptName, throwOnError: true)!;
                object proc = createProc.Invoke(harmony, [pt])!;
                proc.GetType().GetMethod("Patch", Type.EmptyTypes)!.Invoke(proc, null);
            }

            // Regression: calling Building_Storage.Accepts(Thing) on a Building_AetherStorage
            // must NOT recurse into CanAcceptDeposit -> base.Accepts -> StackOverflowException.
            Type vaultType = asm.GetType("TorannMagic.AetherStorage.Building_AetherStorage", throwOnError: true)!;
            var vault = (RimWorld.Building_Storage)RuntimeHelpers.GetUninitializedObject(vaultType);
            var storageSettings = new RimWorld.StorageSettings();
            storageSettings.filter.SetAllowAll(null, true);
            typeof(RimWorld.Building_Storage).GetField("settings", BindingFlags.Public | BindingFlags.Instance)!.SetValue(vault, storageSettings);
            var testItemDef = (ThingDef)RuntimeHelpers.GetUninitializedObject(typeof(ThingDef));
            testItemDef.defName = "TM_AS_TestItem";
            testItemDef.category = ThingCategory.Item;
            testItemDef.stackLimit = 75;
            var allowedDefs = (HashSet<ThingDef>)typeof(ThingFilter)
                .GetField("allowedDefs", BindingFlags.Instance | BindingFlags.NonPublic)!
                .GetValue(storageSettings.filter)!;
            allowedDefs.Add(testItemDef);
            var testItem = (Thing)RuntimeHelpers.GetUninitializedObject(typeof(Thing));
            testItem.def = testItemDef;
            testItem.stackCount = 1;
            Check.Equal(true, vault.Accepts(testItem), "Patched Building_Storage.Accepts returns true on Building_AetherStorage without StackOverflowException");

            MethodInfo directAccept = vaultType.GetMethod("CanAcceptDeposit", [typeof(Thing)])!;
            Check.Equal(true, (bool)directAccept.Invoke(vault, [testItem])!, "Direct CanAcceptDeposit also succeeds without recursion");
        }
        finally
        {
            harmonyType.GetMethod("UnpatchAll", [typeof(string)])!.Invoke(harmony, ["rwom.test.aetherstorage.stasis"]);
        }

        // Verify CompAetherStorage depressurization & fluid acceptance logic (without spawning full map)
        Type propsType = asm.GetType("TorannMagic.AetherStorage.CompProperties_AetherStorage", throwOnError: true)!;
        Type compType = asm.GetType("TorannMagic.AetherStorage.CompAetherStorage", throwOnError: true)!;
        object props = Activator.CreateInstance(propsType)!;
        propsType.GetField("baseMaxStacks")!.SetValue(props, 512);
        propsType.GetField("unpoweredMaxStacks")!.SetValue(props, 3);
        propsType.GetField("maxBufferUnits")!.SetValue(props, 200f);
        propsType.GetField("minOperatingUnits")!.SetValue(props, 0.20f);

        object comp = RuntimeHelpers.GetUninitializedObject(compType);
        typeof(ThingComp).GetField("props", BindingFlags.Public | BindingFlags.Instance)!.SetValue(comp, props);

        PropertyInfo effMax = compType.GetProperty("EffectiveMaxStacks")!;
        Check.Equal(3, (int)effMax.GetValue(comp)!, "Unspawned/depressurized vault caps EffectiveMaxStacks at unpoweredMaxStacks (3)");
        Check.Equal(1f, (float)compType.GetProperty("EffectiveRotRateMultiplier")!.GetValue(comp)!, "Depressurized vault resumes normal rot rate (1f)");
        Check.Equal(false, (bool)compType.GetProperty("BlocksHatching")!.GetValue(comp)!, "Depressurized vault does not block hatching");
        Check.Equal(false, (bool)compType.GetProperty("ProtectsFromDeterioration")!.GetValue(comp)!, "Depressurized vault does not override roof deterioration");

        MethodInfo setBuf = compType.GetMethod("SetBufferForTesting", BindingFlags.Public | BindingFlags.Instance)!;
        setBuf.Invoke(comp, [120f, -1]);
        PropertyInfo bufProp = compType.GetProperty("BufferedUnits")!;
        Check.Equal(120f, (float)bufProp.GetValue(comp)!, "SetBufferForTesting stores buffer units");
        Check.Equal(true, (bool)compType.GetProperty("HasSufficientAether")!.GetValue(comp)!, "HasSufficientAether true when buffered >= minOperatingUnits");

        // Toggle hide items works idempotently
        MethodInfo toggleHide = compType.GetMethod("ToggleHideStoredItems", BindingFlags.Public | BindingFlags.Instance)!;
        PropertyInfo hideProp = compType.GetProperty("HideStoredItems")!;
        bool before = (bool)hideProp.GetValue(comp)!;
        toggleHide.Invoke(comp, null);
        Check.Equal(!before, (bool)hideProp.GetValue(comp)!, "ToggleHideStoredItems flips state");
        toggleHide.Invoke(comp, null);
        Check.Equal(before, (bool)hideProp.GetValue(comp)!, "ToggleHideStoredItems restores state");

        // Startup registers all 5 vault defs + wall access terminal
        Type startupType = asm.GetType("TorannMagic.AetherStorage.AetherStorageStartup", throwOnError: true)!;
        string[] registered = (string[])startupType.GetField("RegisteredDefNames", BindingFlags.Public | BindingFlags.Static)!.GetValue(null)!;
        Check.Equal(6, registered.Length, "5 Aether Vault defs + Wall Terminal registered with AetherFlowToggleUtility");
        foreach (int tier in Tiers)
            Check.Equal(true, registered.Contains($"TM_AS_Vault_{tier}"), $"RegisteredDefNames contains TM_AS_Vault_{tier}");
        Check.Equal(true, registered.Contains("TM_AS_WallTerminal"), "RegisteredDefNames contains TM_AS_WallTerminal");

        // Verify AetherVaultNetwork fee calculation & clamping
        Type netType = asm.GetType("TorannMagic.AetherStorage.AetherVaultNetwork", throwOnError: true)!;
        MethodInfo feeMethod = netType.GetMethod("ComputeTransferFee", BindingFlags.Public | BindingFlags.Static)!;
        Check.Equal(0f, (float)feeMethod.Invoke(null, [0, 20f])!, "Zero items has zero fee");
        float oneClose = (float)feeMethod.Invoke(null, [1, 0f])!;
        Check.Equal(true, Math.Abs(oneClose - 0.26f) < 0.001f, $"1 item at 0 dist fee ({oneClose})");
        float stackFar = (float)feeMethod.Invoke(null, [75, 40f])!;
        Check.Equal(true, Math.Abs(stackFar - 1.20f) < 0.001f, $"75 items at 40 dist fee ({stackFar})");
        float huge = (float)feeMethod.Invoke(null, [10_000, 500f])!;
        Check.Equal(6.0f, huge, "Huge stack/distance fee clamped to 6.0 u");

        // Verify ITab_AetherNetwork type exists & ThingDef registers it
        Type itabType = asm.GetType("TorannMagic.AetherStorage.ITab_AetherNetwork", throwOnError: true)!;
        Check.NotNull(itabType, "ITab_AetherNetwork type exists");
        var defsDoc = XDocument.Load(Path.Combine(fixture.Repository, "RWOM-Aether-Storage", "v1.7", "Defs", "TM_AetherStorage_Defs.xml"));
        Check.Equal(true, defsDoc.ToString().Contains("TorannMagic.AetherStorage.ITab_AetherNetwork", StringComparison.Ordinal), "TM_AetherStorage_Defs registers ITab_AetherNetwork");
    }

    private static void IntegrationsPatchesAndOverflowSafeCapacity(RuntimeFixture fixture)
    {
        // Verify StorageCompat_Patches.xml covers ASF, LWM Deep Storage, and ASF content packs
        string patchPath = Path.Combine(fixture.Repository, "TorannMagic.Integrations", "v1.7", "Patches", "StorageCompat_Patches.xml");
        string xmlText = XDocument.Load(patchPath).ToString();
        foreach (string expected in new[]
        {
            "Adaptive Storage Framework",
            "AdaptiveStorage.ContentsITab",
            "AdaptiveStorage.GroupContentsITab",
            "LWM's Deep Storage",
            "LWM.DeepStorage.Properties",
            "[sbz] Neat Storage",
            "Reel's Expanded Storage",
            "[sbz] Gravship Storage",
            "Adaptive Simple Storage",
            "Adaptive Primitive Storage",
            "VFE Pack for Adaptive Storage Framework",
        })
        {
            Check.Equal(true, xmlText.Contains(expected, StringComparison.Ordinal), $"StorageCompat_Patches.xml covers {expected}");
        }

        // Load candidate TorannMagic.Integrations.dll
        string? intDll = Environment.GetEnvironmentVariable("RWOM_INTEGRATIONS_ASSEMBLY");
        if (string.IsNullOrEmpty(intDll) || !File.Exists(intDll))
            intDll = Path.Combine(fixture.Repository, "TorannMagic.Integrations", "v1.7", "Assemblies", "TorannMagic.Integrations.dll");
        Check.Equal(true, File.Exists(intDll), "TorannMagic.Integrations.dll exists");

        var asm = Assembly.LoadFrom(intDll);
        Type adapter = asm.GetType("TorannMagic.Integrations.StorageFrameworkAdapter", throwOnError: true)!;

        // 64-bit overflow-safe capacity (OgreStack / Stack XXL test!)
        MethodInfo calc = adapter.GetMethod("ComputeSafeVaultItemCapacity", BindingFlags.Public | BindingFlags.Static)!;
        Check.Equal(5_120_000L, (long)calc.Invoke(null, [512, 10_000])!, "512 x 10,000 item capacity");
        Check.Equal(5_120_000_000L, (long)calc.Invoke(null, [512, 10_000_000])!, "512 x 10,000,000 does not overflow int32");
        Check.Equal(0L, (long)calc.Invoke(null, [0, 75])!, "0 stacks yields 0 capacity");

        // Save Storage Settings preset unification across all 5 vault tiers
        MethodInfo mapPreset = adapter.GetMethod("MapAetherVaultPresetKey", BindingFlags.Public | BindingFlags.Static)!;
        foreach (int tier in Tiers)
            Check.Equal("TM_AetherVault", (string?)mapPreset.Invoke(null, [$"TM_AS_Vault_{tier}"]), $"Preset key for TM_AS_Vault_{tier}");
        Check.Equal(null, (string?)mapPreset.Invoke(null, ["Shelf"]), "Vanilla Shelf is not mapped to TM_AetherVault");
    }

    private static void VaultThingIdSaveLoadSafety(RuntimeFixture fixture)
    {
        string asDll = Environment.GetEnvironmentVariable("RWOM_AETHER_STORAGE_ASSEMBLY") ?? "";
        if (string.IsNullOrEmpty(asDll) || !File.Exists(asDll))
            asDll = Path.Combine(fixture.Repository, "RWOM-Aether-Storage", "v1.7", "Assemblies", "TorannMagic.AetherStorage.dll");
        Check.Equal(true, File.Exists(asDll), "TorannMagic.AetherStorage.dll exists");

        var asm = Assembly.LoadFrom(asDll);
        Type startup = asm.GetType("TorannMagic.AetherStorage.AetherStorageStartup", throwOnError: true)!;
        MethodInfo parse = startup.GetMethod("TryParseVaultThingID", BindingFlags.Public | BindingFlags.Static)!;
        Check.NotNull(parse, "TryParseVaultThingID exists");

        int Parse(string id)
        {
            object[] args = [id, 0];
            bool matched = (bool)parse.Invoke(null, args)!;
            Check.Equal(true, matched, $"TryParseVaultThingID matched {id}");
            return (int)args[1];
        }

        object[] nonVaultArgs = ["ElectricSmithy320014", 0];
        Check.Equal(false, (bool)parse.Invoke(null, nonVaultArgs)!, "Non-vault ThingID falls through to vanilla");
        object[] termArgs = ["TM_AS_WallTerminal544758", 0];
        Check.Equal(false, (bool)parse.Invoke(null, termArgs)!, "WallTerminal ThingID falls through to vanilla");

        // All 5 tiers: separator format, legacy 1x-prefixed format, and bare defName
        foreach (int tier in Tiers)
        {
            Check.Equal(12345, Parse($"TM_AS_Vault_{tier}_12345"), $"Separator ID for tier {tier}");
            Check.Equal(585439, Parse($"TM_AS_Vault_{tier}585439"), $"Legacy 1x ID for tier {tier}");
            Check.Equal(0, Parse($"TM_AS_Vault_{tier}"), $"Bare defName for tier {tier}");
        }

        // Real-world user save cases including Int32-overflowing repeated tier prefixes
        Check.Equal(585439, Parse("TM_AS_Vault_512585439"), "User save vault 1 (1x prefix)");
        Check.Equal(512585439, Parse("TM_AS_Vault_512512585439"), "User save vault 1 (2x overflow prefix)");
        Check.Equal(5120, Parse("TM_AS_Vault_5125120"), "User save vault 2 (2x prefix)");
        Check.Equal(5125120, Parse("TM_AS_Vault_5125125120"), "User save vault 2 (3x overflow prefix)");
        Check.Equal(5125120, Parse("TM_AS_Vault_5125125125120"), "4x overflow prefix strips until Int32 fits");

        // Patch classes exist in assembly
        Check.NotNull(asm.GetType("TorannMagic.AetherStorage.Patch_Thing_GetThingID_AetherVault"), "Patch_Thing_GetThingID_AetherVault exists");
        Check.NotNull(asm.GetType("TorannMagic.AetherStorage.Patch_Thing_IDNumberFromThingID_AetherVault"), "Patch_Thing_IDNumberFromThingID_AetherVault exists");
    }
}
