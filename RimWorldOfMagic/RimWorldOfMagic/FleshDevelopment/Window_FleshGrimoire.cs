using System;
using RimWorld;
using TorannMagic.AetherFlow;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace TorannMagic.FleshDevelopment
{
    public class Window_FleshGrimoire : Window
    {
        private readonly Pawn pawn;
        private Vector2 scroll;
        private bool planMode;
        private bool treeView = true;
        private FleshSkill selectedSkill = FleshSkill.Devour;

        private static readonly FleshSkill[] Skills = { FleshSkill.Devour, FleshSkill.Restore, FleshSkill.Empower, FleshSkill.Harden, FleshSkill.Mobility, FleshSkill.Strength, FleshSkill.Industry, FleshSkill.Capacity, FleshSkill.Feast };
        private static readonly string[] Icons = { "01-devour-flesh", "02-restore-flesh", "03-empower-flesh", "04-harden-skin", "06-mobile-flesh", "07-mighty-flesh", "08-industrious-flesh", "09-flesh-capacity", "05-feast-of-flesh" };

        private static readonly Color BgDark = new Color(0.08f, 0.065f, 0.085f, 0.96f);
        private static readonly Color ColBg = new Color(1f, 1f, 1f, 0.03f);
        private static readonly Color ColLockedBg = new Color(0.05f, 0.045f, 0.06f, 0.58f);
        private static readonly Color NodeBg = new Color(0.13f, 0.10f, 0.14f, 0.95f);
        private static readonly Color NodeSelBg = new Color(0.24f, 0.11f, 0.16f, 0.96f);
        private static readonly Color NecroAccent = new Color(0.58f, 0.88f, 0.36f, 0.92f);
        private static readonly Color CrimsonAccent = new Color(0.88f, 0.28f, 0.34f, 0.95f);
        private static readonly Color GoldAccent = new Color(0.91f, 0.78f, 0.44f, 0.92f);
        private static readonly Color MutedText = new Color(0.66f, 0.68f, 0.74f, 1f);
        private static readonly Color LockedText = new Color(0.50f, 0.52f, 0.58f, 1f);

        public override Vector2 InitialSize => new Vector2(1020f, 720f);

        public Window_FleshGrimoire(Pawn pawn) : this(pawn, false) { }

        public Window_FleshGrimoire(Pawn pawn, bool startInPlanMode)
        {
            this.pawn = pawn;
            this.planMode = startInPlanMode;
            doCloseX = true;
            closeOnCancel = true;
            closeOnAccept = false;
            absorbInputAroundWindow = false;
        }

        private static string IconFor(FleshSkill skill)
        {
            int idx = Array.IndexOf(Skills, skill);
            return idx >= 0 && idx < Icons.Length ? Icons[idx] : Icons[0];
        }

        private static bool IsActiveSkill(FleshSkill skill)
            => skill == FleshSkill.Devour || skill == FleshSkill.Restore || skill == FleshSkill.Empower || skill == FleshSkill.Harden || skill == FleshSkill.Feast;

        private static void DrawSingleLine(Rect rect, string text, TextAnchor anchor, Color color)
        {
            var pc = GUI.color;
            var pa = Text.Anchor;
            bool pw = Text.WordWrap;
            GUI.color = color;
            Text.Anchor = anchor;
            Text.WordWrap = false;
            try { Widgets.Label(rect, text); }
            finally { Text.WordWrap = pw; Text.Anchor = pa; GUI.color = pc; }
        }

        public override void DoWindowContents(Rect rect)
        {
            var data = FleshRepository.TryGet(pawn);
            if (data == null || !FleshRepository.IsRaisedUndead(pawn)) { Close(); return; }
            bool control = pawn.Faction == Faction.OfPlayer && !pawn.Dead;
            int now = Find.TickManager.TicksGame;
            var owner = FleshRepository.Owner(pawn);
            bool hasOwner = owner != null && owner.Faction == Faction.OfPlayer && !owner.Dead;
            float width = rect.width - 20f;

            // --- HEADER ---
            Text.Font = GameFont.Medium;
            DrawSingleLine(new Rect(0f, 0f, width - 190f, 34f), "TM_Flesh_Title".Translate() + " — " + pawn.LabelShortCap, TextAnchor.MiddleLeft, Color.white);

            Text.Font = GameFont.Tiny;
            Rect viewBtn = new Rect(width - 102f, 4f, 88f, 26f);
            string viewLbl = treeView
                ? AetherClassSynergy.Tr("TM_SkillTree_ModeTree", "Tree")
                : AetherClassSynergy.Tr("TM_SkillTree_ModeList", "List");
            if (Widgets.ButtonText(viewBtn, viewLbl)) treeView = !treeView;
            TooltipHandler.TipRegion(viewBtn, AetherClassSynergy.Tr(
                "TM_FleshTree_ToggleTip",
                "Switch between the branching Flesh Evolution tree and the classic vertical list."));

            bool debugLevel = DebugSettings.godMode && control;
            if (debugLevel && Widgets.ButtonText(new Rect(width - 248f, 4f, 140f, 26f), "TM_Flesh_DebugLevelUp".Translate()))
                FleshActions.DebugLevelUp(pawn);

            // Top stats + XP / Thirst + Necrotic Aether panel
            Rect statsBox = new Rect(0f, 36f, width, 92f);
            Utils.TMIsekaiUI.Panel(statsBox, FleshPresentation.Border, FleshPresentation.Corner);
            Text.Font = GameFont.Small;

            float necroPct = 0f;
            bool aetherOn = AetherFlowToggleUtility.IsEnabled;
            if (aetherOn && pawn.Spawned && pawn.Map != null)
            {
                var flow = MapComponent_AetherFlow.For(pawn.Map);
                if (flow != null) necroPct = flow.SampleCell(pawn.Position).Impurity0 * 100f;
            }
            float necroPillW = aetherOn ? 185f : 0f;
            DrawSingleLine(new Rect(12f, 41f, width - 24f - necroPillW, 22f),
                "TM_Flesh_Stats".Translate(data.Level, data.Experience.ToString("0.#"), data.RequiredExperience.ToString("0.#"), data.SkillPoints),
                TextAnchor.MiddleLeft, Color.white);
            if (aetherOn)
            {
                Text.Font = GameFont.Tiny;
                string nTxt = AetherClassSynergy.Tr("TM_FleshTree_NecroPill", "Necrotic Aether: {0}%", Mathf.RoundToInt(necroPct));
                Rect np = new Rect(width - necroPillW - 12f, 41f, necroPillW, 22f);
                Widgets.DrawBoxSolid(np, new Color(0.18f, 0.28f, 0.14f, 0.85f));
                GUI.color = necroPct >= 5f ? NecroAccent : new Color(0.55f, 0.62f, 0.55f, 0.55f);
                Widgets.DrawBox(np, 1);
                GUI.color = Color.white;
                DrawSingleLine(np, nTxt, TextAnchor.MiddleCenter, necroPct >= 5f ? NecroAccent : MutedText);
                TooltipHandler.TipRegion(np, AetherClassSynergy.Tr(
                    "TM_FleshTree_NecroPillTip",
                    "Local Necrotic Miasma density at {0}'s tile: {1}%. Undead slowly mend and thrive inside Necrotic Aether (>= 5%).",
                    pawn.LabelShort, Mathf.RoundToInt(necroPct)));
                Text.Font = GameFont.Small;
            }

            Bar(new Rect(12f, 68f, width - 24f, 22f), data.Experience / Math.Max(0.01f, data.RequiredExperience), new Color(0.75f, 0.58f, 0.20f), "TM_Flesh_Experience".Translate());
            Bar(new Rect(12f, 96f, width - 24f, 22f), data.Thirst / Math.Max(0.01f, data.MaxThirst), new Color(0.65f, 0.16f, 0.20f), "TM_Flesh_Thirst".Translate(data.Thirst.ToString("0.#"), data.MaxThirst.ToString("0")));

            // Toolbar: Stop Feast / Plan Mode / Apply / Filter
            bool canStop = hasOwner && (data.FeastUntil > now || data.FeastRage);
            GUI.enabled = canStop;
            if (Widgets.ButtonText(new Rect(0f, 134f, 165f, 28f), "TM_Flesh_Stop".Translate())) FleshMultiplayer.StopFeast(pawn);
            GUI.enabled = true;

            int planCount = data.AutoLevelPlan.Count;
            string planToggleLabel = planCount > 0 ? "TM_Flesh_PlanModeCount".Translate(planCount).ToString() : "TM_Flesh_PlanMode".Translate().ToString();
            Color pc = GUI.color;
            if (planMode) GUI.color = new Color(1f, 0.85f, 0.55f);
            if (Widgets.ButtonText(new Rect(172f, 134f, 168f, 28f), planToggleLabel)) planMode = !planMode;
            GUI.color = pc;

            GUI.enabled = control && planCount > 0 && data.SkillPoints > 0;
            if (Widgets.ButtonText(new Rect(347f, 134f, 126f, 28f), "TM_Flesh_PlanApplyNow".Translate())) FleshActions.ApplyPlanNow(pawn);

            Rect applyAllRect = new Rect(480f, 134f, 174f, 28f);
            TooltipHandler.TipRegion(applyAllRect, "TM_Flesh_PlanApplyAllDesc".Translate());
            GUI.enabled = control && hasOwner && planCount > 0;
            if (Widgets.ButtonText(applyAllRect, "TM_Flesh_PlanApplyAll".Translate()))
            {
                int updated = FleshActions.ApplyPlanToAllOwned(pawn);
                Messages.Message("TM_Flesh_PlanAppliedAll".Translate(updated), MessageTypeDefOf.NeutralEvent, false);
            }

            GUI.enabled = control && planCount > 0;
            if (Widgets.ButtonText(new Rect(661f, 134f, 112f, 28f), "TM_Flesh_PlanClear".Translate())) FleshActions.ClearPlan(pawn);
            GUI.enabled = control;
            string filterBtnLabel = (data.DevourCorpseFilter != null ? "TM_Flesh_CorpseFilterActive" : "TM_Flesh_CorpseFilter").Translate();
            Rect filterBtnRect = new Rect(780f, 134f, Mathf.Max(130f, width - 780f), 28f);
            TooltipHandler.TipRegion(filterBtnRect, "TM_Flesh_CorpseFilterDesc".Translate());
            if (Widgets.ButtonText(filterBtnRect, filterBtnLabel)) Window_FleshCorpseFilter.OpenForUndead(pawn);
            GUI.enabled = true;

            float bodyTop = 168f;
            if (planMode || planCount > 0)
            {
                Text.Font = GameFont.Tiny;
                GUI.color = new Color(0.82f, 0.86f, 0.90f);
                Widgets.Label(new Rect(2f, bodyTop, width - 4f, 24f), "TM_Flesh_PlanHint".Translate());
                GUI.color = Color.white;
                Text.Font = GameFont.Small;
                bodyTop += 26f;
            }

            if (treeView)
            {
                DrawFleshTree(new Rect(0f, bodyTop, rect.width, rect.height - bodyTop), data, now, control);
                return;
            }

            // Classic list view preserved intact
            Rect listViewport = new Rect(0f, bodyTop, rect.width, rect.height - bodyTop);
            Rect view = new Rect(0f, 0f, width, Skills.Length * 250f + 290f);
            Widgets.BeginScrollView(listViewport, ref scroll, view);
            for (int i = 0; i < Skills.Length; i++) Card(new Rect(0, i * 250f, width, 240f), Skills[i], Icons[i], data, now, control);
            float y = Skills.Length * 250f;
            Widgets.Label(new Rect(0, y, width, 30), "TM_Flesh_Gate".Translate());
            for (int i = 0; i < Skills.Length - 1; i++)
            {
                var skill = Skills[i]; int cap = FleshProgress.MaxRank(skill);
                Widgets.Label(new Rect(10, y + 32 + i * 27, width - 20, 27), (data.GetRank(skill) >= cap ? "✓ " : "○ ") + FleshPresentation.SkillLabel(skill) + "  " + data.GetRank(skill) + "/" + cap);
            }
            Widgets.EndScrollView();
        }

        private void DrawFleshTree(Rect area, FleshProgress data, int now, bool control)
        {
            Widgets.DrawBoxSolid(area, BgDark);
            GUI.color = new Color(0.68f, 0.24f, 0.30f, 0.42f);
            Widgets.DrawBox(area, 1);
            GUI.color = Color.white;

            float pad = 10f;
            float colGap = 14f;
            float footerH = 122f;
            float colY = area.y + pad;
            float colH = Mathf.Max(220f, area.height - pad * 2f - footerH - 8f);
            float colW = (area.width - pad * 2f - colGap * 3f) / 4f;

            FleshSkill[][] cols =
            {
                new[] { FleshSkill.Devour, FleshSkill.Restore },
                new[] { FleshSkill.Empower, FleshSkill.Harden },
                new[] { FleshSkill.Mobility, FleshSkill.Strength, FleshSkill.Industry, FleshSkill.Capacity },
                new[] { FleshSkill.Feast }
            };
            string[] colTitles =
            {
                AetherClassSynergy.Tr("TM_FleshTree_Col1", "1 · Hunger"),
                AetherClassSynergy.Tr("TM_FleshTree_Col2", "2 · Combat"),
                AetherClassSynergy.Tr("TM_FleshTree_Col3", "3 · Flesh Growth"),
                AetherClassSynergy.Tr("TM_FleshTree_Col4", "4 · Apex Feast")
            };

            int donePrereqs = 0;
            for (int i = 0; i < Skills.Length - 1; i++)
                if (data.GetRank(Skills[i]) >= FleshProgress.MaxRank(Skills[i])) donePrereqs++;
            bool feastUnlocked = data.CanUnlockFeast;

            var rightPts = new Vector2[4];
            var leftPts = new Vector2[4];

            for (int c = 0; c < 4; c++)
            {
                float cx = area.x + pad + c * (colW + colGap);
                Rect cRect = new Rect(cx, colY, colW, colH);
                bool lockedCol = c == 3 && !feastUnlocked && data.GetRank(FleshSkill.Feast) <= 0;
                Widgets.DrawBoxSolid(cRect, lockedCol ? ColLockedBg : ColBg);
                GUI.color = lockedCol ? new Color(0.55f, 0.45f, 0.50f, 0.25f) : new Color(0.84f, 0.72f, 0.46f, 0.14f);
                Widgets.DrawBox(cRect, 1);
                GUI.color = Color.white;

                Text.Font = GameFont.Tiny;
                Rect hdr = new Rect(cRect.x + 6f, cRect.y + 4f, cRect.width - 12f, 20f);
                DrawSingleLine(hdr, colTitles[c], TextAnchor.MiddleLeft, lockedCol ? LockedText : GoldAccent);
                DrawSingleLine(hdr, c == 3 ? (feastUnlocked ? "✓" : $"{donePrereqs}/8") : "✓", TextAnchor.MiddleRight, lockedCol ? LockedText : NecroAccent);
                Widgets.DrawBoxSolid(new Rect(cRect.x + 6f, cRect.y + 25f, cRect.width - 12f, 1f), new Color(1f, 1f, 1f, 0.08f));

                float ny = cRect.y + 34f;
                for (int i = 0; i < cols[c].Length; i++)
                {
                    FleshSkill sk = cols[c][i];
                    int rank = data.GetRank(sk);
                    int cap = FleshProgress.MaxRank(sk);
                    int planned = data.PlannedCount(sk);
                    bool isSel = selectedSkill == sk;
                    bool isMax = rank >= cap && cap > 0;
                    bool isLockedFeast = sk == FleshSkill.Feast && !feastUnlocked && rank <= 0;

                    float nH = cols[c].Length == 4 ? 64f : 78f;
                    Rect nRect = new Rect(cRect.x + 7f, ny, cRect.width - 14f, nH);
                    if (i == 0) leftPts[c] = new Vector2(nRect.x, nRect.center.y);
                    if (i == 0) rightPts[c] = new Vector2(nRect.xMax, nRect.center.y);

                    Widgets.DrawBoxSolid(nRect, isSel ? NodeSelBg : NodeBg);
                    Color bCol = isSel ? CrimsonAccent : (isMax ? NecroAccent : (isLockedFeast ? new Color(0.45f, 0.48f, 0.54f, 0.35f) : new Color(0.84f, 0.72f, 0.46f, 0.32f)));
                    GUI.color = bCol;
                    Widgets.DrawBox(nRect, isSel ? 2 : 1);
                    GUI.color = Color.white;
                    if (Mouse.IsOver(nRect)) Widgets.DrawHighlight(nRect);

                    Rect ic = new Rect(nRect.x + 6f, nRect.y + 8f, 34f, 34f);
                    GUI.color = isLockedFeast ? new Color(1f, 1f, 1f, 0.35f) : Color.white;
                    GUI.DrawTexture(ic, FleshGizmoPatches.Icon(IconFor(sk)));
                    GUI.color = Color.white;

                    float tx = ic.xMax + 7f;
                    float tw = nRect.xMax - tx - 6f;
                    Text.Font = GameFont.Tiny;
                    DrawSingleLine(new Rect(tx, nRect.y + 6f, tw, 18f), FleshPresentation.SkillLabel(sk), TextAnchor.MiddleLeft, isLockedFeast ? LockedText : Color.white);
                    string rankStr = $"{rank}/{cap}" + (planned > 0 ? $" (+{planned})" : "");
                    DrawSingleLine(new Rect(tx, nRect.y + 24f, tw, 16f), rankStr, TextAnchor.MiddleLeft, planned > 0 ? GoldAccent : (isMax ? NecroAccent : MutedText));

                    // Progress pips
                    float pipY = nRect.yMax - 14f;
                    float pipW = Mathf.Clamp((nRect.width - 14f - (cap - 1) * 2f) / Math.Max(1, cap), 4f, 16f);
                    for (int p = 0; p < cap; p++)
                    {
                        Color pCol = p < rank ? (isMax ? NecroAccent : CrimsonAccent) : (p < rank + planned ? GoldAccent : new Color(1f, 1f, 1f, 0.14f));
                        Widgets.DrawBoxSolid(new Rect(nRect.x + 7f + p * (pipW + 2f), pipY, pipW, 6f), pCol);
                    }

                    string tip = FleshPresentation.SkillLabel(sk) + $" ({rank}/{cap})\n\n" + ("TM_Flesh_" + sk + "Desc").Translate().ToString();
                    if (isLockedFeast)
                        tip += "\n\n" + AetherClassSynergy.Tr("TM_FleshTree_FeastLockTip", "Max out all 8 Flesh skills ({0}/8 done) to unlock Feast of Flesh.", donePrereqs);
                    TooltipHandler.TipRegion(nRect, tip);

                    if (Widgets.ButtonInvisible(nRect))
                    {
                        selectedSkill = sk;
                        SoundDefOf.Click.PlayOneShotOnCamera();
                    }
                    ny += nH + 10f;
                }

                if (c == 3 && !feastUnlocked)
                {
                    Rect gateNote = new Rect(cRect.x + 8f, ny + 4f, cRect.width - 16f, 60f);
                    Widgets.DrawBoxSolid(gateNote, new Color(0.10f, 0.08f, 0.11f, 0.72f));
                    Text.Font = GameFont.Tiny;
                    GUI.color = MutedText;
                    Widgets.Label(gateNote.ContractedBy(5f), "TM_Flesh_Gate".Translate() + $"\n{donePrereqs} / 8");
                    GUI.color = Color.white;
                }
            }

            // Smooth connectors between columns
            for (int c = 0; c < 3; c++)
            {
                Color lnCol = c == 2 && !feastUnlocked ? new Color(0.5f, 0.52f, 0.58f, 0.35f) : new Color(0.84f, 0.32f, 0.38f, 0.55f);
                DrawCurve(rightPts[c], leftPts[c + 1], lnCol, 2f);
            }

            // --- SELECTED SKILL FOOTER ---
            Rect footer = new Rect(area.x + pad, area.yMax - footerH - pad, area.width - pad * 2f, footerH);
            Widgets.DrawBoxSolid(footer, new Color(0.055f, 0.048f, 0.068f, 0.96f));
            GUI.color = CrimsonAccent * 0.7f;
            Widgets.DrawBox(footer, 1);
            GUI.color = Color.white;

            int sRank = data.GetRank(selectedSkill);
            int sCap = FleshProgress.MaxRank(selectedSkill);
            int sPlan = data.PlannedCount(selectedSkill);
            GUI.DrawTexture(new Rect(footer.x + 10f, footer.y + 12f, 52f, 52f), FleshGizmoPatches.Icon(IconFor(selectedSkill)));

            float btnAreaW = 240f;
            float metaX = footer.x + 72f;
            float metaW = Mathf.Max(120f, footer.width - 72f - btnAreaW - 18f);
            Text.Font = GameFont.Small;
            DrawSingleLine(new Rect(metaX, footer.y + 8f, metaW, 22f),
                FleshPresentation.SkillLabel(selectedSkill) + $"  ({sRank}/{sCap})" + (sPlan > 0 ? $"  •  +{sPlan}" : ""),
                TextAnchor.MiddleLeft, Color.white);
            Text.Font = GameFont.Tiny;
            Rect dRect = new Rect(metaX, footer.y + 32f, metaW, 56f);
            Widgets.Label(dRect, ("TM_Flesh_" + selectedSkill + "Desc").Translate());

            if (IsActiveSkill(selectedSkill))
            {
                int remaining = Math.Max(0, data.GetReadyTick(selectedSkill) - now);
                int until = selectedSkill == FleshSkill.Empower ? data.EmpowerUntil : selectedSkill == FleshSkill.Harden ? data.HardenUntil : selectedSkill == FleshSkill.Feast ? data.FeastUntil : 0;
                string status = remaining > 0 ? "TM_Flesh_Cooldown".Translate((remaining / 60f).ToString("0.#")).ToString() : "TM_Flesh_Ready".Translate().ToString();
                if (until > now) status += "  •  " + "TM_Flesh_Active".Translate(((until - now) / 60f).ToString("0.#"));
                DrawSingleLine(new Rect(metaX, footer.yMax - 24f, metaW, 18f), status, TextAnchor.MiddleLeft, remaining > 0 ? MutedText : NecroAccent);
            }

            float bx = footer.xMax - btnAreaW - 10f;
            Rect upRect = new Rect(bx, footer.y + 18f, btnAreaW, 30f);
            if (planMode && control)
            {
                if (sRank >= sCap) DrawSingleLine(upRect, "TM_Flesh_MaxRank".Translate(), TextAnchor.MiddleCenter, NecroAccent);
                else
                {
                    float addW = sPlan > 0 ? btnAreaW - 96f : btnAreaW;
                    GUI.enabled = data.CanQueuePlan(selectedSkill);
                    if (Widgets.ButtonText(new Rect(upRect.x, upRect.y, addW, upRect.height), "TM_Flesh_PlanAdd".Translate()))
                        FleshActions.QueuePlanStep(pawn, selectedSkill);
                    GUI.enabled = true;
                    if (sPlan > 0 && Widgets.ButtonText(new Rect(upRect.x + addW + 6f, upRect.y, 90f, upRect.height), "TM_Flesh_PlanRemove".Translate()))
                        FleshActions.RemoveLastPlanStep(pawn, selectedSkill);
                }
            }
            else
            {
                string upgradeKey = FleshPresentation.UpgradeLabelKey(data, selectedSkill);
                bool canUp = control && data.SkillPoints > 0 && sRank < sCap && (selectedSkill != FleshSkill.Feast || feastUnlocked);
                if (upgradeKey == "TM_Flesh_Upgrade")
                {
                    GUI.enabled = canUp;
                    if (Widgets.ButtonText(upRect, upgradeKey.Translate())) FleshActions.Upgrade(pawn, selectedSkill);
                    GUI.enabled = true;
                }
                else DrawSingleLine(upRect, upgradeKey.Translate(), TextAnchor.MiddleCenter, MutedText);
            }

            if (IsActiveSkill(selectedSkill))
            {
                Rect useRect = new Rect(bx, footer.y + 56f, btnAreaW, 30f);
                string rejection = FleshActions.Rejection(pawn, selectedSkill);
                if (rejection != null) TooltipHandler.TipRegion(useRect, rejection.Translate());
                GUI.enabled = control && rejection == null;
                if (Widgets.ButtonText(useRect, "TM_Flesh_Use".Translate()))
                {
                    if (selectedSkill == FleshSkill.Devour) Close();
                    FleshPresentation.Activate(pawn, selectedSkill);
                }
                GUI.enabled = true;
            }
        }

        private static void DrawCurve(Vector2 start, Vector2 end, Color color, float width)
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

        private void Card(Rect rect, FleshSkill skill, string icon, FleshProgress data, int now, bool control)
        {
            Utils.TMIsekaiUI.Panel(rect, FleshPresentation.Border, FleshPresentation.Corner);
            GUI.DrawTexture(new Rect(rect.x + 10, rect.y + 10, 54, 54), FleshGizmoPatches.Icon(icon));
            int rank = data.GetRank(skill), cap = FleshProgress.MaxRank(skill);
            int planned = data.PlannedCount(skill);
            string header = FleshPresentation.SkillLabel(skill) + "  " + rank + "/" + cap;
            if (planned > 0) header += "  •  " + "TM_Flesh_PlanCardBadge".Translate(planned, data.PlanStepsText(skill));
            Widgets.Label(new Rect(76, rect.y + 10, rect.width - 92, 48), header);
            Widgets.Label(new Rect(76, rect.y + 62, rect.width - 92, 94), ("TM_Flesh_" + skill + "Desc").Translate());
            bool upgrade = control && data.SkillPoints > 0 && rank < cap && (skill != FleshSkill.Feast || data.CanUnlockFeast);
            string upgradeKey = FleshPresentation.UpgradeLabelKey(data, skill);
            Rect upgradeRect = new Rect(14, rect.y + 160, rect.width - 205, 36);
            if (planMode && control) {
                if (rank >= cap) {
                    Widgets.Label(upgradeRect, "TM_Flesh_MaxRank".Translate());
                } else {
                    float addW = planned > 0 ? upgradeRect.width - 108f : upgradeRect.width;
                    GUI.enabled = data.CanQueuePlan(skill);
                    if (Widgets.ButtonText(new Rect(upgradeRect.x, upgradeRect.y, addW, upgradeRect.height), "TM_Flesh_PlanAdd".Translate()))
                        FleshActions.QueuePlanStep(pawn, skill);
                    GUI.enabled = true;
                    if (planned > 0 && Widgets.ButtonText(new Rect(upgradeRect.x + addW + 8f, upgradeRect.y, 100f, upgradeRect.height), "TM_Flesh_PlanRemove".Translate()))
                        FleshActions.RemoveLastPlanStep(pawn, skill);
                }
            } else if (upgradeKey == "TM_Flesh_Upgrade") {
                GUI.enabled = upgrade;
                if (Widgets.ButtonText(upgradeRect, upgradeKey.Translate())) FleshActions.Upgrade(pawn, skill);
                GUI.enabled = true;
            } else Widgets.Label(upgradeRect, upgradeKey.Translate());
            if (IsActiveSkill(skill)) {
                int remaining = Math.Max(0, data.GetReadyTick(skill) - now);
                int until = skill == FleshSkill.Empower ? data.EmpowerUntil : skill == FleshSkill.Harden ? data.HardenUntil : skill == FleshSkill.Feast ? data.FeastUntil : 0;
                string status = remaining > 0 ? "TM_Flesh_Cooldown".Translate((remaining / 60f).ToString("0.#")).ToString() : "TM_Flesh_Ready".Translate().ToString();
                if (until > now) status += "  •  " + "TM_Flesh_Active".Translate(((until - now) / 60f).ToString("0.#"));
                Widgets.Label(new Rect(14, rect.y + 198, rect.width - 28, 40), status);
                string rejection = FleshActions.Rejection(pawn, skill);
                if (rejection != null) TooltipHandler.TipRegion(new Rect(rect.width - 164, rect.y + 162, 150, 30), rejection.Translate());
                GUI.enabled = control && rejection == null;
                if (Widgets.ButtonText(new Rect(rect.width - 164, rect.y + 162, 150, 30), "TM_Flesh_Use".Translate())) {
                    if (skill == FleshSkill.Devour) Close();
                    FleshPresentation.Activate(pawn, skill);
                }
                GUI.enabled = true;
            }
        }

        private static void Bar(Rect rect, float value, Color color, string label)
        {
            Widgets.DrawBoxSolid(rect, new Color(.18f, .18f, .2f));
            Widgets.DrawBoxSolid(new Rect(rect.x, rect.y, rect.width * Mathf.Clamp01(value), rect.height), color);
            Text.Anchor = TextAnchor.MiddleCenter;
            Widgets.Label(rect, label);
            Text.Anchor = TextAnchor.UpperLeft;
        }
    }
}
