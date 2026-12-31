using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Xml;
using System.Xml.Linq;
using RimWorld;
using Verse;

namespace RWoM.RegressionTests;

internal static class IntegrationPackageTests
{
    internal static string Root(RuntimeFixture f) => string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RWOM_STAGED_RELEASE"))
        ? Path.Combine(f.Repository, "TorannMagic.Integrations") : Path.Combine(Environment.GetEnvironmentVariable("RWOM_STAGED_RELEASE")!, "Integrations");
    internal static string Patch(RuntimeFixture f, string file) => Path.Combine(Root(f), "v1.7/Patches", file);
    public static IEnumerable<TestCase> Cases()
    {
        foreach(var test in GizmoFinderAdapterTests.Cases())yield return test;
        yield return new("IntegrationPackage.MetadataAndSingleOwnership", Ownership);
        yield return new("IntegrationPackage.ScrollableResourcesStayScoped", _ =>
        {
            var asm=Assembly.LoadFrom(Environment.GetEnvironmentVariable("RWOM_INTEGRATIONS_ASSEMBLY")!);
            var scope=asm.GetType("TorannMagic.Integrations.ScrollableResourceGizmos",true)!;
            var window=asm.GetType("TorannMagic.Integrations.ScrollableResourceWindow",true)!;
            var flags=BindingFlags.Static|BindingFlags.NonPublic;
            var active=typeof(ModsConfig).GetField("activeModsHashSet",flags)!;
            var oldActive=active.GetValue(null);
            var depth=scope.GetField("Drawing",flags)!;
            var oldDepth=depth.GetValue(null);
            try
            {
                active.SetValue(null,new HashSet<string>());
                Check.Equal(false,(bool)scope.GetMethod("Prepare",flags)!.Invoke(null,null)!,"no Scrollable mod means no adapter patches");
                var methods=(IEnumerable<MethodBase>)scope.GetMethod("TargetMethods",flags)!.Invoke(null,null)!;
                Check.Equal("Gizmo_EnergyStatus,Gizmo_StatusBar",string.Join(',',methods.Select(m=>m.DeclaringType!.Name)),"only RWoM resource renderers enter scope");
                var prefix=window.GetMethod("Prefix",flags)!;
                depth.SetValue(null,0);
                Check.Equal(true,(bool)prefix.Invoke(null,[984698,new UnityEngine.Rect(),null,false])!,"outside RWoM drawing preserves normal window");
                depth.SetValue(null,1);
                Check.Equal(true,(bool)prefix.Invoke(null,[42,new UnityEngine.Rect(),null,false])!,"unrelated windows remain untouched even inside scope");
                scope.GetMethod("Finalizer",flags)!.Invoke(null,[true]);
                Check.Equal(0,(int)depth.GetValue(null)!,"exception finalizer releases drawing scope");
            }
            finally {active.SetValue(null,oldActive);depth.SetValue(null,oldDepth);}
        });
        yield return new("IntegrationPackage.NativeContentEnumeration", Enumeration);
        yield return new("IntegrationPackage.IsekaiSingleOwnership", IsekaiOwnership);
        yield return new("IntegrationPackage.IsekaiLevelingCompat", IsekaiLevelingCompat);
        yield return new("IntegrationPackage.MicroDesignationsCompat", MicroDesignationsCompat);
        yield return new("IntegrationPackage.AlphaBooksCompat", AlphaBooksCompat);
        yield return new("IntegrationPackage.OkagrimUndeadCompat", OkagrimUndeadCompat);
        if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RWOM_STAGED_RELEASE")))
            yield return new("IntegrationPackage.StagedNativeRoots", StagedRoots);
        if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RWOM_VGE_ADAPTER")))
            yield return new("IntegrationPackage.VgeStartup", VgeStartup);
        foreach (bool active in new[] { false, true })
        {
            yield return new("IntegrationPackage.MedPod.Active=" + active, f => TargetPatch(f, "MedPod", "MedPodx.xml", active));
            yield return new("IntegrationPackage.Hellsing.Active=" + active, f => TargetPatch(f, "Hellsing ARMS Ultimate", "Hellsing_DamageTypex.xml", active));
        }
    }
    static void StagedRoots(RuntimeFixture f)
    {
        var stage = Environment.GetEnvironmentVariable("RWOM_STAGED_RELEASE")!;
        using var manifest = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(stage, "manifest.json")));
        var savedAudit = Environment.GetEnvironmentVariable("RWOM_SAVED_TYPE_AUDIT");
        if (!string.IsNullOrEmpty(savedAudit))
        {
            using var audit = System.Text.Json.JsonDocument.Parse(File.ReadAllText(savedAudit));
            var copy = audit.RootElement.GetProperty("copy").GetString()!;
            Check.Equal(audit.RootElement.GetProperty("sha256").GetString()!.ToUpperInvariant(), Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(copy))), "save copy retains original bytes");
            var save = XDocument.Load(copy);
            var names = save.Descendants().Attributes("Class").Select(a=>a.Value).Where(n=>n.StartsWith("TorannMagic.",StringComparison.Ordinal)).Distinct().ToArray();
            Check.Equal(true,names.Length>0,"real saved class names examined");
            foreach (var name in names)
                Check.NotNull(typeof(TorannMagic.MagicData).Assembly.GetType(name), "existing saved type remains in Content: " + name);
            Console.WriteLine("Saved Content type identities resolved: " + names.Length + " (XML inventory, not full game load)");
        }
        foreach (var item in manifest.RootElement.GetProperty("files").EnumerateArray())
        {
            var path = Path.Combine(stage, item.GetProperty("package").GetString()!, item.GetProperty("path").GetString()!);
            Check.Equal(item.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), "staged hash: " + path);
        }
        var modsField = typeof(ModLister).GetField("mods", BindingFlags.Static | BindingFlags.NonPublic)!;
        var activeField = typeof(ModsConfig).GetField("activeModsHashSet", BindingFlags.Static | BindingFlags.NonPublic)!;
        var oldMods = modsField.GetValue(null); var oldActive = activeField.GetValue(null);
        var indexField = typeof(ModLister).GetField("modsByPackageIdIgnorePostfix", BindingFlags.Static | BindingFlags.NonPublic)!;
        var oldIndex = indexField.GetValue(null);
        var ids = new[] { "vanillaexpanded.gravship", "rwmt.multiplayer", "zetrith.multiplayer", "poupun.isekaidungeonsaddon" };
        var metadata = new List<ModMetaData>();
        foreach (var id in ids)
        {
            var directory = Path.Combine(f.WorkingDirectory, "staged-provider", id);
            Directory.CreateDirectory(Path.Combine(directory, "About"));
            new XDocument(new XElement("ModMetaData", new XElement("name", id), new XElement("author", "Fixture"), new XElement("packageId", id),
                new XElement("supportedVersions", new XElement("li", "1.7")))).Save(Path.Combine(directory,"About/About.xml"));
            metadata.Add(new ModMetaData(directory));
        }
        try
        {
            modsField.SetValue(null, metadata);
            indexField.SetValue(null, metadata.ToDictionary(x=>x.PackageId.ToLowerInvariant(), x=>new List<ModMetaData>{x}));
            var xml = new XmlDocument(); xml.Load(Path.Combine(stage,"Integrations/LoadFolders.xml"));
            var folders = new ModLoadFolders(); folders.LoadDataFromXmlCustom(xml.DocumentElement!);
            foreach (var active in new[] { Array.Empty<string>(), new[] { ids[0] }, new[] { ids[1] }, new[] { ids[2] }, ids })
            {
                activeField.SetValue(null, new HashSet<string>(active));
                var roots = folders.FoldersForVersion("1.7").Where(x=>x.ShouldLoad).Select(x=>Path.Combine(stage,"Integrations",x.folderName)).ToList();
                var assemblies = ModContentPack.GetAllFilesForMod(null,"Assemblies/",p=>p.EndsWith(".dll",StringComparison.OrdinalIgnoreCase),roots).Values.Select(x=>x.Name).OrderBy(x=>x).ToArray();
                var expected = new List<string>{"TorannMagic.Integrations.dll"};
                if(active.Contains(ids[0])) expected.Add("TorannMagic.VGE.dll");
                if(active.Contains(ids[1]) || active.Contains(ids[2])) expected.Add("TorannMagic.Multiplayer.dll");
                Check.Equal(string.Join(",",expected.OrderBy(x=>x)),string.Join(",",assemblies),"native conditional assemblies: "+string.Join(",",active));
                var definitions = ModContentPack.GetAllFilesForMod(null,"Defs/",null,roots).Values;
                Check.Equal(active.Contains(ids[3])?1:0,definitions.Count(x=>x.Name=="RWoM_Dungeons.xml"),"native dungeon activation");
            }
            Check.Equal(1,Directory.GetFiles(Path.Combine(stage,"Content"),"*.dll",SearchOption.AllDirectories).Length,"Content ships only its own assembly");
            Check.Equal(1,Directory.GetFiles(Path.Combine(stage,"Core"),"*.dll",SearchOption.AllDirectories).Length,"Core ships only its own assembly");
        }
        finally { modsField.SetValue(null,oldMods); activeField.SetValue(null,oldActive); indexField.SetValue(null,oldIndex); }
    }
    static void IsekaiOwnership(RuntimeFixture f)
    {
        const string relative = "v1.7/IsekaiCompat/Defs/IsekaiDungeons/RWoM_Dungeons.xml";
        Check.Equal(false, File.Exists(Path.Combine(f.Repository, relative)), "Content no longer owns dungeon definitions");
        var path = Path.Combine(Root(f), relative);
        Check.Equal("0BAC92E3986DCB26BD1D519C47D6314EFEF4E0FB71C7F7AFC4688611BDFA5A24",
            Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), "dungeon definitions preserved byte-for-byte");
        var xml = new XmlDocument(); xml.Load(Path.Combine(Root(f), "LoadFolders.xml"));
        var folders = new ModLoadFolders(); folders.LoadDataFromXmlCustom(xml.DocumentElement!);
        var root = folders.FoldersForVersion("1.7").Single(x => x.folderName == Path.Combine("v1.7", "IsekaiCompat"));
        Check.Equal("Poupun.IsekaiDungeonsAddon", root.requiredAnyOfPackageIds.Single(), "native loader retains optional provider gate");
        var files = ModContentPack.GetAllFilesForMod(null, "Defs/", null,
            new List<string> { Path.Combine(Root(f), root.folderName) }).Values;
        Check.Equal(1, files.Count(x => x.Name == "RWoM_Dungeons.xml"), "one native dungeon file owner");
        var parent = XDocument.Load(Path.Combine(f.Repository, "LoadFolders.xml"));
        Check.Equal(false, parent.Descendants("li").Any(x => x.Value.Contains("IsekaiCompat")), "Content does not load adapter root");
    }
    static void IsekaiLevelingCompat(RuntimeFixture f)
    {
        var xml = new XmlDocument();
        xml.Load(Path.Combine(Root(f), "LoadFolders.xml"));
        var folders = new ModLoadFolders();
        folders.LoadDataFromXmlCustom(xml.DocumentElement!);
        var root = folders.FoldersForVersion("1.7").Single(x => x.folderName == Path.Combine("v1.7", "IsekaiLevelingCompat"));
        Check.Equal("JellyCreative.IsekaiLeveling", root.requiredAnyOfPackageIds.Single(), "gated strictly on JellyCreative.IsekaiLeveling");

        string patchPath = Path.Combine(Root(f), root.folderName, "Patches", "RoMTreePatchesCompat.xml");
        Check.Equal(true, File.Exists(patchPath), "IsekaiLevelingCompat patch file exists");
        var source = new XmlDocument();
        source.Load(patchPath);
        var ops = source.SelectNodes("/Patch/Operation")!;
        Check.Equal(true, ops.Count >= 300, $"expected 300+ guarded bonus ops, got {ops.Count}");

        var defs = new XmlDocument();
        defs.LoadXml("<Defs><IsekaiLeveling.SkillTree.PassiveTreeDef><defName>PassiveTree_Mage</defName><nodes><li><nodeId>MG_AS_Omniscience</nodeId><bonuses/></li></nodes></IsekaiLeveling.SkillTree.PassiveTreeDef></Defs>");
        var firstTwo = new[] { ops[0]!, ops[1]! };
        foreach (var op in firstTwo)
            Check.Equal(true, DirectXmlToObject.ObjectFromXml<PatchOperation>(op, false).Apply(defs), "conditional op applies cleanly");
        Check.Equal(1, defs.SelectNodes("//bonuses/li[bonusType='RoM_MaxMana']")!.Count, "first run adds RoM_MaxMana once");
        Check.Equal(1, defs.SelectNodes("//bonuses/li[bonusType='RoM_ManaRegen']")!.Count, "first run adds RoM_ManaRegen once");

        // Second application (simulating upstream Isekai update already applying the same bonuses) must NOT duplicate
        foreach (var op in firstTwo)
            DirectXmlToObject.ObjectFromXml<PatchOperation>(op, false).Apply(defs);
        Check.Equal(1, defs.SelectNodes("//bonuses/li[bonusType='RoM_MaxMana']")!.Count, "second run does not duplicate RoM_MaxMana");
        Check.Equal(1, defs.SelectNodes("//bonuses/li[bonusType='RoM_ManaRegen']")!.Count, "second run does not duplicate RoM_ManaRegen");
    }
    static void AlphaBooksCompat(RuntimeFixture f)
    {
        var xml = new XmlDocument();
        xml.Load(Path.Combine(Root(f), "LoadFolders.xml"));
        var folders = new ModLoadFolders();
        folders.LoadDataFromXmlCustom(xml.DocumentElement!);
        var root = folders.FoldersForVersion("1.7").Single(x => x.folderName == Path.Combine("v1.7", "AlphaBooksCompat"));
        Check.Equal(true, root.requiredAnyOfPackageIds?.Contains("sarg.alphabooks") == true, "AlphaBooksCompat gated by sarg.alphabooks");

        string defPath = Path.Combine(Root(f), root.folderName, "Defs", "AlphaBooks_RWoM_Defs.xml");
        Check.Equal(true, File.Exists(defPath), "AlphaBooks_RWoM_Defs.xml exists");
        var defs = XDocument.Load(defPath);
        var step = defs.Root!.Elements("GenStepDef").Single(x => x.Element("defName")?.Value == "TM_AlphaBooks_RuinedLibraryLoot");
        Check.Equal("ABooks_RuinedLibrary", step.Element("linkWithSite")?.Value, "GenStepDef links to ABooks_RuinedLibrary");
        Check.Equal("460", step.Element("order")?.Value, "GenStepDef runs after library structure gen (450)");
        Check.Equal("TorannMagic.AlphaBooks.GenStep_RWoMLibraryLoot", step.Element("genStep")?.Attribute("Class")?.Value, "GenStepDef class matches");

        string dllPath = Path.Combine(Root(f), root.folderName, "Assemblies", "TorannMagic.AlphaBooks.dll");
        Check.Equal(true, File.Exists(dllPath), "TorannMagic.AlphaBooks.dll built");
        var asm = Assembly.LoadFrom(dllPath);
        var genType = asm.GetType("TorannMagic.AlphaBooks.GenStep_RWoMLibraryLoot", true)!;
        var classify = genType.GetMethod("ClassifyPool", BindingFlags.Public | BindingFlags.Static)!;
        var roll = genType.GetMethod("RollLootCounts", BindingFlags.Public | BindingFlags.Static)!;

        var skillCat = (ThingCategoryDef)RuntimeHelpers.GetUninitializedObject(typeof(ThingCategoryDef));
        skillCat.defName = "TM_SkillBooks";
        var scrollCat = (ThingCategoryDef)RuntimeHelpers.GetUninitializedObject(typeof(ThingCategoryDef));
        scrollCat.defName = "TM_Scrolls";
        ThingDef MakeDef(string name, Type thingClass, ThingCategory cat, params ThingCategoryDef[] cats)
        {
            var d = (ThingDef)RuntimeHelpers.GetUninitializedObject(typeof(ThingDef));
            d.defName = name;
            d.thingClass = thingClass;
            d.category = cat;
            d.thingCategories = cats.ToList();
            return d;
        }

        Check.Equal("Scroll", classify.Invoke(null, [MakeDef("SpellOf_Blink", typeof(ThingWithComps), ThingCategory.Item, scrollCat), skillCat, scrollCat])!.ToString(), "spell scroll classified");
        Check.Equal("Scroll", classify.Invoke(null, [MakeDef("SkillOf_FirstAid", typeof(ThingWithComps), ThingCategory.Item, scrollCat), skillCat, scrollCat])!.ToString(), "skill scroll classified");
        Check.Equal("Scroll", classify.Invoke(null, [MakeDef("TM_CastScroll_Fireball", typeof(ThingWithComps), ThingCategory.Item), skillCat, scrollCat])!.ToString(), "cast scroll classified");
        Check.Equal("Scroll", classify.Invoke(null, [MakeDef("TM_ScrollOfWildSummoning", typeof(ThingWithComps), ThingCategory.Item, skillCat), skillCat, scrollCat])!.ToString(), "wild summoning scroll classified");
        Check.Equal("TornClassBook", classify.Invoke(null, [MakeDef("Torn_BookOfInnerFire", typeof(ThingWithComps), ThingCategory.Item, skillCat), skillCat, scrollCat])!.ToString(), "torn class book classified");
        Check.Equal("FullClassBook", classify.Invoke(null, [MakeDef("BookOfInnerFire", typeof(ThingWithComps), ThingCategory.Item, skillCat), skillCat, scrollCat])!.ToString(), "full class book classified");
        Check.Equal("FullClassBook", classify.Invoke(null, [MakeDef("BookOfGladiator", typeof(ThingWithComps), ThingCategory.Item, skillCat), skillCat, scrollCat])!.ToString(), "combat form classified");
        Check.Equal("RareTome", classify.Invoke(null, [MakeDef("TM_MasterTomeFire", typeof(ThingWithComps), ThingCategory.Item, skillCat), skillCat, scrollCat])!.ToString(), "master tome classified");
        Check.Equal("RareTome", classify.Invoke(null, [MakeDef("TM_SelfWritingTome", typeof(ThingWithComps), ThingCategory.Item, skillCat), skillCat, scrollCat])!.ToString(), "self-writing tome classified");
        Check.Equal("None", classify.Invoke(null, [MakeDef("BookOfQuestion", typeof(ThingWithComps), ThingCategory.Item, skillCat), skillCat, scrollCat])!.ToString(), "BookOfQuestion excluded");
        Check.Equal("None", classify.Invoke(null, [MakeDef("BookOfSuperSoldier", typeof(ThingWithComps), ThingCategory.Item, skillCat), skillCat, scrollCat])!.ToString(), "spacer serum excluded");
        Check.Equal("None", classify.Invoke(null, [MakeDef("TM_MasterTomeRift", typeof(Thing), ThingCategory.Ethereal, skillCat), skillCat, scrollCat])!.ToString(), "ethereal rift excluded");
        Check.Equal("None", classify.Invoke(null, [MakeDef("TM_Grimoire", typeof(Book), ThingCategory.Item, skillCat), skillCat, scrollCat])!.ToString(), "Verse.Book excluded from scatter (already in Alpha Books bookcases)");

        var zero = roll.Invoke(null, [0f])!;
        Check.Equal("(0, 0, 0)", zero.ToString(), "multiplier 0 spawns no extra books");
    }

    static void OkagrimUndeadCompat(RuntimeFixture f)
    {
        var xml = new XmlDocument();
        xml.Load(Path.Combine(Root(f), "LoadFolders.xml"));
        var folders = new ModLoadFolders();
        folders.LoadDataFromXmlCustom(xml.DocumentElement!);
        var v17 = folders.FoldersForVersion("1.7");

        void CheckGate(string folderName, string packageId)
        {
            var entry = v17.Single(x => x.folderName == Path.Combine("v1.7", folderName));
            Check.Equal(true, entry.requiredAnyOfPackageIds?.Contains(packageId) == true, $"{folderName} gated by {packageId}");
        }
        CheckGate("UndeadCoreCompat", "okagrim.undead.1.7");
        CheckGate("UndeadXenotypesCompat", "okagrim.undeadxenotypes.1.7");
        CheckGate("UndeadArmoryCompat", "Okagrim.UndeadLegendaryArmory.1.7");

        void ApplyTwice(string patchRelPath, XmlDocument doc, Action<XmlDocument> verify)
        {
            string full = Path.Combine(Root(f), "v1.7", patchRelPath);
            Check.Equal(true, File.Exists(full), "patch exists: " + patchRelPath);
            var patch = new XmlDocument();
            patch.Load(full);
            var ops = patch.SelectNodes("/Patch/Operation")!;
            Check.Equal(true, ops.Count > 0, "patch has operations: " + patchRelPath);
            for (int pass = 0; pass < 2; pass++)
            {
                foreach (XmlNode op in ops)
                    Check.Equal(true, DirectXmlToObject.ObjectFromXml<PatchOperation>(op, false).Apply(doc), $"{patchRelPath} pass {pass + 1}");
                verify(doc);
            }
        }

        // 1. Undead Core XML idempotency (synthetic)
        var coreSynth = new XmlDocument();
        coreSynth.LoadXml("<Defs>" +
            "<ThingDef><defName>OKU_DarkMetal</defName><statBases/></ThingDef>" +
            "<ThingDef><defName>OKU_AncientCloth</defName><statBases/></ThingDef>" +
            "<ThingDef><defName>OKU_Bones</defName><statBases/></ThingDef>" +
            "<ThingDef><defName>OKU_RotHide</defName><statBases/></ThingDef>" +
            "<ThingDef><defName>OKD_Weave</defName><statBases/></ThingDef>" +
            "<ThingDef><defName>OKD_SpiderHide</defName><statBases/></ThingDef>" +
            "<ThingDef><defName>OKU_NecroStaff</defName><statBases/></ThingDef>" +
            "</Defs>");
        ApplyTwice("UndeadCoreCompat/Patches/UndeadCore_RWoM_Patches.xml", coreSynth, d =>
        {
            foreach (var mat in new[] { "OKU_DarkMetal", "OKU_AncientCloth", "OKU_Bones", "OKU_RotHide", "OKD_Weave", "OKD_SpiderHide" })
            {
                Check.Equal(1, d.SelectNodes($"//ThingDef[defName='{mat}']/statBases/TM_StuffPower_ArcaneResistance")!.Count, mat + " arcane res once");
                Check.Equal(1, d.SelectNodes($"//ThingDef[defName='{mat}']/statBases/StuffPower_Armor_Harmony")!.Count, mat + " harmony armor once");
            }
            Check.Equal(1, d.SelectNodes("//ThingDef[defName='OKU_NecroStaff']/equippedStatOffsets/TM_ArcaneResistance")!.Count, "OKU_NecroStaff arcane res once");
        });

        // 2. Undead Xenotypes XML idempotency (synthetic)
        var xenoSynth = new XmlDocument();
        xenoSynth.LoadXml("<Defs>" +
            "<GeneDef><defName>OKX_Lich</defName></GeneDef>" +
            "<GeneDef><defName>OKX_DeathKnight</defName><statOffsets/></GeneDef>" +
            "</Defs>");
        ApplyTwice("UndeadXenotypesCompat/Patches/UndeadXenotypes_RWoM_Patches.xml", xenoSynth, d =>
        {
            Check.Equal(1, d.SelectNodes("//GeneDef[defName='OKX_Lich']/statOffsets/TM_ArcaneResistance")!.Count, "OKX_Lich arcane res once");
            Check.Equal(1, d.SelectNodes("//GeneDef[defName='OKX_DeathKnight']/statOffsets/TM_ArcaneResistance")!.Count, "OKX_DeathKnight arcane res once");
        });

        // 3. Undead Armory XML idempotency (synthetic, including DuskKit)
        var armorySynth = new XmlDocument();
        armorySynth.LoadXml("<Defs>" +
            "<ThingDef><defName>Okagrim_AinzArmor</defName><statBases/><equippedStatOffsets/></ThingDef>" +
            "<ThingDef><defName>Okagrim_AinzHelmet</defName><statBases/><equippedStatOffsets/></ThingDef>" +
            "<ThingDef><defName>Okagrim_AinzScepter</defName><statBases/></ThingDef>" +
            "<ThingDef><defName>Okagrim_LKArmor</defName><statBases/><equippedStatOffsets/></ThingDef>" +
            "<ThingDef><defName>Okagrim_LKHelm</defName><statBases/><equippedStatOffsets/></ThingDef>" +
            "<ThingDef><defName>Okagrim_LKSword</defName><statBases/></ThingDef>" +
            "<ThingDef><defName>OKA_DKArmor</defName><statBases/><equippedStatOffsets/></ThingDef>" +
            "<ThingDef><defName>OKA_DKHelm</defName><statBases/><equippedStatOffsets/></ThingDef>" +
            "<ThingDef><defName>OKA_DKShield</defName><statBases/><equippedStatOffsets/></ThingDef>" +
            "<ThingDef><defName>OKA_DKSword</defName><statBases/></ThingDef>" +
            "</Defs>");
        ApplyTwice("UndeadArmoryCompat/Patches/UndeadArmory_RWoM_Patches.xml", armorySynth, d =>
        {
            foreach (var item in new[] { "Okagrim_AinzArmor", "Okagrim_AinzHelmet", "Okagrim_LKArmor", "Okagrim_LKHelm", "OKA_DKArmor", "OKA_DKHelm", "OKA_DKShield" })
                Check.Equal(1, d.SelectNodes($"//ThingDef[defName='{item}']/statBases/ArmorRating_Alignment")!.Count, item + " alignment armor once");
            foreach (var item in new[] { "Okagrim_AinzArmor", "Okagrim_AinzHelmet", "Okagrim_AinzScepter", "Okagrim_LKArmor", "Okagrim_LKHelm", "Okagrim_LKSword", "OKA_DKArmor", "OKA_DKHelm", "OKA_DKShield", "OKA_DKSword" })
                Check.Equal(1, d.SelectNodes($"//ThingDef[defName='{item}']/equippedStatOffsets/TM_ArcaneResistance")!.Count, item + " arcane res once");
            foreach (var item in new[] { "Okagrim_AinzArmor", "Okagrim_AinzHelmet", "Okagrim_AinzScepter" })
                Check.Equal(1, d.SelectNodes($"//ThingDef[defName='{item}']/comps/li[@Class='TorannMagic.Enchantment.CompProperties_EnchantedItem']")!.Count, item + " enchantment comp once");
        });

        // 4. Optional check against real Workshop XML files when installed locally
        const string ws = "C:/Program Files (x86)/Steam/steamapps/workshop/content/294100";
        static XmlDocument MergeDefs(params string[] paths)
        {
            var merged = new XmlDocument();
            merged.LoadXml("<Defs/>");
            foreach (var p in paths)
            {
                var doc = new XmlDocument();
                doc.Load(p);
                foreach (XmlNode child in doc.DocumentElement!.ChildNodes)
                    merged.DocumentElement!.AppendChild(merged.ImportNode(child, true));
            }
            return merged;
        }
        string[] coreFiles = [Path.Combine(ws, "3863440340/Defs/Materials.xml"), Path.Combine(ws, "3863440340/Defs/Shared.xml")];
        if (coreFiles.All(File.Exists))
        {
            ApplyTwice("UndeadCoreCompat/Patches/UndeadCore_RWoM_Patches.xml", MergeDefs(coreFiles), d =>
            {
                Check.Equal(1, d.SelectNodes("//ThingDef[defName='OKU_DarkMetal']/statBases/TM_StuffPower_ArcaneResistance")!.Count, "real OKU_DarkMetal");
                Check.Equal(1, d.SelectNodes("//ThingDef[defName='OKU_NecroStaff']/equippedStatOffsets/TM_ArcaneResistance")!.Count, "real OKU_NecroStaff");
            });
        }
        string xenoFile = Path.Combine(ws, "3863440787/1.7/Defs/GeneDefs/Genes.xml");
        if (File.Exists(xenoFile))
        {
            ApplyTwice("UndeadXenotypesCompat/Patches/UndeadXenotypes_RWoM_Patches.xml", MergeDefs(xenoFile), d =>
            {
                Check.Equal(1, d.SelectNodes("//GeneDef[defName='OKX_Lich']/statOffsets/TM_ArcaneResistance")!.Count, "real OKX_Lich");
                Check.Equal(1, d.SelectNodes("//GeneDef[defName='OKX_DeathKnight']/statOffsets/TM_ArcaneResistance")!.Count, "real OKX_DeathKnight");
            });
        }
        string[] armoryFiles = [Path.Combine(ws, "3863440607/Defs/Equipment.xml"), Path.Combine(ws, "3863440607/DuskKit/Defs/DeathKnight.xml")];
        if (armoryFiles.All(File.Exists))
        {
            ApplyTwice("UndeadArmoryCompat/Patches/UndeadArmory_RWoM_Patches.xml", MergeDefs(armoryFiles), d =>
            {
                Check.Equal(1, d.SelectNodes("//ThingDef[defName='Okagrim_AinzScepter']/comps/li[@Class='TorannMagic.Enchantment.CompProperties_EnchantedItem']")!.Count, "real AinzScepter comp");
                Check.Equal(1, d.SelectNodes("//ThingDef[defName='Okagrim_LKArmor']/statBases/ArmorRating_Alignment")!.Count, "real LKArmor");
                Check.Equal(1, d.SelectNodes("//ThingDef[defName='OKA_DKSword']/equippedStatOffsets/TM_ArcaneResistance")!.Count, "real OKA_DKSword");
            });
        }

        // 5. Duskwood biome helper
        Check.Equal(true, TorannMagic.AetherFlow.MapComponent_AetherFlow.IsDuskwoodBiome(new BiomeDef { defName = "Duskwood" }), "Duskwood biome detected");
        Check.Equal(false, TorannMagic.AetherFlow.MapComponent_AetherFlow.IsDuskwoodBiome(new BiomeDef { defName = "TemperateForest" }), "TemperateForest not Duskwood");
        Check.Equal(false, TorannMagic.AetherFlow.MapComponent_AetherFlow.IsDuskwoodBiome(null), "null biome not Duskwood");

        // 6. C# IsUndead, ignoreLichForm & SpiritHostedRaiseUndead.CanRaiseCorpse
        const BindingFlags sf = BindingFlags.Static | BindingFlags.NonPublic;
        var oldGame = Current.Game;
        var tempGame = (Game)RuntimeHelpers.GetUninitializedObject(typeof(Game));
        typeof(Game).GetField("uniqueIDsManager", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)!.SetValue(tempGame, new UniqueIDsManager());
        typeof(Game).GetField("tickManager", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)!.SetValue(tempGame, new TickManager());
        var biotechField = typeof(ModsConfig).GetField("biotechActive", sf)!;
        bool oldBiotech = (bool)biotechField.GetValue(null)!;
        var biotechInstalledField = typeof(ModLister).GetField("biotechInstalled", sf)!;
        bool oldBiotechInstalled = (bool)biotechInstalledField.GetValue(null)!;
        var fleshListField = typeof(DefDatabase<FleshTypeDef>).GetField("defsList", sf)!;
        var fleshMapField = typeof(DefDatabase<FleshTypeDef>).GetField("defsByName", sf)!;
        var geneListField = typeof(DefDatabase<GeneDef>).GetField("defsList", sf)!;
        var geneMapField = typeof(DefDatabase<GeneDef>).GetField("defsByName", sf)!;
        var capListField = typeof(DefDatabase<PawnCapacityDef>).GetField("defsList", sf)!;
        var capMapField = typeof(DefDatabase<PawnCapacityDef>).GetField("defsByName", sf)!;
        var oldFleshList = ((List<FleshTypeDef>)fleshListField.GetValue(null)!).ToList();
        var oldFleshMap = new Dictionary<string, FleshTypeDef>((Dictionary<string, FleshTypeDef>)fleshMapField.GetValue(null)!);
        var oldGeneList = ((List<GeneDef>)geneListField.GetValue(null)!).ToList();
        var oldGeneMap = new Dictionary<string, GeneDef>((Dictionary<string, GeneDef>)geneMapField.GetValue(null)!);
        var oldCapList = ((List<PawnCapacityDef>)capListField.GetValue(null)!).ToList();
        var oldCapMap = new Dictionary<string, PawnCapacityDef>((Dictionary<string, PawnCapacityDef>)capMapField.GetValue(null)!);
        var isUndeadIgnore = typeof(TorannMagic.TM_Calc).GetMethod("IsUndead", sf, null, [typeof(Pawn), typeof(bool)], null)!;
        var canRaise = typeof(TorannMagic.TM_Calc).Assembly.GetType("TorannMagic.Projectile_RaiseUndead", true)!.GetMethod("CanRaiseCorpse", sf)!;

        static void ResetCalcCaches()
        {
            typeof(TorannMagic.TM_Calc).GetField("okagrimFleshDefCount", sf)!.SetValue(null, -1);
            typeof(TorannMagic.TM_Calc).GetField("okagrimGeneDefCount", sf)!.SetValue(null, -1);
        }

        Pawn MakePawn(FleshTypeDef flesh, params GeneDef[] genes)
        {
            var p = (Pawn)RuntimeHelpers.GetUninitializedObject(typeof(Pawn));
            p.stackCount = 1;
            p.def = (ThingDef)RuntimeHelpers.GetUninitializedObject(typeof(ThingDef));
            p.def.defName = "Human";
            p.def.stackLimit = 1;
            p.def.race = new RaceProperties
            {
                body = new BodyDef { corePart = new BodyPartRecord { def = new BodyPartDef { defName = "OkagrimTestBody" } } }
            };
            typeof(RaceProperties).GetField("fleshType", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(p.def.race, flesh);
            p.health = new Pawn_HealthTracker(p);
            p.genes = new Pawn_GeneTracker(p);
            p.genes.SetXenotypeDirect(new XenotypeDef { defName = "Baseliner" });
            foreach (var g in genes)
                Check.NotNull(p.genes.AddGene(g, true), "AddGene succeeded for " + g.defName);
            return p;
        }

        Corpse MakeDeadCorpse(Pawn inner)
        {
            inner.health.SetDead();
            var c = (Corpse)RuntimeHelpers.GetUninitializedObject(typeof(Corpse));
            var owner = new ThingOwner<Pawn>(c, oneStackOnly: true);
            Check.Equal(true, owner.TryAdd(inner, false), "corpse container accepted pawn");
            typeof(Corpse).GetField("innerContainer", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(c, owner);
            Check.Equal(true, c.InnerPawn == inner, "InnerPawn resolves");
            Check.Equal(true, inner.Dead, "inner pawn is Dead");
            Check.Equal(false, inner.Discarded, "inner pawn not Discarded");
            Check.Equal(true, inner.RaceProps.IsFlesh, "inner pawn IsFlesh");
            return c;
        }

        try
        {
            Current.Game = tempGame;
            biotechField.SetValue(null, true);
            biotechInstalledField.SetValue(null, true);
            if (DefDatabase<PawnCapacityDef>.DefCount == 0)
                DefDatabase<PawnCapacityDef>.Add(new PawnCapacityDef { defName = "OkagrimTestCapacity" });
            ResetCalcCaches();
            var okuFlesh = new FleshTypeDef { defName = "OKU_Undead", isOrganic = false };
            var normalFlesh = new FleshTypeDef { defName = "Normal", isOrganic = true };
            if (DefDatabase<FleshTypeDef>.GetNamedSilentFail("OKU_Undead") == null)
                DefDatabase<FleshTypeDef>.Add(okuFlesh);
            else
                okuFlesh = DefDatabase<FleshTypeDef>.GetNamed("OKU_Undead");

            GeneDef EnsureGene(string name)
            {
                var g = DefDatabase<GeneDef>.GetNamedSilentFail(name);
                if (g == null) { g = new GeneDef { defName = name, geneClass = typeof(Gene) }; DefDatabase<GeneDef>.Add(g); }
                return g;
            }
            var gPhys = EnsureGene("OKX_Physiology");
            var gLich = EnsureGene("OKX_Lich");
            var gDK = EnsureGene("OKX_DeathKnight");
            var gZombie = EnsureGene("OKX_Zombie");
            var gArcher = EnsureGene("OKX_Archer");
            var gServant = EnsureGene("OKX_Servant");

            var okuPawn = MakePawn(okuFlesh);
            Check.Equal(true, TorannMagic.TM_Calc.IsUndead(okuPawn), "OKU_Undead flesh is undead");
            Check.Equal(true, (bool)isUndeadIgnore.Invoke(null, [okuPawn, true])!, "OKU_Undead remains undead with ignoreLichForm");

            var lichPawn = MakePawn(normalFlesh, gPhys, gLich);
            Check.Equal(true, TorannMagic.TM_Calc.IsUndead(lichPawn), "OKX_Lich is undead");
            Check.Equal(false, (bool)isUndeadIgnore.Invoke(null, [lichPawn, true])!, "pure OKX_Lich ignored when ignoreLichForm=true");

            var lichXenotypePawn = MakePawn(normalFlesh, gPhys);
            lichXenotypePawn.genes.SetXenotypeDirect(new XenotypeDef { defName = "OKX_Lich" });
            Check.Equal(false, (bool)isUndeadIgnore.Invoke(null, [lichXenotypePawn, true])!, "OKX_Lich xenotype ignored when ignoreLichForm=true");

            foreach (var g in new[] { gDK, gZombie, gArcher, gServant })
            {
                var minion = MakePawn(normalFlesh, gPhys, g);
                Check.Equal(true, (bool)isUndeadIgnore.Invoke(null, [minion, true])!, $"{g.defName} remains undead with ignoreLichForm");
            }
            var lichDk = MakePawn(normalFlesh, gPhys, gLich, gDK);
            Check.Equal(true, (bool)isUndeadIgnore.Invoke(null, [lichDk, true])!, "OKX_Lich + OKX_DeathKnight remains undead with ignoreLichForm");

            var normalPawn = MakePawn(normalFlesh);
            Check.Equal(false, TorannMagic.TM_Calc.IsUndead(normalPawn), "normal pawn is not undead");
            Check.Equal(true, (bool)canRaise.Invoke(null, [MakeDeadCorpse(normalPawn)])!, "normal flesh corpse can be raised");
            var xenoCorpsePawn = MakePawn(normalFlesh, gPhys, gZombie);
            Check.Equal(false, (bool)canRaise.Invoke(null, [MakeDeadCorpse(xenoCorpsePawn)])!, "OKX_Physiology corpse rejected by RaiseUndead");

            biotechField.SetValue(null, false);
            Check.Equal(false, TorannMagic.TM_Calc.IsUndead(lichPawn), "OKX gene ignored when Biotech inactive");
            Check.Equal(true, TorannMagic.TM_Calc.IsUndead(okuPawn), "OKU_Undead flesh works without Biotech");
        }
        finally
        {
            Current.Game = oldGame;
            biotechField.SetValue(null, oldBiotech);
            biotechInstalledField.SetValue(null, oldBiotechInstalled);
            var curFleshList = (List<FleshTypeDef>)fleshListField.GetValue(null)!;
            curFleshList.Clear(); curFleshList.AddRange(oldFleshList);
            var curFleshMap = (Dictionary<string, FleshTypeDef>)fleshMapField.GetValue(null)!;
            curFleshMap.Clear(); foreach (var kv in oldFleshMap) curFleshMap[kv.Key] = kv.Value;
            var curGeneList = (List<GeneDef>)geneListField.GetValue(null)!;
            curGeneList.Clear(); curGeneList.AddRange(oldGeneList);
            var curGeneMap = (Dictionary<string, GeneDef>)geneMapField.GetValue(null)!;
            curGeneMap.Clear(); foreach (var kv in oldGeneMap) curGeneMap[kv.Key] = kv.Value;
            var curCapList = (List<PawnCapacityDef>)capListField.GetValue(null)!;
            curCapList.Clear(); curCapList.AddRange(oldCapList);
            var curCapMap = (Dictionary<string, PawnCapacityDef>)capMapField.GetValue(null)!;
            curCapMap.Clear(); foreach (var kv in oldCapMap) curCapMap[kv.Key] = kv.Value;
            ResetCalcCaches();
        }
    }

    static void MicroDesignationsCompat(RuntimeFixture f)
    {
        var xml = new XmlDocument();
        xml.Load(Path.Combine(Root(f), "LoadFolders.xml"));
        var folders = new ModLoadFolders();
        folders.LoadDataFromXmlCustom(xml.DocumentElement!);
        var root = folders.FoldersForVersion("1.7").Single(x => x.folderName == Path.Combine("v1.7", "MicroDesignationsCompat"));
        Check.Equal("avilmask.MicroDesignations", root.requiredAnyOfPackageIds.Single(), "gated strictly on avilmask.MicroDesignations");

        string patchPath = Path.Combine(Root(f), root.folderName, "Patches", "MicroDesignations_Compat.xml");
        Check.Equal(true, File.Exists(patchPath), "MicroDesignationsCompat patch file exists");
        var source = new XmlDocument();
        source.Load(patchPath);
        var ops = source.SelectNodes("/Patch/Operation")!;
        Check.Equal(2, ops.Count, "two MicroDesignations patch operations");

        var defs = new XmlDocument();
        defs.LoadXml("<Defs><TorannMagic.MagicRecipeDef><defName>TM_CreateSkeletonMR</defName></TorannMagic.MagicRecipeDef><RecipeDef><defName>ArcaneForge_ChunkToMagicyte</defName></RecipeDef></Defs>");
        foreach (XmlNode op in ops)
            Check.Equal(true, DirectXmlToObject.ObjectFromXml<PatchOperation>(op, false).Apply(defs), "MicroDesignations patch applies cleanly");
        Check.Equal(1, defs.SelectNodes("/Defs/TorannMagic.MagicRecipeDef[defName='TM_CreateSkeletonMR']/modExtensions/li[@Class='MicroDesignations.DefExtention' and Ignore='True']")!.Count, "TM_CreateSkeletonMR marked Ignore=True");
        Check.Equal(1, defs.SelectNodes("/Defs/MicroDesignations.RecipeJobDef[defName='ArcaneForge_ChunkToMagicyte' and jobName='DoBill']")!.Count, "ArcaneForge_ChunkToMagicyte mapped to DoBill");
        Check.Equal(0, defs.SelectNodes("/Defs/MicroDesignations.RecipeJobDef/workerClass")!.Count, "RecipeJobDef does not match generic RecipeWorker");

        // Re-applying must be idempotent (Wait: PatchOperationAdd on modExtensions adds once if checked via existing node).
        var secondDefs = new XmlDocument();
        secondDefs.LoadXml("<Defs><TorannMagic.MagicRecipeDef><defName>TM_CreateSkeletonMR</defName><modExtensions><li Class='ExistingExt'/></modExtensions></TorannMagic.MagicRecipeDef><RecipeDef><defName>ArcaneForge_ChunkToMagicyte</defName></RecipeDef><MicroDesignations.RecipeJobDef><defName>ArcaneForge_ChunkToMagicyte</defName><jobName>DoBill</jobName></MicroDesignations.RecipeJobDef></Defs>");
        foreach (XmlNode op in ops)
            Check.Equal(true, DirectXmlToObject.ObjectFromXml<PatchOperation>(op, false).Apply(secondDefs), "MicroDesignations patch preserves existing modExtensions and RecipeJobDef");
        Check.Equal(1, secondDefs.SelectNodes("//li[@Class='ExistingExt']")!.Count, "existing modExtension preserved");
        Check.Equal(1, secondDefs.SelectNodes("//li[@Class='MicroDesignations.DefExtention']")!.Count, "Ignore extension added once alongside existing");
        Check.Equal(1, secondDefs.SelectNodes("/Defs/MicroDesignations.RecipeJobDef[defName='ArcaneForge_ChunkToMagicyte']")!.Count, "existing RecipeJobDef not duplicated");

        // C# adapter contracts
        var asm = Assembly.LoadFrom(Environment.GetEnvironmentVariable("RWOM_INTEGRATIONS_ASSEMBLY")!);
        var adapter = asm.GetType("TorannMagic.Integrations.MicroDesignationsAdapter", true)!;
        var canRun = adapter.GetMethod("CanPawnRunMagicMicroWorkGiver", BindingFlags.Static | BindingFlags.NonPublic)!;
        var unrelatedWg = new RimWorld.WorkGiverDef { defName = "DoBillsStonecut", giverClass = typeof(RimWorld.WorkGiver_DoBill) };
        var magicWg = new RimWorld.WorkGiverDef { defName = "DoBillsArcaneForge", giverClass = typeof(TorannMagic.WorkGiver_DoMagicBill) };
        var normalRecipe = new RecipeDef { defName = "ArcaneForge_ChunkToMagicyte" };
        var magicRecipe = new TorannMagic.MagicRecipeDef { defName = "TM_CreateSkeletonMR" };

        Check.Equal(true, (bool)canRun.Invoke(null, [unrelatedWg, magicRecipe, null!, false])!, "unrelated WorkGiver untouched");
        Check.Equal(false, (bool)canRun.Invoke(null, [magicWg, magicRecipe, null!, false])!, "MagicRecipeDef always blocked from MicroRecipe");
        Check.Equal(false, (bool)canRun.Invoke(null, [magicWg, normalRecipe, null!, false])!, "null pawn blocked for magic WorkGiver");
    }
    static void VgeStartup(RuntimeFixture f)
    {
        const string workshop = "C:/Program Files (x86)/Steam/steamapps/workshop/content/294100";
        Assembly? Resolve(AssemblyLoadContext context, AssemblyName name)
        {
            foreach (var id in new[] { "2023507013", "3609835606", "3799737423" })
            {
                var path = Path.Combine(workshop, id, "1.7/Assemblies", name.Name + ".dll");
                if (File.Exists(path)) return context.LoadFromAssemblyPath(path);
            }
            return null;
        }
        const string owner = "TorannMagic.VGE.MagicalThrusterRefund";
        var registry = (System.Collections.IList)typeof(TorannMagic.Odyssey.MagicalShieldProjectileAdapters)
            .GetField("adapters", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        var before = registry.Cast<object>().ToArray();
        var ht = Assembly.Load("0Harmony").GetType("HarmonyLib.Harmony")!;
        var harmony = Activator.CreateInstance(ht, owner)!;
        AssemblyLoadContext.Default.Resolving += Resolve;
        try
        {
            Assembly.LoadFrom(Path.Combine(workshop,"3609835606/1.7/Assemblies/VanillaGravshipExpanded.dll"));
            if (Environment.GetEnvironmentVariable("RWOM_TEST_VGE_CHAPTER2") == "1")
                Assembly.LoadFrom(Path.Combine(workshop,"3799737423/1.7/Assemblies/VanillaGravshipExpanded2.dll"));
            var adapter = Assembly.LoadFrom(Environment.GetEnvironmentVariable("RWOM_VGE_ADAPTER")!);
            var startup = adapter.GetType("TorannMagic.VGE.MagicalThrusterVgeStartup", true)!;
            RuntimeHelpers.RunClassConstructor(startup.TypeHandle);
            RuntimeHelpers.RunClassConstructor(startup.TypeHandle);
            Check.Equal(1,registry.Cast<object>().Count(a=>a.GetType().FullName=="TorannMagic.VGE.WarpodShieldAdapter"),"startup registers one adapter on repeated access");
            var installed = new List<MethodInfo>();
            foreach (var method in (IEnumerable<MethodBase>)ht.GetMethod("GetAllPatchedMethods")!.Invoke(null,null)!)
            {
                var info = ht.GetMethod("GetPatchInfo")!.Invoke(null,[method])!;
                foreach (var kind in new[]{"Prefixes","Postfixes","Transpilers","Finalizers"})
                    foreach (var patch in (System.Collections.IEnumerable)info.GetType().GetField(kind)!.GetValue(info)!)
                        if ((string)patch.GetType().GetField("owner")!.GetValue(patch)! == owner)
                            installed.Add((MethodInfo)patch.GetType().GetProperty("PatchMethod")!.GetValue(patch)!);
            }
            foreach (var name in new[]{"MagicalCombatArtilleryBeamPatch","MagicalCombatAnticraftImpactPatch","MagicalCombatAnticraftPulsePatch","MagicalCombatWarpodImpactPatch","MagicalCombatWarpodTickPatch","MagicalCombatWarpodSavePatch"})
            {
                var type=adapter.GetType("TorannMagic.Odyssey."+name,true)!;
                bool available=type.GetMethod("TargetMethod")!.Invoke(null,null)!=null;
                Check.Equal(available?1:0,installed.Count(m=>m.DeclaringType==type),"startup installs optional patch once: "+name);
            }
            Check.Equal(0,installed.Count(m=>m.DeclaringType?.Name=="MagicalCombatNativeBeamPatch"),"adapter does not take over native beams");
            Console.WriteLine("VGE startup chapter2 loaded: " + AppDomain.CurrentDomain.GetAssemblies().Any(a=>a.GetName().Name=="VanillaGravshipExpanded2"));
        }
        finally
        {
            ht.GetMethod("UnpatchAll")!.Invoke(harmony,[owner]);
            registry.Clear(); foreach(var value in before) registry.Add(value);
            AssemblyLoadContext.Default.Resolving -= Resolve;
        }
    }
    static void Enumeration(RuntimeFixture f)
    {
        List<string> Roots(string directory, bool includeRoyalty = true)
        {
            var xml = new XmlDocument(); xml.Load(Path.Combine(directory,"LoadFolders.xml"));
            var folders = new ModLoadFolders(); folders.LoadDataFromXmlCustom(xml.DocumentElement!);
            return folders.FoldersForVersion("1.7")
                .Where(folder => includeRoyalty || Path.GetFileName(Path.TrimEndingDirectorySeparator(folder.folderName)) != "RoyaltyCompat")
                .Select(folder => Path.Combine(directory, folder.folderName)).ToList();
        }
        // Include even conditionally inactive parent roots: this is a stronger exclusion check.
        var parentFiles = ModContentPack.GetAllFilesForMod(null, "Patches/", null, Roots(f.Repository)).Values.ToArray();
        var ownFiles = ModContentPack.GetAllFilesForMod(null, "Patches/", null, Roots(Root(f))).Values.ToArray();
        Check.Equal(true, parentFiles.Length > 0, "native loader actually reads main patch content");
        var withoutRoyalty = ModContentPack.GetAllFilesForMod(null, "Patches/", null, Roots(Root(f), includeRoyalty: false));
        Check.Equal(37, withoutRoyalty.Count, "existing integrations without Royalty");
        var titlePatch = ownFiles.Single(file => file.Name == "FactionTitles.xml");
        Check.Equal("RoyaltyCompat", titlePatch.Directory?.Parent?.Name, "faction titles belong to the optional DLC root");
        Check.Equal(true, withoutRoyalty.Values.All(file => file.Name != titlePatch.Name), "faction title patch absent without its DLC root");
        Check.Equal(withoutRoyalty.Count + 2, ownFiles.Length, "Royalty adds its faction title and brazier patches");
        Check.Equal(true, ownFiles.Any(file => file.Name == "AetherDraftBrazierRoyalty.xml" &&
            file.Directory?.Parent?.Name == "RoyaltyCompat"), "Aether draft brazier Royalty patch belongs to optional DLC root");
        Check.Equal(true, ownFiles.Any(file => file.Name == "GolemCombat.xml" &&
            file.Directory?.Parent?.Name == "CombatExtendedCompat"), "golem combat patch is available through the optional CE root");
        Check.Equal(true, ownFiles.Any(file => file.Name == "MagicApparel.xml" &&
            file.Directory?.Parent?.Name == "CombatExtendedCompat"), "magic apparel patch is available through the optional CE root");
        Check.Equal(true, ownFiles.Any(file => file.Name == "GuildTrade.xml" &&
            file.Directory?.Parent?.Name == "CombatExtendedCompat"), "Guild ammunition is available through the optional CE root");
        foreach (var file in ownFiles)
        {
            var hash = SHA256.HashData(File.ReadAllBytes(file.FullName));
            Check.Equal(false, parentFiles.Any(p => p.FullName == file.FullName ||
                SHA256.HashData(File.ReadAllBytes(p.FullName)).SequenceEqual(hash)), "independent patch is not loaded by parent: " + file.Name);
        }
        Check.Equal(false, Directory.Exists(Path.Combine(f.Repository, "v1.7/VGECompat")), "old VGE root removed, not merely disabled");
    }
    static void Ownership(RuntimeFixture f)
    {
        var about = XDocument.Load(Path.Combine(Root(f), "About/About.xml")).Root!;
        Check.Equal("huginn.rwom.integrations", about.Element("packageId")!.Value, "stable independent identity");
        Check.Equal("1.7", string.Join(",", about.Element("supportedVersions")!.Elements().Select(x => x.Value)), "no accidental v1.6 migration");
        Check.Equal("huginn.rwom.core,Torann.ARimworldOfMagic", string.Join(",", about.Element("modDependencies")!.Elements().Select(x => x.Element("packageId")!.Value)), "Core contract and Content required; vendor mods stay optional");
        var folders = XDocument.Load(Path.Combine(Root(f), "LoadFolders.xml"));
        Check.Equal("v1.7,v1.7/RoyaltyCompat,v1.7/VGECompat,v1.7/SOS2Compat,v1.7/MultiplayerCompat,v1.7/IsekaiCompat,v1.7/IsekaiLevelingCompat,v1.7/AbilityAICompat,v1.7/CECompat,v1.7/ModernCCCompat,v1.7/CombatExtendedCompat,v1.7/KindredCompat,v1.7/DiscordPresenceCompat,v1.7/NeedBarsCompat,v1.7/NeedBarsAnimatedCompat,v1.7/JewelryCompat,v1.7/AchievementsCompat,v1.7/UIRethemedCoreCompat,v1.7/UIRethemedResearchCompat,v1.7/UIRethemedColonistCardCompat,v1.7/RimHUDCompat,v1.7/RoECompat,v1.7/VanillaMeleeModesCompat,v1.7/MedievalOverhaulCompat,v1.7/RimFantasyHouseDoyleCompat,v1.7/EpochsGolemsCompat,v1.7/MicroDesignationsCompat,v1.7/ComplexJobsCompat,v1.7/ImmersiveFarmingCompat,v1.7/AscensionCompat,v1.7/ResearchOrganizedCompat,v1.7/WorldDivineCompat,v1.7/AlphaBooksCompat,v1.7/UndeadCoreCompat,v1.7/UndeadXenotypesCompat,v1.7/UndeadArmoryCompat", string.Join(",", folders.Root!.Element("v1.7")!.Elements().Select(x => x.Value)), "explicit adapter content roots");
        var sos2 = folders.Root!.Element("v1.7")!.Elements().Single(x => x.Value == "v1.7/SOS2Compat");
        Check.Equal("kentington.saveourship2", sos2.Attribute("IfModActive")?.Value, "SOS2 adapter loads only when Save Our Ship 2 is active");
        var royalty = folders.Root.Element("v1.7")!.Elements().Single(x => x.Value == "v1.7/RoyaltyCompat");
        Check.Equal("ludeon.rimworld.royalty", royalty.Attribute("IfModActive")?.Value, "faction titles and contracts require Royalty");
        var combatExtended = folders.Root!.Element("v1.7")!.Elements().Single(x => x.Value == "v1.7/CombatExtendedCompat");
        Check.Equal("CETeam.CombatExtended", combatExtended.Attribute("IfModActive")!.Value, "CE XML loads only when Combat Extended is active");
        var parent = XDocument.Load(Path.Combine(f.Repository, "LoadFolders.xml"));
        Check.Equal(false, parent.Descendants("li").Any(x => x.Value.Contains("TorannMagic.Integrations")), "parent does not load independent package");
        foreach (var (file, hash) in new[] {
            ("MedPodx.xml", "5F59FAEE58DBCFE5E7D43A9EEBA122523C3BE05AC189683231ABC987DEFC1E7C"),
            ("Hellsing_DamageTypex.xml", "A4B9860F5E072079926C36C94C46DFC6ACFFFE06A28C525F73541561A1F13A5A"),
            ("KureStaminaPotion.xml", "57ABDB1CC5DE5377586F08AABFEE47FDA08B0F4198E6CE4A712D9A63B27CF905") })
        {
            Check.Equal(false, File.Exists(Path.Combine(f.Repository,"v1.7/Patches",file)), "one patch owner: " + file);
            Check.Equal(hash, Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Patch(f,file)))), "extraction preserves original patch bytes: " + file);
        }
        Check.Equal(true, File.Exists(Path.Combine(f.Repository,"v1.6/Patches/MedPodx.xml")), "v1.6 retained");
    }
    static void TargetPatch(RuntimeFixture f, string name, string file, bool active)
    {
        const BindingFlags flags = BindingFlags.Static | BindingFlags.NonPublic;
        var modsField = typeof(ModLister).GetField("mods", flags)!;
        var activeField = typeof(ModsConfig).GetField("activeModsHashSet", flags)!;
        var previousMods = modsField.GetValue(null);
        var previousActive = activeField.GetValue(null);
        string directory = Path.Combine(f.WorkingDirectory, "integration-target", file);
        Directory.CreateDirectory(Path.Combine(directory,"About"));
        new XDocument(new XElement("ModMetaData",new XElement("name",name),new XElement("author","Fixture"),
            new XElement("packageId","rwom.tests.optional"),new XElement("supportedVersions",new XElement("li","1.7"))))
            .Save(Path.Combine(directory,"About/About.xml"));
        try
        {
            modsField.SetValue(null, new List<ModMetaData> { new(directory) });
            activeField.SetValue(null, active ? new HashSet<string> { "rwom.tests.optional" } : new HashSet<string>());
            var defs = new XmlDocument();
            if (name == "MedPod")
                defs.LoadXml("<Defs><ThingDef Name='MedPodBedBase'><comps><li Class='MedPod.CompProperties_TreatmentRestrictions'><neverTreatableHediffs><li>ExistingRestriction</li></neverTreatableHediffs></li></comps></ThingDef></Defs>");
            else
                defs.LoadXml("<Defs>" + string.Join("", new[] { "TM_Holy","TM_Overwhelm","TM_BurningLight","TM_Shadow","TM_Spirit","TM_ArcaneSpectre","TM_DecayDD","TM_Torment","TM_DeathBolt","TM_CorpseExplosion" }
                    .Select(n => "<DamageDef><defName>" + n + "</defName>" + (new[] {"TM_Torment","TM_DeathBolt","TM_CorpseExplosion"}.Contains(n) ? "<additionalHediffs/>" : "") + "</DamageDef>")) + "</Defs>");
            var before = defs.OuterXml;
            var source = new XmlDocument(); source.Load(Patch(f,file));
            foreach (XmlNode node in source.SelectNodes("/Patch/Operation")!)
                Check.Equal(true, DirectXmlToObject.ObjectFromXml<PatchOperation>(node,false).Apply(defs), "native optional patch succeeds");
            if (!active) Check.Equal(before, defs.OuterXml, "inactive target is no-op");
            else if (name == "MedPod")
            {
                Check.Equal(1, defs.SelectNodes("//neverTreatableHediffs/li[text()='TM_ArcaneWeakness']")!.Count, "one restriction added");
                Check.Equal(1, defs.SelectNodes("//neverTreatableHediffs/li[text()='ExistingRestriction']")!.Count, "other restrictions retained");
            }
            else
            {
                Check.Equal(3, defs.SelectNodes("//additionalHediffs/li[hediff='HSAU_SearingSanctification']")!.Count, "three holy damage integrations");
                Check.Equal(7, defs.SelectNodes("//additionalHediffs/li[hediff='HSAU_DirgeDecay']")!.Count, "seven decay damage integrations");
            }
        }
        finally { modsField.SetValue(null,previousMods); activeField.SetValue(null,previousActive); }
    }
}
