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
        private long cachedMagicTreeKey = long.MinValue;
        private long cachedMightTreeKey = long.MinValue;
        private List<TreeGroup> cachedMagicTreeGroups;
        private List<TreeGroup> cachedMightTreeGroups;
        private int cachedAmbientAetherTick = -99999;
        private int cachedAmbientAetherPawnId = -1;
        private int cachedAmbientAetherPct;
        private int cachedAmbientAetherSlot = AetherAffinityCounters.SlotPure;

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
            public List<SpellMastery.Choice[]> MasteryGroups = new List<SpellMastery.Choice[]>();
            public float MeasuredHeight;
            public float AreaHeight;
            public List<TreeNodeEntry>[] ByStage;
            public float[][] StageNodeYOffsets;
            public float[] ScrollRowHeights;
            public float[] ScrollRowYOffsets;
        }

        private sealed class TreeNodeEntry
        {
            public bool IsMagic;
            public MagicPower MagicPower;
            public MightPower MightPower;
            public TMAbilityDef Ability;
            public string Label;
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
            public AetherAffinityTag Tag;
            public Color TagColor;
            public string TagLabel;
            public bool HasActiveMastery;
            public string FiniteId;
            public int FiniteLines;
            public float MeasuredHeight;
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

        private long ComputeTreeCacheKey(bool isMagic)
        {
            long key = (pawn?.thingIDNumber ?? 0);
            unchecked
            {
                key = key * 31 + (isMagic ? 1 : 2);
                key = key * 31 + filterEpoch;
                key = key * 31 + progressionRevision;
                key = key * 31 + SpellMastery.MasteryRevision;
                key = key * 31 + (AetherFlowToggleUtility.IsEnabled ? 1 : 0);
                key = key * 31 + (DebugSettings.godMode ? 1 : 0);
                key = key * 31 + (filterLearnedOnly ? 1 : 0);
                key = key * 31 + (planModeActive ? 1 : 0);
                key = key * 31 + TotalStagedActionsCount * 97 + TotalSavedPlanStepsCount;
                key = key * 31 + StringComparer.Ordinal.GetHashCode(spellSearchQuery ?? string.Empty);
                key = key * 31 + StringComparer.Ordinal.GetHashCode(LanguageDatabase.activeLanguage?.folderName ?? string.Empty);
                if (isMagic && magic?.MagicData != null)
                {
                    var mp = magic.MagicData.AllMagicPowers;
                    for (int i = 0; i < mp.Count; i++)
                        if (mp[i] != null) key = key * 31 + mp[i].level + (mp[i].learned ? 7 : 0);
                    var ms = magic.MagicData.AllMagicPowerSkills;
                    for (int i = 0; i < ms.Count; i++)
                        if (ms[i] != null) key = key * 31 + ms[i].level;
                }
                else if (!isMagic && might?.MightData != null)
                {
                    var wp = might.MightData.AllMightPowers;
                    for (int i = 0; i < wp.Count; i++)
                        if (wp[i] != null) key = key * 31 + wp[i].level + (wp[i].learned ? 7 : 0);
                    var ws = might.MightData.AllMightPowerSkills;
                    for (int i = 0; i < ws.Count; i++)
                        if (ws[i] != null) key = key * 31 + ws[i].level;
                }
            }
            return key;
        }

        private List<TreeGroup> GetCachedTreeGroups(bool isMagic)
        {
            long key = ComputeTreeCacheKey(isMagic);
            if (isMagic)
            {
                if (cachedMagicTreeGroups != null && cachedMagicTreeKey == key)
                    return cachedMagicTreeGroups;
                var built = BuildTreeGroups(true);
                for (int i = 0; i < built.Count; i++) FinalizeGroupLayout(built[i]);
                cachedMagicTreeGroups = built;
                cachedMagicTreeKey = key;
                return built;
            }
            else
            {
                if (cachedMightTreeGroups != null && cachedMightTreeKey == key)
                    return cachedMightTreeGroups;
                var built = BuildTreeGroups(false);
                for (int i = 0; i < built.Count; i++) FinalizeGroupLayout(built[i]);
                cachedMightTreeGroups = built;
                cachedMightTreeKey = key;
                return built;
            }
        }

        private void PopulateNodeVisualMeta(TreeNodeEntry entry)
        {
            var ab = entry.Ability;
            entry.Label = ab != null ? ab.LabelCap.ToString() : string.Empty;
            entry.Tag = AetherClassSynergy.ResolveTagForAbility(ab, pawn);
            entry.TagColor = AetherClassSynergy.GetTagColor(entry.Tag);
            entry.TagLabel = AetherClassSynergy.GetTagLabel(entry.Tag);
            entry.HasActiveMastery = SpellMastery.ActiveChoiceForDef(pawn, ab) != null;
            int subCount = entry.IsMagic ? (entry.MagicSkills?.Count ?? 0) : (entry.MightSkills?.Count ?? 0);
            if (subCount > 0)
            {
                entry.FiniteId = null;
                entry.FiniteLines = 0;
                entry.MeasuredHeight = 42f + subCount * 20f + 6f;
            }
            else
            {
                var defs = entry.IsMagic ? entry.MagicPower?.TMabilityDefs : entry.MightPower?.TMabilityDefs;
                entry.FiniteId = PrimaryAbilityDefName(defs, ab);
                entry.FiniteLines = GetInlineFiniteSkillLineCount(entry.FiniteId, 0);
                entry.MeasuredHeight = 42f + (entry.FiniteLines > 0 ? (entry.FiniteLines * 24f + 6f) : 0f);
            }
        }

        private List<TreeGroup> BuildTreeGroups(bool isMagic)
        {
            var groups = new List<TreeGroup>();
            bool hasState = ClassIdentity.TryGetState(pawn, out var state);
            DisciplineDomain dom = isMagic ? DisciplineDomain.Magic : DisciplineDomain.Might;
            int legacyStage = ResolveLegacyStageIndex(isMagic);

            // Fast O(pawn learned powers) eligible mastery lookup across RWoM + Odyssey + ALL Kure classes!
            var allMastery = SpellMastery.GetEligibleChoiceGroups(pawn, dom);
            var claimedMastery = new HashSet<string>(StringComparer.Ordinal);
            var eligibleSpellKeys = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < allMastery.Count; i++)
                if (allMastery[i].Length > 0 && !string.IsNullOrEmpty(allMastery[i][0].Spell))
                    eligibleSpellKeys.Add(allMastery[i][0].Spell);

            // O(pawn classes) preview mastery lookup (no full 996/3000 scan!)
            var previewMasteryGroups = new List<SpellMastery.Choice[]>();
            if (hasState)
            {
                for (int dIdx = 0; dIdx < state.Disciplines.Count; dIdx++)
                {
                    var d = state.Disciplines[dIdx];
                    if (d == null || (d.Domain & dom) == 0 || string.IsNullOrEmpty(d.ClassId)) continue;
                    var classGroups = SpellMastery.ChoiceGroupsForClass(d.ClassId, dom);
                    for (int gIdx = 0; gIdx < classGroups.Length; gIdx++)
                    {
                        var cg = classGroups[gIdx];
                        if (cg.Length == 0 || cg[0].Domain != dom) continue;
                        if (string.IsNullOrEmpty(cg[0].Spell) || eligibleSpellKeys.Contains(cg[0].Spell)) continue;
                        previewMasteryGroups.Add(cg);
                    }
                }
            }

            List<SpellMastery.Choice[]> TakeMasteryFor(string classId, HashSet<string> groupAbilityDefs = null)
            {
                var result = new List<SpellMastery.Choice[]>();
                for (int i = 0; i < allMastery.Count; i++)
                {
                    var g = allMastery[i];
                    var first = g[0];
                    if (claimedMastery.Contains(first.Spell)) continue;
                    bool match = (!string.IsNullOrEmpty(classId) && first.ClassId == classId)
                        || (groupAbilityDefs != null && first.AbilityDefName != null && groupAbilityDefs.Contains(first.AbilityDefName));
                    if (match)
                    {
                        result.Add(g);
                        claimedMastery.Add(first.Spell);
                    }
                }
                if (result.Count == 0 && !string.IsNullOrEmpty(classId))
                {
                    for (int i = 0; i < previewMasteryGroups.Count; i++)
                    {
                        var pg = previewMasteryGroups[i];
                        var first = pg[0];
                        if (claimedMastery.Contains(first.Spell)) continue;
                        if (first.ClassId == classId)
                        {
                            result.Add(pg);
                            claimedMastery.Add(first.Spell);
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
                    var entry = new TreeNodeEntry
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
                    PopulateNodeVisualMeta(entry);
                    return entry;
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
                        var poolSet = new HashSet<MagicPower>(pool);
                        var owned = renderList.Where(p => !claimedPowers.Contains(p) && poolSet.Contains(p)).ToList();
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
                if (leftover.Count > 0 || allMastery.Any(g => !claimedMastery.Contains(g[0].Spell)))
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
                    var standaloneSet = new HashSet<MagicPower>(magic.MagicData.MagicPowersStandalone);
                    var customStandaloneSet = new HashSet<MagicPower>(magic.MagicData.MagicPowersCustomStandalone);
                    var abDefs = new HashSet<string>(StringComparer.Ordinal);
                    for (int i = 0; i < leftover.Count; i++)
                    {
                        var p = leftover[i];
                        var ab = (TMAbilityDef)p.abilityDef;
                        bool isScroll = p.requiresScroll || ab.learnItem != null
                            || (!standaloneSet.Contains(p) && !customStandaloneSet.Contains(p));
                        abDefs.Add(ab.defName);
                        grp.Entries.Add(MakeMagicEntry(p, null, sTitle, isScroll, i, leftover.Count));
                    }
                    grp.MasteryGroups = TakeMasteryFor(null, abDefs);
                    // Attach any remaining unclaimed Magic mastery forks (e.g. TM_Heal)
                    foreach (var g in allMastery.Where(x => !claimedMastery.Contains(x[0].Spell)))
                    {
                        grp.MasteryGroups.Add(g);
                        claimedMastery.Add(g[0].Spell);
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
                string scrollsLabelCached = TreeTr("TM_SkillTree_GroupScrolls", "Scrolls & Shared");

                TreeNodeEntry MakeMightEntry(MightPower p, string classId, string origin, int idx, int total)
                {
                    var ab = (TMAbilityDef)p.abilityDef;
                    var entry = new TreeNodeEntry
                    {
                        IsMagic = false,
                        MightPower = p,
                        Ability = ab,
                        Stage = ResolveTreeStageForClass(classId, p.TMabilityDefs, p.learnCost, false, idx, total),
                        OriginLabel = origin,
                        FromScroll = ab.learnItem != null && !string.IsNullOrEmpty(origin) && origin == scrollsLabelCached,
                        MightSkills = GetMightSkills(ab)
                    };
                    PopulateNodeVisualMeta(entry);
                    return entry;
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
                        var poolSet = new HashSet<MightPower>(pool);
                        var owned = renderList.Where(p => !claimedPowers.Contains(p) && poolSet.Contains(p)).ToList();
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
                if (leftover.Count > 0 || allMastery.Any(g => !claimedMastery.Contains(g[0].Spell)))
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
                    foreach (var g in allMastery.Where(x => !claimedMastery.Contains(x[0].Spell)))
                    {
                        grp.MasteryGroups.Add(g);
                        claimedMastery.Add(g[0].Spell);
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

        private const float TreeFooterHeight = 132f;

        private static void FinalizeGroupLayout(TreeGroup grp)
        {
            if (grp.Kind == TreeGroupKind.Scrolls)
            {
                int rows = Mathf.CeilToInt(grp.Entries.Count / 4f);
                var rowH = new float[rows];
                var rowY = new float[rows];
                float curY = 0f;
                for (int r = 0; r < rows; r++)
                {
                    float rh = 44f;
                    for (int c = 0; c < 4; c++)
                    {
                        int idx = r * 4 + c;
                        if (idx >= grp.Entries.Count) break;
                        rh = Mathf.Max(rh, grp.Entries[idx].MeasuredHeight);
                    }
                    rowY[r] = curY;
                    rowH[r] = rh;
                    curY += rh + 4f;
                }
                grp.ScrollRowHeights = rowH;
                grp.ScrollRowYOffsets = rowY;
                grp.MeasuredHeight = 26f + Mathf.Max(48f, curY) + 10f;
                return;
            }

            var byStage = new List<TreeNodeEntry>[4];
            var offsets = new float[4][];
            for (int s = 0; s < 4; s++) byStage[s] = new List<TreeNodeEntry>();
            for (int i = 0; i < grp.Entries.Count; i++)
                byStage[StageToColumnIndex(grp.Entries[i].Stage)].Add(grp.Entries[i]);

            float maxColH = 92f;
            for (int s = 0; s < 4; s++)
            {
                var list = byStage[s];
                var ys = new float[list.Count];
                float ch = 27f;
                for (int i = 0; i < list.Count; i++)
                {
                    ys[i] = ch;
                    ch += list[i].MeasuredHeight + 6f;
                }
                offsets[s] = ys;
                maxColH = Mathf.Max(maxColH, ch + 8f);
            }
            grp.ByStage = byStage;
            grp.StageNodeYOffsets = offsets;
            grp.AreaHeight = maxColH;
            grp.MeasuredHeight = 26f + maxColH + 8f;
        }

        private static float MeasureGroupHeight(TreeGroup grp) => grp.MeasuredHeight;

        private float MeasureSkillTreeSectionHeight(float width, bool isMagic)
        {
            var allGroups = GetCachedTreeGroups(isMagic);
            if (allGroups.Count == 0) return 44f + 56f;
            var visible = FilterVisibleGroups(isMagic, allGroups);
            float filterBarH = allGroups.Count > 1 ? 28f : 0f;
            float groupsH = 0f;
            for (int i = 0; i < visible.Count; i++) groupsH += visible[i].MeasuredHeight + 8f;
            return 44f + filterBarH + groupsH + TreeFooterHeight + 16f;
        }

        private float DrawSkillTreeSection(Rect center, float startY, bool isMagic)
        {
            float width = center.width;
            var allGroups = GetCachedTreeGroups(isMagic);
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
                int curTick = Find.TickManager?.TicksGame ?? 0;
                int pid = pawn?.thingIDNumber ?? -1;
                if (cachedAmbientAetherPawnId != pid || curTick - cachedAmbientAetherTick >= 30 || curTick < cachedAmbientAetherTick)
                {
                    cachedAmbientAetherPawnId = pid;
                    cachedAmbientAetherTick = curTick;
                    cachedAmbientAetherPct = 0;
                    cachedAmbientAetherSlot = AetherAffinityCounters.SlotPure;
                    if (pawn.Spawned && pawn.Map != null)
                    {
                        var flow = MapComponent_AetherFlow.For(pawn.Map);
                        if (flow != null)
                        {
                            cachedAmbientAetherPct = Mathf.RoundToInt(flow.SampleCell(pawn.Position).Density * 100f);
                            cachedAmbientAetherSlot = AetherClassSynergy.ResolveDominantAmbientSlot(pawn.Map, pawn.Position, out _);
                        }
                    }
                }
                int pct = cachedAmbientAetherPct;
                int slot = cachedAmbientAetherSlot;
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
                float gh = MeasureGroupHeight(grp);
                Rect gBox = new Rect(box.x + 8f, curY, box.width - 16f, gh);
                DrawSingleTreeGroup(gBox, grp, selectedEntry, isMagic, points, aetherOn);
                curY += gh + 8f;
            }

            // --- BOTTOM SELECTED-NODE INSPECTOR + 3-BRANCH SPECIALIZATION BAR ---
            if (selectedEntry != null)
            {
                Rect footer = new Rect(box.x + 10f, box.yMax - TreeFooterHeight - 8f, box.width - 20f, TreeFooterHeight);
                Widgets.DrawBoxSolid(footer, new Color(0.055f, 0.070f, 0.095f, 0.96f));
                AetherAffinityTag selTag = AetherClassSynergy.ResolveTagForAbility(selectedEntry.Ability, pawn);
                Color selCol = AetherClassSynergy.GetTagColor(selTag);
                GUI.color = new Color(selCol.r, selCol.g, selCol.b, 0.55f);
                Widgets.DrawBox(footer, 1);
                GUI.color = Color.white;

                // Top row of footer: icon + name/tag + description + preview/learn button
                Rect fIcon = new Rect(footer.x + 8f, footer.y + 10f, 44f, 44f);
                if (selectedEntry.Icon != null)
                    Widgets.DrawTextureFitted(fIcon, selectedEntry.Icon, 1f);

                float actW = 132f;
                float prevW = 28f;
                float fMetaX = fIcon.xMax + 10f;
                float fMetaW = Mathf.Max(80f, footer.xMax - fMetaX - actW - prevW - 22f);

                string originTag = !string.IsNullOrEmpty(selectedEntry.OriginLabel) ? $" · {selectedEntry.OriginLabel}" : "";
                Text.Font = GameFont.Small;
                DrawSingleLineLabel(new Rect(fMetaX, footer.y + 5f, fMetaW, 20f),
                    selectedEntry.Ability.LabelCap.ToString() + (aetherOn ? $"  [{AetherClassSynergy.GetTagLabel(selTag)}]" : "") + originTag,
                    TextAnchor.MiddleLeft, Color.white);

                Text.Font = GameFont.Tiny;
                string fDesc = selectedEntry.Ability.GetDescription() ?? string.Empty;
                string aetherLine = aetherOn ? AetherClassSynergy.BuildTooltipLine(pawn, selectedEntry.Ability, !isMagic) : string.Empty;
                string combined = string.IsNullOrEmpty(aetherLine) ? fDesc : (aetherLine + "\n" + fDesc);
                Rect fDescRect = new Rect(fMetaX, footer.y + 25f, fMetaW, 38f);
                Widgets.Label(fDescRect, combined);
                TooltipHandler.TipRegion(fDescRect, combined);

                Rect prevRect = new Rect(footer.xMax - actW - prevW - 14f, footer.y + 19f, prevW, 26f);
                if (Widgets.ButtonText(prevRect, "▶"))
                    TriggerSpellPreview(selectedEntry.Ability);
                TooltipHandler.TipRegion(prevRect, "TM_VfxPreview_Tooltip".CanTranslate() ? "TM_VfxPreview_Tooltip".Translate().ToString() : "Preview ability VFX");

                Rect actRect = new Rect(footer.xMax - actW - 8f, footer.y + 19f, actW, 26f);
                if (isMagic) DrawMagicPowerAction(actRect, selectedEntry.MagicPower, points);
                else DrawMightPowerAction(actRect, selectedEntry.MightPower, points);

                // Bottom row of footer: horizontal 1-of-3 Specialization fork for the SELECTED ability
                Widgets.DrawBoxSolid(new Rect(footer.x + 8f, footer.y + 66f, footer.width - 16f, 1f), new Color(1f, 1f, 1f, 0.10f));
                DisciplineDomain sDom = selectedEntry.IsMagic ? DisciplineDomain.Magic : DisciplineDomain.Might;
                var selChoices = SpellMastery.ChoicesForAbility(selectedEntry.Ability, sDom);
                DrawHorizontalMasteryRow(new Rect(footer.x + 8f, footer.y + 72f, footer.width - 16f, 52f), selectedEntry.Ability, selChoices);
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

            // Compact 4-column shelf for Scrolls & Shared (with viewport Y-culling!)
            if (grp.Kind == TreeGroupKind.Scrolls)
            {
                var rowHeights = grp.ScrollRowHeights;
                var rowOffsets = grp.ScrollRowYOffsets;
                int rows = rowHeights != null ? rowHeights.Length : Mathf.CeilToInt(grp.Entries.Count / 4f);
                for (int r = 0; r < rows; r++)
                {
                    float sy = bodyY + (rowOffsets != null ? rowOffsets[r] : r * 56f);
                    float rh = rowHeights != null ? rowHeights[r] : 56f;
                    if (sy + rh < activeCenterVisTop || sy > activeCenterVisBottom)
                        continue;
                    for (int c = 0; c < 4; c++)
                    {
                        int idx = r * 4 + c;
                        if (idx >= grp.Entries.Count) break;
                        var node = grp.Entries[idx];
                        float nx = gBox.x + 6f + c * (colW + colGap);
                        DrawTreeNodeCardAndSubs(nx, sy, colW, node, selectedEntry, true, isMagic, points, aetherOn);
                    }
                }
                return;
            }

            // Stage-column branching tree (Class / Chaos / Wanderer)
            var byStage = grp.ByStage;
            var stageOffsets = grp.StageNodeYOffsets;
            float areaH = gBox.yMax - bodyY - 6f;

            Vector2 lastRight0 = Vector2.zero, lastRight1 = Vector2.zero, lastRight2 = Vector2.zero;
            bool hasRight0 = false, hasRight1 = false, hasRight2 = false;
            Vector2 firstLeft1a = Vector2.zero, firstLeft1b = Vector2.zero; int leftCount1 = 0;
            Vector2 firstLeft2a = Vector2.zero, firstLeft2b = Vector2.zero; int leftCount2 = 0;
            Vector2 firstLeft3a = Vector2.zero, firstLeft3b = Vector2.zero; int leftCount3 = 0;

            for (int s = 0; s < 4; s++)
            {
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
                if (Mouse.IsOver(chRect))
                {
                    TooltipHandler.TipRegion(chRect, TreeTr(
                        "TM_SkillTree_ColTip",
                        "Stage {0}: {1} ({2}).",
                        s + 1,
                        sLabel,
                        unlocked ? TreeTr("TM_SkillTree_Unlocked", "Unlocked") : TreeTr("TM_SkillTree_Locked", "Locked — advance your class stage")));
                }

                var list = byStage[s];
                var ys = stageOffsets[s];
                for (int i = 0; i < list.Count; i++)
                {
                    var node = list[i];
                    float ny = colRect.y + ys[i];
                    if (s == 1 && leftCount1 < 2) { if (leftCount1 == 0) firstLeft1a = new Vector2(colRect.x + 5f, ny + 20f); else firstLeft1b = new Vector2(colRect.x + 5f, ny + 20f); leftCount1++; }
                    else if (s == 2 && leftCount2 < 2) { if (leftCount2 == 0) firstLeft2a = new Vector2(colRect.x + 5f, ny + 20f); else firstLeft2b = new Vector2(colRect.x + 5f, ny + 20f); leftCount2++; }
                    else if (s == 3 && leftCount3 < 2) { if (leftCount3 == 0) firstLeft3a = new Vector2(colRect.x + 5f, ny + 20f); else firstLeft3b = new Vector2(colRect.x + 5f, ny + 20f); leftCount3++; }
                    if (i == list.Count - 1)
                    {
                        if (s == 0) { lastRight0 = new Vector2(colRect.xMax - 5f, ny + 20f); hasRight0 = true; }
                        else if (s == 1) { lastRight1 = new Vector2(colRect.xMax - 5f, ny + 20f); hasRight1 = true; }
                        else if (s == 2) { lastRight2 = new Vector2(colRect.xMax - 5f, ny + 20f); hasRight2 = true; }
                    }
                    if (ny + node.MeasuredHeight < activeCenterVisTop || ny > activeCenterVisBottom)
                        continue;
                    DrawTreeNodeCardAndSubs(colRect.x + 5f, ny, colRect.width - 10f, node, selectedEntry, unlocked, isMagic, points, aetherOn);
                }
            }

            // Clean Bezier stage connectors (node -> next stage only)
            void DrawStageLinks(int stageIdx, bool hasSrc, Vector2 src, int dstCount, Vector2 dstA, Vector2 dstB)
            {
                if (!hasSrc || dstCount == 0) return;
                bool lit = stageIdx + 1 <= grp.StageIndex;
                Color col = lit ? new Color(grp.Accent.r, grp.Accent.g, grp.Accent.b, 0.45f) : new Color(0.45f, 0.52f, 0.62f, 0.32f);
                float lw = lit ? 1.8f : 1.2f;
                DrawBezierConnector(src, dstA, col, lw);
                if (dstCount > 1) DrawBezierConnector(src, dstB, col, lw);
            }
            DrawStageLinks(0, hasRight0, lastRight0, leftCount1, firstLeft1a, firstLeft1b);
            DrawStageLinks(1, hasRight1, lastRight1, leftCount2, firstLeft2a, firstLeft2b);
            DrawStageLinks(2, hasRight2, lastRight2, leftCount3, firstLeft3a, firstLeft3b);
        }

        private float DrawTreeNodeCardAndSubs(float x, float y, float w, TreeNodeEntry node, TreeNodeEntry selectedEntry, bool stageUnlocked, bool isMagic, int points, bool aetherOn)
        {
            float startY = y;
            bool isSel = ReferenceEquals(node, selectedEntry);
            Rect nRect = new Rect(x, y, w, 40f);
            Color nTagColor = node.TagColor;

            Widgets.DrawBoxSolid(nRect, isSel ? TreeNodeSelectedBg : TreeNodeBg);
            Color border = isSel ? nTagColor : (node.Learned ? (node.FromScroll ? TreeAccentScroll : TreeBorderGold) : new Color(1f, 1f, 1f, 0.14f));
            GUI.color = border;
            Widgets.DrawBox(nRect, isSel ? 2 : 1);
            GUI.color = Color.white;
            bool isNodeHovered = Mouse.IsOver(nRect);
            if (isNodeHovered) Widgets.DrawHighlight(nRect);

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
                node.Label, TextAnchor.MiddleLeft,
                node.Learned ? Color.white : (stageUnlocked ? new Color(0.84f, 0.87f, 0.92f) : TreeLockedText));

            if (aetherOn)
            {
                Rect dot = new Rect(metaX, nRect.y + 26f, 6f, 6f);
                Widgets.DrawBoxSolid(dot, nTagColor);
                Label(new Rect(dot.xMax + 3f, nRect.y + 20f, nRect.xMax - dot.xMax - badgeW - 2f, 16f),
                    node.TagLabel, TextAnchor.MiddleLeft, TreeSubText);
            }

            bool hasActiveMastery = node.HasActiveMastery;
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
            if (isNodeHovered)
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
            else if (node.FiniteLines > 0 && !string.IsNullOrEmpty(node.FiniteId))
            {
                string finiteId = node.FiniteId;
                int finiteLines = node.FiniteLines;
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
                    bool subHover = Mouse.IsOver(subRect);
                    if (canUp && subHover) Widgets.DrawHighlight(subRect);

                    string fKey = "TM_Finite_" + finiteId + (fl == 0 ? "_A" : "_B");
                    string fDesc = LanguageDatabase.activeLanguage != null && fKey.CanTranslate() ? fKey.Translate().ToString() : fKey;
                    string shortTxt = fDesc.Length > 26 ? fDesc.Substring(0, 24).TrimEnd() + "…" : fDesc;
                    Text.Font = GameFont.Tiny;
                    float availW = subRect.width - 36f;
                    string shown = Text.CalcSize(fDesc).x <= availW ? fDesc : shortTxt;
                    DrawSingleLineLabel(new Rect(subRect.x + 4f, subRect.y, availW, subRect.height), shown, TextAnchor.MiddleLeft, canUp ? Color.white : TreeSubText);
                    DrawSkillPips(new Rect(subRect.xMax - 30f, subRect.y, 27f, subRect.height), dispRank, 3);

                    if (subHover)
                    {
                        TooltipHandler.TipRegion(subRect, $"{fDesc}\n({dispRank}/3)\n\n" + (canUp
                            ? TreeTr("TM_SkillTree_SubUpgradeTip", "Click to upgrade (+1, costs 1 SP).")
                            : (dispRank >= 3 ? TreeTr("TM_SkillTree_SubMaxTip", "Maximum rank reached.") : TreeTr("TM_SkillTree_SubLockedTip", "Learn the ability and earn SP to upgrade."))));
                    }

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
            return y - startY;
        }

        private void DrawHorizontalMasteryRow(Rect area, TMAbilityDef ability, SpellMastery.Choice[] choices)
        {
            Text.Font = GameFont.Tiny;
            if (choices == null || choices.Length == 0 || ability == null)
            {
                DrawSingleLineLabel(area,
                    TreeTr("TM_SkillTree_NoForkYet", "No bespoke specialization fork for this ability yet — its Aether tag and resonance bonuses are active."),
                    TextAnchor.MiddleLeft, TreeLockedText);
                return;
            }

            string spName = ability.LabelCap.ToString();
            bool eligible = SpellMastery.Eligible(pawn, choices[0], out _);
            bool owns = eligible || SpellMastery.OwnsAbility(pawn, ability, choices[0].Domain);
            string activeId = eligible ? SpellMastery.GetSelectedMastery(pawn, choices[0].Spell) : null;

            string hdr = eligible
                ? ("✦ " + TreeTr("TM_SkillTree_ForkHeader", "{0} (1/3)", spName))
                : (owns
                    ? ("🔒 " + TreeTr("TM_SkillTree_ForkStageLockedHeader", "Master stage: {0} (1/3)", spName))
                    : ("🔒 " + TreeTr("TM_SkillTree_ForkLockedHeader", "Learn {0} (1/3)", spName)));
            DrawSingleLineLabel(new Rect(area.x, area.y, area.width, 16f), hdr, TextAnchor.MiddleLeft, eligible ? TreeBorderAether : TreeLockedText);

            float cardY = area.y + 18f;
            float cardH = Mathf.Max(30f, area.height - 18f);
            float gap = 6f;
            float cardW = (area.width - gap * (choices.Length - 1)) / choices.Length;

            for (int i = 0; i < choices.Length; i++)
            {
                var choice = choices[i];
                bool isCur = eligible && activeId == choice.Id;
                Rect mRect = new Rect(area.x + i * (cardW + gap), cardY, cardW, cardH);
                Widgets.DrawBoxSolid(mRect, isCur ? new Color(0.11f, 0.31f, 0.38f, 0.96f) : new Color(0.08f, 0.11f, 0.16f, eligible ? 0.92f : 0.60f));
                Color barCol = isCur ? TreeBorderAether : (eligible ? (choice.IsAetherBranch ? new Color(0.27f, 0.72f, 0.95f, 0.72f) : TreeBorderDim) : new Color(0.45f, 0.52f, 0.62f, 0.30f));
                Widgets.DrawBoxSolid(new Rect(mRect.x, mRect.y, 3f, mRect.height), barCol);
                if (isCur)
                {
                    GUI.color = TreeBorderAether;
                    Widgets.DrawBox(mRect, 1);
                    GUI.color = Color.white;
                }
                bool hovered = Mouse.IsOver(mRect);
                if (eligible && hovered) Widgets.DrawHighlight(mRect);

                string shortName = AetherClassSynergy.ShortMasteryLabel(choice.Id);
                string mark = isCur ? "✓ " : (choice.IsAetherBranch ? "✦ " : "• ");
                string kind = choice.Branch == SpellMastery.MasteryBranch.Aether
                    ? TreeTr("TM_SkillTree_BranchAether", "Aether")
                    : (choice.Branch == SpellMastery.MasteryBranch.Classic
                        ? TreeTr("TM_SkillTree_BranchClassic", "Classic")
                        : TreeTr("TM_SkillTree_BranchTactical", "Tactical"));
                DrawSingleLineLabel(new Rect(mRect.x + 7f, mRect.y + 2f, mRect.width - 12f, 15f),
                    mark + shortName, TextAnchor.MiddleLeft, isCur ? Color.white : (eligible ? new Color(0.90f, 0.93f, 0.97f) : TreeLockedText));
                DrawSingleLineLabel(new Rect(mRect.x + 7f, mRect.y + 17f, mRect.width - 12f, 14f),
                    kind, TextAnchor.MiddleLeft, eligible && choice.IsAetherBranch ? TreeBorderAether : TreeSubText);

                if (hovered)
                {
                    string fullDesc = ("TM_Mastery_" + choice.Id).Translate().ToString();
                    string tip = fullDesc + "\n\n" + (!eligible
                        ? (owns
                            ? TreeTr("TM_SkillTree_ForkStageLockedTip", "Preview of the 1-of-3 specialization for {0}. Reach Master / Ascended stage to unlock.", spName)
                            : TreeTr("TM_SkillTree_ForkLockedTip", "Preview of the 1-of-3 specialization for {0}. Learn {0} (and reach Master / Ascended stage) to unlock.", spName))
                        : (isCur
                            ? TreeTr("TM_SkillTree_MasteryActiveTip", "Currently active specialization.")
                            : (string.IsNullOrEmpty(activeId)
                                ? TreeTr("TM_SkillTree_MasteryFreeTip", "Click to activate this specialization (first choice is free).")
                                : TreeTr("TM_SkillTree_MasterySwapTip", "Click to change specialization via Magic Circle ritual ({0} Raw Magicyte).", choice.Magicyte))));
                    TooltipHandler.TipRegion(mRect, tip);
                }

                if (eligible && !isCur && Widgets.ButtonInvisible(mRect))
                    SelectOrRitualMastery(pawn, choice);
            }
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
            bool subHover = Mouse.IsOver(rect);
            if (canUp && subHover) Widgets.DrawHighlight(rect);

            Text.Font = GameFont.Tiny;
            float maxLblW = Mathf.Max(20f, rect.width - 38f);
            ResolveSubSkillLabels(sk.label, out string fullLbl, out string shortLbl);
            string shownLbl = Text.CalcSize(fullLbl).x <= maxLblW ? fullLbl : shortLbl;
            DrawSingleLineLabel(new Rect(rect.x + 4f, rect.y, maxLblW, rect.height), shownLbl, TextAnchor.MiddleLeft, canUp ? Color.white : TreeSubText);
            DrawSkillPips(new Rect(rect.xMax - 32f, rect.y, 29f, rect.height), disp, Mathf.Max(1, max));

            if (subHover)
            {
                string desc = sk.desc.CanTranslate() ? sk.desc.Translate().ToString() : sk.desc;
                TooltipHandler.TipRegion(rect, $"{fullLbl} ({disp}/{max})\n{desc}\n\n" + (canUp
                    ? TreeTr("TM_SkillTree_SubUpgradeTip", "Click to upgrade (+1, costs 1 SP).")
                    : (disp >= max ? TreeTr("TM_SkillTree_SubMaxTip", "Maximum rank reached.") : TreeTr("TM_SkillTree_SubLockedTip", "Learn the ability and earn SP to upgrade."))));
            }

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
            bool subHover = Mouse.IsOver(rect);
            if (canUp && subHover) Widgets.DrawHighlight(rect);

            Text.Font = GameFont.Tiny;
            float maxLblW = Mathf.Max(20f, rect.width - 38f);
            ResolveSubSkillLabels(sk.label, out string fullLbl, out string shortLbl);
            string shownLbl = Text.CalcSize(fullLbl).x <= maxLblW ? fullLbl : shortLbl;
            DrawSingleLineLabel(new Rect(rect.x + 4f, rect.y, maxLblW, rect.height), shownLbl, TextAnchor.MiddleLeft, canUp ? Color.white : TreeSubText);
            DrawSkillPips(new Rect(rect.xMax - 32f, rect.y, 29f, rect.height), disp, Mathf.Max(1, max));

            if (subHover)
            {
                string desc = sk.desc.CanTranslate() ? sk.desc.Translate().ToString() : sk.desc;
                TooltipHandler.TipRegion(rect, $"{fullLbl} ({disp}/{max})\n{desc}\n\n" + (canUp
                    ? TreeTr("TM_SkillTree_SubUpgradeTip", "Click to upgrade (+1, costs 1 SP).")
                    : (disp >= max ? TreeTr("TM_SkillTree_SubMaxTip", "Maximum rank reached.") : TreeTr("TM_SkillTree_SubLockedTip", "Learn the ability and earn SP to upgrade."))));
            }

            if (canUp && Widgets.ButtonInvisible(rect))
            {
                if (planModeActive) StageMightSkill(node.Ability, node.MightPower, sk);
                else TM_SyncedCommands.UpgradeMightSkill(pawn, node.Ability?.defName, sk.label, sk.level);
            }
        }

        private static void ResolveSubSkillLabels(string labelKey, out string full, out string shortName)
        {
            if (string.IsNullOrEmpty(labelKey)) { full = shortName = "?"; return; }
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
