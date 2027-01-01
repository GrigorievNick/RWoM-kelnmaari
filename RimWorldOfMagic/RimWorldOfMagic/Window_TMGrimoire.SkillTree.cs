using System;
using System.Collections.Generic;
using System.Linq;
using AbilityUser;
using RimWorld;
using TorannMagic.AetherFlow;
using TorannMagic.ClassProgression;
using TorannMagic.Utils;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace TorannMagic
{
    public partial class Window_TMGrimoire
    {
        private TMAbilityDef selectedTreeMagicAbility;
        private TMAbilityDef selectedTreeMightAbility;
        private string selectedTreeMagicGroupFilter;
        private string selectedTreeMightGroupFilter;

        private enum TreeGroupKind
        {
            Class = 0,
            Chaos = 1,
            Wanderer = 2,
            Scrolls = 3
        }

        private sealed class TreeGroup
        {
            public string Id;
            public string Title;
            public string Tooltip;
            public TreeGroupKind Kind;
            public int StageIndex;
            public Color Accent;
            public List<TreeNodeEntry> Entries = new List<TreeNodeEntry>();
            public List<IGrouping<string, SpellMastery.Choice>> MasteryGroups = new List<IGrouping<string, SpellMastery.Choice>>();
        }

        private sealed class TreeNodeEntry
        {
            public bool IsMagic;
            public MagicPower MagicPower;
            public MightPower MightPower;
            public TMAbilityDef Ability;
            public InitiationStage Stage;
            public string OriginLabel;
            public bool FromScroll;
            public bool Learned => IsMagic ? (MagicPower?.learned == true) : (MightPower?.learned == true);
            public Texture2D Icon => IsMagic ? MagicPower?.Icon : MightPower?.Icon;
            public int Level => IsMagic ? (MagicPower?.level ?? 0) : (MightPower?.level ?? 0);
            public int MaxLevel => IsMagic ? (MagicPower?.maxLevel ?? 0) : (MightPower?.maxLevel ?? 0);
            public List<MagicPowerSkill> MagicSkills;
            public List<MightPowerSkill> MightSkills;
            public bool DirectMagicAccess;
        }

        private static readonly Color TreeBg = new Color(0.075f, 0.090f, 0.120f, 0.94f);
        private static readonly Color TreeColBg = new Color(1f, 1f, 1f, 0.028f);
        private static readonly Color TreeColLockedBg = new Color(0.055f, 0.068f, 0.090f, 0.58f);
        private static readonly Color TreeNodeBg = new Color(0.105f, 0.128f, 0.175f, 0.95f);
        private static readonly Color TreeNodeSelectedBg = new Color(0.19f, 0.14f, 0.11f, 0.96f);
        private static readonly Color TreeBorderDim = new Color(0.84f, 0.73f, 0.46f, 0.24f);
        private static readonly Color TreeBorderGold = new Color(0.91f, 0.80f, 0.50f, 0.78f);
        private static readonly Color TreeBorderAether = new Color(0.27f, 0.85f, 1.00f, 0.92f);
        private static readonly Color TreeBorderDone = new Color(0.30f, 0.82f, 0.50f, 0.85f);
        private static readonly Color TreeAccentChaos = new Color(0.76f, 0.44f, 0.98f, 0.92f);
        private static readonly Color TreeAccentWanderer = new Color(0.38f, 0.84f, 0.64f, 0.92f);
        private static readonly Color TreeAccentScroll = new Color(0.55f, 0.76f, 0.98f, 0.92f);
        private static readonly Color TreeLockedText = new Color(0.50f, 0.55f, 0.63f, 1f);
        private static readonly Color TreeSubText = new Color(0.62f, 0.67f, 0.74f, 1f);

        private static string TreeTr(string key, string fallback, params NamedArgument[] args)
            => AetherClassSynergy.Tr(key, fallback, args);

        private static string StageDisplayName(int zeroBasedIndex)
        {
            var stage = (InitiationStage)Mathf.Clamp(zeroBasedIndex + 1, (int)InitiationStage.Foundation, (int)InitiationStage.Ascended);
            string key = "TM_ProgressionStage_" + stage;
            return LanguageDatabase.activeLanguage != null && key.CanTranslate() ? key.Translate().ToString() : stage.ToString();
        }

        private static int StageToColumnIndex(InitiationStage stage)
            => Mathf.Clamp((int)stage - 1, 0, 3);

        private static void DrawSingleLineLabel(Rect rect, string text, TextAnchor anchor, Color color)
        {
            if (string.IsNullOrEmpty(text)) return;
            var prevCol = GUI.color;
            var prevAnchor = Text.Anchor;
            bool prevWrap = Text.WordWrap;
            GUI.color = color;
            Text.Anchor = anchor;
            Text.WordWrap = false;
            try { Widgets.Label(rect, text); }
            finally
            {
                Text.WordWrap = prevWrap;
                Text.Anchor = prevAnchor;
                GUI.color = prevCol;
            }
        }

        private static List<MightPower> MightPowersForClassId(MightData data, string classId)
        {
            if (data == null || string.IsNullOrEmpty(classId)) return null;
            return classId switch
            {
                "rwom.gladiator" => data.MightPowersG,
                "rwom.sniper" => data.MightPowersS,
                "rwom.bladedancer" => data.MightPowersB,
                "rwom.ranger" => data.MightPowersR,
                "rwom.commander" => data.MightPowersC,
                "rwom.supersoldier" => data.MightPowersSS,
                "rwom.monk" => data.MightPowersM,
                "rwom.psionic" => data.MightPowersP,
                "rwom.deathknight" => data.MightPowersDK,
                "rwom.faceless" => data.MightPowersF,
                "rwom.shadowwalker" => data.MightPowersShadow,
                "rwom.apothecary" => data.MightPowersApothecary,
                "rwom.wanderer" => data.MightPowersW,
                _ => null
            };
        }

        private InitiationStage ResolveTreeStageForClass(string classId, IEnumerable<AbilityUser.AbilityDef> family, int learnCost, bool requiresScroll, int index, int total)
        {
            if (!string.IsNullOrEmpty(classId) && family != null)
            {
                var profile = ClassIdentity.Profile(classId);
                if (profile?.spells != null)
                {
                    var defs = new HashSet<AbilityUser.AbilityDef>(family);
                    var matched = profile.spells
                        .Where(s => s?.ability != null && defs.Contains(s.ability) && s.stage >= InitiationStage.Foundation && s.stage <= InitiationStage.Ascended)
                        .Select(s => s.stage)
                        .ToList();
                    if (matched.Count > 0) return matched.Min();
                }
            }
            if (requiresScroll || learnCost >= 3) return InitiationStage.Ascended;
            if (total <= 2) return index == 0 ? InitiationStage.Foundation : InitiationStage.Adept;
            if (total <= 4)
            {
                return index switch
                {
                    0 => InitiationStage.Foundation,
                    1 => InitiationStage.Adept,
                    2 => InitiationStage.Master,
                    _ => InitiationStage.Ascended
                };
            }
            float frac = total <= 1 ? 0f : (float)index / (total - 1);
            if (frac < 0.30f) return InitiationStage.Foundation;
            if (frac < 0.62f) return InitiationStage.Adept;
            if (frac < 0.86f) return InitiationStage.Master;
            return InitiationStage.Ascended;
        }

        private int ResolveLegacyStageIndex(bool isMagic)
        {
            int lvl = isMagic ? (magic?.MagicData?.MagicUserLevel ?? 0) : (might?.MightData?.MightUserLevel ?? 0);
            if (lvl >= 30) return 3;
            if (lvl >= 10) return 2;
            if (lvl >= 4) return 1;
            return 0;
        }

        private List<TreeGroup> BuildTreeGroups(bool isMagic)
        {
            var groups = new List<TreeGroup>();
            bool hasState = ClassIdentity.TryGetState(pawn, out var state);
            DisciplineDomain dom = isMagic ? DisciplineDomain.Magic : DisciplineDomain.Might;
            int legacyStage = ResolveLegacyStageIndex(isMagic);

            var allMastery = SpellMastery.Choices
                .Where(c => c.Domain == dom && SpellMastery.Eligible(pawn, c, out _))
                .GroupBy(c => c.Spell)
                .ToList();
            var claimedMastery = new HashSet<string>(StringComparer.Ordinal);

            // Also track preview mastery forks for classes whose signature spell isn't learned yet (e.g. Necromancer before Death Bolt)
            var previewMasteryGroups = new List<IGrouping<string, SpellMastery.Choice>>();
            if (isMagic && hasState || !isMagic && hasState)
            {
                foreach (var mg in SpellMastery.Choices.Where(c => c.Domain == dom).GroupBy(c => c.Spell))
                {
                    if (allMastery.Any(a => a.Key == mg.Key)) continue;
                    string cid = mg.First().ClassId;
                    if (!string.IsNullOrEmpty(cid) && state.Find(cid) != null)
                        previewMasteryGroups.Add(mg);
                }
            }

            List<IGrouping<string, SpellMastery.Choice>> TakeMasteryFor(string classId, HashSet<string> groupAbilityDefs = null)
            {
                var result = new List<IGrouping<string, SpellMastery.Choice>>();
                foreach (var g in allMastery)
                {
                    if (claimedMastery.Contains(g.Key)) continue;
                    var first = g.First();
                    bool match = (!string.IsNullOrEmpty(classId) && first.ClassId == classId)
                        || (groupAbilityDefs != null && first.AbilityDefName != null && groupAbilityDefs.Contains(first.AbilityDefName));
                    if (match)
                    {
                        result.Add(g);
                        claimedMastery.Add(g.Key);
                    }
                }
                if (result.Count == 0 && !string.IsNullOrEmpty(classId))
                {
                    foreach (var pg in previewMasteryGroups)
                    {
                        if (claimedMastery.Contains(pg.Key)) continue;
                        if (pg.First().ClassId == classId)
                        {
                            result.Add(pg);
                            claimedMastery.Add(pg.Key);
                        }
                    }
                }
                return result;
            }

            if (isMagic && magic?.MagicData != null && magicRenderable != null)
            {
                var renderList = magic.MagicData.AllMagicPowers
                    .Where(p => p?.abilityDef is TMAbilityDef && magicRenderable.Contains(p) && MatchesMagicPowerFilter(p))
                    .ToList();
                var claimedPowers = new HashSet<MagicPower>();

                TreeNodeEntry MakeMagicEntry(MagicPower p, string classId, string origin, bool fromScroll, int idx, int total)
                {
                    var ab = (TMAbilityDef)p.abilityDef;
                    bool direct = HasClassicClassUpgradeAccess(p);
                    return new TreeNodeEntry
                    {
                        IsMagic = true,
                        MagicPower = p,
                        Ability = ab,
                        Stage = ResolveTreeStageForClass(classId, p.TMabilityDefs, p.learnCost, p.requiresScroll, idx, total),
                        OriginLabel = origin,
                        FromScroll = fromScroll,
                        MagicSkills = GetMagicSkills(p, ab, direct),
                        DirectMagicAccess = direct
                    };
                }

                // 1. Active progression disciplines (supports full Multiclass!)
                if (hasState)
                {
                    foreach (var disc in state.Disciplines.Where(d => d != null && (d.Domain & DisciplineDomain.Magic) != 0))
                    {
                        if (disc.ClassId == "rwom.chaos" || disc.ClassId == "rwom.wanderer") continue;
                        var profile = ClassIdentity.Profile(disc.ClassId);
                        List<MagicPower> pool = null;
                        if (CustomClassProgression.IsCustomProfileId(disc.ClassId))
                            pool = CustomClassProgression.ResolveMagicPowers(magic.MagicData, CustomClassProgression.FindClassByProfileId(disc.ClassId));
                        else if (profile != null)
                            pool = ClassInitiation.Powers(magic.MagicData, profile);

                        if (pool == null) continue;
                        var owned = renderList.Where(p => !claimedPowers.Contains(p) && pool.Contains(p)).ToList();
                        if (owned.Count == 0) continue;

                        string title = ClassIdentity.DisciplineLabel(disc.ClassId);
                        var grp = new TreeGroup
                        {
                            Id = disc.ClassId,
                            Title = title,
                            Tooltip = TreeTr("TM_SkillTree_GroupClassTip", "Class discipline: {0}. Abilities are grouped by progression stage (Foundation → Ascended).", title),
                            Kind = TreeGroupKind.Class,
                            StageIndex = StageToColumnIndex(disc.Stage),
                            Accent = TreeBorderGold
                        };
                        var abDefs = new HashSet<string>(StringComparer.Ordinal);
                        for (int i = 0; i < owned.Count; i++)
                        {
                            claimedPowers.Add(owned[i]);
                            abDefs.Add(owned[i].abilityDef.defName);
                            grp.Entries.Add(MakeMagicEntry(owned[i], disc.ClassId, title, false, i, owned.Count));
                        }
                        grp.MasteryGroups = TakeMasteryFor(disc.ClassId, abDefs);
                        groups.Add(grp);
                    }
                }
                else
                {
                    // Legacy save: main class group (excluding Chaos & Wanderer which get dedicated trees below)
                    var classGroup = GetMagicClassGroup();
                    bool isChaosLegacy = pawn.story?.traits?.HasTrait(TorannMagicDefOf.ChaosMage) == true;
                    bool isWandererLegacy = pawn.story?.traits?.HasTrait(TorannMagicDefOf.TM_Wanderer) == true;
                    if (classGroup != null && !isChaosLegacy && !isWandererLegacy)
                    {
                        var owned = renderList.Where(p => !claimedPowers.Contains(p) && classGroup.Contains(p)).ToList();
                        if (owned.Count > 0)
                        {
                            string title = ClassLabel();
                            var grp = new TreeGroup
                            {
                                Id = "legacy.magic",
                                Title = title,
                                Tooltip = TreeTr("TM_SkillTree_GroupClassTip", "Class discipline: {0}. Abilities are grouped by progression stage (Foundation → Ascended).", title),
                                Kind = TreeGroupKind.Class,
                                StageIndex = legacyStage,
                                Accent = TreeBorderGold
                            };
                            var abDefs = new HashSet<string>(StringComparer.Ordinal);
                            for (int i = 0; i < owned.Count; i++)
                            {
                                claimedPowers.Add(owned[i]);
                                abDefs.Add(owned[i].abilityDef.defName);
                                grp.Entries.Add(MakeMagicEntry(owned[i], null, title, false, i, owned.Count));
                            }
                            grp.MasteryGroups = TakeMasteryFor(null, abDefs);
                            groups.Add(grp);
                        }
                    }
                }

                // 2. Chaos Mage dedicated tree (ChaosTradition + active randomized chaosSnapshot)
                bool hasChaos = (hasState && state.Find("rwom.chaos") != null)
                    || pawn.story?.traits?.HasTrait(TorannMagicDefOf.ChaosMage) == true
                    || chaosSnapshot.Count > 0;
                if (hasChaos)
                {
                    var chaosPool = renderList.Where(p => !claimedPowers.Contains(p)
                        && (magic.MagicData.MagicPowersCM.Contains(p) || chaosSnapshot.Contains(p))).ToList();
                    if (chaosPool.Count > 0)
                    {
                        int cStage = hasState && state.Find("rwom.chaos") != null
                            ? StageToColumnIndex(state.Find("rwom.chaos").Stage)
                            : legacyStage;
                        string cTitle = TreeTr("TM_SkillTree_GroupChaos", "Chaos Mage");
                        var grp = new TreeGroup
                        {
                            Id = "rwom.chaos",
                            Title = cTitle,
                            Tooltip = TreeTr("TM_SkillTree_GroupChaosTip", "Chaos Mage pool: Chaos Tradition anchors an ever-shifting set of randomized spells from other disciplines."),
                            Kind = TreeGroupKind.Chaos,
                            StageIndex = cStage,
                            Accent = TreeAccentChaos
                        };
                        var abDefs = new HashSet<string>(StringComparer.Ordinal);
                        for (int i = 0; i < chaosPool.Count; i++)
                        {
                            claimedPowers.Add(chaosPool[i]);
                            abDefs.Add(chaosPool[i].abilityDef.defName);
                            bool isTrad = chaosPool[i].abilityDef.defName == "TM_ChaosTradition";
                            var entry = MakeMagicEntry(chaosPool[i], "rwom.chaos", cTitle, false, i, chaosPool.Count);
                            if (isTrad) entry.Stage = InitiationStage.Foundation;
                            else if (i <= 2) entry.Stage = InitiationStage.Adept;
                            else if (i <= 4) entry.Stage = InitiationStage.Master;
                            else entry.Stage = InitiationStage.Ascended;
                            grp.Entries.Add(entry);
                        }
                        grp.MasteryGroups = TakeMasteryFor("rwom.chaos", abDefs);
                        groups.Add(grp);
                    }
                }

                // 3. Wanderer Magic dedicated tree (cantrips / Wanderer craft)
                var wDisc = hasState ? state.Find("rwom.wanderer") : null;
                bool hasWandererM = (wDisc != null && (wDisc.Domain & DisciplineDomain.Magic) != 0)
                    || pawn.story?.traits?.HasTrait(TorannMagicDefOf.TM_Wanderer) == true;
                if (hasWandererM)
                {
                    var wPool = renderList.Where(p => !claimedPowers.Contains(p) && magic.MagicData.MagicPowersW.Contains(p)).ToList();
                    if (wPool.Count > 0)
                    {
                        int wStage = wDisc != null ? StageToColumnIndex(wDisc.Stage) : legacyStage;
                        string wTitle = TreeTr("TM_SkillTree_GroupWanderer", "Wanderer");
                        var grp = new TreeGroup
                        {
                            Id = "rwom.wanderer.magic",
                            Title = wTitle,
                            Tooltip = TreeTr("TM_SkillTree_GroupWandererTip", "Wanderer path: cantrips, survival arts, and flexible lessons that prepare a pawn for specialized disciplines."),
                            Kind = TreeGroupKind.Wanderer,
                            StageIndex = wStage,
                            Accent = TreeAccentWanderer
                        };
                        var abDefs = new HashSet<string>(StringComparer.Ordinal);
                        for (int i = 0; i < wPool.Count; i++)
                        {
                            claimedPowers.Add(wPool[i]);
                            abDefs.Add(wPool[i].abilityDef.defName);
                            grp.Entries.Add(MakeMagicEntry(wPool[i], "rwom.wanderer", wTitle, false, i, wPool.Count));
                        }
                        grp.MasteryGroups = TakeMasteryFor("rwom.wanderer", abDefs);
                        groups.Add(grp);
                    }
                }

                // 4. Scrolls & Shared spells (everything learned from scrolls, standalone, or cross-class)
                var leftover = renderList.Where(p => !claimedPowers.Contains(p)).ToList();
                if (leftover.Count > 0 || allMastery.Any(g => !claimedMastery.Contains(g.Key)))
                {
                    string sTitle = TreeTr("TM_SkillTree_GroupScrolls", "Scrolls & Shared");
                    var grp = new TreeGroup
                    {
                        Id = "scrolls.magic",
                        Title = sTitle,
                        Tooltip = TreeTr("TM_SkillTree_GroupScrollsTip", "Abilities learned from scrolls, standalone cantrips, or shared spells outside your primary class tree(s)."),
                        Kind = TreeGroupKind.Scrolls,
                        StageIndex = 3,
                        Accent = TreeAccentScroll
                    };
                    var abDefs = new HashSet<string>(StringComparer.Ordinal);
                    for (int i = 0; i < leftover.Count; i++)
                    {
                        var p = leftover[i];
                        var ab = (TMAbilityDef)p.abilityDef;
                        bool isScroll = p.requiresScroll || ab.learnItem != null
                            || (!magic.MagicData.MagicPowersStandalone.Contains(p) && !magic.MagicData.MagicPowersCustomStandalone.Contains(p));
                        abDefs.Add(ab.defName);
                        grp.Entries.Add(MakeMagicEntry(p, null, sTitle, isScroll, i, leftover.Count));
                    }
                    grp.MasteryGroups = TakeMasteryFor(null, abDefs);
                    // Attach any remaining unclaimed Magic mastery forks (e.g. TM_Heal)
                    foreach (var g in allMastery.Where(x => !claimedMastery.Contains(x.Key)))
                    {
                        grp.MasteryGroups.Add(g);
                        claimedMastery.Add(g.Key);
                    }
                    groups.Add(grp);
                }
            }
            else if (!isMagic && might?.MightData != null && mightRenderable != null)
            {
                var renderList = might.MightData.AllMightPowers
                    .Where(p => p?.abilityDef is TMAbilityDef && mightRenderable.Contains(p) && MatchesMightPowerFilter(p))
                    .ToList();
                var claimedPowers = new HashSet<MightPower>();

                TreeNodeEntry MakeMightEntry(MightPower p, string classId, string origin, int idx, int total)
                {
                    var ab = (TMAbilityDef)p.abilityDef;
                    return new TreeNodeEntry
                    {
                        IsMagic = false,
                        MightPower = p,
                        Ability = ab,
                        Stage = ResolveTreeStageForClass(classId, p.TMabilityDefs, p.learnCost, false, idx, total),
                        OriginLabel = origin,
                        FromScroll = ab.learnItem != null && !string.IsNullOrEmpty(origin) && origin == TreeTr("TM_SkillTree_GroupScrolls", "Scrolls & Shared"),
                        MightSkills = GetMightSkills(ab)
                    };
                }

                // 1. Active Might progression disciplines (supports full Multiclass!)
                if (hasState)
                {
                    foreach (var disc in state.Disciplines.Where(d => d != null && (d.Domain & DisciplineDomain.Might) != 0))
                    {
                        if (disc.ClassId == "rwom.wanderer") continue;
                        List<MightPower> pool = CustomClassProgression.IsCustomProfileId(disc.ClassId)
                            ? CustomClassProgression.ActiveMightPowers(pawn, might.MightData)
                            : MightPowersForClassId(might.MightData, disc.ClassId);
                        if (pool == null) continue;
                        var owned = renderList.Where(p => !claimedPowers.Contains(p) && pool.Contains(p)).ToList();
                        if (owned.Count == 0) continue;

                        string title = ClassIdentity.DisciplineLabel(disc.ClassId);
                        var grp = new TreeGroup
                        {
                            Id = disc.ClassId,
                            Title = title,
                            Tooltip = TreeTr("TM_SkillTree_GroupClassTip", "Class discipline: {0}. Abilities are grouped by progression stage (Foundation → Ascended).", title),
                            Kind = TreeGroupKind.Class,
                            StageIndex = StageToColumnIndex(disc.Stage),
                            Accent = TreeBorderGold
                        };
                        var abDefs = new HashSet<string>(StringComparer.Ordinal);
                        for (int i = 0; i < owned.Count; i++)
                        {
                            claimedPowers.Add(owned[i]);
                            abDefs.Add(owned[i].abilityDef.defName);
                            grp.Entries.Add(MakeMightEntry(owned[i], disc.ClassId, title, i, owned.Count));
                        }
                        grp.MasteryGroups = TakeMasteryFor(disc.ClassId, abDefs);
                        groups.Add(grp);
                    }
                }
                else
                {
                    var classGroup = GetMightClassGroup();
                    bool isWayfarerLegacy = pawn.story?.traits?.HasTrait(TorannMagicDefOf.TM_Wayfarer) == true;
                    if (classGroup != null && !isWayfarerLegacy)
                    {
                        var owned = renderList.Where(p => !claimedPowers.Contains(p) && classGroup.Contains(p)).ToList();
                        if (owned.Count > 0)
                        {
                            string title = ClassLabel();
                            var grp = new TreeGroup
                            {
                                Id = "legacy.might",
                                Title = title,
                                Tooltip = TreeTr("TM_SkillTree_GroupClassTip", "Class discipline: {0}. Abilities are grouped by progression stage (Foundation → Ascended).", title),
                                Kind = TreeGroupKind.Class,
                                StageIndex = legacyStage,
                                Accent = TreeBorderGold
                            };
                            var abDefs = new HashSet<string>(StringComparer.Ordinal);
                            for (int i = 0; i < owned.Count; i++)
                            {
                                claimedPowers.Add(owned[i]);
                                abDefs.Add(owned[i].abilityDef.defName);
                                grp.Entries.Add(MakeMightEntry(owned[i], null, title, i, owned.Count));
                            }
                            grp.MasteryGroups = TakeMasteryFor(null, abDefs);
                            groups.Add(grp);
                        }
                    }
                }

                // 2. Wanderer / Wayfarer Might dedicated tree (MightPowersW + WandererLessons.MartialPicks)
                var wPath = hasState ? WandererLessons.Path(pawn) : null;
                bool hasWayfarer = (wPath != null && (wPath.Domain & DisciplineDomain.Might) != 0)
                    || pawn.story?.traits?.HasTrait(TorannMagicDefOf.TM_Wayfarer) == true;
                if (hasWayfarer)
                {
                    IEnumerable<MightPower> picks = wPath != null
                        ? might.MightData.MightPowersW.Concat(WandererLessons.MartialPicks(might, wPath))
                        : might.MightData.MightPowersW;
                    var wSet = new HashSet<MightPower>(picks);
                    var wPool = renderList.Where(p => !claimedPowers.Contains(p) && wSet.Contains(p)).ToList();
                    if (wPool.Count > 0)
                    {
                        int wStage = wPath != null ? StageToColumnIndex(wPath.Stage) : legacyStage;
                        string wTitle = TreeTr("TM_SkillTree_GroupWayfarer", "Wayfarer / Wanderer");
                        var grp = new TreeGroup
                        {
                            Id = "rwom.wanderer.might",
                            Title = wTitle,
                            Tooltip = TreeTr("TM_SkillTree_GroupWayfarerTip", "Wayfarer martial path: field training, lessons, and borrowed combat picks from other martial classes."),
                            Kind = TreeGroupKind.Wanderer,
                            StageIndex = wStage,
                            Accent = TreeAccentWanderer
                        };
                        var abDefs = new HashSet<string>(StringComparer.Ordinal);
                        for (int i = 0; i < wPool.Count; i++)
                        {
                            claimedPowers.Add(wPool[i]);
                            abDefs.Add(wPool[i].abilityDef.defName);
                            grp.Entries.Add(MakeMightEntry(wPool[i], "rwom.wanderer", wTitle, i, wPool.Count));
                        }
                        grp.MasteryGroups = TakeMasteryFor("rwom.wanderer", abDefs);
                        groups.Add(grp);
                    }
                }

                // 3. Scrolls, Standalone & Extra Martial Picks
                var leftover = renderList.Where(p => !claimedPowers.Contains(p)).ToList();
                if (leftover.Count > 0 || allMastery.Any(g => !claimedMastery.Contains(g.Key)))
                {
                    string sTitle = TreeTr("TM_SkillTree_GroupScrolls", "Scrolls & Shared");
                    var grp = new TreeGroup
                    {
                        Id = "scrolls.might",
                        Title = sTitle,
                        Tooltip = TreeTr("TM_SkillTree_GroupScrollsTip", "Abilities learned from scrolls, standalone techniques, or cross-class picks outside your primary class tree(s)."),
                        Kind = TreeGroupKind.Scrolls,
                        StageIndex = 3,
                        Accent = TreeAccentScroll
                    };
                    var abDefs = new HashSet<string>(StringComparer.Ordinal);
                    for (int i = 0; i < leftover.Count; i++)
                    {
                        abDefs.Add(leftover[i].abilityDef.defName);
                        grp.Entries.Add(MakeMightEntry(leftover[i], null, sTitle, i, leftover.Count));
                    }
                    grp.MasteryGroups = TakeMasteryFor(null, abDefs);
                    foreach (var g in allMastery.Where(x => !claimedMastery.Contains(x.Key)))
                    {
                        grp.MasteryGroups.Add(g);
                        claimedMastery.Add(g.Key);
                    }
                    groups.Add(grp);
                }
            }

            return groups;
        }

        private List<TreeGroup> FilterVisibleGroups(bool isMagic, List<TreeGroup> allGroups)
        {
            string filter = isMagic ? selectedTreeMagicGroupFilter : selectedTreeMightGroupFilter;
            if (string.IsNullOrEmpty(filter) || allGroups.All(g => g.Id != filter))
                return allGroups;
            return allGroups.Where(g => g.Id == filter).ToList();
        }

        private float MeasureFiniteSubHeight(TreeNodeEntry node)
        {
            var defs = node.IsMagic ? node.MagicPower?.TMabilityDefs : node.MightPower?.TMabilityDefs;
            int classicCount = node.IsMagic ? (node.MagicSkills?.Count ?? 0) : (node.MightSkills?.Count ?? 0);
            string finiteId = PrimaryAbilityDefName(defs, node.Ability);
            int finiteLines = GetInlineFiniteSkillLineCount(finiteId, classicCount);
            return finiteLines > 0 ? (finiteLines * 24f + 6f) : 0f;
        }

        private IGrouping<string, SpellMastery.Choice> SelectedMasteryForkForGroup(TreeGroup grp, TreeNodeEntry selectedEntry)
        {
            if (selectedEntry != null && grp.Entries.Contains(selectedEntry))
            {
                DisciplineDomain dom = selectedEntry.IsMagic ? DisciplineDomain.Magic : DisciplineDomain.Might;
                var choices = SpellMastery.ChoicesForAbility(selectedEntry.Ability, dom);
                if (choices.Length > 0)
                    return choices.GroupBy(c => c.Spell).FirstOrDefault();
            }
            return grp.MasteryGroups.FirstOrDefault();
        }

        private float MeasureGroupHeight(TreeGroup grp, TreeNodeEntry selectedEntry)
        {
            var fork = SelectedMasteryForkForGroup(grp, selectedEntry);
            if (grp.Kind == TreeGroupKind.Scrolls)
            {
                int rows = Mathf.CeilToInt(grp.Entries.Count / 4f);
                float maxCellH = 56f;
                for (int r = 0; r < rows; r++)
                {
                    float rh = 44f;
                    for (int c = 0; c < 4; c++)
                    {
                        int idx = r * 4 + c;
                        if (idx >= grp.Entries.Count) break;
                        var e = grp.Entries[idx];
                        int sc = e.IsMagic ? (e.MagicSkills?.Count ?? 0) : (e.MightSkills?.Count ?? 0);
                        rh = Mathf.Max(rh, 42f + sc * 20f + (sc > 0 ? 6f : 0f) + MeasureFiniteSubHeight(e) + 6f);
                    }
                    maxCellH = Mathf.Max(maxCellH, rh);
                }
                float mh = fork != null ? (30f + fork.Count() * 34f + 8f) : 0f;
                return 26f + Math.Max(1, rows) * maxCellH + mh + 10f;
            }

            var byStage = new List<TreeNodeEntry>[4];
            for (int s = 0; s < 4; s++) byStage[s] = new List<TreeNodeEntry>();
            foreach (var e in grp.Entries) byStage[StageToColumnIndex(e.Stage)].Add(e);

            float maxColH = 92f;
            for (int s = 0; s < 4; s++)
            {
                float ch = 28f;
                foreach (var node in byStage[s])
                {
                    int subCount = node.IsMagic ? (node.MagicSkills?.Count ?? 0) : (node.MightSkills?.Count ?? 0);
                    ch += 42f + subCount * 20f + (subCount > 0 ? 6f : 0f) + MeasureFiniteSubHeight(node) + 8f;
                }
                if (s == 2 && fork != null)
                    ch += 32f + fork.Count() * 34f + 10f;
                maxColH = Mathf.Max(maxColH, ch + 8f);
            }
            return 26f + maxColH + 8f;
        }

        private float MeasureSkillTreeSectionHeight(float width, bool isMagic)
        {
            var allGroups = BuildTreeGroups(isMagic);
            if (allGroups.Count == 0) return 44f + 56f;
            var visible = FilterVisibleGroups(isMagic, allGroups);
            var allVisibleEntries = visible.SelectMany(g => g.Entries).ToList();
            TMAbilityDef curSelected = isMagic ? selectedTreeMagicAbility : selectedTreeMightAbility;
            TreeNodeEntry selectedEntry = allVisibleEntries.FirstOrDefault(e => e.Ability == curSelected) ?? allVisibleEntries.FirstOrDefault();
            float filterBarH = allGroups.Count > 1 ? 28f : 0f;
            float groupsH = visible.Sum(g => MeasureGroupHeight(g, selectedEntry) + 8f);
            return 44f + filterBarH + groupsH + 74f + 16f;
        }

        private float DrawSkillTreeSection(Rect center, float startY, bool isMagic)
        {
            float width = center.width;
            var allGroups = BuildTreeGroups(isMagic);
            var visibleGroups = FilterVisibleGroups(isMagic, allGroups);
            int points = isMagic ? (magic?.MagicData?.MagicAbilityPoints ?? 0) : (might?.MightData?.MightAbilityPoints ?? 0);
            int level = isMagic ? (magic?.MagicData?.MagicUserLevel ?? 0) : (might?.MightData?.MightUserLevel ?? 0);

            float totalH = MeasureSkillTreeSectionHeight(width, isMagic);
            Rect box = new Rect(0f, startY, width, totalH);
            Widgets.DrawBoxSolid(box, TreeBg);
            GUI.color = new Color(0.84f, 0.73f, 0.46f, 0.36f);
            Widgets.DrawBox(box, 1);
            GUI.color = Color.white;

            // --- TOP HEADER BAR ---
            Rect topBar = new Rect(box.x, box.y, box.width, 44f);
            Widgets.DrawBoxSolid(topBar, new Color(0.11f, 0.135f, 0.185f, 0.92f));
            Widgets.DrawBoxSolid(new Rect(topBar.x, topBar.yMax - 1f, topBar.width, 1f), TreeBorderDim);

            Color crestColor = isMagic ? new Color(0.95f, 0.56f, 0.24f, 1f) : new Color(0.86f, 0.72f, 0.36f, 1f);
            Rect crest = new Rect(topBar.x + 10f, topBar.y + 7f, 30f, 30f);
            Widgets.DrawBoxSolid(crest, crestColor * 0.30f);
            GUI.color = crestColor;
            Widgets.DrawBox(crest, 1);
            GUI.color = Color.white;
            Text.Font = GameFont.Small;
            Label(crest, isMagic ? "✦" : "⚔", TextAnchor.MiddleCenter, Color.white);

            string sectionTitle = (isMagic ? "TM_Header" : "TM_HeaderMight").Translate().ToString()
                + " — " + TreeTr("TM_SkillTree_TitleSuffix", "Skill Tree");
            float rightControlsW = Mathf.Min(390f, topBar.width * 0.56f);
            Label(new Rect(crest.xMax + 9f, topBar.y + 4f, topBar.width - crest.xMax - rightControlsW - 14f, 20f),
                sectionTitle, TextAnchor.MiddleLeft, TMIsekaiUI.LabelGold);

            var classGroupsOnly = visibleGroups.Where(g => g.Kind != TreeGroupKind.Scrolls).ToList();
            int topStage = classGroupsOnly.Count > 0 ? classGroupsOnly.Max(g => g.StageIndex) : ResolveLegacyStageIndex(isMagic);
            float px = crest.xMax + 9f;
            float py = topBar.y + 26f;
            Rect pipsTipRect = new Rect(px, py - 2f, 220f, 16f);
            for (int i = 0; i < 4; i++)
                Widgets.DrawBoxSolid(new Rect(px + i * 11f, py + 2f, 7f, 7f), i <= topStage ? TMIsekaiUI.LabelGold : new Color(1f, 1f, 1f, 0.14f));
            string stageName = StageDisplayName(topStage);
            Text.Font = GameFont.Tiny;
            DrawSingleLineLabel(new Rect(px + 48f, py - 2f, 210f, 16f),
                TreeTr("TM_SkillTree_StageLine", "Stage: {0} ({1}/4) · Lv {2}", stageName, topStage + 1, level),
                TextAnchor.MiddleLeft, TreeSubText);
            TooltipHandler.TipRegion(pipsTipRect, TreeTr(
                "TM_SkillTree_StageTip",
                "Highest active class stage ({0}/4: {1}). Each class in a multiclass pawn shows its own stage bar below.",
                topStage + 1, stageName));

            float rx = topBar.xMax - 10f;
            bool aetherOn = AetherFlowToggleUtility.IsEnabled;
            Text.Font = GameFont.Tiny;
            if (aetherOn && AetherClassSynergy.CanUseOverchannel(pawn))
            {
                bool oc = AetherClassSynergy.IsOverchannelActive(pawn);
                string ocText = TreeTr("TM_GrimoireOverchannelBtn", "Overchannel: {0}", oc ? "ON" : "OFF");
                float ocW = Mathf.Clamp(Text.CalcSize(ocText).x + 18f, 88f, 150f);
                rx -= ocW;
                Rect ocRect = new Rect(rx, topBar.y + 10f, ocW, 24f);
                Widgets.DrawBoxSolid(ocRect, oc ? new Color(0.10f, 0.36f, 0.44f, 0.96f) : new Color(0.15f, 0.17f, 0.22f, 0.95f));
                GUI.color = oc ? TreeBorderAether : TreeBorderDim;
                Widgets.DrawBox(ocRect, 1);
                GUI.color = Color.white;
                DrawSingleLineLabel(ocRect, ocText, TextAnchor.MiddleCenter, oc ? Color.white : TreeSubText);
                if (Widgets.ButtonInvisible(ocRect))
                {
                    AetherClassSynergy.SetOverchannel(pawn, !oc);
                    SoundDefOf.Tick_High.PlayOneShotOnCamera();
                }
                TooltipHandler.TipRegion(ocRect, isMagic
                    ? TreeTr("TM_Overchannel_DescMage", "Draw ambient Aether: -30% mana cost & +20% spell power (density >= 35%), deeper suction and slight overload.")
                    : TreeTr("TM_Overchannel_DescMight", "Channel ambient Aether: -20% stamina cost & +18% damage (density >= 55%), local drain and slight overload."));
                rx -= 6f;
            }

            if (aetherOn)
            {
                int pct = 0;
                int slot = AetherAffinityCounters.SlotPure;
                if (pawn.Spawned && pawn.Map != null)
                {
                    var flow = MapComponent_AetherFlow.For(pawn.Map);
                    if (flow != null)
                    {
                        pct = Mathf.RoundToInt(flow.SampleCell(pawn.Position).Density * 100f);
                        slot = AetherClassSynergy.ResolveDominantAmbientSlot(pawn.Map, pawn.Position, out _);
                    }
                }
                var aTag = (AetherAffinityTag)slot;
                string aLabel = AetherClassSynergy.GetTagLabel(aTag);
                Color aCol = AetherClassSynergy.GetTagColor(aTag);
                string aTxt = TreeTr("TM_SkillTree_AetherPill", "Aether: {0}% · {1}", pct, aLabel);
                float aW = Mathf.Clamp(Text.CalcSize(aTxt).x + 20f, 100f, 240f);
                rx -= aW;
                Rect aRect = new Rect(rx, topBar.y + 10f, aW, 24f);
                Widgets.DrawBoxSolid(aRect, new Color(aCol.r * 0.25f, aCol.g * 0.25f, aCol.b * 0.25f, 0.85f));
                GUI.color = new Color(aCol.r, aCol.g, aCol.b, 0.65f);
                Widgets.DrawBox(aRect, 1);
                GUI.color = Color.white;
                DrawSingleLineLabel(aRect, aTxt, TextAnchor.MiddleCenter, Color.Lerp(aCol, Color.white, 0.35f));
                TooltipHandler.TipRegion(aRect, TreeTr(
                    "TM_SkillTree_AetherPillTip",
                    "Local ambient Aether density at {0}'s tile: {1}% (dominant: {2}). Matching abilities trigger Resonance bonuses.",
                    pawn.LabelShort, pct, aLabel));
                rx -= 6f;
            }

            string spTxt = TreeTr("TM_SkillTree_SpPill", "SP: {0}", points);
            float spW = Mathf.Clamp(Text.CalcSize(spTxt).x + 18f, 56f, 96f);
            rx -= spW;
            Rect spRect = new Rect(rx, topBar.y + 10f, spW, 24f);
            Widgets.DrawBoxSolid(spRect, new Color(0.28f, 0.22f, 0.08f, 0.90f));
            GUI.color = TreeBorderGold;
            Widgets.DrawBox(spRect, 1);
            GUI.color = Color.white;
            DrawSingleLineLabel(spRect, spTxt, TextAnchor.MiddleCenter, TMIsekaiUI.LabelGold);
            TooltipHandler.TipRegion(spRect, TreeTr(
                "TM_SkillTree_SpPillTip",
                "Available skill points for {0}. Click any node or sub-branch dot to learn or upgrade.",
                (isMagic ? "TM_Header" : "TM_HeaderMight").Translate().ToString()));

            if (allGroups.Count == 0)
            {
                Text.Font = GameFont.Small;
                Label(new Rect(box.x + 14f, topBar.yMax + 14f, box.width - 28f, 34f),
                    TreeTr("TM_SkillTree_Empty", "No abilities match the current filter."),
                    TextAnchor.MiddleCenter, TreeSubText);
                return startY + totalH + 10f;
            }

            float curY = topBar.yMax + 6f;

            // --- MULTICLASS / ORIGIN QUICK-FILTER CHIP BAR ---
            if (allGroups.Count > 1)
            {
                float fx = box.x + 10f;
                string activeFilter = isMagic ? selectedTreeMagicGroupFilter : selectedTreeMightGroupFilter;
                Text.Font = GameFont.Tiny;

                bool allOn = string.IsNullOrEmpty(activeFilter);
                string allLbl = TreeTr("TM_SkillTree_FilterAll", "All ({0})", allGroups.Count);
                float allW = Mathf.Clamp(Text.CalcSize(allLbl).x + 14f, 48f, 90f);
                Rect allRect = new Rect(fx, curY, allW, 20f);
                DrawTreeFilterChip(allRect, allLbl, allOn, TreeBorderGold,
                    TreeTr("TM_SkillTree_FilterAllTip", "Show all class trees, Chaos, Wanderer, and scroll-learned spells."));
                if (Widgets.ButtonInvisible(allRect))
                {
                    if (isMagic) selectedTreeMagicGroupFilter = null;
                    else selectedTreeMightGroupFilter = null;
                    viewHeightKey = long.MinValue;
                }
                fx += allW + 5f;

                foreach (var g in allGroups)
                {
                    bool gOn = activeFilter == g.Id;
                    string gLbl = g.Title + $" ({g.Entries.Count})";
                    float gw = Mathf.Clamp(Text.CalcSize(gLbl).x + 14f, 60f, 165f);
                    if (fx + gw > box.xMax - 10f) break;
                    Rect gr = new Rect(fx, curY, gw, 20f);
                    DrawTreeFilterChip(gr, gLbl, gOn, g.Accent, g.Tooltip);
                    if (Widgets.ButtonInvisible(gr))
                    {
                        if (isMagic) selectedTreeMagicGroupFilter = gOn ? null : g.Id;
                        else selectedTreeMightGroupFilter = gOn ? null : g.Id;
                        viewHeightKey = long.MinValue;
                    }
                    fx += gw + 5f;
                }
                curY += 28f;
            }

            // Pick valid selected node across visible groups
            var allVisibleEntries = visibleGroups.SelectMany(g => g.Entries).ToList();
            TMAbilityDef curSelected = isMagic ? selectedTreeMagicAbility : selectedTreeMightAbility;
            TreeNodeEntry selectedEntry = allVisibleEntries.FirstOrDefault(e => e.Ability == curSelected) ?? allVisibleEntries.FirstOrDefault();
            if (selectedEntry != null)
            {
                if (isMagic) selectedTreeMagicAbility = selectedEntry.Ability;
                else selectedTreeMightAbility = selectedEntry.Ability;
            }

            // --- RENDER EACH TREE GROUP ---
            foreach (var grp in visibleGroups)
            {
                float gh = MeasureGroupHeight(grp, selectedEntry);
                Rect gBox = new Rect(box.x + 8f, curY, box.width - 16f, gh);
                DrawSingleTreeGroup(gBox, grp, selectedEntry, isMagic, points, aetherOn);
                curY += gh + 8f;
            }

            // --- BOTTOM SELECTED-NODE INSPECTOR BAR ---
            if (selectedEntry != null)
            {
                Rect footer = new Rect(box.x + 10f, box.yMax - 74f - 8f, box.width - 20f, 74f);
                Widgets.DrawBoxSolid(footer, new Color(0.055f, 0.070f, 0.095f, 0.96f));
                AetherAffinityTag selTag = AetherClassSynergy.ResolveTagForAbility(selectedEntry.Ability, pawn);
                Color selCol = AetherClassSynergy.GetTagColor(selTag);
                GUI.color = new Color(selCol.r, selCol.g, selCol.b, 0.55f);
                Widgets.DrawBox(footer, 1);
                GUI.color = Color.white;

                Rect fIcon = new Rect(footer.x + 8f, footer.y + 15f, 44f, 44f);
                if (selectedEntry.Icon != null)
                    Widgets.DrawTextureFitted(fIcon, selectedEntry.Icon, 1f);

                float actW = 132f;
                float prevW = 28f;
                float fMetaX = fIcon.xMax + 10f;
                float fMetaW = Mathf.Max(80f, footer.xMax - fMetaX - actW - prevW - 22f);

                string originTag = !string.IsNullOrEmpty(selectedEntry.OriginLabel) ? $" · {selectedEntry.OriginLabel}" : "";
                Text.Font = GameFont.Small;
                Label(new Rect(fMetaX, footer.y + 6f, fMetaW, 20f),
                    selectedEntry.Ability.LabelCap.ToString() + (aetherOn ? $"  [{AetherClassSynergy.GetTagLabel(selTag)}]" : "") + originTag,
                    TextAnchor.MiddleLeft, Color.white);

                Text.Font = GameFont.Tiny;
                string fDesc = selectedEntry.Ability.GetDescription() ?? string.Empty;
                string aetherLine = aetherOn ? AetherClassSynergy.BuildTooltipLine(pawn, selectedEntry.Ability, !isMagic) : string.Empty;
                string combined = string.IsNullOrEmpty(aetherLine) ? fDesc : (aetherLine + "\n" + fDesc);
                Rect fDescRect = new Rect(fMetaX, footer.y + 27f, fMetaW, 42f);
                Widgets.Label(fDescRect, combined);
                TooltipHandler.TipRegion(fDescRect, combined);

                Rect prevRect = new Rect(footer.xMax - actW - prevW - 14f, footer.y + 24f, prevW, 26f);
                if (Widgets.ButtonText(prevRect, "▶"))
                    TriggerSpellPreview(selectedEntry.Ability);
                TooltipHandler.TipRegion(prevRect, "TM_VfxPreview_Tooltip".CanTranslate() ? "TM_VfxPreview_Tooltip".Translate().ToString() : "Preview ability VFX");

                Rect actRect = new Rect(footer.xMax - actW - 8f, footer.y + 24f, actW, 26f);
                if (isMagic) DrawMagicPowerAction(actRect, selectedEntry.MagicPower, points);
                else DrawMightPowerAction(actRect, selectedEntry.MightPower, points);
            }

            return startY + totalH + 10f;
        }

        private static void DrawTreeFilterChip(Rect rect, string label, bool active, Color accent, string tooltip)
        {
            Widgets.DrawBoxSolid(rect, active ? new Color(accent.r * 0.32f, accent.g * 0.32f, accent.b * 0.32f, 0.95f) : new Color(0.11f, 0.13f, 0.17f, 0.9f));
            GUI.color = active ? accent : new Color(1f, 1f, 1f, 0.14f);
            Widgets.DrawBox(rect, 1);
            GUI.color = Color.white;
            if (Mouse.IsOver(rect)) Widgets.DrawHighlight(rect);
            Label(rect, label, TextAnchor.MiddleCenter, active ? Color.white : TreeSubText);
            if (!string.IsNullOrEmpty(tooltip)) TooltipHandler.TipRegion(rect, tooltip);
        }

        private void DrawSingleTreeGroup(Rect gBox, TreeGroup grp, TreeNodeEntry selectedEntry, bool isMagic, int points, bool aetherOn)
        {
            Widgets.DrawBoxSolid(gBox, new Color(0.065f, 0.078f, 0.105f, 0.65f));
            GUI.color = new Color(grp.Accent.r, grp.Accent.g, grp.Accent.b, 0.28f);
            Widgets.DrawBox(gBox, 1);
            GUI.color = Color.white;

            // Group strip header
            Rect head = new Rect(gBox.x, gBox.y, gBox.width, 22f);
            Widgets.DrawBoxSolid(head, new Color(grp.Accent.r * 0.18f, grp.Accent.g * 0.18f, grp.Accent.b * 0.18f, 0.72f));
            Widgets.DrawBoxSolid(new Rect(head.x, head.y, 3f, head.height), grp.Accent);
            Text.Font = GameFont.Tiny;
            string prefix = grp.Kind switch
            {
                TreeGroupKind.Chaos => "◈ ",
                TreeGroupKind.Wanderer => "❖ ",
                TreeGroupKind.Scrolls => "📜 ",
                _ => "▪ "
            };
            Label(new Rect(head.x + 8f, head.y, head.width - 130f, head.height),
                prefix + grp.Title, TextAnchor.MiddleLeft, Color.Lerp(grp.Accent, Color.white, 0.35f));

            if (grp.Kind != TreeGroupKind.Scrolls)
            {
                float sx = head.xMax - 118f;
                for (int i = 0; i < 4; i++)
                    Widgets.DrawBoxSolid(new Rect(sx + i * 9f, head.y + 8f, 6f, 6f), i <= grp.StageIndex ? grp.Accent : new Color(1f, 1f, 1f, 0.14f));
                string st = StageDisplayName(grp.StageIndex);
                DrawSingleLineLabel(new Rect(sx + 40f, head.y, 72f, head.height), st, TextAnchor.MiddleRight, TreeSubText);
            }
            else
            {
                Label(new Rect(head.xMax - 118f, head.y, 110f, head.height),
                    TreeTr("TM_SkillTree_ScrollBadge", "{0} spells", grp.Entries.Count),
                    TextAnchor.MiddleRight, TreeAccentScroll);
            }
            TooltipHandler.TipRegion(head, grp.Tooltip);

            float bodyY = head.yMax + 4f;
            const float colGap = 12f;
            float colW = (gBox.width - 12f - colGap * 3f) / 4f;

            // Compact 4-column shelf for Scrolls & Shared
            if (grp.Kind == TreeGroupKind.Scrolls)
            {
                float sy = bodyY;
                int rows = Mathf.CeilToInt(grp.Entries.Count / 4f);
                for (int r = 0; r < rows; r++)
                {
                    float rowMaxH = 44f;
                    for (int c = 0; c < 4; c++)
                    {
                        int idx = r * 4 + c;
                        if (idx >= grp.Entries.Count) break;
                        var node = grp.Entries[idx];
                        float nx = gBox.x + 6f + c * (colW + colGap);
                        float nh = DrawTreeNodeCardAndSubs(nx, sy, colW, node, selectedEntry, true, isMagic, points, aetherOn);
                        rowMaxH = Mathf.Max(rowMaxH, nh);
                    }
                    sy += rowMaxH + 4f;
                }
                var scrollFork = SelectedMasteryForkForGroup(grp, selectedEntry);
                if (scrollFork != null)
                    sy = DrawMasteryForkBlock(gBox.x + 6f, sy, gBox.width - 12f, scrollFork);
                return;
            }

            // Stage-column branching tree (Class / Chaos / Wanderer)
            var byStage = new List<TreeNodeEntry>[4];
            for (int s = 0; s < 4; s++) byStage[s] = new List<TreeNodeEntry>();
            foreach (var e in grp.Entries) byStage[StageToColumnIndex(e.Stage)].Add(e);

            float areaH = gBox.yMax - bodyY - 6f;
            var nodeRight = new Dictionary<int, List<Vector2>>();
            var nodeLeft = new Dictionary<int, List<Vector2>>();
            Vector2? mLeft = null;
            Vector2? mRight = null;

            for (int s = 0; s < 4; s++)
            {
                nodeRight[s] = new List<Vector2>();
                nodeLeft[s] = new List<Vector2>();
                float cx = gBox.x + 6f + s * (colW + colGap);
                Rect colRect = new Rect(cx, bodyY, colW, areaH);
                bool unlocked = s <= grp.StageIndex;
                Widgets.DrawBoxSolid(colRect, unlocked ? TreeColBg : TreeColLockedBg);
                GUI.color = unlocked ? new Color(1f, 1f, 1f, 0.08f) : new Color(0.55f, 0.62f, 0.72f, 0.16f);
                Widgets.DrawBox(colRect, 1);
                GUI.color = Color.white;

                string sLabel = StageDisplayName(s);
                string sName = $"{s + 1} · {sLabel}";
                Rect chRect = new Rect(colRect.x + 5f, colRect.y + 3f, colRect.width - 10f, 18f);
                Text.Font = GameFont.Tiny;
                DrawSingleLineLabel(chRect, sName, TextAnchor.MiddleLeft, unlocked ? grp.Accent : TreeLockedText);
                DrawSingleLineLabel(chRect, unlocked ? "✓" : "🔒", TextAnchor.MiddleRight, unlocked ? TreeBorderDone : TreeLockedText);
                Widgets.DrawBoxSolid(new Rect(colRect.x + 5f, colRect.y + 22f, colRect.width - 10f, 1f), new Color(1f, 1f, 1f, 0.08f));
                TooltipHandler.TipRegion(chRect, TreeTr(
                    "TM_SkillTree_ColTip",
                    "Stage {0}: {1} ({2}).",
                    s + 1,
                    sLabel,
                    unlocked ? TreeTr("TM_SkillTree_Unlocked", "Unlocked") : TreeTr("TM_SkillTree_Locked", "Locked — advance your class stage")));

                float ny = colRect.y + 27f;
                foreach (var node in byStage[s])
                {
                    nodeLeft[s].Add(new Vector2(colRect.x + 5f, ny + 20f));
                    nodeRight[s].Add(new Vector2(colRect.xMax - 5f, ny + 20f));
                    ny += DrawTreeNodeCardAndSubs(colRect.x + 5f, ny, colRect.width - 10f, node, selectedEntry, unlocked, isMagic, points, aetherOn) + 6f;
                }

                var stageFork = s == 2 ? SelectedMasteryForkForGroup(grp, selectedEntry) : null;
                if (stageFork != null)
                {
                    if (!mLeft.HasValue) mLeft = new Vector2(colRect.x + 5f, ny + 34f);
                    ny = DrawMasteryForkBlock(colRect.x + 5f, ny, colRect.width - 10f, stageFork);
                    mRight = new Vector2(colRect.xMax - 5f, ny - 20f);
                }
            }

            // Bezier stage connectors
            for (int s = 0; s < 3; s++)
            {
                if (nodeRight[s].Count == 0) continue;
                Vector2 src = nodeRight[s].Last();
                if (nodeLeft[s + 1].Count > 0)
                {
                    foreach (var dst in nodeLeft[s + 1].Take(2))
                        DrawBezierConnector(src, dst, s + 1 <= grp.StageIndex ? new Color(grp.Accent.r, grp.Accent.g, grp.Accent.b, 0.45f) : new Color(0.45f, 0.52f, 0.62f, 0.32f), s + 1 <= grp.StageIndex ? 1.8f : 1.2f);
                }
                else if (s == 1 && mLeft.HasValue)
                {
                    DrawBezierConnector(src, mLeft.Value, new Color(0.27f, 0.85f, 1f, 0.62f), 2.0f);
                }
            }
            if (mRight.HasValue && nodeLeft[3].Count > 0)
                DrawBezierConnector(mRight.Value, nodeLeft[3].First(), grp.StageIndex >= 3 ? grp.Accent : new Color(0.45f, 0.52f, 0.62f, 0.32f), 1.6f);
        }

        private float DrawTreeNodeCardAndSubs(float x, float y, float w, TreeNodeEntry node, TreeNodeEntry selectedEntry, bool stageUnlocked, bool isMagic, int points, bool aetherOn)
        {
            float startY = y;
            bool isSel = ReferenceEquals(node, selectedEntry);
            Rect nRect = new Rect(x, y, w, 40f);
            AetherAffinityTag nTag = AetherClassSynergy.ResolveTagForAbility(node.Ability, pawn);
            Color nTagColor = AetherClassSynergy.GetTagColor(nTag);

            Widgets.DrawBoxSolid(nRect, isSel ? TreeNodeSelectedBg : TreeNodeBg);
            Color border = isSel ? nTagColor : (node.Learned ? (node.FromScroll ? TreeAccentScroll : TreeBorderGold) : new Color(1f, 1f, 1f, 0.14f));
            GUI.color = border;
            Widgets.DrawBox(nRect, isSel ? 2 : 1);
            GUI.color = Color.white;
            if (Mouse.IsOver(nRect)) Widgets.DrawHighlight(nRect);

            Rect icRect = new Rect(nRect.x + 5f, nRect.y + 6f, 28f, 28f);
            if (node.Icon != null)
            {
                GUI.color = node.Learned || stageUnlocked ? Color.white : new Color(1f, 1f, 1f, 0.35f);
                Widgets.DrawTextureFitted(icRect, node.Icon, 1f);
                GUI.color = Color.white;
            }
            else
            {
                Widgets.DrawBoxSolid(icRect, new Color(0.2f, 0.24f, 0.32f, 0.8f));
            }

            float metaX = icRect.xMax + 5f;
            float badgeW = 22f;
            Text.Font = GameFont.Tiny;
            Label(new Rect(metaX, nRect.y + 3f, nRect.xMax - metaX - badgeW - 2f, 18f),
                node.Ability.LabelCap.ToString(), TextAnchor.MiddleLeft,
                node.Learned ? Color.white : (stageUnlocked ? new Color(0.84f, 0.87f, 0.92f) : TreeLockedText));

            if (aetherOn)
            {
                Rect dot = new Rect(metaX, nRect.y + 26f, 6f, 6f);
                Widgets.DrawBoxSolid(dot, nTagColor);
                Label(new Rect(dot.xMax + 3f, nRect.y + 20f, nRect.xMax - dot.xMax - badgeW - 2f, 16f),
                    AetherClassSynergy.GetTagLabel(nTag), TextAnchor.MiddleLeft, TreeSubText);
            }

            bool hasActiveMastery = SpellMastery.ActiveChoiceForDef(pawn, node.Ability) != null;
            string badge = hasActiveMastery ? "✦" : (node.Learned ? (node.MaxLevel > 0 ? $"{node.Level}" : "✓") : (!stageUnlocked ? "🔒" : "+"));
            Rect bRect = new Rect(nRect.xMax - badgeW - 3f, nRect.y + 10f, badgeW, 18f);
            Widgets.DrawBoxSolid(bRect, hasActiveMastery ? new Color(0.10f, 0.34f, 0.42f, 0.9f) : new Color(1f, 1f, 1f, 0.08f));
            Label(bRect, badge, TextAnchor.MiddleCenter, hasActiveMastery ? TreeBorderAether : (node.Learned ? TMIsekaiUI.LabelGold : TreeSubText));

            if (Widgets.ButtonInvisible(nRect))
            {
                if (isMagic) selectedTreeMagicAbility = node.Ability;
                else selectedTreeMightAbility = node.Ability;
                TriggerSpellPreview(node.Ability);
            }
            TooltipHandler.TipRegion(nRect, BuildTreeNodeTooltip(node, stageUnlocked));
            y += 42f;

            int subCount = node.IsMagic ? (node.MagicSkills?.Count ?? 0) : (node.MightSkills?.Count ?? 0);
            if (subCount > 0)
            {
                float treeX = x + 9f;
                float subStartY = y;
                for (int k = 0; k < subCount; k++)
                {
                    Rect subRect = new Rect(treeX + 8f, y, w - 17f, 18f);
                    Widgets.DrawBoxSolid(new Rect(treeX, subRect.center.y - 0.5f, 8f, 1.5f), new Color(0.91f, 0.80f, 0.50f, 0.35f));
                    if (node.IsMagic) DrawTreeMagicSubNode(subRect, node, node.MagicSkills[k], points);
                    else DrawTreeMightSubNode(subRect, node, node.MightSkills[k], points);
                    y += 20f;
                }
                Widgets.DrawBoxSolid(new Rect(treeX, subStartY - 2f, 1.5f, y - subStartY - 7f), new Color(0.91f, 0.80f, 0.50f, 0.35f));
                y += 6f;
            }
            else
            {
                // Inline FiniteSkillTrees upgrades (e.g. Teach Magic / Наставник Магии and all 83 finite abilities)
                var defs = node.IsMagic ? node.MagicPower?.TMabilityDefs : node.MightPower?.TMabilityDefs;
                string finiteId = PrimaryAbilityDefName(defs, node.Ability);
                int finiteLines = GetInlineFiniteSkillLineCount(finiteId, 0);
                if (finiteLines > 0)
                {
                    float treeX = x + 9f;
                    float subStartY = y;
                    bool learnedNow = node.IsMagic
                        ? (node.Learned || IsStagedMagicLearned(node.MagicPower))
                        : (node.Learned || IsStagedMightLearned(node.MightPower));
                    bool ownsOrStaged = FiniteSkillTrees.Owns(pawn, finiteId)
                        || (node.IsMagic ? IsStagedMagicLearned(node.MagicPower) : IsStagedMightLearned(node.MightPower));

                    for (int fl = 0; fl < finiteLines; fl++)
                    {
                        Rect subRect = new Rect(treeX + 8f, y, w - 17f, 22f);
                        Widgets.DrawBoxSolid(new Rect(treeX, subRect.center.y - 0.5f, 8f, 1.5f), new Color(0.55f, 0.76f, 0.98f, 0.45f));

                        int baseRank = FiniteSkillTrees.Rank(pawn, finiteId, fl);
                        int stagedExtra = StagedFiniteSkillExtra(finiteId, !node.IsMagic, fl);
                        int dispRank = baseRank + stagedExtra;
                        bool canUp = learnedNow && ownsOrStaged && dispRank < 3 && points >= 1;

                        Widgets.DrawBoxSolid(subRect, dispRank >= 3 ? new Color(0.11f, 0.27f, 0.17f, 0.85f) : new Color(0.10f, 0.15f, 0.22f, 0.82f));
                        GUI.color = dispRank >= 3 ? TreeBorderDone : (canUp ? TreeAccentScroll : new Color(1f, 1f, 1f, 0.12f));
                        Widgets.DrawBox(subRect, 1);
                        GUI.color = Color.white;
                        if (canUp && Mouse.IsOver(subRect)) Widgets.DrawHighlight(subRect);

                        string fKey = "TM_Finite_" + finiteId + (fl == 0 ? "_A" : "_B");
                        string fDesc = LanguageDatabase.activeLanguage != null && fKey.CanTranslate() ? fKey.Translate().ToString() : fKey;
                        string shortTxt = fDesc.Length > 26 ? fDesc.Substring(0, 24).TrimEnd() + "…" : fDesc;
                        Text.Font = GameFont.Tiny;
                        float availW = subRect.width - 36f;
                        string shown = Text.CalcSize(fDesc).x <= availW ? fDesc : shortTxt;
                        DrawSingleLineLabel(new Rect(subRect.x + 4f, subRect.y, availW, subRect.height), shown, TextAnchor.MiddleLeft, canUp ? Color.white : TreeSubText);
                        DrawSkillPips(new Rect(subRect.xMax - 30f, subRect.y, 27f, subRect.height), dispRank, 3);

                        TooltipHandler.TipRegion(subRect, $"{fDesc}\n({dispRank}/3)\n\n" + (canUp
                            ? TreeTr("TM_SkillTree_SubUpgradeTip", "Click to upgrade (+1, costs 1 SP).")
                            : (dispRank >= 3 ? TreeTr("TM_SkillTree_SubMaxTip", "Maximum rank reached.") : TreeTr("TM_SkillTree_SubLockedTip", "Learn the ability and earn SP to upgrade."))));

                        if (canUp && Widgets.ButtonInvisible(subRect))
                        {
                            if (planModeActive) StageFiniteSkill(finiteId, !node.IsMagic, fl);
                            else ProgressionCommands.BuySkill(pawn, finiteId, fl, baseRank);
                        }
                        y += 24f;
                    }
                    Widgets.DrawBoxSolid(new Rect(treeX, subStartY - 2f, 1.5f, y - subStartY - 9f), new Color(0.55f, 0.76f, 0.98f, 0.45f));
                    y += 6f;
                }
            }
            return y - startY;
        }

        private float DrawMasteryForkBlock(float x, float y, float w, IGrouping<string, SpellMastery.Choice> mg)
        {
            var first = mg.First();
            string spName = first.Ability != null ? first.Ability.LabelCap.ToString() : first.Spell;
            bool eligible = SpellMastery.Eligible(pawn, first, out _);
            string activeId = eligible ? SpellMastery.GetSelectedMastery(pawn, first.Spell) : null;
            Text.Font = GameFont.Tiny;
            string hdr = eligible
                ? ("✦ " + TreeTr("TM_SkillTree_ForkHeader", "{0} (1/3)", spName))
                : ("🔒 " + TreeTr("TM_SkillTree_ForkLockedHeader", "Learn {0} (1/3)", spName));
            float hdrH = Mathf.Max(18f, Text.CalcHeight(hdr, Mathf.Max(40f, w - 4f)) + 2f);
            Label(new Rect(x + 2f, y, w - 4f, hdrH), hdr, TextAnchor.MiddleLeft, eligible ? TreeBorderAether : TreeLockedText);
            TooltipHandler.TipRegion(new Rect(x + 2f, y, w - 4f, hdrH), eligible
                ? TreeTr("TM_SkillTree_ForkTip", "Specialization fork (1 of 3) for {0}. First choice is free; changing uses a Magic Circle ritual.", spName)
                : TreeTr("TM_SkillTree_ForkLockedTip", "Preview of the 1-of-3 specialization for {0}. Learn {0} (and reach Master / Ascended stage) to unlock.", spName));
            y += hdrH + 2f;

            float forkTop = y;
            float forkX = x + 4f;
            foreach (var choice in mg)
            {
                bool isCur = eligible && activeId == choice.Id;
                Rect mRect = new Rect(forkX + 7f, y, w - 11f, 31f);
                Widgets.DrawBoxSolid(new Rect(forkX, mRect.center.y - 0.5f, 7f, 1.5f), eligible ? new Color(0.27f, 0.85f, 1f, 0.45f) : new Color(0.45f, 0.52f, 0.62f, 0.28f));
                Widgets.DrawBoxSolid(mRect, isCur ? new Color(0.11f, 0.31f, 0.38f, 0.96f) : new Color(0.08f, 0.11f, 0.16f, eligible ? 0.90f : 0.60f));
                Color barCol = isCur ? TreeBorderAether : (eligible ? (choice.IsAetherBranch ? new Color(0.27f, 0.72f, 0.95f, 0.65f) : TreeBorderDim) : new Color(0.45f, 0.52f, 0.62f, 0.30f));
                Widgets.DrawBoxSolid(new Rect(mRect.x, mRect.y, 3f, mRect.height), barCol);
                if (eligible && Mouse.IsOver(mRect)) Widgets.DrawHighlight(mRect);

                string shortName = AetherClassSynergy.ShortMasteryLabel(choice.Id);
                string mark = isCur ? "✓ " : (choice.IsAetherBranch ? "✦ " : "• ");
                DrawSingleLineLabel(new Rect(mRect.x + 6f, mRect.y + 1f, mRect.width - 10f, 15f),
                    mark + shortName, TextAnchor.MiddleLeft, isCur ? Color.white : (eligible ? new Color(0.88f, 0.92f, 0.96f) : TreeLockedText));
                string kind = choice.IsAetherBranch
                    ? TreeTr("TM_SkillTree_BranchAether", "Aether")
                    : (choice.DamageFactor > 1f ? TreeTr("TM_SkillTree_BranchClassic", "Classic") : TreeTr("TM_SkillTree_BranchTactical", "Tactical"));
                DrawSingleLineLabel(new Rect(mRect.x + 6f, mRect.y + 15f, mRect.width - 10f, 14f),
                    kind, TextAnchor.MiddleLeft, eligible && choice.IsAetherBranch ? TreeBorderAether : TreeSubText);

                string fullDesc = ("TM_Mastery_" + choice.Id).Translate().ToString();
                string tip = fullDesc + "\n\n" + (!eligible
                    ? TreeTr("TM_SkillTree_ForkLockedTip", "Preview of the 1-of-3 specialization for {0}. Learn {0} (and reach Master / Ascended stage) to unlock.", spName)
                    : (isCur
                        ? TreeTr("TM_SkillTree_MasteryActiveTip", "Currently active specialization.")
                        : (string.IsNullOrEmpty(activeId)
                            ? TreeTr("TM_SkillTree_MasteryFreeTip", "Click to activate this specialization (first choice is free).")
                            : TreeTr("TM_SkillTree_MasterySwapTip", "Click to change specialization via Magic Circle ritual ({0} Raw Magicyte).", choice.Magicyte))));
                TooltipHandler.TipRegion(mRect, tip);

                if (eligible && !isCur && Widgets.ButtonInvisible(mRect))
                    SelectOrRitualMastery(pawn, choice);
                y += 34f;
            }
            Widgets.DrawBoxSolid(new Rect(forkX, forkTop, 1.5f, y - forkTop - 16f), eligible ? new Color(0.27f, 0.85f, 1f, 0.45f) : new Color(0.45f, 0.52f, 0.62f, 0.28f));
            return y + 6f;
        }

        private void DrawTreeMagicSubNode(Rect rect, TreeNodeEntry node, MagicPowerSkill sk, int points)
        {
            int disp = MagicSkillDisplayLevel(node.Ability, sk, node.DirectMagicAccess) + StagedMagicSkillExtra(node.Ability, sk, node.MagicPower);
            int max = MagicSkillDisplayMax(sk, node.DirectMagicAccess);
            bool learnedNow = node.Learned || IsStagedMagicLearned(node.MagicPower);
            bool canUp = CanUpgradeMagicSkill(node.Ability, sk, node.DirectMagicAccess, learnedNow, StagedMagicSkillExtra(node.Ability, sk, node.MagicPower), points);

            Widgets.DrawBoxSolid(rect, disp >= max && max > 0 ? new Color(0.11f, 0.27f, 0.17f, 0.85f) : new Color(1f, 1f, 1f, 0.045f));
            GUI.color = disp >= max && max > 0 ? TreeBorderDone : (canUp ? TreeBorderGold * 0.7f : new Color(1f, 1f, 1f, 0.10f));
            Widgets.DrawBox(rect, 1);
            GUI.color = Color.white;
            if (canUp && Mouse.IsOver(rect)) Widgets.DrawHighlight(rect);

            Text.Font = GameFont.Tiny;
            float maxLblW = Mathf.Max(20f, rect.width - 38f);
            string shownLbl = SmartSubSkillLabel(sk.label, maxLblW);
            string fullLbl = SmartSubSkillLabel(sk.label, 9999f);
            DrawSingleLineLabel(new Rect(rect.x + 4f, rect.y, maxLblW, rect.height), shownLbl, TextAnchor.MiddleLeft, canUp ? Color.white : TreeSubText);
            DrawSkillPips(new Rect(rect.xMax - 32f, rect.y, 29f, rect.height), disp, Mathf.Max(1, max));

            string desc = sk.desc.CanTranslate() ? sk.desc.Translate().ToString() : sk.desc;
            TooltipHandler.TipRegion(rect, $"{fullLbl} ({disp}/{max})\n{desc}\n\n" + (canUp
                ? TreeTr("TM_SkillTree_SubUpgradeTip", "Click to upgrade (+1, costs 1 SP).")
                : (disp >= max ? TreeTr("TM_SkillTree_SubMaxTip", "Maximum rank reached.") : TreeTr("TM_SkillTree_SubLockedTip", "Learn the ability and earn SP to upgrade."))));

            if (canUp && Widgets.ButtonInvisible(rect))
            {
                if (planModeActive) StageMagicSkill(node.Ability, node.MagicPower, sk);
                else TM_SyncedCommands.UpgradeMagicSkill(pawn, node.Ability?.defName, sk.label, sk.level);
            }
        }

        private void DrawTreeMightSubNode(Rect rect, TreeNodeEntry node, MightPowerSkill sk, int points)
        {
            int stagedExtra = StagedMightSkillExtra(node.Ability, sk, node.MightPower);
            int disp = MightSkillDisplayLevel(node.Ability, sk) + stagedExtra;
            int max = sk.levelMax;
            bool learnedNow = node.Learned || IsStagedMightLearned(node.MightPower);
            bool canUp = CanUpgradeMightSkill(node.Ability, sk, learnedNow, stagedExtra, points);

            Widgets.DrawBoxSolid(rect, disp >= max && max > 0 ? new Color(0.11f, 0.27f, 0.17f, 0.85f) : new Color(1f, 1f, 1f, 0.045f));
            GUI.color = disp >= max && max > 0 ? TreeBorderDone : (canUp ? TreeBorderGold * 0.7f : new Color(1f, 1f, 1f, 0.10f));
            Widgets.DrawBox(rect, 1);
            GUI.color = Color.white;
            if (canUp && Mouse.IsOver(rect)) Widgets.DrawHighlight(rect);

            Text.Font = GameFont.Tiny;
            float maxLblW = Mathf.Max(20f, rect.width - 38f);
            string shownLbl = SmartSubSkillLabel(sk.label, maxLblW);
            string fullLbl = SmartSubSkillLabel(sk.label, 9999f);
            DrawSingleLineLabel(new Rect(rect.x + 4f, rect.y, maxLblW, rect.height), shownLbl, TextAnchor.MiddleLeft, canUp ? Color.white : TreeSubText);
            DrawSkillPips(new Rect(rect.xMax - 32f, rect.y, 29f, rect.height), disp, Mathf.Max(1, max));

            string desc = sk.desc.CanTranslate() ? sk.desc.Translate().ToString() : sk.desc;
            TooltipHandler.TipRegion(rect, $"{fullLbl} ({disp}/{max})\n{desc}\n\n" + (canUp
                ? TreeTr("TM_SkillTree_SubUpgradeTip", "Click to upgrade (+1, costs 1 SP).")
                : (disp >= max ? TreeTr("TM_SkillTree_SubMaxTip", "Maximum rank reached.") : TreeTr("TM_SkillTree_SubLockedTip", "Learn the ability and earn SP to upgrade."))));

            if (canUp && Widgets.ButtonInvisible(rect))
            {
                if (planModeActive) StageMightSkill(node.Ability, node.MightPower, sk);
                else TM_SyncedCommands.UpgradeMightSkill(pawn, node.Ability?.defName, sk.label, sk.level);
            }
        }

        private static string SmartSubSkillLabel(string labelKey, float maxWidth)
        {
            if (string.IsNullOrEmpty(labelKey)) return "?";
            string full, shortName;
            if (labelKey.EndsWith("_pwr", StringComparison.OrdinalIgnoreCase))
            {
                full = TreeTr("TM_SkillTree_FullPwr", "Power");
                shortName = TreeTr("TM_SkillTree_ShortPwr", "Pwr.");
            }
            else if (labelKey.EndsWith("_eff", StringComparison.OrdinalIgnoreCase))
            {
                full = TreeTr("TM_SkillTree_FullEff", "Efficiency");
                shortName = TreeTr("TM_SkillTree_ShortEff", "Eff.");
            }
            else if (labelKey.EndsWith("_ver", StringComparison.OrdinalIgnoreCase))
            {
                full = TreeTr("TM_SkillTree_FullVer", "Versatility");
                shortName = TreeTr("TM_SkillTree_ShortVer", "Vers.");
            }
            else if (labelKey.EndsWith("_str", StringComparison.OrdinalIgnoreCase))
            {
                full = TreeTr("TM_SkillTree_FullStr", "Strength");
                shortName = TreeTr("TM_SkillTree_ShortStr", "Str.");
            }
            else
            {
                int us = labelKey.LastIndexOf('_');
                full = shortName = us >= 0 && us + 1 < labelKey.Length ? labelKey.Substring(us + 1) : labelKey;
            }
            return Text.CalcSize(full).x <= maxWidth ? full : shortName;
        }

        private static void DrawSkillPips(Rect rect, int current, int max)
        {
            int shown = Mathf.Min(max, 4);
            float pipW = 5f;
            float gap = 2f;
            float totalW = shown * pipW + (shown - 1) * gap;
            float x = rect.xMax - totalW;
            float y = rect.center.y - 2.5f;
            bool isMax = current >= max && max > 0;
            for (int i = 0; i < shown; i++)
            {
                Color c = i < current ? (isMax ? TreeBorderDone : TMIsekaiUI.LabelGold) : new Color(1f, 1f, 1f, 0.16f);
                Widgets.DrawBoxSolid(new Rect(x + i * (pipW + gap), y, pipW, 5f), c);
            }
        }

        private static void DrawBezierConnector(Vector2 start, Vector2 end, Color color, float width)
        {
            const int segs = 10;
            float mx = (start.x + end.x) * 0.5f;
            Vector2 c1 = new Vector2(mx, start.y);
            Vector2 c2 = new Vector2(mx, end.y);
            Vector2 prev = start;
            for (int i = 1; i <= segs; i++)
            {
                float t = (float)i / segs;
                float u = 1f - t;
                Vector2 pt = u * u * u * start + 3f * u * u * t * c1 + 3f * u * t * t * c2 + t * t * t * end;
                Widgets.DrawLine(prev, pt, color, width);
                prev = pt;
            }
        }

        private string BuildTreeNodeTooltip(TreeNodeEntry node, bool stageUnlocked)
        {
            string tip = node.Ability.LabelCap.ToString();
            if (!string.IsNullOrEmpty(node.OriginLabel))
                tip += $" ({node.OriginLabel})";
            if (node.FromScroll && node.Ability.learnItem != null)
                tip += "\n" + TreeTr("TM_SkillTree_ScrollOrigin", "Scroll: {0}", node.Ability.learnItem.LabelCap.ToString());
            string aetherLine = AetherFlowToggleUtility.IsEnabled
                ? AetherClassSynergy.BuildTooltipLine(pawn, node.Ability, !node.IsMagic)
                : string.Empty;
            if (!string.IsNullOrEmpty(aetherLine)) tip += "\n" + aetherLine;
            string desc = node.Ability.GetDescription();
            if (!string.IsNullOrEmpty(desc)) tip += "\n\n" + desc;
            if (!node.Learned)
                tip += "\n\n" + (stageUnlocked
                    ? TreeTr("TM_SkillTree_NodeUnlearnedTip", "Click to select and learn in the footer bar.")
                    : TreeTr("TM_SkillTree_NodeLockedTip", "Advance your class stage to unlock this ability."));
            return tip;
        }
    }
}
