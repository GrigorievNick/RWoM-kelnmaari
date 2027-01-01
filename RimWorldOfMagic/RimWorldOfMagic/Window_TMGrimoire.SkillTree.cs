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

        private static readonly Color TreeBg = new Color(0.075f, 0.090f, 0.120f, 0.94f);
        private static readonly Color TreeColBg = new Color(1f, 1f, 1f, 0.028f);
        private static readonly Color TreeColLockedBg = new Color(0.055f, 0.068f, 0.090f, 0.58f);
        private static readonly Color TreeNodeBg = new Color(0.105f, 0.128f, 0.175f, 0.95f);
        private static readonly Color TreeNodeSelectedBg = new Color(0.19f, 0.14f, 0.11f, 0.96f);
        private static readonly Color TreeBorderDim = new Color(0.84f, 0.73f, 0.46f, 0.24f);
        private static readonly Color TreeBorderGold = new Color(0.91f, 0.80f, 0.50f, 0.78f);
        private static readonly Color TreeBorderAether = new Color(0.27f, 0.85f, 1.00f, 0.92f);
        private static readonly Color TreeBorderDone = new Color(0.30f, 0.82f, 0.50f, 0.85f);
        private static readonly Color TreeLockedText = new Color(0.50f, 0.55f, 0.63f, 1f);
        private static readonly Color TreeSubText = new Color(0.62f, 0.67f, 0.74f, 1f);

        private sealed class TreeNodeEntry
        {
            public bool IsMagic;
            public MagicPower MagicPower;
            public MightPower MightPower;
            public TMAbilityDef Ability;
            public InitiationStage Stage;
            public bool Learned => IsMagic ? (MagicPower?.learned == true) : (MightPower?.learned == true);
            public Texture2D Icon => IsMagic ? MagicPower?.Icon : MightPower?.Icon;
            public int Level => IsMagic ? (MagicPower?.level ?? 0) : (MightPower?.level ?? 0);
            public int MaxLevel => IsMagic ? (MagicPower?.maxLevel ?? 0) : (MightPower?.maxLevel ?? 0);
            public List<MagicPowerSkill> MagicSkills;
            public List<MightPowerSkill> MightSkills;
            public bool DirectMagicAccess;
        }

        private static string TreeTr(string key, string fallback, params NamedArgument[] args)
            => AetherClassSynergy.Tr(key, fallback, args);

        private InitiationStage ResolveTreeStage(bool isMagic, IEnumerable<AbilityUser.AbilityDef> family, int learnCost, bool requiresScroll, int index, int total)
        {
            if (ClassIdentity.TryGetState(pawn, out var state) && family != null)
            {
                var defs = new HashSet<AbilityUser.AbilityDef>(family);
                var matches = state.Disciplines.Where(p => p != null)
                    .SelectMany(path => (ClassIdentity.Profile(path.ClassId)?.spells ?? new List<DisciplineSpell>())
                        .Where(s => s?.ability != null && defs.Contains(s.ability))
                        .Select(s => s.stage))
                    .Where(s => s >= InitiationStage.Foundation && s <= InitiationStage.Ascended)
                    .ToList();
                if (matches.Count > 0)
                    return matches.Min();
            }

            // Smart deterministic fallback for legacy saves, standalone spells & Kure custom classes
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

        private int ResolveCurrentStageIndex(bool isMagic)
        {
            if (ClassIdentity.TryGetState(pawn, out var state))
            {
                DisciplineDomain targetDomain = isMagic ? DisciplineDomain.Magic : DisciplineDomain.Might;
                var matching = state.Disciplines.Where(d => d != null && (d.Domain & targetDomain) != 0).ToList();
                if (matching.Count > 0)
                    return Mathf.Clamp((int)matching.Max(d => d.Stage), 0, 3);
            }
            int lvl = isMagic ? (magic?.MagicData?.MagicUserLevel ?? 0) : (might?.MightData?.MightUserLevel ?? 0);
            if (lvl >= 30) return 3;
            if (lvl >= 10) return 2;
            if (lvl >= 4) return 1;
            return 0;
        }

        private List<TreeNodeEntry> BuildTreeEntries(bool isMagic)
        {
            var list = new List<TreeNodeEntry>();
            if (isMagic && magic?.MagicData != null && magicRenderable != null)
            {
                var raw = magic.MagicData.AllMagicPowers
                    .Where(p => p?.abilityDef is TMAbilityDef && magicRenderable.Contains(p) && MatchesMagicPowerFilter(p))
                    .ToList();
                for (int i = 0; i < raw.Count; i++)
                {
                    var p = raw[i];
                    var ab = (TMAbilityDef)p.abilityDef;
                    bool direct = HasClassicClassUpgradeAccess(p);
                    list.Add(new TreeNodeEntry
                    {
                        IsMagic = true,
                        MagicPower = p,
                        Ability = ab,
                        Stage = ResolveTreeStage(true, p.TMabilityDefs, p.learnCost, p.requiresScroll, i, raw.Count),
                        MagicSkills = GetMagicSkills(p, ab, direct),
                        DirectMagicAccess = direct
                    });
                }
            }
            else if (!isMagic && might?.MightData != null && mightRenderable != null)
            {
                var raw = might.MightData.AllMightPowers
                    .Where(p => p?.abilityDef is TMAbilityDef && mightRenderable.Contains(p) && MatchesMightPowerFilter(p))
                    .ToList();
                for (int i = 0; i < raw.Count; i++)
                {
                    var p = raw[i];
                    var ab = (TMAbilityDef)p.abilityDef;
                    list.Add(new TreeNodeEntry
                    {
                        IsMagic = false,
                        MightPower = p,
                        Ability = ab,
                        Stage = ResolveTreeStage(false, p.TMabilityDefs, p.learnCost, false, i, raw.Count),
                        MightSkills = GetMightSkills(ab)
                    });
                }
            }
            return list;
        }

        private float MeasureSkillTreeSectionHeight(float width, bool isMagic)
        {
            var entries = BuildTreeEntries(isMagic);
            if (entries.Count == 0) return 44f + 56f;

            var byStage = new List<TreeNodeEntry>[4];
            for (int s = 0; s < 4; s++) byStage[s] = new List<TreeNodeEntry>();
            foreach (var e in entries) byStage[Mathf.Clamp((int)e.Stage, 0, 3)].Add(e);

            DisciplineDomain dom = isMagic ? DisciplineDomain.Magic : DisciplineDomain.Might;
            var eligibleGroups = SpellMastery.Choices
                .Where(c => c.Domain == dom && SpellMastery.Eligible(pawn, c, out _))
                .GroupBy(c => c.Spell)
                .ToList();

            float maxColH = 120f;
            for (int s = 0; s < 4; s++)
            {
                float ch = 30f; // column header + pad
                foreach (var node in byStage[s])
                {
                    int subCount = node.IsMagic ? (node.MagicSkills?.Count ?? 0) : (node.MightSkills?.Count ?? 0);
                    ch += 42f + subCount * 20f + (subCount > 0 ? 6f : 0f) + 8f;
                }
                if (s == 2 && eligibleGroups.Count > 0)
                {
                    foreach (var g in eligibleGroups)
                        ch += 22f + g.Count() * 34f + 8f;
                }
                maxColH = Mathf.Max(maxColH, ch + 10f);
            }

            float headerH = 44f;
            float footerH = 74f;
            return headerH + maxColH + footerH + 22f;
        }

        private float DrawSkillTreeSection(Rect center, float startY, bool isMagic)
        {
            float width = center.width;
            var entries = BuildTreeEntries(isMagic);
            int curStage = ResolveCurrentStageIndex(isMagic);
            int points = isMagic ? (magic?.MagicData?.MagicAbilityPoints ?? 0) : (might?.MightData?.MightAbilityPoints ?? 0);
            int level = isMagic ? (magic?.MagicData?.MagicUserLevel ?? 0) : (might?.MightData?.MightUserLevel ?? 0);
            DisciplineDomain dom = isMagic ? DisciplineDomain.Magic : DisciplineDomain.Might;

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

            // Stage pips
            float px = crest.xMax + 9f;
            float py = topBar.y + 26f;
            Rect pipsTipRect = new Rect(px, py - 2f, 220f, 16f);
            for (int i = 0; i < 4; i++)
            {
                Rect pip = new Rect(px + i * 11f, py + 2f, 7f, 7f);
                Widgets.DrawBoxSolid(pip, i <= curStage ? TMIsekaiUI.LabelGold : new Color(1f, 1f, 1f, 0.14f));
            }
            string stageName = ("TM_ProgressionStage_" + (InitiationStage)curStage).Translate().ToString();
            Text.Font = GameFont.Tiny;
            Label(new Rect(px + 48f, py - 2f, 175f, 16f),
                TreeTr("TM_SkillTree_StageLine", "Stage: {0} ({1}/4) · Lv {2}", stageName, curStage + 1, level),
                TextAnchor.MiddleLeft, TreeSubText);
            TooltipHandler.TipRegion(pipsTipRect, TreeTr(
                "TM_SkillTree_StageTip",
                "Current class stage ({0}/4: {1}). Higher stages unlock deeper branches and Mastery specializations.",
                curStage + 1, stageName));

            // Right-side header pills: SP, Aether, Overchannel
            float rx = topBar.xMax - 10f;
            bool aetherOn = AetherFlowToggleUtility.IsEnabled;
            if (aetherOn && AetherClassSynergy.CanUseOverchannel(pawn))
            {
                bool oc = AetherClassSynergy.IsOverchannelActive(pawn);
                string ocText = TreeTr("TM_GrimoireOverchannelBtn", "Overchannel: {0}", oc ? "ON" : "OFF");
                float ocW = Mathf.Clamp(Text.CalcSize(ocText).x + 16f, 88f, 130f);
                rx -= ocW;
                Rect ocRect = new Rect(rx, topBar.y + 10f, ocW, 24f);
                Widgets.DrawBoxSolid(ocRect, oc ? new Color(0.10f, 0.36f, 0.44f, 0.96f) : new Color(0.15f, 0.17f, 0.22f, 0.95f));
                GUI.color = oc ? TreeBorderAether : TreeBorderDim;
                Widgets.DrawBox(ocRect, 1);
                GUI.color = Color.white;
                Label(ocRect, ocText, TextAnchor.MiddleCenter, oc ? Color.white : TreeSubText);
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
                float aW = Mathf.Clamp(Text.CalcSize(aTxt).x + 14f, 94f, 155f);
                rx -= aW;
                Rect aRect = new Rect(rx, topBar.y + 10f, aW, 24f);
                Widgets.DrawBoxSolid(aRect, new Color(aCol.r * 0.25f, aCol.g * 0.25f, aCol.b * 0.25f, 0.85f));
                GUI.color = new Color(aCol.r, aCol.g, aCol.b, 0.65f);
                Widgets.DrawBox(aRect, 1);
                GUI.color = Color.white;
                Label(aRect, aTxt, TextAnchor.MiddleCenter, Color.Lerp(aCol, Color.white, 0.35f));
                TooltipHandler.TipRegion(aRect, TreeTr(
                    "TM_SkillTree_AetherPillTip",
                    "Local ambient Aether density at {0}'s tile: {1}% (dominant: {2}). Matching abilities trigger Resonance bonuses.",
                    pawn.LabelShort, pct, aLabel));
                rx -= 6f;
            }

            string spTxt = TreeTr("TM_SkillTree_SpPill", "SP: {0}", points);
            float spW = Mathf.Clamp(Text.CalcSize(spTxt).x + 16f, 52f, 84f);
            rx -= spW;
            Rect spRect = new Rect(rx, topBar.y + 10f, spW, 24f);
            Widgets.DrawBoxSolid(spRect, new Color(0.28f, 0.22f, 0.08f, 0.90f));
            GUI.color = TreeBorderGold;
            Widgets.DrawBox(spRect, 1);
            GUI.color = Color.white;
            Label(spRect, spTxt, TextAnchor.MiddleCenter, TMIsekaiUI.LabelGold);
            TooltipHandler.TipRegion(spRect, TreeTr(
                "TM_SkillTree_SpPillTip",
                "Available skill points for {0}. Click any node or sub-branch dot to learn or upgrade.",
                (isMagic ? "TM_Header" : "TM_HeaderMight").Translate().ToString()));

            if (entries.Count == 0)
            {
                Text.Font = GameFont.Small;
                Label(new Rect(box.x + 14f, topBar.yMax + 14f, box.width - 28f, 34f),
                    TreeTr("TM_SkillTree_Empty", "No abilities match the current filter."),
                    TextAnchor.MiddleCenter, TreeSubText);
                return startY + totalH + 10f;
            }

            // Ensure a valid selected node
            TMAbilityDef curSelected = isMagic ? selectedTreeMagicAbility : selectedTreeMightAbility;
            TreeNodeEntry selectedEntry = entries.FirstOrDefault(e => e.Ability == curSelected) ?? entries.First();
            if (isMagic) selectedTreeMagicAbility = selectedEntry.Ability;
            else selectedTreeMightAbility = selectedEntry.Ability;

            // --- 4 STAGE COLUMNS ---
            float innerPad = 10f;
            float colGap = 14f;
            float areaY = topBar.yMax + 8f;
            float areaH = totalH - 44f - 74f - 22f;
            float colW = (box.width - innerPad * 2f - colGap * 3f) / 4f;

            var byStage = new List<TreeNodeEntry>[4];
            for (int s = 0; s < 4; s++) byStage[s] = new List<TreeNodeEntry>();
            foreach (var e in entries) byStage[Mathf.Clamp((int)e.Stage, 0, 3)].Add(e);

            var eligibleGroups = SpellMastery.Choices
                .Where(c => c.Domain == dom && SpellMastery.Eligible(pawn, c, out _))
                .GroupBy(c => c.Spell)
                .ToList();

            var nodeCentersRight = new Dictionary<int, List<Vector2>>();
            var nodeCentersLeft = new Dictionary<int, List<Vector2>>();
            Vector2? masteryAnchorLeft = null;
            Vector2? masteryAnchorRight = null;

            for (int s = 0; s < 4; s++)
            {
                nodeCentersRight[s] = new List<Vector2>();
                nodeCentersLeft[s] = new List<Vector2>();
                float cx = box.x + innerPad + s * (colW + colGap);
                Rect colRect = new Rect(cx, areaY, colW, areaH);
                bool stageUnlocked = s <= curStage;
                Widgets.DrawBoxSolid(colRect, stageUnlocked ? TreeColBg : TreeColLockedBg);
                GUI.color = stageUnlocked ? new Color(1f, 1f, 1f, 0.08f) : new Color(0.55f, 0.62f, 0.72f, 0.18f);
                Widgets.DrawBox(colRect, 1);
                GUI.color = Color.white;

                string sLabel = $"{s + 1} · " + ("TM_ProgressionStage_" + (InitiationStage)s).Translate().ToString();
                Rect chRect = new Rect(colRect.x + 6f, colRect.y + 4f, colRect.width - 12f, 19f);
                Text.Font = GameFont.Tiny;
                Label(chRect, sLabel, TextAnchor.MiddleLeft, stageUnlocked ? TMIsekaiUI.LabelGold : TreeLockedText);
                Label(chRect, stageUnlocked ? "✓" : "🔒", TextAnchor.MiddleRight, stageUnlocked ? TreeBorderDone : TreeLockedText);
                Widgets.DrawBoxSolid(new Rect(colRect.x + 6f, colRect.y + 24f, colRect.width - 12f, 1f), new Color(1f, 1f, 1f, 0.08f));
                TooltipHandler.TipRegion(chRect, TreeTr(
                    "TM_SkillTree_ColTip",
                    "Stage {0}: {1} ({2}).",
                    s + 1,
                    ("TM_ProgressionStage_" + (InitiationStage)s).Translate().ToString(),
                    stageUnlocked
                        ? TreeTr("TM_SkillTree_Unlocked", "Unlocked")
                        : TreeTr("TM_SkillTree_Locked", "Locked — advance your class stage")));

                float ny = colRect.y + 30f;
                foreach (var node in byStage[s])
                {
                    bool isSel = ReferenceEquals(node, selectedEntry);
                    Rect nRect = new Rect(colRect.x + 6f, ny, colRect.width - 12f, 40f);
                    AetherAffinityTag nTag = AetherClassSynergy.ResolveTagForAbility(node.Ability, pawn);
                    Color nTagColor = AetherClassSynergy.GetTagColor(nTag);

                    Color bg = isSel ? TreeNodeSelectedBg : TreeNodeBg;
                    Widgets.DrawBoxSolid(nRect, bg);
                    Color border = isSel ? nTagColor : (node.Learned ? TreeBorderGold : new Color(1f, 1f, 1f, 0.14f));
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

                    nodeCentersLeft[s].Add(new Vector2(nRect.x, nRect.center.y));
                    nodeCentersRight[s].Add(new Vector2(nRect.xMax, nRect.center.y));
                    ny += 42f;

                    // Nested sub-branch upgrades (pwr / eff / ver)
                    int subCount = node.IsMagic ? (node.MagicSkills?.Count ?? 0) : (node.MightSkills?.Count ?? 0);
                    if (subCount > 0)
                    {
                        float treeX = colRect.x + 14f;
                        float subStartY = ny;
                        for (int k = 0; k < subCount; k++)
                        {
                            Rect subRect = new Rect(treeX + 8f, ny, colRect.xMax - treeX - 14f, 18f);
                            Widgets.DrawBoxSolid(new Rect(treeX, subRect.center.y - 0.5f, 8f, 1.5f), new Color(0.91f, 0.80f, 0.50f, 0.35f));

                            if (node.IsMagic)
                                DrawTreeMagicSubNode(subRect, node, node.MagicSkills[k], points);
                            else
                                DrawTreeMightSubNode(subRect, node, node.MightSkills[k], points);
                            ny += 20f;
                        }
                        Widgets.DrawBoxSolid(new Rect(treeX, subStartY - 2f, 1.5f, ny - subStartY - 7f), new Color(0.91f, 0.80f, 0.50f, 0.35f));
                        ny += 6f;
                    }
                    ny += 6f;
                }

                // Master Column: 3-Branch Mastery Fork (1 of 3)
                if (s == 2 && eligibleGroups.Count > 0)
                {
                    foreach (var g in eligibleGroups)
                    {
                        var first = g.First();
                        string spName = first.Ability != null ? first.Ability.LabelCap.ToString() : first.Spell;
                        string activeId = SpellMastery.GetSelectedMastery(pawn, first.Spell);
                        Text.Font = GameFont.Tiny;
                        Label(new Rect(colRect.x + 7f, ny, colRect.width - 14f, 18f),
                            "✦ " + TreeTr("TM_SkillTree_ForkHeader", "{0} (1/3)", spName),
                            TextAnchor.MiddleLeft, TreeBorderAether);
                        ny += 18f;

                        float forkTop = ny;
                        float forkX = colRect.x + 9f;
                        foreach (var choice in g)
                        {
                            bool isCur = activeId == choice.Id;
                            Rect mRect = new Rect(forkX + 7f, ny, colRect.xMax - forkX - 13f, 31f);
                            Widgets.DrawBoxSolid(new Rect(forkX, mRect.center.y - 0.5f, 7f, 1.5f), new Color(0.27f, 0.85f, 1f, 0.45f));
                            Widgets.DrawBoxSolid(mRect, isCur ? new Color(0.11f, 0.31f, 0.38f, 0.96f) : new Color(0.08f, 0.11f, 0.16f, 0.90f));
                            Color barCol = isCur ? TreeBorderAether : (choice.IsAetherBranch ? new Color(0.27f, 0.72f, 0.95f, 0.65f) : TreeBorderDim);
                            Widgets.DrawBoxSolid(new Rect(mRect.x, mRect.y, 3f, mRect.height), barCol);
                            if (Mouse.IsOver(mRect)) Widgets.DrawHighlight(mRect);

                            string shortName = AetherClassSynergy.ShortMasteryLabel(choice.Id);
                            string mark = isCur ? "✓ " : (choice.IsAetherBranch ? "✦ " : "• ");
                            Label(new Rect(mRect.x + 6f, mRect.y + 1f, mRect.width - 10f, 15f),
                                mark + shortName, TextAnchor.MiddleLeft, isCur ? Color.white : new Color(0.88f, 0.92f, 0.96f));
                            string kind = choice.IsAetherBranch
                                ? TreeTr("TM_SkillTree_BranchAether", "Aether")
                                : (choice.DamageFactor > 1f ? TreeTr("TM_SkillTree_BranchClassic", "Classic") : TreeTr("TM_SkillTree_BranchTactical", "Tactical"));
                            Label(new Rect(mRect.x + 6f, mRect.y + 15f, mRect.width - 10f, 14f),
                                kind, TextAnchor.MiddleLeft, choice.IsAetherBranch ? TreeBorderAether : TreeSubText);

                            if (!masteryAnchorLeft.HasValue) masteryAnchorLeft = new Vector2(mRect.x, mRect.center.y);
                            masteryAnchorRight = new Vector2(mRect.xMax, mRect.center.y);

                            string fullDesc = ("TM_Mastery_" + choice.Id).Translate().ToString();
                            string tip = fullDesc + "\n\n" + (isCur
                                ? TreeTr("TM_SkillTree_MasteryActiveTip", "Currently active specialization.")
                                : (string.IsNullOrEmpty(activeId)
                                    ? TreeTr("TM_SkillTree_MasteryFreeTip", "Click to activate this specialization (first choice is free).")
                                    : TreeTr("TM_SkillTree_MasterySwapTip", "Click to change specialization via Magic Circle ritual ({0} Raw Magicyte).", choice.Magicyte)));
                            TooltipHandler.TipRegion(mRect, tip);

                            if (!isCur && Widgets.ButtonInvisible(mRect))
                                SelectOrRitualMastery(pawn, choice);

                            ny += 34f;
                        }
                        Widgets.DrawBoxSolid(new Rect(forkX, forkTop, 1.5f, ny - forkTop - 16f), new Color(0.27f, 0.85f, 1f, 0.45f));
                        ny += 8f;
                    }
                }
            }

            // --- CONNECTOR LINES BETWEEN COLUMNS ---
            for (int s = 0; s < 3; s++)
            {
                if (nodeCentersRight[s].Count == 0) continue;
                Vector2 src = nodeCentersRight[s].Last();
                if (nodeCentersLeft[s + 1].Count > 0)
                {
                    foreach (var dst in nodeCentersLeft[s + 1].Take(2))
                        DrawBezierConnector(src, dst, s + 1 <= curStage ? new Color(0.91f, 0.80f, 0.50f, 0.48f) : new Color(0.45f, 0.52f, 0.62f, 0.35f), s + 1 <= curStage ? 1.8f : 1.2f);
                }
                else if (s == 1 && masteryAnchorLeft.HasValue)
                {
                    DrawBezierConnector(src, masteryAnchorLeft.Value, new Color(0.27f, 0.85f, 1f, 0.62f), 2.0f);
                }
            }
            if (masteryAnchorRight.HasValue && nodeCentersLeft[3].Count > 0)
                DrawBezierConnector(masteryAnchorRight.Value, nodeCentersLeft[3].First(), curStage >= 3 ? TreeBorderGold : new Color(0.45f, 0.52f, 0.62f, 0.35f), 1.6f);

            // --- BOTTOM SELECTED-NODE INSPECTOR BAR ---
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

            Text.Font = GameFont.Small;
            Label(new Rect(fMetaX, footer.y + 6f, fMetaW, 20f),
                selectedEntry.Ability.LabelCap.ToString() + (aetherOn ? $"  [{AetherClassSynergy.GetTagLabel(selTag)}]" : ""),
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

            return startY + totalH + 10f;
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

            string shortLbl = ShortSubSkillLabel(sk.label);
            Text.Font = GameFont.Tiny;
            Label(new Rect(rect.x + 4f, rect.y, rect.width - 36f, rect.height), shortLbl, TextAnchor.MiddleLeft, canUp ? Color.white : TreeSubText);
            DrawSkillPips(new Rect(rect.xMax - 32f, rect.y, 29f, rect.height), disp, Mathf.Max(1, max));

            string desc = sk.desc.CanTranslate() ? sk.desc.Translate().ToString() : sk.desc;
            TooltipHandler.TipRegion(rect, $"{shortLbl} ({disp}/{max})\n{desc}\n\n" + (canUp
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

            string shortLbl = ShortSubSkillLabel(sk.label);
            Text.Font = GameFont.Tiny;
            Label(new Rect(rect.x + 4f, rect.y, rect.width - 36f, rect.height), shortLbl, TextAnchor.MiddleLeft, canUp ? Color.white : TreeSubText);
            DrawSkillPips(new Rect(rect.xMax - 32f, rect.y, 29f, rect.height), disp, Mathf.Max(1, max));

            string desc = sk.desc.CanTranslate() ? sk.desc.Translate().ToString() : sk.desc;
            TooltipHandler.TipRegion(rect, $"{shortLbl} ({disp}/{max})\n{desc}\n\n" + (canUp
                ? TreeTr("TM_SkillTree_SubUpgradeTip", "Click to upgrade (+1, costs 1 SP).")
                : (disp >= max ? TreeTr("TM_SkillTree_SubMaxTip", "Maximum rank reached.") : TreeTr("TM_SkillTree_SubLockedTip", "Learn the ability and earn SP to upgrade."))));

            if (canUp && Widgets.ButtonInvisible(rect))
            {
                if (planModeActive) StageMightSkill(node.Ability, node.MightPower, sk);
                else TM_SyncedCommands.UpgradeMightSkill(pawn, node.Ability?.defName, sk.label, sk.level);
            }
        }

        private static string ShortSubSkillLabel(string labelKey)
        {
            if (string.IsNullOrEmpty(labelKey)) return "?";
            if (labelKey.EndsWith("_pwr", StringComparison.OrdinalIgnoreCase)) return TreeTr("TM_SkillTree_ShortPwr", "Power");
            if (labelKey.EndsWith("_eff", StringComparison.OrdinalIgnoreCase)) return TreeTr("TM_SkillTree_ShortEff", "Eff.");
            if (labelKey.EndsWith("_ver", StringComparison.OrdinalIgnoreCase)) return TreeTr("TM_SkillTree_ShortVer", "Vers.");
            if (labelKey.EndsWith("_str", StringComparison.OrdinalIgnoreCase)) return TreeTr("TM_SkillTree_ShortStr", "Str.");
            int us = labelKey.LastIndexOf('_');
            return us >= 0 && us + 1 < labelKey.Length ? labelKey.Substring(us + 1) : labelKey;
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
