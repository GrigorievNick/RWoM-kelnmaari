using RimWorld;
using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using TorannMagic.TMDefs;

namespace TorannMagic.Golems
{
    [StaticConstructorOnStartup]
    internal class ITab_GolemPawn : ITab
    {
        private static readonly Vector2 WinSize = new Vector2(432f, 584f);
        private static readonly List<TM_GolemUpgrade> NoUpgrades = new List<TM_GolemUpgrade>();
        private Vector2 scrollPosition = Vector2.zero;
        private int selectedSubTab;
        private string pawnMasterName = "None";
        private bool abilityOptions = false;
        private bool changeName = false;

        private static List<BodyPartDef> upgradesCoveringParts;
        private static List<BodyPartDef> UpgradesCoverParts
        {
            get
            {
                if(upgradesCoveringParts == null)
                {
                    upgradesCoveringParts = new List<BodyPartDef>();
                    upgradesCoveringParts.Clear();
                }
                return upgradesCoveringParts;
            }
        }

        private static List<TM_GolemUpgrade> Upgrades
        {
            get
            {
                if (Find.Selector.SingleSelectedThing is TMPawnGolem golemPawn)
                {
                    CompGolem cg = golemPawn.TryGetComp<CompGolem>();
                    if (cg != null)
                    {
                        return cg.Upgrades;
                    }
                    
                }
                return null;
            }
        }

        public static int ActiveUpgradeCount
        {
            get
            {
                int num = 0;
                List<TM_GolemUpgrade> upgrades = Upgrades;
                if (upgrades == null) return num;
                foreach(TM_GolemUpgrade gu in upgrades)
                {
                    if(Extended.GolemUpgradeList.Shows(gu))
                    {
                        num++;
                    }
                }
                return num;
            }
        }

        public override bool IsVisible
        {
            get
            {
                return Find.Selector.SingleSelectedThing is TMPawnGolem golem
                    && golem.TryGetComp<CompGolem>() != null;
            }
        }

        public ITab_GolemPawn()
        {
            this.size = ITab_GolemPawn.WinSize;
            this.labelKey = "TabGolem";
        }

        protected override void FillTab()
        {
            TMPawnGolem golem_pawn  = Find.Selector.SingleSelectedThing as TMPawnGolem;
            if (golem_pawn == null || golem_pawn.Golem == null) return;

            DrawSubTabs();
            if (selectedSubTab == 1)
            {
                DrawWorkPriorities(golem_pawn);
                return;
            }

            List<TM_GolemUpgrade> installedUpgrades = Upgrades ?? NoUpgrades;
            if (installedUpgrades != null)
            {
                if (golem_pawn.Golem.pawnMaster != null)
                {
                    pawnMasterName = golem_pawn.Golem.pawnMaster.Label;
                }
                else
                {
                    pawnMasterName = "None";
                }
                int num = 2;
                float scrollHeight = ActiveUpgradeCount > 3 ? 470 + ActiveUpgradeCount * 20 : 550;
                Rect canvas = new Rect(17f, 48f, ITab_GolemPawn.WinSize.x, ITab_GolemPawn.WinSize.y);
                Rect rect = new Rect(canvas.x, canvas.y, ITab_GolemPawn.WinSize.x - 34f, ITab_GolemPawn.WinSize.y - 68f);
                Rect sRect = new Rect(rect.x, rect.y, rect.width - 34, scrollHeight);
                scrollPosition = GUI.BeginScrollView(rect, scrollPosition, sRect, false, true);

                Rect rect2 = GetRowRect(rect, num, 10);
                rect2.width -= 34f;
                Text.Font = GameFont.Small;
                Rect rectNameLabel = new Rect(rect2.x, rect2.y, 100f, 28f);                
                Widgets.Label(rectNameLabel, "TM_GolemName".Translate());
                string tmpName = golem_pawn.LabelShortCap;
                Rect rectNameButton = new Rect(rect2.x + 110, rect2.y, 254f, rectNameLabel.height);
                changeName = Widgets.ButtonText(rectNameButton, tmpName, true, false, true);
                if (changeName)
                {
                    GolemNameWindow newWindow = new GolemNameWindow();
                    newWindow.cg = golem_pawn.Golem;
                    newWindow.golemName = golem_pawn.Label;
                    Find.WindowStack.Add(newWindow);
                }

                //if (tmpName != "")
                //{
                //    golem_pawn.Name = NameTriple.FromString(tmpName);
                //}
                //else
                //{
                //    golem_pawn.Name = NameTriple.FromString("Blank");
                //}
                num +=2;
                Rect rectMasterLabel = GetRowRect(rectNameLabel, num, 10);
                Widgets.Label(rectMasterLabel, "TM_GolemMasterLabel".Translate());
                Rect rectPawnMaster = GetRowRect(rectNameButton, num, 10);
                GolemUtility.MasterButton(rectPawnMaster, pawnMasterName, golem_pawn.Golem);
                //if (Widgets.ButtonText(rectPawnMaster, pawnMasterName))
                //{
                //    List<string> tmpPawns = new List<string>();
                //    tmpPawns.Add("None");
                //    foreach (Pawn p in TM_Calc.GolemancersInFaction(golem_pawn.Faction).Where((Pawn x) => x != golem_pawn.Golem.pawnMaster))
                //    {
                //        tmpPawns.Add(p.LabelShort);
                //    }
                //    List<FloatMenuOption> list = new List<FloatMenuOption>();
                //    foreach (string pawnName in tmpPawns)
                //    {
                //        string text = pawnName;
                //        FloatMenuOption item = new FloatMenuOption(text, delegate
                //        {
                //            if (pawnName != pawnMasterName)
                //            {
                //                golem_pawn.Golem.pawnMaster = TM_Calc.GolemancersInFaction(golem_pawn.Faction).FirstOrDefault((Pawn p) => p.LabelShort == pawnName);
                //            }
                //            if (pawnName == "None")
                //            {
                //                golem_pawn.Golem.pawnMaster = null;
                //            }
                //        });
                //        list.Add(item);
                //    }
                //    Find.WindowStack.Add(new FloatMenu(list));
                //}
                //TooltipHandler.TipRegion(rectPawnMaster, "TM_GolemMasterDesc".Translate());
                num += 2;
                Rect rowButtons = GetRowRect(rect2, num, 10);
                float halfBtnW = (rowButtons.width - 8f) * 0.5f;
                if (Widgets.ButtonText(new Rect(rowButtons.x, rowButtons.y, halfBtnW, rowButtons.height),
                    GolemComponentOrderPlanner.Tr("TM_GolemGrimoire_Title", "Golem Grimoire"), true, false, true))
                {
                    Window_GolemGrimoire.OpenFor(golem_pawn);
                }
                abilityOptions = Widgets.ButtonText(new Rect(rowButtons.x + halfBtnW + 8f, rowButtons.y, halfBtnW, rowButtons.height),
                    "TM_GolemAbilitiesButton".Translate(), true, false, true);
                if (abilityOptions)
                {
                    GolemAbilitiesWindow newWindow = new GolemAbilitiesWindow();
                    newWindow.cg = golem_pawn.Golem;
                    Find.WindowStack.Add(newWindow);
                }
                num += 2;
                Rect rectAllowedAreas = GetRowRect(rect2, num);
                rectAllowedAreas.width = rect2.width / 2.2f;               
                AreaAllowedGUI.DoAllowedAreaSelectors(rectAllowedAreas, golem_pawn);
                TooltipHandler.TipRegion(rectAllowedAreas, "TM_GolemAssignArea".Translate());
                num += 2;
                Rect rectFollowMaster = GetRowRect(rectAllowedAreas, num);
                rectFollowMaster.width = rect2.width / 2.2f;
                Widgets.CheckboxLabeled(rectFollowMaster, "TM_GolemFollowsMaster".Translate(), ref golem_pawn.Golem.followsMaster, false);
                TooltipHandler.TipRegion(rectFollowMaster, "TM_GolemFollowsMasterDesc".Translate());
                Rect rectFollowMasterDrafted = rectFollowMaster;
                rectFollowMasterDrafted.x += rectFollowMasterDrafted.width + 34f;
                Widgets.CheckboxLabeled(rectFollowMasterDrafted, "TM_GolemDraftedFollow".Translate(), ref golem_pawn.Golem.followsMasterDrafted, false);
                TooltipHandler.TipRegion(rectFollowMasterDrafted, "TM_GolemDraftedFollowDesc".Translate());
                num += 2;
                Rect rectShowDormantPos = GetRowRect(rect2, num);
                rectShowDormantPos.width = rect2.width / 2.2f;
                Widgets.CheckboxLabeled(rectShowDormantPos, "TM_GolemShowDormant".Translate(), ref golem_pawn.showDormantPosition, false);
                TooltipHandler.TipRegion(rectShowDormantPos, "TM_GolemShowDormantDesc".Translate());
                Rect rectRestrictedAggression = rectShowDormantPos;
                rectRestrictedAggression.x += rectRestrictedAggression.width + 34f;
                Widgets.CheckboxLabeled(rectRestrictedAggression, "TM_GolemRestrictedAggression".Translate(), ref golem_pawn.Golem.checkThreatPath, false);
                TooltipHandler.TipRegion(rectRestrictedAggression, "TM_GolemRestrictedAggressionDesc".Translate());
                num += 2;

                Rect rectStayDormant = GetRowRect(rect2, num);
                Widgets.CheckboxLabeled(rectStayDormant, "TM_GolemDormantWhenUpgrading".Translate(), ref golem_pawn.Golem.remainDormantWhenUpgrading, false);
                TooltipHandler.TipRegion(rectStayDormant, "TM_GolemDormantWhenUpgradingDesc".Translate());
                num += 2;
                Rect rectUseAbilitiesDormant = GetRowRect(rect2, num);
                Widgets.CheckboxLabeled(rectUseAbilitiesDormant, "TM_GolemUseAbilitiesWhileDormant".Translate(), ref golem_pawn.Golem.useAbilitiesWhenDormant, false);
                TooltipHandler.TipRegion(rectUseAbilitiesDormant, "TM_GolemUseAbilitiesWhileDormantDesc".Translate());
                num += 2;

                Rect rectThreatRange = GetRowRect(rect2, num);
                golem_pawn.Golem.threatRange = Widgets.HorizontalSlider(rectThreatRange, golem_pawn.Golem.threatRange, 0f, 100f, false, "TM_GolemThreatRange".Translate() + " " + golem_pawn.Golem.threatRange.ToString("N"), "0", "100", 1f);
                TooltipHandler.TipRegion(rectThreatRange, "TM_GolemThreatRangeDesc".Translate());
                num += 2;

                Rect rectAbilityMinimum = GetRowRect(rect2, num);
                golem_pawn.Golem.minEnergyPctForAbilities = Widgets.HorizontalSlider(rectAbilityMinimum, golem_pawn.Golem.minEnergyPctForAbilities, 0f, 1f, false, "TM_GolemAbilityMinimum".Translate() + " " + golem_pawn.Golem.minEnergyPctForAbilities.ToString("P2"), "0%", "100%", .01f);
                TooltipHandler.TipRegion(rectAbilityMinimum, "TM_GolemAbilityMinimumDesc".Translate());
                num += 2;

                Rect rectRestMinimum = GetRowRect(rect2, num);
                golem_pawn.Golem.energyPctShouldRest = Widgets.HorizontalSlider(rectRestMinimum, golem_pawn.Golem.energyPctShouldRest, 0f, 1f, false, "TM_GolemRestMinimum".Translate() + " " + golem_pawn.Golem.energyPctShouldRest.ToString("P2"), "0%", "100%", .01f);
                TooltipHandler.TipRegion(rectRestMinimum, "TM_GolemRestMinimumDesc".Translate());
                num += 2;

                Rect rectAwakeMinimum = GetRowRect(rect2, num);
                golem_pawn.Golem.energyPctShouldAwaken = Widgets.HorizontalSlider(rectAwakeMinimum, golem_pawn.Golem.energyPctShouldAwaken, .1f, 1f, false, "TM_GolemAwakenMinimum".Translate() + " " + TM_GolemUtility.ShouldAwkenString(golem_pawn.Golem.energyPctShouldAwaken), "10%", "100%", .01f);
                TooltipHandler.TipRegion(rectAwakeMinimum, "TM_GolemAwakenMinimumDesc".Translate());
                num += 2;

                Rect rectUpgradeLabel = GetRowRect(rect2, num, 10);
                string upgrades = "TM_UpgradesVerbatum".Translate();
                Widgets.Label(rectUpgradeLabel, upgrades);
                Widgets.DrawLineHorizontal(rectUpgradeLabel.x, rectUpgradeLabel.yMax-10, rect.width);
                num++;                
                Text.Font = GameFont.Tiny;
                Rect rectUpgrades = GetRowRect(rect2, num);                
                foreach(TM_GolemUpgrade gu in installedUpgrades)
                {                    
                    if (Extended.GolemUpgradeList.Shows(gu) && gu.golemUpgradeDef.maxLevel > 0)
                    {
                        Rect rectZ = GetRowRect(rect2, num);
                        GUI.color = Color.white;
                        if (gu.currentLevel == gu.golemUpgradeDef.maxLevel)
                        {
                            GUI.color = Color.cyan;
                        }
                        if(!gu.enabled)
                        {
                            GUI.color = Color.red;
                        }

                        upgrades = gu.golemUpgradeDef.label + ": " + gu.currentLevel + "/" + gu.golemUpgradeDef.maxLevel;
                        Widgets.Label(rectZ, upgrades);
                        TooltipHandler.TipRegion(rectZ, gu.golemUpgradeDef.description);
                        num++;
                    }
                }
                GUI.EndScrollView();
                Text.Font = GameFont.Small;
                GUI.color = Color.white;
                Text.Anchor = TextAnchor.UpperLeft;
            }
        }

        private void DrawSubTabs()
        {
            Rect tabBar = new Rect(17f, 17f, WinSize.x - 34f, 28f);
            float tabWidth = (tabBar.width - 6f) / 2f;
            if (Widgets.ButtonText(new Rect(tabBar.x, tabBar.y, tabWidth, tabBar.height),
                "TM_GolemSettingsTab".Translate(), true, selectedSubTab == 0, true))
            {
                selectedSubTab = 0;
                scrollPosition = Vector2.zero;
            }
            if (Widgets.ButtonText(new Rect(tabBar.x + tabWidth + 6f, tabBar.y, tabWidth, tabBar.height),
                "TM_GolemWorkPrioritiesTab".Translate(), true, selectedSubTab == 1, true))
            {
                selectedSubTab = 1;
                scrollPosition = Vector2.zero;
            }
        }

        private void DrawWorkPriorities(TMPawnGolem golem)
        {
            List<TM_GolemDef.GolemWorkTypes> workTypes = golem.GolemDef?.golemWorkTypes;
            Pawn_WorkSettings workSettings = golem.workSettings;
            if (workSettings != null)
            {
                Extended.GolemWorkFix.EnsureTableSize(workSettings);
            }

            Rect rect = new Rect(17f, 48f, WinSize.x - 34f, WinSize.y - 68f);
            int rowCount = workTypes?.Count ?? 0;
            float contentHeight = Math.Max(rect.height, 40f + rowCount * 34f);
            Rect viewRect = new Rect(0f, 0f, rect.width - 16f, contentHeight);
            scrollPosition = GUI.BeginScrollView(rect, scrollPosition, viewRect, false, true);

            Text.Font = GameFont.Medium;
            Widgets.Label(new Rect(0f, 0f, viewRect.width, 30f), "TM_GolemWorkPrioritiesTab".Translate());
            Text.Font = GameFont.Small;

            if (workTypes == null || workTypes.Count == 0)
            {
                Widgets.Label(new Rect(0f, 36f, viewRect.width, 28f), "TM_GolemNoWorkTypes".Translate());
            }
            else
            {
                HashSet<WorkTypeDef> drawnWorkTypes = new HashSet<WorkTypeDef>();
                float y = 36f;
                foreach (TM_GolemDef.GolemWorkTypes workType in workTypes)
                {
                    WorkTypeDef def = workType?.workTypeDef;
                    if (def == null || !drawnWorkTypes.Add(def)) continue;

                    bool available = WorkTypeAvailable(workTypes, def, golem.Golem.Upgrades);
                    Rect row = new Rect(0f, y, viewRect.width, 30f);
                    Widgets.Label(new Rect(row.x, row.y, 150f, row.height), def.pawnLabel);
                    if (available && workSettings != null)
                    {
                        int priority = workSettings.GetPriority(def);
                        Rect sliderRect = new Rect(row.x + 154f, row.y, row.width - 194f, row.height);
                        int newPriority = Mathf.RoundToInt(Widgets.HorizontalSlider(sliderRect,
                            priority, 0f, 4f, false, null, "0", "4", 1f));
                        if (newPriority != priority)
                        {
                            workSettings.SetPriority(def, newPriority);
                        }
                        Widgets.Label(new Rect(row.xMax - 36f, row.y, 36f, row.height),
                            newPriority == 0 ? "TM_GolemWorkPriorityOff".Translate() : newPriority.ToString());
                    }
                    else
                    {
                        Widgets.Label(new Rect(row.x + 154f, row.y, row.width - 154f, row.height),
                            "TM_GolemWorkTypeUnavailable".Translate());
                    }
                    y += 34f;
                }
            }

            GUI.EndScrollView();
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;
        }

        private static bool WorkTypeAvailable(List<TM_GolemDef.GolemWorkTypes> workTypes, WorkTypeDef workTypeDef,
            List<TM_GolemUpgrade> upgrades)
        {
            foreach (TM_GolemDef.GolemWorkTypes workType in workTypes)
            {
                if (workType?.workTypeDef != workTypeDef || !workType.enabled) continue;
                if (!workType.requiresUpgrade) return true;
                if (upgrades == null || workType.golemUpgradeDef == null) continue;
                foreach (TM_GolemUpgrade upgrade in upgrades)
                {
                    if (upgrade?.golemUpgradeDef == workType.golemUpgradeDef && upgrade.currentLevel > 0) return true;
                }
            }
            return false;
        }

        public static Rect GetRowRect(Rect inRect, int row, float addedHeight = 0f)
        {
            float y = 18f * (float)row;
            Rect result = new Rect(inRect.x, y, inRect.width, 18f + addedHeight);
            return result;
        }
    }
}
