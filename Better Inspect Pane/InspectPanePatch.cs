using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;

namespace ASQBetterInspectPane
{
	// Token: 0x0200000F RID: 15
	[NullableContext(1)]
	[Nullable(0)]
	[HarmonyPatch(typeof(InspectPaneFiller), "DoPaneContentsFor")]
	[StaticConstructorOnStartup]
	public static class InspectPanePatch
	{
		// Token: 0x06000053 RID: 83 RVA: 0x00004B78 File Offset: 0x00002D78
		public static bool Prefix(ISelectable sel, Rect rect)
		{
			InspectPanePatch.currentFrame = Time.frameCount;
			Thing thing;
			WorldObject worldObject;
			Zone zone;
			if (!InspectPanePatch.ShouldDrawCustomPane(sel, out thing, out worldObject, out zone))
			{
				return true;
			}
			if (thing != null)
			{
				InspectPanePatch.RefreshCompCache(thing, thing as ThingWithComps);
				CompPower compPower = InspectPanePatch.cachedPower;
				InspectPanePatch.RefreshGridCache((compPower != null) ? compPower.PowerNet : null);
			}
			Pawn cachePawn = thing as Pawn;
			if (cachePawn != null)
			{
				InspectPanePatch.RefreshPawnNeedCache(cachePawn);
			}
			if (zone != null)
			{
				InspectPanePatch.RefreshZoneCache(zone);
			}
			if (sel is Zone_Stockpile || sel is Building_Storage || sel is Building_Bookcase)
			{
				InspectPanePatch.RefreshStorageCache(sel);
			}
			Widgets.BeginGroup(rect);
			try
			{
				float rowSpacing = MyModTemplateSettings.rowSpacing;
				float y = InspectPanePatch.DrawSeparator(rect.width, rowSpacing) + rowSpacing;
				Pawn pawn = thing as Pawn;
				if (pawn != null && MyModTemplateSettings.enablePawnPolicyRow)
				{
					bool policyRowDrawn;
					y = InspectPanePatch.DrawPawnPolicyRow(rect, pawn, y, out policyRowDrawn);
					if (policyRowDrawn)
					{
						y += rowSpacing;
					}
				}
				Pawn jobPawn = thing as Pawn;
				string currentJobLine = "";
				string nextJobLine = "";
				bool flag = jobPawn != null && InspectPanePatch.TryGetPawnJobLines(jobPawn, out currentJobLine, out nextJobLine);
				bool jobBelowInfo = flag && MyModTemplateSettings.pawnJobAreaBelowInspectText;
				InspectPanePatch.PawnJobLayout jobLayout = flag ? InspectPanePatch.MeasurePawnJobLayout(rect, jobBelowInfo, currentJobLine, nextJobLine) : default(InspectPanePatch.PawnJobLayout);
				float jobReservedHeight = jobBelowInfo ? InspectPanePatch.CalcPawnJobBlockHeight(jobLayout) : 0f;
				bool skillDrawn = false;
				Pawn pawnContent = thing as Pawn;
				bool anyBars;
				if (pawnContent != null)
				{
					y = InspectPanePatch.DrawPawnContentBlock(rect, pawnContent, y, out anyBars, out skillDrawn);
				}
				else if (thing != null)
				{
					y = InspectPanePatch.DrawBarBlock(rect, thing, y, out anyBars);
				}
				else if (worldObject != null)
				{
					y = InspectPanePatch.DrawWorldObjectBarBlock(rect, worldObject, y, out anyBars);
				}
				else
				{
					y = InspectPanePatch.DrawZoneBarBlock(rect, zone, y, out anyBars);
				}
				bool jobAbove = flag && !jobBelowInfo;
				if (jobAbove)
				{
					y = InspectPanePatch.DrawPawnJobBlock(rect, y, anyBars || skillDrawn, jobLayout);
				}
				if (anyBars || skillDrawn || jobAbove)
				{
					y = InspectPanePatch.DrawSeparator(rect.width, y);
				}
				Rect info = rect.AtZero();
				info.yMin = y;
				info.yMax = Mathf.Max(y, rect.height - jobReservedHeight);
				if (MyModTemplateSettings.overrideInspectString)
				{
					InspectPanePatch.DrawInspectStringFor(sel, info);
				}
				else
				{
					InspectPaneFiller.DrawInspectStringFor(sel, info);
				}
				if (jobBelowInfo)
				{
					InspectPanePatch.DrawPawnJobBlockBelow(rect, info.yMax, jobLayout);
				}
				if (Mouse.IsOver(rect))
				{
					Rect rect2 = new Rect(rect.width - 16f - 2f, rect.height - 16f - 2f, 16f, 16f);
					if (Widgets.ButtonImage(rect2, InspectPanePatch.SettingsIconTex, true, null))
					{
						Find.WindowStack.Add(new Dialog_MyModSettings());
					}
					TooltipHandler.TipRegionByKey(rect2, "BetterInspectPane.OpenSettingsTip");
				}
			}
			finally
			{
				Widgets.EndGroup();
			}
			return false;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00004E1C File Offset: 0x0000301C
		[NullableContext(2)]
		internal static bool ShouldDrawCustomPane(ISelectable sel, out Thing thing, out WorldObject worldObject, out Zone zone)
		{
			thing = (sel as Thing);
			worldObject = (sel as WorldObject);
			zone = (sel as Zone);
			return MyModTemplateSettings.enabled && ((thing is Pawn && MyModTemplateSettings.enablePawns) || (thing != null && !(thing is Pawn) && !thing.def.onlyShowInspectString) || (worldObject != null && MyModTemplateSettings.enableWorldObjects) || (zone != null && MyModTemplateSettings.enableZones));
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00004E94 File Offset: 0x00003094
		private static float DrawSeparator(float width, float y)
		{
			if (!MyModTemplateSettings.showSeparators)
			{
				return y;
			}
			Widgets.DrawBoxSolid(new Rect(0f, y, width, MyModTemplateSettings.separatorHeight), InspectPanePatch.SeparatorColor);
			return y + MyModTemplateSettings.separatorHeight;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00004EC4 File Offset: 0x000030C4
		private static float DrawPawnPolicyRow(Rect rect, Pawn pawn, float y, out bool drawn)
		{
			Pawn_FoodRestrictionTracker foodTracker = pawn.foodRestriction;
			Pawn_OutfitTracker outfitTracker = pawn.outfits;
			Pawn_PlayerSettings playerSettings = pawn.playerSettings;
			Pawn_TimetableTracker timetable = pawn.timetable;
			InspectPanePatch.RefreshPolicyRowCache(pawn);
			bool brBasicKnown = BoundedRationalityReflection.IsBasicKnown(pawn);
			FoodPolicy foodPolicy = (foodTracker != null) ? foodTracker.CurrentFoodPolicy : null;
			bool foodApplicable = foodPolicy != null && brBasicKnown;
			bool timetableApplicable = timetable != null && !pawn.IsPrisonerOfColony && brBasicKnown;
			ApparelPolicy outfitPolicy = (outfitTracker != null) ? outfitTracker.CurrentApparelPolicy : null;
			bool outfitApplicable = outfitPolicy != null && brBasicKnown;
			bool areaApplicable = playerSettings != null && playerSettings.SupportsAllowedAreas && pawn.Faction == Faction.OfPlayer && pawn.HostFaction == null && (!pawn.IsMutant || pawn.mutant.Def.respectsAllowedArea) && BoundedRationalityReflection.IsAreaKnown(pawn);
			MechanitorControlGroup mechControlGroup = InspectPanePatch.cachedPolicyRowControlGroup;
			bool controlGroupApplicable = false;
			if (mechControlGroup != null)
			{
				Pawn_MechanitorTracker tracker2 = mechControlGroup.Tracker;
				controlGroupApplicable = (!((tracker2 != null) ? tracker2.controlGroups : null).NullOrEmpty<MechanitorControlGroup>() && BoundedRationalityReflection.IsBasicKnown(pawn));
			}
			bool trainingApplicable = InspectPanePatch.cachedPolicyRowTrainingLabel != null && BoundedRationalityReflection.IsBasicKnown(pawn);
			int count = ((foodApplicable > false) + (timetableApplicable > false) + (outfitApplicable > false) + (areaApplicable > false) + (controlGroupApplicable > false) + (trainingApplicable > false)) ? 1 : 0;
			if (count == 0)
			{
				drawn = false;
				return y;
			}
			drawn = true;
			float gap = MyModTemplateSettings.pawnColumnGap;
			float cellWidth = (rect.width - gap * (float)(count - 1)) / (float)count;
			float rowHeight = Mathf.Ceil(Mathf.Max(MyModTemplateSettings.policyRowHeight, MyModTemplateSettings.BarTextLineHeight(MyModTemplateSettings.policyRowFontSize, MyModTemplateSettings.pawnPolicyRowUseTinyFont)));
			float x = 0f;
			if (foodApplicable)
			{
				Pawn_FoodRestrictionTracker tracker = foodTracker;
				Action <>9__2;
				InspectPanePatch.DrawPolicyCell(new Rect(x, y, cellWidth, rowHeight), "BetterInspectPane.PolicyRow.Food", foodPolicy.label, null, delegate(Rect _)
				{
					List<FloatMenuOption> options = new List<FloatMenuOption>();
					foreach (FoodPolicy policy in Current.Game.foodRestrictionDatabase.AllFoodRestrictions)
					{
						FoodPolicy captured = policy;
						options.Add(new FloatMenuOption(policy.label, delegate()
						{
							tracker.CurrentFoodPolicy = captured;
						}, MenuOptionPriority.Default, null, null, 0f, null, null, true, 0));
					}
					List<FloatMenuOption> list = options;
					string label = "AssignTabEdit".Translate();
					Action action;
					if ((action = <>9__2) == null)
					{
						action = (<>9__2 = delegate()
						{
							Find.WindowStack.Add(new Dialog_ManageFoodPolicies(tracker.CurrentFoodPolicy));
						});
					}
					list.Add(new FloatMenuOption(label, action, MenuOptionPriority.Default, null, null, 0f, null, null, true, 0));
					Find.WindowStack.Add(new FloatMenu(options));
				}, null);
				x += cellWidth + gap;
			}
			if (timetableApplicable)
			{
				TimeAssignmentDef assignment = timetable.CurrentAssignment;
				InspectPanePatch.DrawPolicyCell(new Rect(x, y, cellWidth, rowHeight), "BetterInspectPane.PolicyRow.Timetable", assignment.LabelCap, assignment.ColorTexture, delegate(Rect _)
				{
					InspectPanePatch.OpenScheduleTab();
				}, null);
				x += cellWidth + gap;
			}
			if (outfitApplicable)
			{
				Pawn_OutfitTracker tracker = outfitTracker;
				bool lodger = pawn.IsQuestLodger();
				string outfitValue = lodger ? "Unchangeable".Translate() : outfitPolicy.label;
				Action <>9__6;
				InspectPanePatch.DrawPolicyCell(new Rect(x, y, cellWidth, rowHeight), "BetterInspectPane.PolicyRow.Outfit", outfitValue, null, lodger ? null : new Action<Rect>(delegate(Rect _)
				{
					List<FloatMenuOption> options = new List<FloatMenuOption>();
					foreach (ApparelPolicy policy in Current.Game.outfitDatabase.AllOutfits)
					{
						ApparelPolicy captured = policy;
						options.Add(new FloatMenuOption(policy.label, delegate()
						{
							tracker.CurrentApparelPolicy = captured;
						}, MenuOptionPriority.Default, null, null, 0f, null, null, true, 0));
					}
					List<FloatMenuOption> list = options;
					string label = "AssignTabEdit".Translate();
					Action action;
					if ((action = <>9__6) == null)
					{
						action = (<>9__6 = delegate()
						{
							Find.WindowStack.Add(new Dialog_ManageApparelPolicies(tracker.CurrentApparelPolicy));
						});
					}
					list.Add(new FloatMenuOption(label, action, MenuOptionPriority.Default, null, null, 0f, null, null, true, 0));
					Find.WindowStack.Add(new FloatMenu(options));
				}), null);
				x += cellWidth + gap;
			}
			if (controlGroupApplicable)
			{
				MechanitorControlGroup currentGroup = mechControlGroup;
				InspectPanePatch.DrawPolicyCell(new Rect(x, y, cellWidth, rowHeight), "BetterInspectPane.PolicyRow.ControlGroup", currentGroup.Index.ToString(), null, delegate(Rect _)
				{
					InspectPanePatch.OpenMechControlGroupMenu(pawn, currentGroup);
				}, null);
				x += cellWidth + gap;
			}
			if (trainingApplicable)
			{
				InspectPanePatch.DrawPolicyCell(new Rect(x, y, cellWidth, rowHeight), "BetterInspectPane.PolicyRow.Training", InspectPanePatch.cachedPolicyRowTrainingLabel, null, delegate(Rect _)
				{
					InspectPanePatch.OpenTrainingTab();
				}, null);
				x += cellWidth + gap;
			}
			if (areaApplicable)
			{
				Pawn_PlayerSettings settings = playerSettings;
				Area currentArea = settings.AreaRestrictionInPawnCurrentMap;
				Texture2D areaTex = (currentArea != null) ? currentArea.ColorTexture : BaseContent.GreyTex;
				Action<Area> <>9__11;
				InspectPanePatch.DrawPolicyCell(new Rect(x, y, cellWidth, rowHeight), "BetterInspectPane.PolicyRow.Area", AreaUtility.AreaAllowedLabel(pawn), areaTex, delegate(Rect _)
				{
					Action<Area> selAction;
					if ((selAction = <>9__11) == null)
					{
						selAction = (<>9__11 = delegate(Area a)
						{
							settings.AreaRestrictionInPawnCurrentMap = a;
						});
					}
					AreaUtility.MakeAllowedAreaListFloatMenu(selAction, true, true, pawn.MapHeld);
				}, delegate
				{
					Area areaRestrictionInPawnCurrentMap = settings.AreaRestrictionInPawnCurrentMap;
					if (areaRestrictionInPawnCurrentMap == null)
					{
						return;
					}
					areaRestrictionInPawnCurrentMap.MarkForDraw();
				});
			}
			y += rowHeight;
			if (!MyModTemplateSettings.showSeparators)
			{
				return y;
			}
			return InspectPanePatch.DrawSeparator(rect.width, y + MyModTemplateSettings.rowSpacing);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000052FE File Offset: 0x000034FE
		private static Rect SnapRectToWholePixels(Rect rect)
		{
			return Rect.MinMaxRect(Mathf.Round(rect.xMin), Mathf.Round(rect.yMin), Mathf.Round(rect.xMax), Mathf.Round(rect.yMax));
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00005338 File Offset: 0x00003538
		[NullableContext(2)]
		private static void DrawPolicyCell(Rect cellRect, [Nullable(1)] string titleKey, [Nullable(1)] string value, Texture2D fillTex, Action<Rect> onCell, Action hover = null)
		{
			string str = titleKey.Translate();
			Widgets.DrawBoxSolid(cellRect, MyModTemplateSettings.emptyColor);
			if (fillTex != null)
			{
				Widgets.FillableBar(cellRect, 1f, fillTex, null, false);
			}
			bool mouseOver = Mouse.IsOver(cellRect);
			if (mouseOver)
			{
				if (hover != null)
				{
					hover();
				}
				Widgets.DrawBox(InspectPanePatch.SnapRectToWholePixels(cellRect), 1, null);
			}
			Rect textRect = new Rect(cellRect.x + 4f, cellRect.y - 4f, cellRect.width - 4f, cellRect.height + 8f);
			string text = str + value;
			GUI.color = Color.white;
			bool prevWordWrap = Text.WordWrap;
			Text.WordWrap = false;
			Text.Anchor = TextAnchor.MiddleLeft;
			using (new FontSizeScope(MyModTemplateSettings.policyRowFontSize, MyModTemplateSettings.pawnPolicyRowUseTinyFont))
			{
				Widgets.Label(textRect, text.Truncate(Mathf.Max(1f, textRect.width), null));
			}
			Text.Anchor = TextAnchor.UpperLeft;
			Text.WordWrap = prevWordWrap;
			if (onCell != null && Widgets.ButtonInvisible(cellRect, true))
			{
				onCell(cellRect);
			}
			if (mouseOver)
			{
				TooltipHandler.TipRegion(cellRect, text);
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00005474 File Offset: 0x00003674
		private static void RefreshPolicyRowCache(Pawn pawn)
		{
			if (!InspectPanePatch.NeedsFrameRefresh<Pawn>(ref InspectPanePatch.cachedPolicyRowPawn, ref InspectPanePatch.cachedPolicyRowRefreshFrame, pawn, 30))
			{
				return;
			}
			InspectPanePatch.cachedPolicyRowControlGroup = null;
			InspectPanePatch.cachedPolicyRowTrainingLabel = null;
			try
			{
				if (ModsConfig.BiotechActive && pawn.IsColonyMech)
				{
					InspectPanePatch.cachedPolicyRowControlGroup = pawn.GetMechControlGroup();
				}
			}
			catch (Exception ex)
			{
				InspectPanePatch.cachedPolicyRowControlGroup = null;
				Log.WarningOnce("ASQBetterInspectPane: 读取机械控制组失败，本次按无控制组处理。ex=" + ex.Message, 81752344);
			}
			try
			{
				if (pawn.training != null && pawn.Faction == Faction.OfPlayer && !pawn.RaceProps.hideTrainingTab && (!pawn.IsMutant || pawn.mutant.Def.tameable))
				{
					InspectPanePatch.cachedPolicyRowTrainingLabel = InspectPanePatch.BottomLearnedTrainingLabel(pawn);
				}
			}
			catch (Exception ex2)
			{
				InspectPanePatch.cachedPolicyRowTrainingLabel = null;
				Log.WarningOnce("ASQBetterInspectPane: 读取训练信息失败，本次按无训练处理。ex=" + ex2.Message, 81752345);
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000556C File Offset: 0x0000376C
		private static void OpenMechControlGroupMenu(Pawn mech, MechanitorControlGroup currentGroup)
		{
			Pawn_MechanitorTracker tracker = currentGroup.Tracker;
			List<MechanitorControlGroup> groups = (tracker != null) ? tracker.controlGroups : null;
			if (groups == null || groups.Count == 0)
			{
				return;
			}
			try
			{
				List<FloatMenuOption> options = new List<FloatMenuOption>(groups.Count);
				for (int i = 0; i < groups.Count; i++)
				{
					MechanitorControlGroup group = groups[i];
					if (group == currentGroup)
					{
						options.Add(new FloatMenuOption("CannotAssignMechToControlGroup".Translate(group.LabelIndexWithWorkMode) + ": " + "AssignMechAlreadyAssigned".Translate(), null, MenuOptionPriority.Default, null, null, 0f, null, null, true, 0));
					}
					else
					{
						MechanitorControlGroup captured = group;
						options.Add(new FloatMenuOption("AssignMechToControlGroup".Translate(group.LabelIndexWithWorkMode), delegate()
						{
							InspectPanePatch.AssignMechToControlGroup(mech, captured);
						}, MenuOptionPriority.Default, null, null, 0f, null, null, true, 0));
					}
				}
				Find.WindowStack.Add(new FloatMenu(options));
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 构建机械控制组菜单失败。ex=" + ex.Message, 81752346);
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000056C0 File Offset: 0x000038C0
		private static void AssignMechToControlGroup(Pawn mech, MechanitorControlGroup group)
		{
			try
			{
				group.Assign(mech);
				if (InspectPanePatch.cachedPolicyRowPawn == mech)
				{
					InspectPanePatch.cachedPolicyRowControlGroup = group;
				}
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 分配机械控制组失败。ex=" + ex.Message, 81752347);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00005714 File Offset: 0x00003914
		private static void OpenTrainingTab()
		{
			try
			{
				InspectPaneUtility.OpenTab(typeof(ITab_Pawn_Training));
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 打开训练标签页失败。ex=" + ex.Message, 81752348);
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00005760 File Offset: 0x00003960
		private static string BottomLearnedTrainingLabel(Pawn pawn)
		{
			Pawn_TrainingTracker training = pawn.training;
			if (training == null)
			{
				return "NoneLower".Translate();
			}
			List<TrainableDef> trainables = TrainableUtility.TrainableDefsInListOrder;
			for (int i = trainables.Count - 1; i >= 0; i--)
			{
				TrainableDef td = trainables[i];
				if (training.HasLearned(td))
				{
					bool visible;
					training.CanAssignToTrain(td, out visible);
					if (visible)
					{
						return td.LabelCap;
					}
				}
			}
			return "NoneLower".Translate();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000057DA File Offset: 0x000039DA
		private static void OpenScheduleTab()
		{
			if (InspectPanePatch.cachedScheduleTab == null)
			{
				InspectPanePatch.cachedScheduleTab = InspectPanePatch.ResolveScheduleTab();
			}
			if (InspectPanePatch.cachedScheduleTab == null)
			{
				return;
			}
			Find.MainTabsRoot.SetCurrentTab(InspectPanePatch.cachedScheduleTab, true);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00005808 File Offset: 0x00003A08
		[NullableContext(2)]
		private static MainButtonDef ResolveScheduleTab()
		{
			MainButtonDef def = DefDatabase<MainButtonDef>.GetNamed("Schedule", false);
			if (def != null)
			{
				return def;
			}
			foreach (MainButtonDef candidate in DefDatabase<MainButtonDef>.AllDefs)
			{
				if (candidate.tabWindowClass == typeof(MainTabWindow_Schedule))
				{
					return candidate;
				}
			}
			return null;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000587C File Offset: 0x00003A7C
		private static float DrawBarBlock(Rect rect, Thing thing, float y, out bool anyBars)
		{
			Pawn pawn = thing as Pawn;
			if (pawn != null)
			{
				List<InspectPanePatch.BarRowInfo> pawnBars = InspectPanePatch.CollectPawnBars(pawn);
				anyBars = (pawnBars.Count > 0);
				if (pawnBars.Count == 0)
				{
					return y;
				}
				int pawnColumns = MyModTemplateSettings.PawnLayoutColumns;
				if (pawnColumns != 1)
				{
					return InspectPanePatch.DrawBarsGrid(rect, pawnBars, y, pawnColumns, MyModTemplateSettings.pawnColumnGap, MyModTemplateSettings.pawnEvenSplitTwoBarRows);
				}
				return InspectPanePatch.DrawBarsSingleColumn(rect, pawnBars, y);
			}
			else
			{
				List<InspectPanePatch.BarRowInfo> bars = InspectPanePatch.CollectBars(thing);
				anyBars = (bars.Count > 0);
				if (bars.Count == 0)
				{
					return y;
				}
				int columns = MyModTemplateSettings.LayoutColumns;
				if (columns != 1)
				{
					return InspectPanePatch.DrawBarsGrid(rect, bars, y, columns, MyModTemplateSettings.columnGap, MyModTemplateSettings.evenSplitTwoBarRows);
				}
				return InspectPanePatch.DrawBarsSingleColumn(rect, bars, y);
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000591C File Offset: 0x00003B1C
		private static float DrawPawnContentBlock(Rect rect, Pawn pawn, float y, out bool anyBars, out bool skillDrawn)
		{
			List<InspectPanePatch.BarRowInfo> bars = InspectPanePatch.CollectPawnBars(pawn);
			anyBars = (bars.Count > 0);
			List<SkillRecord> skills = InspectPanePatch.CollectVisiblePawnSkills(pawn);
			skillDrawn = (skills != null);
			int columns = MyModTemplateSettings.PawnLayoutColumns;
			if (skills == null || !MyModTemplateSettings.pawnSkillSplitColumns)
			{
				if (anyBars)
				{
					y = ((columns == 1) ? InspectPanePatch.DrawBarsSingleColumn(rect, bars, y) : InspectPanePatch.DrawBarsGrid(rect, bars, y, columns, MyModTemplateSettings.pawnColumnGap, MyModTemplateSettings.pawnEvenSplitTwoBarRows));
				}
				if (skills != null)
				{
					y = InspectPanePatch.DrawPawnSkillBlock(rect, skills, y);
				}
				return y;
			}
			float ratio = Mathf.Clamp(MyModTemplateSettings.pawnSkillSplitRatio, 0.2f, 0.8f);
			float gap = Mathf.Max(0f, MyModTemplateSettings.pawnColumnGap);
			float leftWidth = (rect.width - gap) * ratio;
			float rightWidth = rect.width - gap - leftWidth;
			Rect leftRect = new Rect(rect.x, y, leftWidth, rect.height);
			Rect rightRect = new Rect(rect.x + leftWidth + gap, y, rightWidth, rect.height);
			float a = anyBars ? ((columns == 1) ? InspectPanePatch.DrawBarsSingleColumn(leftRect, bars, y) : InspectPanePatch.DrawBarsGrid(leftRect, bars, y, columns, MyModTemplateSettings.pawnColumnGap, MyModTemplateSettings.pawnEvenSplitTwoBarRows)) : y;
			float rightBottom = InspectPanePatch.DrawPawnSkillGrid(rightRect, skills, y, 2);
			return Mathf.Max(a, rightBottom) + MyModTemplateSettings.pawnSkillSpacing;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00005A4C File Offset: 0x00003C4C
		private static bool TryGetPawnJobLines(Pawn pawn, out string currentLine, out string nextLine)
		{
			currentLine = "";
			nextLine = "";
			if (!MyModTemplateSettings.enablePawnJobArea || !InspectPanePatch.ShouldShowPawnJobArea(pawn))
			{
				return false;
			}
			if (InspectPanePatch.cachedJobPawn == pawn && InspectPanePatch.cachedJobShowNext == MyModTemplateSettings.pawnJobShowNext && Time.frameCount - InspectPanePatch.cachedJobFrame < 15)
			{
				currentLine = InspectPanePatch.cachedJobCurrentLine;
				nextLine = InspectPanePatch.cachedJobNextLine;
				return InspectPanePatch.cachedJobHasContent;
			}
			InspectPanePatch.cachedJobPawn = pawn;
			InspectPanePatch.cachedJobShowNext = MyModTemplateSettings.pawnJobShowNext;
			InspectPanePatch.cachedJobFrame = Time.frameCount;
			string current = InspectPanePatch.CurrentActionReport(pawn);
			if (!current.NullOrEmpty())
			{
				currentLine = "BetterInspectPane.CurrentJobLabel".Translate(current);
			}
			if (MyModTemplateSettings.pawnJobShowNext)
			{
				string next = InspectPanePatch.NextActionReport(pawn);
				if (!next.NullOrEmpty())
				{
					nextLine = "BetterInspectPane.NextJobLabel".Translate(next);
				}
			}
			InspectPanePatch.cachedJobCurrentLine = currentLine;
			InspectPanePatch.cachedJobNextLine = nextLine;
			InspectPanePatch.cachedJobHasContent = (!currentLine.NullOrEmpty() || !nextLine.NullOrEmpty());
			return InspectPanePatch.cachedJobHasContent;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00005B4C File Offset: 0x00003D4C
		private static InspectPanePatch.PawnJobLayout MeasurePawnJobLayout(Rect rect, bool reserveSettingsButtonSpace, string currentLine, string nextLine)
		{
			float width = InspectPanePatch.JobAreaWidth(rect, reserveSettingsButtonSpace);
			if (InspectPanePatch.cachedJobLayoutPawn == InspectPanePatch.cachedJobPawn && InspectPanePatch.cachedJobLayoutFrame == InspectPanePatch.cachedJobFrame && Mathf.Abs(InspectPanePatch.cachedJobLayoutWidth - width) < 0.5f && InspectPanePatch.cachedJobLayoutFontSize == MyModTemplateSettings.pawnJobFontSize && InspectPanePatch.cachedJobLayoutReserveNext == MyModTemplateSettings.pawnJobReserveNextHeight)
			{
				return InspectPanePatch.cachedJobLayout;
			}
			InspectPanePatch.PawnJobLayout layout = default(InspectPanePatch.PawnJobLayout);
			layout.currentLine = InspectPanePatch.TruncatePawnJobLine(width, currentLine);
			layout.nextLine = InspectPanePatch.TruncatePawnJobLine(width, nextLine);
			bool hasCurrent = !currentLine.NullOrEmpty();
			bool hasNext = !nextLine.NullOrEmpty();
			string probeLine = hasCurrent ? currentLine : nextLine;
			float lineHeight = InspectPanePatch.CalcPawnJobLineHeight(width, probeLine);
			layout.currentHeight = lineHeight;
			layout.nextHeight = lineHeight;
			if (!hasNext && hasCurrent && MyModTemplateSettings.pawnJobShowNext && MyModTemplateSettings.pawnJobReserveNextHeight)
			{
				layout.reserveNext = true;
			}
			if (hasCurrent && (hasNext || layout.reserveNext))
			{
				layout.lineStep = InspectPanePatch.CalcPawnJobLineStep(width, probeLine, probeLine, lineHeight);
			}
			layout.hasContent = (hasCurrent || hasNext);
			InspectPanePatch.cachedJobLayoutPawn = InspectPanePatch.cachedJobPawn;
			InspectPanePatch.cachedJobLayoutFrame = InspectPanePatch.cachedJobFrame;
			InspectPanePatch.cachedJobLayoutWidth = width;
			InspectPanePatch.cachedJobLayoutFontSize = MyModTemplateSettings.pawnJobFontSize;
			InspectPanePatch.cachedJobLayoutReserveNext = MyModTemplateSettings.pawnJobReserveNextHeight;
			InspectPanePatch.cachedJobLayout = layout;
			return layout;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00005C88 File Offset: 0x00003E88
		private static bool ShouldShowPawnJobArea(Pawn pawn)
		{
			Faction faction = pawn.Faction;
			if (faction == null)
			{
				return true;
			}
			Faction player = Faction.OfPlayerSilentFail;
			if (player == null || faction == player)
			{
				return true;
			}
			FactionRelationKind factionRelationKind = faction.RelationKindWith(player);
			if (factionRelationKind != FactionRelationKind.Hostile)
			{
				return factionRelationKind != FactionRelationKind.Ally || MyModTemplateSettings.pawnJobShowForAllies;
			}
			return MyModTemplateSettings.pawnJobShowForEnemies;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00005CCC File Offset: 0x00003ECC
		private static float DrawPawnJobBlock(Rect rect, float y, bool separatorAbove, InspectPanePatch.PawnJobLayout layout)
		{
			if (separatorAbove)
			{
				if (MyModTemplateSettings.showSeparators)
				{
					y = InspectPanePatch.DrawSeparator(rect.width, y);
				}
				y += MyModTemplateSettings.rowSpacing;
			}
			y = InspectPanePatch.DrawPawnJobLines(rect, y, layout);
			return y + MyModTemplateSettings.rowSpacing;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00005D04 File Offset: 0x00003F04
		private static void DrawPawnJobBlockBelow(Rect rect, float y, InspectPanePatch.PawnJobLayout layout)
		{
			Rect area = new Rect(rect.x, y, InspectPanePatch.JobAreaWidth(rect, true), rect.height - y);
			if (MyModTemplateSettings.showSeparators)
			{
				y = InspectPanePatch.DrawSeparator(rect.width, y);
			}
			y += MyModTemplateSettings.rowSpacing;
			InspectPanePatch.DrawPawnJobLines(area, y, layout);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00005D58 File Offset: 0x00003F58
		private static float CalcPawnJobBlockHeight(InspectPanePatch.PawnJobLayout layout)
		{
			if (!layout.hasContent)
			{
				return 0f;
			}
			bool hasCurrent = !layout.currentLine.NullOrEmpty();
			bool hasNext = !layout.nextLine.NullOrEmpty();
			float height = 0f;
			if (MyModTemplateSettings.showSeparators)
			{
				height += MyModTemplateSettings.separatorHeight;
			}
			height += MyModTemplateSettings.rowSpacing;
			if (hasCurrent && (hasNext || layout.reserveNext))
			{
				height += layout.lineStep + MyModTemplateSettings.pawnJobLineGap + layout.nextHeight;
			}
			else if (hasCurrent)
			{
				height += layout.currentHeight;
			}
			else if (hasNext)
			{
				height += layout.nextHeight;
			}
			return height + 2f;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00005DF8 File Offset: 0x00003FF8
		private static float JobAreaWidth(Rect rect, bool reserveSettingsButtonSpace)
		{
			float reserved = reserveSettingsButtonSpace ? 18f : 0f;
			return Mathf.Max(1f, rect.width - reserved);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00005E28 File Offset: 0x00004028
		private static float CalcPawnJobLineHeight(float width, string text)
		{
			bool prevWordWrap = Text.WordWrap;
			Text.WordWrap = false;
			float result;
			try
			{
				using (new FontSizeScope(MyModTemplateSettings.pawnJobFontSize, false))
				{
					result = Text.CalcHeight(text, Mathf.Max(1f, width));
				}
			}
			finally
			{
				Text.WordWrap = prevWordWrap;
			}
			return result;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00005E94 File Offset: 0x00004094
		private static string TruncatePawnJobLine(float width, string text)
		{
			if (text.NullOrEmpty())
			{
				return "";
			}
			bool prevWordWrap = Text.WordWrap;
			Text.WordWrap = false;
			string result;
			try
			{
				using (new FontSizeScope(MyModTemplateSettings.pawnJobFontSize, false))
				{
					result = text.Truncate(Mathf.Max(1f, width), null);
				}
			}
			finally
			{
				Text.WordWrap = prevWordWrap;
			}
			return result;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00005F10 File Offset: 0x00004110
		private static float CalcPawnJobLineStep(float width, string first, string second, float secondHeight)
		{
			bool prevWordWrap = Text.WordWrap;
			Text.WordWrap = false;
			float result;
			try
			{
				using (new FontSizeScope(MyModTemplateSettings.pawnJobFontSize, false))
				{
					result = Text.CalcHeight(first + "\n" + second, Mathf.Max(1f, width)) - secondHeight;
				}
			}
			finally
			{
				Text.WordWrap = prevWordWrap;
			}
			return result;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00005F88 File Offset: 0x00004188
		private static float DrawPawnJobLines(Rect area, float y, InspectPanePatch.PawnJobLayout layout)
		{
			bool flag = !layout.currentLine.NullOrEmpty();
			bool hasNext = !layout.nextLine.NullOrEmpty();
			if (flag)
			{
				InspectPanePatch.DrawPawnJobLine(area, y, layout.currentLine, layout.currentHeight);
				if (!hasNext && !layout.reserveNext)
				{
					return y + layout.currentHeight;
				}
				float secondTop = y + layout.lineStep + MyModTemplateSettings.pawnJobLineGap;
				if (hasNext)
				{
					InspectPanePatch.DrawPawnJobLine(area, secondTop, layout.nextLine, layout.nextHeight);
				}
				return secondTop + layout.nextHeight;
			}
			else
			{
				if (hasNext)
				{
					InspectPanePatch.DrawPawnJobLine(area, y, layout.nextLine, layout.nextHeight);
					return y + layout.nextHeight;
				}
				return y;
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000602C File Offset: 0x0000422C
		private static void DrawPawnJobLine(Rect rect, float y, string text, float height)
		{
			bool prevWordWrap = Text.WordWrap;
			TextAnchor prevAnchor = Text.Anchor;
			Text.WordWrap = false;
			Text.Anchor = TextAnchor.UpperLeft;
			GUI.color = Color.white;
			try
			{
				using (new FontSizeScope(MyModTemplateSettings.pawnJobFontSize, false))
				{
					Widgets.BeginGroup(new Rect(rect.x, y, rect.width, height));
					try
					{
						Widgets.Label(new Rect(0f, 0f, rect.width, height), text);
					}
					finally
					{
						Widgets.EndGroup();
					}
				}
			}
			finally
			{
				Text.Anchor = prevAnchor;
				Text.WordWrap = prevWordWrap;
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000060EC File Offset: 0x000042EC
		[return: Nullable(2)]
		private static string CurrentActionReport(Pawn pawn)
		{
			string result;
			try
			{
				result = pawn.GetJobReport();
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 读取当前行动失败，已忽略。ex=" + ex.Message, 61728391);
				result = null;
			}
			return result;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00006134 File Offset: 0x00004334
		[return: Nullable(2)]
		private static string NextActionReport(Pawn pawn)
		{
			Pawn_JobTracker tracker = pawn.jobs;
			if (tracker == null || tracker.jobQueue.Count == 0)
			{
				return null;
			}
			string result;
			try
			{
				Job job = tracker.jobQueue[0].job;
				if (job == null)
				{
					result = null;
				}
				else
				{
					string report = job.GetReport(pawn).CapitalizeFirst();
					if (report.NullOrEmpty())
					{
						result = null;
					}
					else
					{
						int remaining = tracker.jobQueue.Count - 1;
						result = ((remaining > 0) ? (report + " (+" + remaining.ToString() + ")") : report);
					}
				}
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 读取下一个行动失败，已忽略。ex=" + ex.Message, 61728392);
				result = null;
			}
			return result;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000061F4 File Offset: 0x000043F4
		private static float DrawWorldObjectBarBlock(Rect rect, WorldObject wo, float y, out bool anyBars)
		{
			List<InspectPanePatch.BarRowInfo> bars = InspectPanePatch.CollectWorldObjectBars(wo);
			anyBars = (bars.Count > 0);
			if (bars.Count == 0)
			{
				return y;
			}
			int columns = MyModTemplateSettings.LayoutColumns;
			if (columns != 1)
			{
				return InspectPanePatch.DrawBarsGrid(rect, bars, y, columns, MyModTemplateSettings.columnGap, MyModTemplateSettings.evenSplitTwoBarRows);
			}
			return InspectPanePatch.DrawBarsSingleColumn(rect, bars, y);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00006244 File Offset: 0x00004444
		private static float DrawZoneBarBlock(Rect rect, Zone zone, float y, out bool anyBars)
		{
			List<InspectPanePatch.BarRowInfo> bars = InspectPanePatch.CollectZoneBars(zone);
			anyBars = (bars.Count > 0);
			if (bars.Count == 0)
			{
				return y;
			}
			int columns = MyModTemplateSettings.LayoutColumns;
			if (columns != 1)
			{
				return InspectPanePatch.DrawBarsGrid(rect, bars, y, columns, MyModTemplateSettings.columnGap, MyModTemplateSettings.evenSplitTwoBarRows);
			}
			return InspectPanePatch.DrawBarsSingleColumn(rect, bars, y);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00006294 File Offset: 0x00004494
		private static float DrawBarsSingleColumn(Rect rect, List<InspectPanePatch.BarRowInfo> bars, float y)
		{
			foreach (InspectPanePatch.BarRowInfo bar in bars)
			{
				y = InspectPanePatch.DrawBarRow(rect, y, bar);
			}
			return y;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000062E8 File Offset: 0x000044E8
		private static float DrawBarsGrid(Rect rect, List<InspectPanePatch.BarRowInfo> bars, float y, int columns, float gap, bool evenSplit)
		{
			List<ValueTuple<InspectPanePatch.BarRowInfo, int, int>> rowBars = InspectPanePatch.barGridRowScratch;
			rowBars.Clear();
			float rowHeight = 0f;
			int col = 0;
			bool rebalanceRows = evenSplit && columns >= 3;
			for (int i = 0; i < bars.Count; i++)
			{
				InspectPanePatch.BarRowInfo bar = bars[i];
				int w = InspectPanePatch.SpanBaseWidth(bar.span, columns);
				if (col + w > columns)
				{
					y = InspectPanePatch.DrawRow(rect, y, rowBars, rowHeight, columns, rebalanceRows, gap);
					rowBars.Clear();
					rowHeight = 0f;
					col = 0;
				}
				if (bar.span == MyModTemplateSettings.BarSpan.Adaptive)
				{
					if (i + 1 < bars.Count && InspectPanePatch.SpanBaseWidth(bars[i + 1].span, columns) <= columns - (col + 1))
					{
						w = 1;
					}
					else if (col == 0)
					{
						w = columns;
					}
					else if (rebalanceRows && col == 1)
					{
						w = 1;
					}
					else
					{
						w = columns - col;
					}
				}
				bool flag = rebalanceRows && bar.span == MyModTemplateSettings.BarSpan.Adaptive && col == 1;
				rowBars.Add(new ValueTuple<InspectPanePatch.BarRowInfo, int, int>(bar, col, w));
				rowHeight = Mathf.Max(rowHeight, bar.height);
				col += w;
				if (flag)
				{
					col = columns;
				}
			}
			if (rowBars.Count > 0)
			{
				y = InspectPanePatch.DrawRow(rect, y, rowBars, rowHeight, columns, rebalanceRows, gap);
			}
			return y;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000641C File Offset: 0x0000461C
		private static int SpanBaseWidth(MyModTemplateSettings.BarSpan span, int columns)
		{
			if (span == MyModTemplateSettings.BarSpan.FullRow)
			{
				return columns;
			}
			if (span != MyModTemplateSettings.BarSpan.TwoColumns)
			{
				return 1;
			}
			if (columns < 2)
			{
				return 1;
			}
			return 2;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00006434 File Offset: 0x00004634
		private static float DrawRow(Rect rect, float y, [TupleElementNames(new string[]
		{
			"bar",
			"col",
			"width"
		})] [Nullable(new byte[]
		{
			1,
			0
		})] List<ValueTuple<InspectPanePatch.BarRowInfo, int, int>> rowBars, float rowHeight, int columns, bool rebalance, float gap)
		{
			if (rebalance && rowBars.Count <= 2)
			{
				bool allSingle = true;
				using (List<ValueTuple<InspectPanePatch.BarRowInfo, int, int>>.Enumerator enumerator = rowBars.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Item3 != 1)
						{
							allSingle = false;
							break;
						}
					}
				}
				if (allSingle)
				{
					float halfW = (rect.width - gap) * 0.5f;
					for (int i = 0; i < rowBars.Count; i++)
					{
						InspectPanePatch.BarRowInfo bar = rowBars[i].Item1;
						float x = (float)i * (halfW + gap);
						float barY = y + (rowHeight - bar.height) * 0.5f;
						InspectPanePatch.DrawBarRow(new Rect(x, barY, halfW, bar.height), barY, bar);
					}
					return y + rowHeight + MyModTemplateSettings.rowSpacing;
				}
			}
			float colWidth = (rect.width - gap * (float)(columns - 1)) / (float)columns;
			foreach (ValueTuple<InspectPanePatch.BarRowInfo, int, int> valueTuple in rowBars)
			{
				InspectPanePatch.BarRowInfo bar2 = valueTuple.Item1;
				int col = valueTuple.Item2;
				int width = valueTuple.Item3;
				float x2 = (float)col * (colWidth + gap);
				float barWidth = (float)width * colWidth + (float)(width - 1) * gap;
				float barY2 = y + (rowHeight - bar2.height) * 0.5f;
				InspectPanePatch.DrawBarRow(new Rect(x2, barY2, barWidth, bar2.height), barY2, bar2);
			}
			return y + rowHeight + MyModTemplateSettings.rowSpacing;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000065C0 File Offset: 0x000047C0
		private static float DrawBarRow(Rect rect, float y, InspectPanePatch.BarRowInfo info)
		{
			float labelWidth = (MyModTemplateSettings.labelStyle == MyModTemplateSettings.LabelStyle.Embedded) ? 0f : MyModTemplateSettings.labelWidth;
			float valueWidth = (MyModTemplateSettings.barValueStyle == MyModTemplateSettings.BarValueStyle.Normal) ? MyModTemplateSettings.valueWidth : 0f;
			float fixedWidth = labelWidth + valueWidth;
			if (fixedWidth > rect.width && rect.width > 0f)
			{
				float scale = rect.width / fixedWidth;
				labelWidth *= scale;
				valueWidth *= scale;
			}
			float barWidth = Mathf.Max(0f, rect.width - labelWidth - valueWidth);
			Rect barRect = new Rect(rect.x + labelWidth, y, barWidth, info.height);
			Widgets.DrawBoxSolid(barRect, MyModTemplateSettings.emptyColor);
			InspectPanePatch.DrawBarFill(barRect, info.eased, info.color);
			Action<Rect> onBarDrawn = info.onBarDrawn;
			if (onBarDrawn != null)
			{
				onBarDrawn(barRect);
			}
			bool useTinyFont = MyModTemplateSettings.barUseTinyFont;
			int labelSize = Mathf.RoundToInt((float)MyModTemplateSettings.labelFontSize * info.fontScale);
			int valueSize = Mathf.RoundToInt((float)MyModTemplateSettings.valueFontSize * info.fontScale);
			float textRectHeight = Mathf.Max(info.height, 24f);
			textRectHeight = Mathf.Max(textRectHeight, MyModTemplateSettings.BarTextLineHeight(labelSize, useTinyFont));
			textRectHeight = Mathf.Max(textRectHeight, MyModTemplateSettings.BarTextLineHeight(valueSize, useTinyFont));
			float textRectY = y + (info.height - textRectHeight) * 0.5f;
			GUI.color = Color.white;
			bool prevWordWrap = Text.WordWrap;
			Text.WordWrap = false;
			if (MyModTemplateSettings.labelStyle == MyModTemplateSettings.LabelStyle.Embedded)
			{
				InspectPanePatch.DrawBarTextMasked(new Rect(barRect.x + MyModTemplateSettings.embedInsetLabel, textRectY + 1f, Mathf.Max(1f, barRect.width - 2f * MyModTemplateSettings.embedInsetLabel), textRectHeight), info.eased, info.label, TextAnchor.MiddleLeft, labelSize, MyModTemplateSettings.embedInsetLabel, info.whiteFont, -1f, useTinyFont);
			}
			else
			{
				Rect labelTextRect = new Rect(rect.x, textRectY, labelWidth, textRectHeight);
				Widgets.BeginGroup(labelTextRect);
				try
				{
					Text.Anchor = TextAnchor.MiddleLeft;
					using (new FontSizeScope(labelSize, useTinyFont))
					{
						Widgets.Label(labelTextRect.AtZero(), info.label);
					}
				}
				finally
				{
					Widgets.EndGroup();
				}
			}
			if (MyModTemplateSettings.barValueStyle == MyModTemplateSettings.BarValueStyle.Embedded)
			{
				InspectPanePatch.DrawBarTextMasked(new Rect(barRect.x + MyModTemplateSettings.embedInsetValue, textRectY + 1f, Mathf.Max(1f, barRect.width - 2f * MyModTemplateSettings.embedInsetValue), textRectHeight), info.eased, info.value, TextAnchor.MiddleRight, valueSize, MyModTemplateSettings.embedInsetValue, info.whiteFont, -1f, useTinyFont);
			}
			else if (MyModTemplateSettings.barValueStyle == MyModTemplateSettings.BarValueStyle.Normal)
			{
				Rect valueTextRect = new Rect(rect.x + rect.width - valueWidth, textRectY, valueWidth, textRectHeight);
				Widgets.BeginGroup(valueTextRect);
				try
				{
					Text.Anchor = TextAnchor.MiddleRight;
					using (new FontSizeScope(valueSize, useTinyFont))
					{
						Widgets.Label(valueTextRect.AtZero(), info.value);
					}
				}
				finally
				{
					Widgets.EndGroup();
				}
			}
			Text.WordWrap = prevWordWrap;
			Text.Anchor = TextAnchor.UpperLeft;
			if (MyModTemplateSettings.pawnBarTooltips && info.tooltipNeed != null && Mouse.IsOver(rect))
			{
				TooltipHandler.TipRegion(rect, new TipSignal(new Func<string>(info.tooltipNeed.GetTipString), rect.GetHashCode()));
			}
			return y + info.height + MyModTemplateSettings.rowSpacing;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00006930 File Offset: 0x00004B30
		private static void DrawBarFill(Rect barRect, float easedValue, Color solidColor)
		{
			float easedPx = barRect.width * Mathf.Clamp01(easedValue);
			if (easedPx > 0f)
			{
				Widgets.DrawBoxSolid(new Rect(barRect.x, barRect.y, easedPx, barRect.height), solidColor);
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00006978 File Offset: 0x00004B78
		private static void DrawBarTextMasked(Rect textRect, float easedValue, string text, TextAnchor anchor, int fontSize, float insetX, bool forceWhite = false, float maskLeftInset = -1f, bool useTinyFont = false)
		{
			if (string.IsNullOrEmpty(text) || textRect.width <= 0f)
			{
				return;
			}
			Widgets.BeginGroup(textRect);
			try
			{
				Rect full = textRect.AtZero();
				Text.Anchor = anchor;
				GUI.color = Color.white;
				using (new FontSizeScope(fontSize, useTinyFont))
				{
					float eased = Mathf.Clamp01(easedValue);
					if (forceWhite || eased < 1f)
					{
						Widgets.Label(full, text);
					}
					if (!forceWhite && eased > 0f)
					{
						float leftInset = (maskLeftInset >= 0f) ? maskLeftInset : insetX;
						float clipW = Mathf.Clamp((textRect.width + insetX + leftInset) * eased - leftInset, 0f, textRect.width);
						if (clipW > 0f)
						{
							Widgets.BeginGroup(new Rect(0f, 0f, clipW, textRect.height));
							try
							{
								GUI.color = Color.black;
								Widgets.Label(full, text);
							}
							finally
							{
								Widgets.EndGroup();
							}
							GUI.color = Color.white;
						}
					}
				}
			}
			finally
			{
				Widgets.EndGroup();
			}
			Text.Anchor = TextAnchor.UpperLeft;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00006AAC File Offset: 0x00004CAC
		private static Color GetHealthColor(float fillPct)
		{
			if (fillPct >= 0.95f)
			{
				return MyModTemplateSettings.fullColor;
			}
			if (fillPct <= 0.5f)
			{
				return MyModTemplateSettings.lowColor;
			}
			return MyModTemplateSettings.midColor;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00006AD0 File Offset: 0x00004CD0
		[return: Nullable(new byte[]
		{
			2,
			1
		})]
		private static List<SkillRecord> CollectVisiblePawnSkills(Pawn pawn)
		{
			if (!MyModTemplateSettings.pawnShowSkills || pawn.skills == null || !BoundedRationalityReflection.IsSkillsKnown(pawn))
			{
				return null;
			}
			List<SkillRecord> skills = InspectPanePatch.CollectVanillaSkills(pawn);
			skills.RemoveAll((SkillRecord skill) => !BoundedRationalityReflection.IsSkillKnown(skill));
			if (skills.Count == 0)
			{
				return null;
			}
			skills.SortByDescending((SkillRecord s) => s.def.listOrder);
			return skills;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00006B54 File Offset: 0x00004D54
		private static float DrawPawnSkillBlock(Rect rect, List<SkillRecord> skills, float y)
		{
			float spacing = MyModTemplateSettings.pawnSkillSpacing;
			if (MyModTemplateSettings.showSeparators)
			{
				y = InspectPanePatch.DrawSeparator(rect.width, y);
			}
			y += spacing;
			y = InspectPanePatch.DrawPawnSkillGrid(rect, skills, y, (int)MyModTemplateSettings.pawnSkillColumns);
			return y + spacing;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00006B94 File Offset: 0x00004D94
		private static float DrawPawnSkillGrid(Rect area, List<SkillRecord> skills, float y, int columns)
		{
			float colGap = MyModTemplateSettings.pawnSkillColumnGap;
			float rowGap = MyModTemplateSettings.pawnSkillRowGap;
			float barHeight = MyModTemplateSettings.pawnSkillBarHeight;
			float barSpace = area.width - colGap * (float)(columns - 1);
			int baseColWidth = Mathf.Max(1, Mathf.FloorToInt(barSpace / (float)columns));
			int extraPx = Mathf.Max(0, Mathf.FloorToInt(barSpace) - baseColWidth * columns);
			float rowHeight = barHeight + rowGap;
			int rows = (skills.Count + columns - 1) / columns;
			InspectPanePatch.skillBarVisuals.Clear();
			for (int i = 0; i < skills.Count; i++)
			{
				int row = i / columns;
				int col = i % columns;
				float width = (float)(baseColWidth + ((col < extraPx) ? 1 : 0));
				float x = area.x + (float)col * colGap + (float)(col * baseColWidth) + (float)Mathf.Min(col, extraPx);
				float rowY = y + (float)row * rowHeight;
				InspectPanePatch.SkillBarVisual visual;
				InspectPanePatch.PrepareSkillBarVisual(new Rect(x, rowY, width, barHeight), skills[i], out visual);
				InspectPanePatch.skillBarVisuals.Add(visual);
			}
			InspectPanePatch.DrawSkillBarLayers();
			return y + (float)rows * barHeight + (float)(rows - 1) * rowGap;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00006C94 File Offset: 0x00004E94
		private static List<SkillRecord> CollectVanillaSkills(Pawn pawn)
		{
			List<SkillRecord> result = InspectPanePatch.vanillaSkillsScratch;
			result.Clear();
			List<SkillRecord> records = pawn.skills.skills;
			for (int i = 0; i < InspectPanePatch.VanillaSkillDefs.Count; i++)
			{
				SkillDef def = InspectPanePatch.VanillaSkillDefs[i];
				if (def != null)
				{
					for (int j = 0; j < records.Count; j++)
					{
						if (records[j].def == def)
						{
							result.Add(records[j]);
							break;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00006D14 File Offset: 0x00004F14
		private static void PrepareSkillBarVisual(Rect barRect, SkillRecord skill, out InspectPanePatch.SkillBarVisual visual)
		{
			visual = default(InspectPanePatch.SkillBarVisual);
			visual.rect = barRect;
			visual.skill = skill;
			visual.plainText = MyModTemplateSettings.pawnSkillPlainText;
			visual.fill = (visual.plainText ? 0f : (MyModTemplateSettings.pawnSkillTotalProgress ? Mathf.Clamp01(((float)skill.Level + skill.XpProgressPercent) / 20f) : Mathf.Clamp01(skill.XpProgressPercent)));
			bool useTinyFont = MyModTemplateSettings.pawnSkillUseTinyFont;
			visual.useTinyFont = useTinyFont;
			int size = MyModTemplateSettings.pawnSkillFontSize;
			visual.size = size;
			float lineHeight = MyModTemplateSettings.BarTextLineHeight(size, useTinyFont);
			float textRectHeight = Mathf.Max(barRect.height, 24f);
			textRectHeight = Mathf.Max(textRectHeight, lineHeight);
			visual.textRectHeight = textRectHeight;
			visual.textRectY = barRect.y + (barRect.height - textRectHeight) * 0.5f;
			float inset = 3f;
			visual.inset = inset;
			Texture2D passionIcon = (MyModTemplateSettings.pawnSkillPassionStyle == MyModTemplateSettings.SkillPassionStyle.Icon) ? InspectPanePatch.PassionIconFor(skill) : null;
			visual.passionIcon = passionIcon;
			bool passionIconAfterName = passionIcon != null && MyModTemplateSettings.pawnSkillPassionIconAfterName;
			float labelLeft = inset;
			if (passionIcon != null && !passionIconAfterName)
			{
				labelLeft = 0f;
				float iconSize = Mathf.Max(1f, Mathf.Min(barRect.height, lineHeight));
				float iconY = barRect.y + (barRect.height - iconSize) * 0.5f;
				visual.leftIconRect = new Rect(barRect.x + labelLeft, iconY, iconSize, iconSize);
				labelLeft += iconSize + 0f;
			}
			visual.labelLeft = labelLeft;
			visual.whiteFont = (visual.plainText || MyModTemplateSettings.pawnSkillWhiteFont);
			visual.valueText = InspectPanePatch.SkillLevelText(skill);
			visual.labelText = InspectPanePatch.PawnSkillLabel(skill);
			if (passionIconAfterName)
			{
				float nameWidth;
				using (new FontSizeScope(size, useTinyFont))
				{
					nameWidth = Text.CalcSize(visual.labelText).x;
				}
				float iconSize2 = Mathf.Max(1f, Mathf.Min(barRect.height, lineHeight));
				float iconX = barRect.x + labelLeft + nameWidth + 1f;
				if (iconX + iconSize2 <= barRect.x + barRect.width - inset)
				{
					float iconY2 = barRect.y + (barRect.height - iconSize2) * 0.5f;
					visual.rightIconRect = new Rect(iconX, iconY2, iconSize2, iconSize2);
				}
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00006F84 File Offset: 0x00005184
		private static void DrawSkillBarLayers()
		{
			for (int layer = 0; layer < InspectPanePatch.skillBarDrawLayers.Length; layer++)
			{
				Action<InspectPanePatch.SkillBarVisual> draw = InspectPanePatch.skillBarDrawLayers[layer];
				for (int i = 0; i < InspectPanePatch.skillBarVisuals.Count; i++)
				{
					draw(InspectPanePatch.skillBarVisuals[i]);
				}
			}
			if (MyModTemplateSettings.pawnBarTooltips)
			{
				for (int j = 0; j < InspectPanePatch.skillBarVisuals.Count; j++)
				{
					InspectPanePatch.DrawSkillTooltip(InspectPanePatch.skillBarVisuals[j].rect, InspectPanePatch.skillBarVisuals[j].skill);
				}
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00007014 File Offset: 0x00005214
		private static void DrawSkillBarBackground(InspectPanePatch.SkillBarVisual visual)
		{
			if (visual.plainText)
			{
				return;
			}
			Widgets.DrawBoxSolid(visual.rect, MyModTemplateSettings.emptyColor);
			if (visual.fill > 0f)
			{
				Widgets.DrawBoxSolid(new Rect(visual.rect.x, visual.rect.y, visual.rect.width * visual.fill, visual.rect.height), MyModTemplateSettings.pawnSkillColor);
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000708D File Offset: 0x0000528D
		private static void DrawSkillBarLeftIcon(InspectPanePatch.SkillBarVisual visual)
		{
			if (visual.passionIcon == null || visual.leftIconRect.width <= 0f)
			{
				return;
			}
			GUI.color = Color.white;
			GUI.DrawTexture(visual.leftIconRect, visual.passionIcon);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000070CC File Offset: 0x000052CC
		private static void DrawSkillBarValueText(InspectPanePatch.SkillBarVisual visual)
		{
			InspectPanePatch.DrawBarTextMasked(new Rect(visual.rect.x + visual.inset, visual.textRectY, Mathf.Max(1f, visual.rect.width - 2f * visual.inset), visual.textRectHeight), visual.fill, visual.valueText, TextAnchor.MiddleRight, visual.size, visual.inset, visual.whiteFont, -1f, visual.useTinyFont);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00007150 File Offset: 0x00005350
		private static void DrawSkillBarLabelText(InspectPanePatch.SkillBarVisual visual)
		{
			InspectPanePatch.DrawBarTextMasked(new Rect(visual.rect.x + visual.labelLeft, visual.textRectY, Mathf.Max(1f, visual.rect.width - visual.labelLeft - visual.inset), visual.textRectHeight), visual.fill, visual.labelText, TextAnchor.MiddleLeft, visual.size, visual.inset, visual.whiteFont, visual.labelLeft, visual.useTinyFont);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000071D5 File Offset: 0x000053D5
		private static void DrawSkillBarRightIcon(InspectPanePatch.SkillBarVisual visual)
		{
			if (visual.passionIcon == null || visual.rightIconRect.width <= 0f)
			{
				return;
			}
			GUI.color = Color.white;
			GUI.DrawTexture(visual.rightIconRect, visual.passionIcon);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00007214 File Offset: 0x00005414
		private static string SkillLevelText(SkillRecord skill)
		{
			if (!MyModTemplateSettings.pawnSkillShowProgressText)
			{
				return skill.Level.ToStringCached();
			}
			string text = ((float)skill.Level + skill.XpProgressPercent).ToString("0.00");
			int dot = text.IndexOf('.');
			return "<b>" + text.Substring(0, dot) + "</b>" + text.Substring(dot);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00007278 File Offset: 0x00005478
		private static void DrawSkillTooltip(Rect rect, SkillRecord skill)
		{
			if (InspectPanePatch.SkillDescriptionMethod == null || !Mouse.IsOver(rect))
			{
				return;
			}
			string text = InspectPanePatch.SkillDescriptionMethod.Invoke(null, new object[]
			{
				skill
			}) as string;
			if (text != null && !string.IsNullOrEmpty(text))
			{
				TooltipHandler.TipRegion(rect, new TipSignal(text, skill.def.GetHashCode() * 397945));
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000072E0 File Offset: 0x000054E0
		private static string PawnSkillLabel(SkillRecord skill)
		{
			if (InspectPanePatch.skillLabelCacheLanguage != LanguageDatabase.activeLanguage || InspectPanePatch.skillLabelCacheStyle != MyModTemplateSettings.pawnSkillPassionStyle)
			{
				InspectPanePatch.skillLabelCache.Clear();
				InspectPanePatch.skillLabelCacheLanguage = LanguageDatabase.activeLanguage;
				InspectPanePatch.skillLabelCacheStyle = MyModTemplateSettings.pawnSkillPassionStyle;
			}
			ValueTuple<SkillDef, Passion, MyModTemplateSettings.SkillPassionStyle> key = new ValueTuple<SkillDef, Passion, MyModTemplateSettings.SkillPassionStyle>(skill.def, skill.passion, MyModTemplateSettings.pawnSkillPassionStyle);
			string cached;
			if (InspectPanePatch.skillLabelCache.TryGetValue(key, out cached))
			{
				return cached;
			}
			TaggedString translated;
			string label;
			if (("BetterInspectPane.Skill_" + skill.def.defName).TryTranslate(out translated))
			{
				label = translated.RawText + InspectPanePatch.PassionTextSuffix(skill);
			}
			else
			{
				label = skill.def.skillLabel;
				if (string.IsNullOrEmpty(label))
				{
					label = skill.def.LabelCap;
				}
			}
			InspectPanePatch.skillLabelCache[key] = label;
			return label;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000073B0 File Offset: 0x000055B0
		private static string PassionTextSuffix(SkillRecord skill)
		{
			if (MyModTemplateSettings.pawnSkillPassionStyle != MyModTemplateSettings.SkillPassionStyle.Text || skill.passion == Passion.None)
			{
				return string.Empty;
			}
			string indicator;
			if (VSEPassionReflection.TryGetIndicator(skill.passion, out indicator))
			{
				return indicator.Trim();
			}
			Passion passion = skill.passion;
			if (passion == Passion.Minor)
			{
				return "+";
			}
			if (passion != Passion.Major)
			{
				return string.Empty;
			}
			return "++";
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000740C File Offset: 0x0000560C
		[return: Nullable(2)]
		private static Texture2D PassionIconFor(SkillRecord skill)
		{
			if (skill.TotallyDisabled || skill.passion == Passion.None)
			{
				return null;
			}
			Texture2D vseIcon;
			if (VSEPassionReflection.TryGetIcon(skill.passion, out vseIcon))
			{
				return vseIcon;
			}
			Passion passion = skill.passion;
			if (passion == Passion.Minor)
			{
				return SkillUI.PassionMinorIcon;
			}
			if (passion != Passion.Major)
			{
				return null;
			}
			return SkillUI.PassionMajorIcon;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000745C File Offset: 0x0000565C
		private static void DrawExplosiveMarker(Rect barRect, Thing thing)
		{
			if (!MyModTemplateSettings.enableExplosiveThreshold)
			{
				return;
			}
			int explosiveThreshold = InspectPanePatch.GetExplosiveThreshold();
			if (explosiveThreshold <= 0)
			{
				return;
			}
			float thresholdPercent = (float)explosiveThreshold / (float)thing.MaxHitPoints;
			if (thresholdPercent <= 0f || thresholdPercent >= 1f)
			{
				return;
			}
			float x = barRect.x + barRect.width * thresholdPercent;
			float markerW = MyModTemplateSettings.thinExplosiveMarker ? 1f : 2f;
			Widgets.DrawBoxSolid(new Rect(x, barRect.y, markerW, barRect.height), MyModTemplateSettings.explosiveColor);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000074DC File Offset: 0x000056DC
		private static void DrawThresholdMarker(Rect barRect, float fraction)
		{
			if (fraction <= 0f || fraction >= 1f)
			{
				return;
			}
			float x = barRect.x + barRect.width * fraction;
			float height = Mathf.Min(MyModTemplateSettings.thresholdMarkerHeight, barRect.height);
			Widgets.DrawBoxSolid(new Rect(x, barRect.yMax - height, 1f, height), Color.black);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000753C File Offset: 0x0000573C
		private static void DrawMoodThresholdMarkers(Rect barRect, Pawn pawn)
		{
			if (!MyModTemplateSettings.enableThresholdMarkers)
			{
				return;
			}
			Pawn_MindState mindState = pawn.mindState;
			MentalBreaker breaker = (mindState != null) ? mindState.mentalBreaker : null;
			if (breaker == null)
			{
				return;
			}
			InspectPanePatch.DrawThresholdMarker(barRect, breaker.BreakThresholdMinor);
			InspectPanePatch.DrawThresholdMarker(barRect, breaker.BreakThresholdMajor);
			InspectPanePatch.DrawThresholdMarker(barRect, breaker.BreakThresholdExtreme);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000758C File Offset: 0x0000578C
		private static void DrawBleedThresholdMarkers(Rect barRect)
		{
			if (!MyModTemplateSettings.enableThresholdMarkers)
			{
				return;
			}
			HediffDef bloodLoss = HediffDefOf.BloodLoss;
			List<HediffStage> stages = (bloodLoss != null) ? bloodLoss.stages : null;
			if (stages == null)
			{
				return;
			}
			for (int i = 0; i < stages.Count; i++)
			{
				float minSeverity = stages[i].minSeverity;
				if (minSeverity > 0f && minSeverity < 1f)
				{
					InspectPanePatch.DrawThresholdMarker(barRect, 1f - minSeverity);
				}
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000075F4 File Offset: 0x000057F4
		private static void DrawPainThresholdMarkers(Rect barRect, Pawn pawn, bool inverted)
		{
			if (!MyModTemplateSettings.enableThresholdMarkers)
			{
				return;
			}
			float threshold = pawn.GetStatValue(StatDefOf.PainShockThreshold, true, -1);
			InspectPanePatch.DrawThresholdMarker(barRect, inverted ? (1f - threshold) : threshold);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000762C File Offset: 0x0000582C
		private static void DrawInspectStringFor(ISelectable sel, Rect rect)
		{
			InspectPanePatch.RefreshInspectStringCache(sel, rect.width);
			if (MyModTemplateSettings.adaptivePaneHeight)
			{
				float currentPaneHeight = Mathf.Max(165f, MyModTemplateSettings.EffectivePaneHeight);
				float deficit = InspectPanePatch.cachedInspectStringHeight + 2f - rect.height;
				float required = Mathf.Min(600f, currentPaneHeight + deficit);
				required = Mathf.Ceil(required);
				if (InspectPanePatch.adaptiveHeightTarget != sel)
				{
					MyModTemplateSettings.requiredPaneHeight = required;
					InspectPanePatch.adaptiveHeightTarget = sel;
				}
				else if (required > MyModTemplateSettings.requiredPaneHeight)
				{
					MyModTemplateSettings.requiredPaneHeight = required;
				}
			}
			else if (MyModTemplateSettings.requiredPaneHeight > 0f)
			{
				InspectPanePatch.ResetAdaptivePaneHeight();
			}
			InspectPanePatch.DrawInspectStringText(InspectPanePatch.cachedInspectString, rect);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000076C8 File Offset: 0x000058C8
		internal static void ResetAdaptivePaneHeight()
		{
			MyModTemplateSettings.requiredPaneHeight = 0f;
			InspectPanePatch.adaptiveHeightTarget = null;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000076DA File Offset: 0x000058DA
		[NullableContext(2)]
		internal static ISelectable GetCurrentSelected()
		{
			if (WorldRendererUtility.WorldSelected)
			{
				return Find.WorldSelector.FirstSelectedObject;
			}
			if (!(Find.UIRoot is UIRoot_Play))
			{
				return null;
			}
			return Find.Selector.FirstSelectedObject as ISelectable;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000770B File Offset: 0x0000590B
		[NullableContext(2)]
		internal static void SyncAdaptivePaneHeight(ISelectable sel)
		{
			if (sel != InspectPanePatch.adaptiveHeightTarget)
			{
				InspectPanePatch.ResetAdaptivePaneHeight();
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000771C File Offset: 0x0000591C
		private static void RefreshInspectStringCache(ISelectable sel, float width)
		{
			if (InspectPanePatch.cachedInspectStringOwner == sel && Mathf.Abs(InspectPanePatch.cachedInspectStringWidth - width) < 0.5f && Time.frameCount - InspectPanePatch.cachedInspectStringFrame < 15)
			{
				return;
			}
			InspectPanePatch.cachedInspectStringOwner = sel;
			InspectPanePatch.cachedInspectStringFrame = Time.frameCount;
			InspectPanePatch.cachedInspectStringWidth = width;
			string text;
			try
			{
				text = sel.GetInspectString();
				Thing thing = sel as Thing;
				if (thing != null)
				{
					string inspectStringLowPriority = thing.GetInspectStringLowPriority();
					if (!inspectStringLowPriority.NullOrEmpty())
					{
						if (!text.NullOrEmpty())
						{
							text = text.TrimEndNewlines() + "\n";
						}
						text += inspectStringLowPriority;
					}
				}
			}
			catch (Exception ex)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
				defaultInterpolatedStringHandler.AppendLiteral("GetInspectString exception on ");
				defaultInterpolatedStringHandler.AppendFormatted<ISelectable>(sel);
				defaultInterpolatedStringHandler.AppendLiteral(":\n");
				defaultInterpolatedStringHandler.AppendFormatted<Exception>(ex);
				text = defaultInterpolatedStringHandler.ToStringAndClear();
				Log.ErrorOnce(text, 837163520);
			}
			InspectPanePatch.cachedInspectString = (text ?? "");
			string extra = InspectPanePatch.GetExtraText(sel);
			HashSet<StatDef> hashSet;
			string pinned = InfoCardPlusReflection.GetPinnedText(sel, out hashSet);
			string pre = InspectPanePatch.GetFactionDefLabelText(sel);
			InspectPanePatch.cachedInspectString = InspectPanePatch.AssembleInspectString(sel, InspectPanePatch.cachedInspectString, extra, pinned, pre);
			using (new FontSizeScope(MyModTemplateSettings.infoFontSize, false))
			{
				bool wordWrap = Text.WordWrap;
				Text.WordWrap = true;
				InspectPanePatch.cachedInspectStringHeight = Text.CalcHeight(InspectPanePatch.cachedInspectString, Mathf.Max(1f, width - 16f));
				Text.WordWrap = wordWrap;
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000078A0 File Offset: 0x00005AA0
		internal static string GetExtraText([Nullable(2)] ISelectable sel)
		{
			PlanetTile tile = Find.WorldSelector.SelectedTile;
			if (InspectPanePatch.cachedExtraOwner == sel && InspectPanePatch.cachedExtraTileId == tile.tileId && Time.frameCount - InspectPanePatch.cachedExtraFrame < 15)
			{
				return InspectPanePatch.cachedExtraText;
			}
			InspectPanePatch.cachedExtraOwner = sel;
			InspectPanePatch.cachedExtraTileId = tile.tileId;
			InspectPanePatch.cachedExtraFrame = Time.frameCount;
			HashSet<StatDef> hashSet;
			InfoCardPlusReflection.GetPinnedText(sel, out hashSet);
			StringBuilder sb = new StringBuilder();
			if (WorldRendererUtility.WorldSelected)
			{
				InspectPanePatch.GenWorldTileExtra(sb, tile);
				if (sel is WorldObject)
				{
					InspectPanePatch.GenNormalObjectExtra(sb, sel);
				}
			}
			else
			{
				InspectPanePatch.GenNormalObjectExtra(sb, sel);
			}
			InspectPanePatch.cachedExtraText = sb.ToString();
			return InspectPanePatch.cachedExtraText;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00007948 File Offset: 0x00005B48
		internal static void DrawInspectStringText(string str, Rect rect)
		{
			using (new FontSizeScope(MyModTemplateSettings.infoFontSize, false))
			{
				FieldInfo inspectStringScrollPosField = InspectPanePatch.InspectStringScrollPosField;
				object obj = (inspectStringScrollPosField != null) ? inspectStringScrollPosField.GetValue(null) : null;
				Vector2 vector;
				if (obj is Vector2)
				{
					Vector2 v = (Vector2)obj;
					vector = v;
				}
				else
				{
					vector = default(Vector2);
				}
				Vector2 scrollPos = vector;
				Widgets.LabelScrollable(rect, str, ref scrollPos, true, true, false);
				FieldInfo inspectStringScrollPosField2 = InspectPanePatch.InspectStringScrollPosField;
				if (inspectStringScrollPosField2 != null)
				{
					inspectStringScrollPosField2.SetValue(null, scrollPos);
				}
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000079D8 File Offset: 0x00005BD8
		internal static string GetFactionDefLabelText([Nullable(2)] ISelectable sel)
		{
			if (InspectPanePatch.cachedFactionDefLabelOwner == sel && Time.frameCount - InspectPanePatch.cachedFactionDefLabelFrame < 15)
			{
				return InspectPanePatch.cachedFactionDefLabelText;
			}
			InspectPanePatch.cachedFactionDefLabelOwner = sel;
			InspectPanePatch.cachedFactionDefLabelFrame = Time.frameCount;
			InspectPanePatch.cachedFactionDefLabelText = "";
			if (MyModTemplateSettings.enabled && MyModTemplateSettings.enableExtraFactionDefLabelText)
			{
				Settlement settlement = sel as Settlement;
				if (settlement != null && settlement.Faction != null && settlement.Faction != Faction.OfPlayerSilentFail)
				{
					FactionDef def = settlement.Faction.def;
					string label = (def != null) ? def.label : null;
					if (!label.NullOrEmpty())
					{
						InspectPanePatch.cachedFactionDefLabelText = "BetterInspectPane.FactionDefLabel".Translate(label);
					}
				}
			}
			return InspectPanePatch.cachedFactionDefLabelText;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00007A88 File Offset: 0x00005C88
		private static StringBuilder GenNormalObjectExtra(StringBuilder sb, [Nullable(2)] ISelectable sel)
		{
			Pawn pawn = sel as Pawn;
			if (pawn != null)
			{
				InspectPanePatch.GenPawnExtra(sb, pawn);
				return sb;
			}
			if (!MyModTemplateSettings.enabled || !MyModTemplateSettings.enableExtraNormalObjectText)
			{
				return sb;
			}
			WorldObject wo = sel as WorldObject;
			if (wo != null)
			{
				InspectPanePatch.GenWorldObjectExtra(sb, wo);
				return sb;
			}
			Thing thing = sel as Thing;
			if (thing == null)
			{
				return sb;
			}
			if (MyModTemplateSettings.enableExtraMarketValueText && !InfoCardPlusReflection.IsPinnedStat(StatDefOf.MarketValue))
			{
				if (thing.stackCount > 1)
				{
					float unit = thing.MarketValue;
					float total = unit * (float)thing.stackCount;
					if (total > 0f)
					{
						InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.MarketValueStackLabel".Translate(total.ToStringMoney(null), unit.ToStringMoney(null)));
					}
				}
				else
				{
					float marketValue = thing.MarketValue;
					if (marketValue > 0f)
					{
						InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.MarketValueLabel".Translate(marketValue.ToStringMoney(null)));
					}
				}
			}
			if (MyModTemplateSettings.enableExtraFactionText)
			{
				Faction faction = thing.Faction;
				if (faction != null)
				{
					if (!MyModTemplateSettings.hideFactionPlayerText || !faction.IsPlayer)
					{
						InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.FactionLabel".Translate(faction.Name));
					}
				}
				else if (!MyModTemplateSettings.hideFactionNoneText)
				{
					InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.NoFactionLabel".Translate());
				}
			}
			if (MyModTemplateSettings.enableExtraWeaponText && (MyModTemplateSettings.enableExtraWeaponDamageText || MyModTemplateSettings.enableExtraWeaponCooldownText || MyModTemplateSettings.enableExtraWeaponDpsText || MyModTemplateSettings.enableExtraWeaponArmorPenText || MyModTemplateSettings.enableExtraWeaponRangeText))
			{
				InspectPanePatch.EnsureWeaponStatsCached(thing);
				if (MyModTemplateSettings.enableExtraWeaponDpsText)
				{
					if (InspectPanePatch.cachedRangedDps > 0f)
					{
						InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.RangedDPSLabel".Translate(InspectPanePatch.cachedRangedDps.ToString("F1")));
					}
					if (InspectPanePatch.cachedMeleeDps > 0f)
					{
						InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.MeleeDPSLabel".Translate(InspectPanePatch.cachedMeleeDps.ToString("F1")));
					}
				}
				if (MyModTemplateSettings.enableExtraWeaponRangeText && InspectPanePatch.cachedIsRanged && InspectPanePatch.cachedRangedRange > 0f)
				{
					InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.RangedRangeLabel".Translate(InspectPanePatch.cachedRangedRange.ToString("0.##")));
				}
				if (MyModTemplateSettings.enableExtraWeaponCooldownText)
				{
					if (InspectPanePatch.cachedIsRanged)
					{
						if (InspectPanePatch.cachedRangedCooldown > 0f)
						{
							InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.RangedCooldownLabel".Translate(InspectPanePatch.cachedRangedCooldown.ToString("F1"), InspectPanePatch.cachedRangedWarmup.ToString("F1")));
						}
					}
					else if (InspectPanePatch.cachedMeleeCooldown > 0f)
					{
						InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.MeleeCooldownLabel".Translate(InspectPanePatch.cachedMeleeCooldown.ToString("F2")));
					}
				}
				if (MyModTemplateSettings.enableExtraWeaponDamageText && InspectPanePatch.cachedIsRanged && InspectPanePatch.cachedRangedDamagePerShot > 0f)
				{
					InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.DamagePerShotLabel".Translate(InspectPanePatch.cachedRangedDamagePerShot));
				}
				if (MyModTemplateSettings.enableExtraWeaponArmorPenText)
				{
					float armorPen = InspectPanePatch.cachedIsRanged ? InspectPanePatch.cachedRangedArmorPen : InspectPanePatch.cachedMeleeArmorPen;
					if (armorPen > 0f && !InfoCardPlusReflection.IsPinnedStat(InspectPanePatch.cachedIsRanged ? null : InspectPanePatch.MeleeWeaponAverageArmorPenetrationStat))
					{
						InspectPanePatch.AppendLineTo(sb, (InspectPanePatch.cachedIsRanged ? "BetterInspectPane.RangedArmorPenLabel" : "BetterInspectPane.MeleeArmorPenLabel").Translate(armorPen.ToString("P0")));
					}
				}
			}
			if (MyModTemplateSettings.enableExtraApparelText && thing.def.IsApparel)
			{
				if (MyModTemplateSettings.enableExtraApparelLayerText)
				{
					InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.ApparelLayersLabel".Translate(thing.def.apparel.GetLayersString()));
				}
				if (MyModTemplateSettings.enableExtraApparelSharpArmorText && !InfoCardPlusReflection.IsPinnedStat(StatDefOf.ArmorRating_Sharp))
				{
					float sharp = thing.GetStatValue(StatDefOf.ArmorRating_Sharp, true, -1);
					if (sharp > 0f)
					{
						InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.ApparelSharpArmorLabel".Translate(StatDefOf.ArmorRating_Sharp.ValueToString(sharp, ToStringNumberSense.Absolute, true)));
					}
				}
				if (MyModTemplateSettings.enableExtraApparelBluntArmorText && !InfoCardPlusReflection.IsPinnedStat(StatDefOf.ArmorRating_Blunt))
				{
					float blunt = thing.GetStatValue(StatDefOf.ArmorRating_Blunt, true, -1);
					if (blunt > 0f)
					{
						InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.ApparelBluntArmorLabel".Translate(StatDefOf.ArmorRating_Blunt.ValueToString(blunt, ToStringNumberSense.Absolute, true)));
					}
				}
				if (MyModTemplateSettings.enableExtraApparelHeatArmorText && !InfoCardPlusReflection.IsPinnedStat(StatDefOf.ArmorRating_Heat))
				{
					float heat = thing.GetStatValue(StatDefOf.ArmorRating_Heat, true, -1);
					if (heat > 0f)
					{
						InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.ApparelHeatArmorLabel".Translate(StatDefOf.ArmorRating_Heat.ValueToString(heat, ToStringNumberSense.Absolute, true)));
					}
				}
			}
			if (MyModTemplateSettings.enableExtraNutritionText && thing.def.IsIngestible && !InfoCardPlusReflection.IsPinnedStat(StatDefOf.Nutrition))
			{
				float nutrition = thing.GetStatValue(StatDefOf.Nutrition, true, -1);
				if (nutrition > 0f)
				{
					InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.NutritionLabel".Translate(StatDefOf.Nutrition.ValueToString(nutrition, ToStringNumberSense.Absolute, true)));
				}
			}
			if (MyModTemplateSettings.enableExtraBeautyText && !InfoCardPlusReflection.IsPinnedStat(StatDefOf.Beauty))
			{
				float beauty = thing.GetStatValue(StatDefOf.Beauty, true, -1);
				if (beauty != 0f)
				{
					InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.BeautyLabel".Translate(beauty.ToString("+0.##;-0.##;0")));
				}
			}
			if (MyModTemplateSettings.enableExtraComfortText && thing is Building && !InfoCardPlusReflection.IsPinnedStat(StatDefOf.Comfort))
			{
				float comfort = thing.GetStatValue(StatDefOf.Comfort, true, -1);
				if (comfort > 0f)
				{
					InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.ComfortLabel".Translate(StatDefOf.Comfort.ValueToString(comfort, ToStringNumberSense.Absolute, true)));
				}
			}
			float ceHeight;
			if (MyModTemplateSettings.enableExtraCeHeightText && CombatExtendedHeightReflection.TryGetHeight(thing, out ceHeight))
			{
				InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.CeHeightLabel".Translate(ceHeight.ToString("0.##")));
			}
			return sb;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000808C File Offset: 0x0000628C
		private static void GenPawnExtra(StringBuilder sb, Pawn pawn)
		{
			if (!MyModTemplateSettings.enabled || !MyModTemplateSettings.enableExtraPawnText)
			{
				return;
			}
			if (MyModTemplateSettings.enableExtraPawnTraitText)
			{
				Pawn_StoryTracker story = pawn.story;
				List<Trait> list;
				if (story == null)
				{
					list = null;
				}
				else
				{
					TraitSet traits2 = story.traits;
					list = ((traits2 != null) ? traits2.allTraits : null);
				}
				List<Trait> traits = list;
				if (traits != null && traits.Count > 0)
				{
					StringBuilder names = new StringBuilder();
					for (int i = 0; i < traits.Count; i++)
					{
						Trait trait = traits[i];
						if (trait != null && BoundedRationalityReflection.IsTraitKnown(trait))
						{
							string label;
							try
							{
								label = trait.LabelCap;
							}
							catch (Exception ex)
							{
								Log.WarningOnce("ASQBetterInspectPane: 读取 Pawn 特性失败，已忽略。ex=" + ex.Message, 13982456);
								goto IL_BC;
							}
							if (!label.NullOrEmpty())
							{
								if (names.Length > 0)
								{
									names.Append(", ");
								}
								names.Append(label);
							}
						}
						IL_BC:;
					}
					if (names.Length > 0)
					{
						InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.TraitLabel".Translate(names.ToString()).RawText);
					}
				}
			}
			if (MyModTemplateSettings.enableExtraButcherText && pawn.RaceProps != null && !pawn.RaceProps.Humanlike)
			{
				try
				{
					string products = "";
					if (pawn.RaceProps.meatDef != null)
					{
						int meat = Mathf.RoundToInt(pawn.GetStatValue(StatDefOf.MeatAmount, true, -1));
						if (meat > 0)
						{
							products = pawn.RaceProps.meatDef.LabelCap + " × " + meat.ToString();
						}
					}
					if (pawn.RaceProps.leatherDef != null)
					{
						int leather = Mathf.RoundToInt(pawn.GetStatValue(StatDefOf.LeatherAmount, true, -1));
						if (leather > 0)
						{
							if (products.Length > 0)
							{
								products += "BetterInspectPane.ButcherProductsSeparator".Translate();
							}
							products = products + (pawn.RaceProps.leatherDef.LabelCap + " × ") + leather.ToString();
						}
					}
					if (products.Length > 0)
					{
						InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.ButcherProductsLabel".Translate(products));
					}
				}
				catch (Exception ex2)
				{
					Log.WarningOnce("ASQBetterInspectPane: 读取屠宰产出失败，已忽略。ex=" + ex2.Message, 51578423);
				}
			}
			float ceHeight;
			if (MyModTemplateSettings.enableExtraCeHeightPawnText && CombatExtendedHeightReflection.TryGetHeight(pawn, out ceHeight))
			{
				InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.CeHeightLabel".Translate(ceHeight.ToString("0.##")));
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00008320 File Offset: 0x00006520
		private static void GenWorldObjectExtra(StringBuilder sb, WorldObject wo)
		{
			if (!MyModTemplateSettings.enableExtraNaturalGoodwillText)
			{
				return;
			}
			Faction faction = wo.Faction;
			if (faction == null || faction == Faction.OfPlayer || !faction.HasGoodwill)
			{
				return;
			}
			if (faction.def.permanentEnemy)
			{
				InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.PermanentEnemyLabel".Translate());
				return;
			}
			int naturalGoodwill = faction.NaturalGoodwill;
			string labelKey = (naturalGoodwill >= 75) ? "BetterInspectPane.NaturalGoodwillFriendlyLabel" : ((naturalGoodwill <= -75) ? "BetterInspectPane.NaturalGoodwillHostileLabel" : "BetterInspectPane.NaturalGoodwillNeutralLabel");
			InspectPanePatch.AppendLineTo(sb, labelKey.Translate(naturalGoodwill.ToString()));
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000083B5 File Offset: 0x000065B5
		private static void AppendLineTo(StringBuilder sb, string text)
		{
			if (sb.Length > 0)
			{
				sb.Append('\n');
			}
			sb.Append(text);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000083D4 File Offset: 0x000065D4
		internal static string AssembleInspectString([Nullable(2)] ISelectable sel, string vanilla, string extra, string pinned, string pre = "")
		{
			Pawn pawn = sel as Pawn;
			if (pawn != null)
			{
				if (MyModTemplateSettings.enablePawns && MyModTemplateSettings.enablePawnJobArea && InspectPanePatch.ShouldShowPawnJobArea(pawn))
				{
					vanilla = InspectPanePatch.StripPawnCurrentActionText(pawn, vanilla);
				}
				StringBuilder stringBuilder = new StringBuilder();
				InspectPanePatch.AppendMergedPart(stringBuilder, extra);
				InspectPanePatch.AppendMergedPart(stringBuilder, pinned);
				InspectPanePatch.AppendMergedPart(stringBuilder, vanilla);
				return stringBuilder.ToString();
			}
			bool flag = MyModTemplateSettings.infoCardPlusPinnedPosition == MyModTemplateSettings.InfoCardPlusPinnedPosition.Before;
			StringBuilder sb = new StringBuilder();
			if (flag)
			{
				InspectPanePatch.AppendMergedPart(sb, pinned);
			}
			InspectPanePatch.AppendMergedPart(sb, pre);
			InspectPanePatch.AppendMergedPart(sb, vanilla);
			InspectPanePatch.AppendMergedPart(sb, extra);
			if (!flag)
			{
				InspectPanePatch.AppendMergedPart(sb, pinned);
			}
			return sb.ToString();
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00008468 File Offset: 0x00006668
		private static string StripPawnCurrentActionText(Pawn pawn, string vanilla)
		{
			if (vanilla.NullOrEmpty())
			{
				return vanilla;
			}
			string jobReport = null;
			try
			{
				jobReport = pawn.GetJobReport();
			}
			catch (Exception)
			{
			}
			string jobLine = jobReport.NullOrEmpty() ? "" : jobReport.EndWithPeriod();
			string queuedPrefix = "Queued".Translate() + ": ";
			string[] lines = vanilla.Split('\n', StringSplitOptions.None);
			StringBuilder sb = new StringBuilder(vanilla.Length);
			bool removed = false;
			for (int i = 0; i < lines.Length; i++)
			{
				string line = lines[i].TrimEnd('\r');
				bool remove = false;
				if (!jobLine.NullOrEmpty() && (line == jobLine || line.EndsWith(": " + jobLine, StringComparison.Ordinal)))
				{
					remove = true;
				}
				if (!remove && MyModTemplateSettings.pawnJobShowNext && line.StartsWith(queuedPrefix, StringComparison.Ordinal))
				{
					remove = true;
				}
				if (remove)
				{
					removed = true;
				}
				else
				{
					if (sb.Length > 0)
					{
						sb.Append('\n');
					}
					sb.Append(line);
				}
			}
			if (!removed)
			{
				return vanilla;
			}
			return sb.ToString();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00008588 File Offset: 0x00006788
		private static void AppendMergedPart(StringBuilder sb, string part)
		{
			if (part.NullOrEmpty())
			{
				return;
			}
			part = part.TrimEndNewlines();
			if (part.NullOrEmpty())
			{
				return;
			}
			if (sb.Length > 0)
			{
				sb.Append('\n');
			}
			sb.Append(part);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000085C0 File Offset: 0x000067C0
		private static void EnsureWeaponStatsCached(Thing thing)
		{
			if (InspectPanePatch.cachedWeaponThing == thing)
			{
				return;
			}
			InspectPanePatch.cachedWeaponThing = thing;
			InspectPanePatch.ResetWeaponStats();
			ThingDef def = thing.def;
			if (def == null)
			{
				return;
			}
			try
			{
				List<Tool> tools = def.tools;
				List<VerbProperties> verbs = def.Verbs;
				bool hasTools = !tools.NullOrEmpty<Tool>();
				if (hasTools || !verbs.NullOrEmpty<VerbProperties>())
				{
					VerbProperties rangedVerb = InspectPanePatch.FindRangedVerb(verbs);
					InspectPanePatch.cachedIsRanged = (rangedVerb != null);
					if (rangedVerb != null)
					{
						float damagePerShot = InspectPanePatch.cachedRangedDamagePerShot = InspectPanePatch.SafeStat((float)rangedVerb.defaultProjectile.projectile.GetDamageAmount(thing, null));
						InspectPanePatch.cachedRangedWarmup = InspectPanePatch.SafeStat(rangedVerb.warmupTime * thing.GetStatValue(StatDefOf.RangedWeapon_WarmupMultiplier, true, -1));
						InspectPanePatch.cachedRangedCooldown = InspectPanePatch.SafeStat(thing.GetStatValue(StatDefOf.RangedWeapon_Cooldown, true, -1));
						InspectPanePatch.cachedRangedDps = InspectPanePatch.GetRangedDps(damagePerShot, rangedVerb, InspectPanePatch.cachedRangedWarmup, InspectPanePatch.cachedRangedCooldown);
						InspectPanePatch.cachedRangedArmorPen = InspectPanePatch.SafeStat(rangedVerb.defaultProjectile.projectile.GetArmorPenetration(thing, null));
						InspectPanePatch.cachedRangedRange = InspectPanePatch.SafeStat(rangedVerb.range);
					}
					bool flag = hasTools || InspectPanePatch.HasMeleeVerb(verbs);
					InspectPanePatch.cachedMeleeCooldown = InspectPanePatch.SafeStat(flag ? InspectPanePatch.GetMeleeCooldown(thing, tools, verbs) : 0f);
					InspectPanePatch.cachedMeleeDps = InspectPanePatch.SafeStat(flag ? thing.GetStatValue(StatDefOf.MeleeWeapon_AverageDPS, true, -1) : 0f);
					InspectPanePatch.cachedMeleeArmorPen = ((flag && InspectPanePatch.MeleeWeaponAverageArmorPenetrationStat != null) ? InspectPanePatch.SafeStat(thing.GetStatValue(InspectPanePatch.MeleeWeaponAverageArmorPenetrationStat, true, -1)) : 0f);
				}
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 计算武器附加信息失败，已忽略。def=" + def.defName + " 异常=" + ex.Message, 39812744);
				InspectPanePatch.ResetWeaponStats();
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00008784 File Offset: 0x00006984
		private static void ResetWeaponStats()
		{
			InspectPanePatch.cachedIsRanged = false;
			InspectPanePatch.cachedRangedDamagePerShot = 0f;
			InspectPanePatch.cachedRangedWarmup = 0f;
			InspectPanePatch.cachedRangedCooldown = 0f;
			InspectPanePatch.cachedRangedDps = 0f;
			InspectPanePatch.cachedRangedRange = 0f;
			InspectPanePatch.cachedMeleeCooldown = 0f;
			InspectPanePatch.cachedMeleeDps = 0f;
			InspectPanePatch.cachedRangedArmorPen = 0f;
			InspectPanePatch.cachedMeleeArmorPen = 0f;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000087F1 File Offset: 0x000069F1
		private static float SafeStat(float value)
		{
			if (float.IsNaN(value) || float.IsInfinity(value) || value <= 0f)
			{
				return 0f;
			}
			return value;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00008814 File Offset: 0x00006A14
		[NullableContext(2)]
		private static VerbProperties FindRangedVerb([Nullable(new byte[]
		{
			2,
			1
		})] List<VerbProperties> verbs)
		{
			if (verbs == null)
			{
				return null;
			}
			for (int i = 0; i < verbs.Count; i++)
			{
				VerbProperties v = verbs[i];
				if (v != null && v.Ranged && v.defaultProjectile != null && v.defaultProjectile.projectile != null && v.defaultProjectile.projectile.damageDef != null)
				{
					return v;
				}
			}
			return null;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00008874 File Offset: 0x00006A74
		private static float GetRangedDps(float damagePerShot, VerbProperties verb, float warmup, float cooldown)
		{
			if (damagePerShot <= 0f || verb == null)
			{
				return 0f;
			}
			float burstTime = (float)(Mathf.Max(0, verb.burstShotCount - 1) * verb.ticksBetweenBurstShots) / 60f;
			float cycleSeconds = warmup + burstTime + cooldown;
			if (cycleSeconds <= 0f)
			{
				return 0f;
			}
			return damagePerShot * (float)verb.burstShotCount / cycleSeconds;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000088D0 File Offset: 0x00006AD0
		private static float GetMeleeCooldown(Thing thing, [Nullable(new byte[]
		{
			2,
			1
		})] List<Tool> tools, [Nullable(new byte[]
		{
			2,
			1
		})] List<VerbProperties> verbs)
		{
			if (tools != null)
			{
				float totalWeight = 0f;
				float weightedCooldown = 0f;
				for (int i = 0; i < tools.Count; i++)
				{
					Tool tool = tools[i];
					if (tool != null)
					{
						float weight = tool.chanceFactor;
						if (weight > 0f && !float.IsNaN(weight) && !float.IsInfinity(weight))
						{
							totalWeight += weight;
							weightedCooldown += tool.AdjustedCooldown(thing) * weight;
						}
					}
				}
				if (totalWeight > 0f)
				{
					return weightedCooldown / totalWeight;
				}
			}
			if (verbs != null)
			{
				for (int j = 0; j < verbs.Count; j++)
				{
					VerbProperties v = verbs[j];
					if (v != null && v.IsMeleeAttack)
					{
						return v.defaultCooldownTime * thing.GetStatValue(StatDefOf.MeleeWeapon_CooldownMultiplier, true, -1);
					}
				}
			}
			return 0f;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00008994 File Offset: 0x00006B94
		private static bool HasMeleeVerb([Nullable(new byte[]
		{
			2,
			1
		})] List<VerbProperties> verbs)
		{
			if (verbs == null)
			{
				return false;
			}
			for (int i = 0; i < verbs.Count; i++)
			{
				VerbProperties v = verbs[i];
				if (v != null && v.IsMeleeAttack)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000089D0 File Offset: 0x00006BD0
		private static StringBuilder GenWorldTileExtra(StringBuilder sb, PlanetTile tile)
		{
			if (!MyModTemplateSettings.enabled || !MyModTemplateSettings.enableExtraMapTileText || !tile.Valid)
			{
				return sb;
			}
			float pollutionScore = WorldPollutionUtility.CalculateNearbyPollutionScore(tile);
			if (pollutionScore > 0f)
			{
				InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.NearPollutionLabel".Translate(pollutionScore.ToString("0.##")));
			}
			string factions = InspectPanePatch.GetNearbyFactionsText(tile);
			if (!factions.NullOrEmpty())
			{
				InspectPanePatch.AppendLineTo(sb, "BetterInspectPane.NearFactionLabel".Translate(factions));
			}
			return sb;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00008A58 File Offset: 0x00006C58
		private static string GetNearbyFactionsText(PlanetTile tile)
		{
			List<Pair<Settlement, int>> offsets = new List<Pair<Settlement, int>>();
			SettlementProximityGoodwillUtility.AppendProximityGoodwillOffsets(tile, offsets, true, true);
			StringBuilder names = new StringBuilder();
			List<Faction> seen = new List<Faction>();
			for (int i = 0; i < offsets.Count; i++)
			{
				Faction faction = offsets[i].First.Faction;
				if (!seen.Contains(faction))
				{
					seen.Add(faction);
					if (names.Length > 0)
					{
						names.Append('、');
					}
					names.Append(faction.Name);
				}
			}
			return names.ToString();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00008AE3 File Offset: 0x00006CE3
		private static bool NeedsFrameRefresh<T>([Nullable(2)] ref T owner, ref int refreshFrame, T newOwner, int intervalFrames = 30) where T : class
		{
			if (owner == newOwner && InspectPanePatch.currentFrame - refreshFrame < intervalFrames)
			{
				return false;
			}
			owner = newOwner;
			refreshFrame = InspectPanePatch.currentFrame;
			return true;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00008B14 File Offset: 0x00006D14
		private static bool IsGrowingZone(Zone zone)
		{
			return zone is IPlantToGrowSettable;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00008B1F File Offset: 0x00006D1F
		private static ThingDef GetZonePlantDef(Zone zone)
		{
			return ((IPlantToGrowSettable)zone).GetPlantDefToGrow();
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00008B2C File Offset: 0x00006D2C
		private static void RefreshZoneCache(Zone zone)
		{
			if (!InspectPanePatch.NeedsFrameRefresh<Zone>(ref InspectPanePatch.cachedZoneOwner, ref InspectPanePatch.cachedZoneRefreshFrame, zone, 60))
			{
				return;
			}
			InspectPanePatch.cachedGrowingPlanted = 0;
			InspectPanePatch.cachedGrowingTotal = 0;
			InspectPanePatch.cachedZoneGrowth = -1f;
			InspectPanePatch.cachedZoneGrowthCount = 0;
			InspectPanePatch.cachedFishingRemaining = 0;
			InspectPanePatch.cachedFishingTarget = 0;
			Map map = zone.Map;
			if (map == null)
			{
				return;
			}
			if (InspectPanePatch.IsGrowingZone(zone))
			{
				if (MyModTemplateSettings.enableGrowingBar || MyModTemplateSettings.enableZoneGrowthBar)
				{
					bool growingBarOn = MyModTemplateSettings.enableGrowingBar;
					bool zoneGrowthBarOn = MyModTemplateSettings.enableZoneGrowthBar;
					ThingDef plantDef = InspectPanePatch.GetZonePlantDef(zone);
					if (plantDef == null)
					{
						return;
					}
					int planted = 0;
					float growthSum = 0f;
					int growthCount = 0;
					bool spacingRestricted = plantDef.plant.blockAdjacentSow;
					List<IntVec3> cells = zone.cells;
					int plantableEmpty = 0;
					int staticCapacity = spacingRestricted ? 0 : cells.Count;
					if (spacingRestricted && growingBarOn)
					{
						InspectPanePatch.spacingBlockedCells.Clear();
						InspectPanePatch.sowBlockMap.Clear();
						for (int i = 0; i < cells.Count; i++)
						{
							IntVec3 c = cells[i];
							Plant plant = c.GetPlant(map);
							InspectPanePatch.sowBlockMap[c] = (plant != null && (plant.def.plant.blockAdjacentSow || plant.sown));
							if (plant != null && plant.def == plantDef)
							{
								planted++;
								if (zoneGrowthBarOn)
								{
									growthSum += plant.Growth;
									growthCount++;
								}
							}
						}
						for (int j = 0; j < cells.Count; j++)
						{
							IntVec3 c2 = cells[j];
							Plant plant2 = c2.GetPlant(map);
							if ((plant2 == null || plant2.def != plantDef) && !InspectPanePatch.SowBlockedByNeighbor(c2, map))
							{
								plantableEmpty++;
							}
							if (!InspectPanePatch.spacingBlockedCells.Contains(c2))
							{
								staticCapacity++;
								InspectPanePatch.MarkSpacingBlocked(c2);
							}
						}
					}
					else
					{
						for (int k = 0; k < cells.Count; k++)
						{
							Plant plant3 = cells[k].GetPlant(map);
							if (plant3 != null && plant3.def == plantDef)
							{
								planted++;
								if (zoneGrowthBarOn)
								{
									growthSum += plant3.Growth;
									growthCount++;
								}
							}
						}
					}
					InspectPanePatch.cachedGrowingPlanted = planted;
					InspectPanePatch.cachedGrowingTotal = ((spacingRestricted && ((float)planted > (float)staticCapacity * 0.9f || (planted > 0 && plantableEmpty == 0))) ? (planted + plantableEmpty) : staticCapacity);
					InspectPanePatch.cachedZoneGrowth = ((growthCount > 0) ? (growthSum / (float)growthCount) : -1f);
					InspectPanePatch.cachedZoneGrowthCount = growthCount;
					return;
				}
			}
			else
			{
				Zone_Fishing fishing = zone as Zone_Fishing;
				if (fishing != null && MyModTemplateSettings.enableFishingBar)
				{
					InspectPanePatch.cachedFishingRemaining = ((fishing.cells.Count > 0) ? Mathf.RoundToInt(map.waterBodyTracker.FishPopulationAt(fishing.cells[0])) : 0);
					InspectPanePatch.cachedFishingTarget = Mathf.FloorToInt(map.waterBodyTracker.MaxPopulationAt(fishing.cells[0]));
				}
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00008DF8 File Offset: 0x00006FF8
		private static void MarkSpacingBlocked(IntVec3 c)
		{
			for (int d = 0; d < 8; d++)
			{
				InspectPanePatch.spacingBlockedCells.Add(c + GenAdj.AdjacentCells[d]);
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00008E30 File Offset: 0x00007030
		private static bool SowBlockedByNeighbor(IntVec3 c, Map map)
		{
			for (int d = 0; d < 8; d++)
			{
				IntVec3 i = c + GenAdj.AdjacentCells[d];
				bool blocks;
				if (InspectPanePatch.sowBlockMap.TryGetValue(i, out blocks))
				{
					if (blocks)
					{
						return true;
					}
				}
				else if (i.InBounds(map))
				{
					Plant p = i.GetPlant(map);
					if (p != null && (p.def.plant.blockAdjacentSow || p.sown))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00008EA0 File Offset: 0x000070A0
		private static void RefreshStorageCache(ISelectable sel)
		{
			if (!InspectPanePatch.NeedsFrameRefresh<ISelectable>(ref InspectPanePatch.cachedStorageOwner, ref InspectPanePatch.cachedStorageRefreshFrame, sel, 30))
			{
				return;
			}
			InspectPanePatch.cachedStorageUsed = 0;
			InspectPanePatch.cachedStorageTotal = 0;
			if (!MyModTemplateSettings.enableStorageBar)
			{
				return;
			}
			Zone_Stockpile stockpile = sel as Zone_Stockpile;
			if (stockpile != null && stockpile.Map != null)
			{
				int total = stockpile.CellCount;
				InspectPanePatch.cachedStorageUsed = Mathf.Max(0, total - stockpile.SpaceRemaining);
				InspectPanePatch.cachedStorageTotal = total;
				return;
			}
			Building_Storage storage = sel as Building_Storage;
			if (storage != null && storage.Spawned)
			{
				int a = Mathf.Max(0, storage.def.building.maxItemsInCell * storage.def.Size.Area);
				InspectPanePatch.cachedStorageUsed = Mathf.Min(a, storage.slotGroup.HeldThingsCount);
				InspectPanePatch.cachedStorageTotal = a;
				return;
			}
			Building_Bookcase bookcase = sel as Building_Bookcase;
			if (bookcase != null && bookcase.Spawned)
			{
				int a2 = Mathf.Max(0, bookcase.MaximumBooks);
				InspectPanePatch.cachedStorageUsed = Mathf.Min(a2, bookcase.HeldBooks.Count);
				InspectPanePatch.cachedStorageTotal = a2;
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00008FA0 File Offset: 0x000071A0
		[NullableContext(2)]
		private static void RefreshGridCache(PowerNet net)
		{
			if (net == null)
			{
				InspectPanePatch.cachedGridOwner = null;
				InspectPanePatch.cachedGridStored = 0f;
				InspectPanePatch.cachedGridMax = 0f;
				return;
			}
			if (!InspectPanePatch.NeedsFrameRefresh<PowerNet>(ref InspectPanePatch.cachedGridOwner, ref InspectPanePatch.cachedGridRefreshFrame, net, 30))
			{
				return;
			}
			InspectPanePatch.cachedGridStored = net.CurrentStoredEnergy();
			float max = 0f;
			List<CompPowerBattery> batteries = net.batteryComps;
			for (int i = 0; i < batteries.Count; i++)
			{
				max += batteries[i].Props.storedEnergyMax;
			}
			InspectPanePatch.cachedGridMax = max;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00009024 File Offset: 0x00007224
		private static void RefreshCompCache(Thing thing, [Nullable(2)] ThingWithComps twc)
		{
			if (InspectPanePatch.cachedCompOwner == thing)
			{
				return;
			}
			InspectPanePatch.cachedCompOwner = thing;
			InspectPanePatch.cachedInterceptor = ((twc != null) ? twc.GetComp<CompProjectileInterceptor>() : null);
			InspectPanePatch.cachedDestroyAfterDelay = ((twc != null) ? twc.GetComp<CompDestroyAfterDelay>() : null);
			InspectPanePatch.cachedRefuelable = ((twc != null) ? twc.GetComp<CompRefuelable>() : null);
			InspectPanePatch.cachedRottable = ((twc != null) ? twc.GetComp<CompRottable>() : null);
			InspectPanePatch.cachedExplosive = ((twc != null) ? twc.GetComp<CompExplosive>() : null);
			InspectPanePatch.cachedBattery = ((twc != null) ? twc.GetComp<CompPowerBattery>() : null);
			InspectPanePatch.cachedPower = ((twc != null) ? twc.GetComp<CompPower>() : null);
			InspectPanePatch.cachedGravMaintainable = GravMaintenanceReflection.FindComp(twc);
			InspectPanePatch.cachedVefProcessor = VEFProcessorReflection.FindComp(twc);
			InspectPanePatch.cachedPipeResource = PipeNetReflection.FindComp(twc);
			InspectPanePatch.cachedScanner = ((twc != null) ? twc.GetComp<CompScanner>() : null);
			InspectPanePatch.cachedDeepDrill = ((twc != null) ? twc.GetComp<CompDeepDrill>() : null);
			InspectPanePatch.cachedBiosculpter = ((twc != null) ? twc.GetComp<CompBiosculpterPod>() : null);
			InspectPanePatch.cachedAtomizer = ((twc != null) ? twc.GetComp<CompAtomizer>() : null);
			InspectPanePatch.cachedExplosiveThreshold = -1;
			InspectPanePatch.cachedTurretGun = (thing as Building_TurretGun);
			InspectPanePatch.cachedHibernatable = ((twc != null) ? twc.GetComp<CompHibernatable>() : null);
			InspectPanePatch.cachedSpawnerPawn = ((twc != null) ? twc.GetComp<CompSpawnerPawn>() : null);
			InspectPanePatch.cachedCountdown = ((twc != null) ? twc.GetComp<CompSendSignalOnCountdown>() : null);
			InspectPanePatch.cachedPollutionPump = ((twc != null) ? twc.GetComp<CompPollutionPump>() : null);
			InspectPanePatch.cachedTerrainPumpDry = ((twc != null) ? twc.GetComp<CompTerrainPumpDry>() : null);
			InspectPanePatch.cachedGravEngine = (thing as Building_GravEngine);
			InspectPanePatch.cachedPilotConsole = ((twc != null) ? twc.GetComp<CompPilotConsole>() : null);
			InspectPanePatch.cachedHeatsink = GravshipHeatsinkReflection.FindComp(twc);
			InspectPanePatch.cachedMilkable = ((twc != null) ? twc.GetComp<CompMilkable>() : null);
			InspectPanePatch.cachedShearable = ((twc != null) ? twc.GetComp<CompShearable>() : null);
			InspectPanePatch.cachedEggLayer = ((twc != null) ? twc.GetComp<CompEggLayer>() : null);
			InspectPanePatch.cachedDryadHolder = ((twc != null) ? twc.GetComp<CompDryadHolder>() : null);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000091F0 File Offset: 0x000073F0
		private static void RefreshPawnNeedCache(Pawn pawn)
		{
			if (InspectPanePatch.cachedNeedOwner == pawn)
			{
				return;
			}
			InspectPanePatch.cachedNeedOwner = pawn;
			InspectPanePatch.cachedBladderNeed = null;
			InspectPanePatch.cachedHygieneNeed = null;
			InspectPanePatch.cachedThirstNeed = null;
			if (pawn.needs == null)
			{
				return;
			}
			List<Need> needs = pawn.needs.AllNeeds;
			for (int i = 0; i < needs.Count; i++)
			{
				Need need = needs[i];
				if (need.def != null)
				{
					string defName = need.def.defName;
					if (!(defName == "Bladder"))
					{
						if (!(defName == "Hygiene"))
						{
							if (defName == "DBHThirst")
							{
								InspectPanePatch.cachedThirstNeed = need;
							}
						}
						else
						{
							InspectPanePatch.cachedHygieneNeed = need;
						}
					}
					else
					{
						InspectPanePatch.cachedBladderNeed = need;
					}
				}
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000092A0 File Offset: 0x000074A0
		private static List<InspectPanePatch.BarRowInfo> CollectSpecs(List<MyModTemplateSettings.BarType> order, Func<MyModTemplateSettings.BarType, InspectPanePatch.BarRowInfo?> resolve)
		{
			List<InspectPanePatch.BarRowInfo> bars = InspectPanePatch.collectSpecsScratch;
			bars.Clear();
			for (int i = 0; i < order.Count; i++)
			{
				InspectPanePatch.BarRowInfo? spec = resolve(order[i]);
				if (spec != null)
				{
					bars.Add(spec.Value);
				}
			}
			return bars;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000092F0 File Offset: 0x000074F0
		private static List<InspectPanePatch.BarRowInfo> CollectBars(Thing thing)
		{
			float healthFill = thing.def.useHitPoints ? Mathf.Clamp01((float)thing.HitPoints / (float)thing.MaxHitPoints) : 0f;
			float shieldFill = MyModTemplateSettings.enableShieldBar ? InspectPanePatch.GetShieldFillPercent() : 0f;
			InspectPanePatch.BeginEaseFrame(thing);
			List<InspectPanePatch.BarRowInfo> list = InspectPanePatch.CollectSpecs(MyModTemplateSettings.mainBarOrder, (MyModTemplateSettings.BarType type) => InspectPanePatch.ThingBarSpec(type, thing, healthFill, shieldFill));
			InspectPanePatch.EaseCollectedBars(list);
			return list;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00009388 File Offset: 0x00007588
		private static InspectPanePatch.BarRowInfo BuildBar(string label, string value, float fill, Color color, float height, float fontScale, MyModTemplateSettings.BarSpan span, MyModTemplateSettings.BarType type, [Nullable(2)] Action<Rect> onBarDrawn = null, [Nullable(2)] Need tooltipNeed = null)
		{
			return new InspectPanePatch.BarRowInfo
			{
				label = label,
				value = value,
				fill = fill,
				eased = fill,
				height = height,
				fontScale = fontScale,
				whiteFont = MyModTemplateSettings.WhiteFontFor(type),
				color = color,
				span = span,
				type = type,
				onBarDrawn = onBarDrawn,
				tooltipNeed = tooltipNeed
			};
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000940C File Offset: 0x0000760C
		private static InspectPanePatch.BarRowInfo? ThingBarSpec(MyModTemplateSettings.BarType type, Thing thing, float healthFill, float shieldFill)
		{
			switch (type)
			{
			case MyModTemplateSettings.BarType.Health:
				return InspectPanePatch.HealthSpec(thing, healthFill);
			case MyModTemplateSettings.BarType.Shield:
				return InspectPanePatch.ShieldSpec(shieldFill);
			case MyModTemplateSettings.BarType.Ammo:
				return InspectPanePatch.AmmoSpec();
			case MyModTemplateSettings.BarType.Freshness:
				return InspectPanePatch.FreshnessSpec();
			case MyModTemplateSettings.BarType.Work:
				return InspectPanePatch.WorkSpec(thing);
			case MyModTemplateSettings.BarType.Growth:
				return InspectPanePatch.GrowthSpec(thing);
			case MyModTemplateSettings.BarType.Storage:
				return InspectPanePatch.StorageSpec(thing);
			case MyModTemplateSettings.BarType.Battery:
				return InspectPanePatch.BatterySpec();
			case MyModTemplateSettings.BarType.PowerGrid:
				return InspectPanePatch.PowerGridSpec();
			case MyModTemplateSettings.BarType.Research:
				return InspectPanePatch.ResearchSpec(thing);
			case MyModTemplateSettings.BarType.Maintenance:
				return InspectPanePatch.MaintenanceSpec(thing);
			case MyModTemplateSettings.BarType.PipeNet:
				return InspectPanePatch.PipeNetSpec(thing);
			case MyModTemplateSettings.BarType.Cooldown:
				return InspectPanePatch.CooldownSpec(thing);
			case MyModTemplateSettings.BarType.Charge:
				return InspectPanePatch.ChargeSpec(thing);
			}
			return null;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000094D8 File Offset: 0x000076D8
		private static InspectPanePatch.BarRowInfo? HealthSpec(Thing thing, float fillPct)
		{
			if (thing.def.useHitPoints)
			{
				return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.HealthLabel".Translate(), InspectPanePatch.GetHealthValueText(thing, fillPct), fillPct, InspectPanePatch.GetHealthColor(fillPct), MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.healthBarHeightOffset), MyModTemplateSettings.healthFontScale, MyModTemplateSettings.healthBarSpan, MyModTemplateSettings.BarType.Health, delegate(Rect barRect)
				{
					InspectPanePatch.DrawExplosiveMarker(barRect, thing);
				}, null));
			}
			if (!MyModTemplateSettings.showInfiniteDurabilityBar)
			{
				return null;
			}
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.HealthLabel".Translate(), "BetterInspectPane.InfiniteDurabilityValue".Translate(), 1f, InspectPanePatch.GetHealthColor(1f), MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.healthBarHeightOffset), MyModTemplateSettings.healthFontScale, MyModTemplateSettings.healthBarSpan, MyModTemplateSettings.BarType.Health, null, null));
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000095B4 File Offset: 0x000077B4
		private static InspectPanePatch.BarRowInfo? ShieldSpec(float shieldFill)
		{
			if (!MyModTemplateSettings.enableShieldBar || (MyModTemplateSettings.autoHideShieldAtZero && shieldFill <= 0f && InspectPanePatch.GetStoredEased(MyModTemplateSettings.BarType.Shield) <= 0.002f))
			{
				return null;
			}
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.ShieldLabel".Translate(), InspectPanePatch.GetShieldValueText(shieldFill), shieldFill, MyModTemplateSettings.shieldColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.shieldBarHeightOffset), MyModTemplateSettings.shieldFontScale, MyModTemplateSettings.shieldBarSpan, MyModTemplateSettings.BarType.Shield, null, null));
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000962C File Offset: 0x0000782C
		private static InspectPanePatch.BarRowInfo? AmmoSpec()
		{
			if (!MyModTemplateSettings.enableAmmoBar)
			{
				return null;
			}
			CompRefuelable refuelable = InspectPanePatch.cachedRefuelable;
			if (refuelable == null)
			{
				return null;
			}
			float fuel = refuelable.Fuel;
			float capacity = refuelable.Props.fuelCapacity;
			float fill = (capacity > 0f) ? Mathf.Clamp01(fuel / capacity) : 0f;
			string fuelLabel = refuelable.Props.FuelGizmoLabel;
			if (fuelLabel.NullOrEmpty() || fuelLabel.Length > 4)
			{
				BuildingProperties building = refuelable.parent.def.building;
				if (((building != null) ? building.turretGunDef : null) != null)
				{
					fuelLabel = "BetterInspectPane.AmmoLabel".Translate();
				}
				else
				{
					fuelLabel = "BetterInspectPane.FuelLabel".Translate();
				}
			}
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar(fuelLabel, InspectPanePatch.GetAmmoValueText(fuel, capacity, fill), fill, MyModTemplateSettings.ammoColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.ammoBarHeightOffset), MyModTemplateSettings.ammoFontScale, MyModTemplateSettings.ammoBarSpan, MyModTemplateSettings.BarType.Ammo, null, null));
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00009720 File Offset: 0x00007920
		private static InspectPanePatch.BarRowInfo? FreshnessSpec()
		{
			if (!MyModTemplateSettings.enableFreshnessBar)
			{
				return null;
			}
			CompRottable rottable = InspectPanePatch.cachedRottable;
			if (rottable == null || rottable.PropsRot.TicksToRotStart <= 0)
			{
				return null;
			}
			float fill = Mathf.Clamp01(1f - rottable.RotProgressPct);
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.FreshnessLabel".Translate(), InspectPanePatch.GetFreshnessValueText(rottable, fill), fill, MyModTemplateSettings.freshnessColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.freshnessBarHeightOffset), MyModTemplateSettings.freshnessFontScale, MyModTemplateSettings.freshnessBarSpan, MyModTemplateSettings.BarType.Freshness, null, null));
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000097B0 File Offset: 0x000079B0
		private static InspectPanePatch.BarRowInfo? WorkSpec(Thing thing)
		{
			if (!MyModTemplateSettings.enableWorkBar)
			{
				return null;
			}
			float workLeft;
			float totalWork;
			bool buildingSource;
			if (!InspectPanePatch.TryGetWorkProgress(thing, out workLeft, out totalWork, out buildingSource))
			{
				if (MyModTemplateSettings.autoHideWorkAtHundred || !InspectPanePatch.IsWorkSource(thing))
				{
					return null;
				}
				workLeft = 0f;
				totalWork = 100f;
				buildingSource = true;
			}
			float fill = Mathf.Clamp01(1f - workLeft / totalWork);
			InspectPanePatch.AddProgressSample(ref InspectPanePatch.workSample, thing, workLeft, true, 0f, 0, 30);
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.WorkLabel".Translate(), InspectPanePatch.GetWorkValueText(workLeft, fill, buildingSource), fill, MyModTemplateSettings.workColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.workBarHeightOffset), MyModTemplateSettings.workFontScale, MyModTemplateSettings.workBarSpan, MyModTemplateSettings.BarType.Work, null, null));
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00009868 File Offset: 0x00007A68
		private static InspectPanePatch.BarRowInfo? ResearchSpec(Thing thing)
		{
			if (!MyModTemplateSettings.enableResearchBar)
			{
				return null;
			}
			if (!(thing is Building_ResearchBench))
			{
				return null;
			}
			ResearchProjectDef project = Find.ResearchManager.GetProject(null);
			float fill;
			float max;
			float left;
			if (project == null)
			{
				if (MyModTemplateSettings.autoHideResearchAtHundred)
				{
					return null;
				}
				InspectPanePatch.cachedResearchProject = null;
				InspectPanePatch.researchSample.shownTicks = -1;
				InspectPanePatch.researchSample.raiseSinceTick = 0;
				fill = 1f;
				max = 1f;
				left = 0f;
			}
			else
			{
				fill = project.ProgressPercent;
				max = project.Cost;
				left = Mathf.Max(0f, max - project.ProgressReal);
				if (project != InspectPanePatch.cachedResearchProject)
				{
					InspectPanePatch.cachedResearchProject = project;
					InspectPanePatch.researchSample.shownTicks = -1;
					InspectPanePatch.researchSample.raiseSinceTick = 0;
				}
				InspectPanePatch.AddProgressSample(ref InspectPanePatch.researchSample, thing, left, false, 2.4E-05f, 300, 300);
			}
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.ResearchLabel".Translate(), InspectPanePatch.GetResearchValueText(left, fill, max), fill, MyModTemplateSettings.researchColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.researchBarHeightOffset), MyModTemplateSettings.researchFontScale, MyModTemplateSettings.researchBarSpan, MyModTemplateSettings.BarType.Research, null, null));
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000998C File Offset: 0x00007B8C
		private static InspectPanePatch.BarRowInfo? GrowthSpec(Thing thing)
		{
			if (!MyModTemplateSettings.enableGrowthBar)
			{
				return null;
			}
			float cocoonFill;
			int cocoonTicksLeft;
			if (InspectPanePatch.cachedDryadHolder != null && InspectPanePatch.TryGetDryadCocoonGrowth(out cocoonFill, out cocoonTicksLeft))
			{
				return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.GrowthLabel".Translate(), InspectPanePatch.GetCocoonGrowthValueText(cocoonTicksLeft, cocoonFill), cocoonFill, MyModTemplateSettings.growthColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.growthBarHeightOffset), MyModTemplateSettings.growthFontScale, MyModTemplateSettings.growthBarSpan, MyModTemplateSettings.BarType.Growth, null, null));
			}
			Plant plant = thing as Plant;
			if (plant == null)
			{
				return null;
			}
			float fill = Mathf.Clamp01(plant.Growth);
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.GrowthLabel".Translate(), InspectPanePatch.GetGrowthValueText(plant, fill), fill, MyModTemplateSettings.growthColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.growthBarHeightOffset), MyModTemplateSettings.growthFontScale, MyModTemplateSettings.growthBarSpan, MyModTemplateSettings.BarType.Growth, null, null));
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00009A5C File Offset: 0x00007C5C
		private static bool TryGetDryadCocoonGrowth(out float fill, out int remainingTicks)
		{
			fill = 0f;
			remainingTicks = -1;
			if (InspectPanePatch.cachedDryadHolder != null && !(InspectPanePatch.DryadHolderTickCompleteField == null))
			{
				object value = InspectPanePatch.DryadHolderTickCompleteField.GetValue(InspectPanePatch.cachedDryadHolder);
				if (value is int)
				{
					int tickComplete = (int)value;
					if (tickComplete >= 0)
					{
						CompProperties_DryadCocoon cocoonProps = InspectPanePatch.cachedDryadHolder.props as CompProperties_DryadCocoon;
						if (cocoonProps != null)
						{
							remainingTicks = Mathf.Max(0, tickComplete - Find.TickManager.TicksGame);
							int totalTicks = (int)(60000f * cocoonProps.daysToComplete);
							fill = ((totalTicks > 0) ? Mathf.Clamp01(1f - (float)remainingTicks / (float)totalTicks) : 1f);
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00009B00 File Offset: 0x00007D00
		private static InspectPanePatch.BarRowInfo? BatterySpec()
		{
			if (!MyModTemplateSettings.enableBatteryBar)
			{
				return null;
			}
			CompPowerBattery battery = InspectPanePatch.cachedBattery;
			if (battery == null || battery.Props.storedEnergyMax <= 0f)
			{
				return null;
			}
			float fill = Mathf.Clamp01(battery.StoredEnergy / battery.Props.storedEnergyMax);
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.BatteryLabel".Translate(), InspectPanePatch.GetBatteryValueText(battery, fill), fill, MyModTemplateSettings.batteryColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.batteryBarHeightOffset), MyModTemplateSettings.batteryFontScale, MyModTemplateSettings.batteryBarSpan, MyModTemplateSettings.BarType.Battery, null, null));
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00009B9C File Offset: 0x00007D9C
		private static InspectPanePatch.BarRowInfo? PowerGridSpec()
		{
			if (!MyModTemplateSettings.enablePowerGridBar)
			{
				return null;
			}
			if (InspectPanePatch.cachedPower == null)
			{
				return null;
			}
			if (InspectPanePatch.cachedGridMax <= 0f)
			{
				return null;
			}
			float fill = Mathf.Clamp01(InspectPanePatch.cachedGridStored / InspectPanePatch.cachedGridMax);
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.PowerGridLabel".Translate(), InspectPanePatch.GetPowerGridValueText(fill), fill, MyModTemplateSettings.powerGridColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.powerGridBarHeightOffset), MyModTemplateSettings.powerGridFontScale, MyModTemplateSettings.powerGridBarSpan, MyModTemplateSettings.BarType.PowerGrid, null, null));
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00009C30 File Offset: 0x00007E30
		private static InspectPanePatch.BarRowInfo? MaintenanceSpec(Thing thing)
		{
			if (!MyModTemplateSettings.enableMaintenanceBar)
			{
				return null;
			}
			ThingComp comp = InspectPanePatch.cachedGravMaintainable;
			float maintenance;
			bool maintenanceFalls;
			if (comp == null || !GravMaintenanceReflection.TryGetMaintenance(comp, out maintenance, out maintenanceFalls))
			{
				return null;
			}
			if (!maintenanceFalls)
			{
				return null;
			}
			float fill = Mathf.Clamp01(maintenance);
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.MaintenanceLabel".Translate(), InspectPanePatch.GetMaintenanceValueText(fill), fill, MyModTemplateSettings.maintenanceColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.maintenanceBarHeightOffset), MyModTemplateSettings.maintenanceFontScale, MyModTemplateSettings.maintenanceBarSpan, MyModTemplateSettings.BarType.Maintenance, null, null));
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00009CC4 File Offset: 0x00007EC4
		private static InspectPanePatch.BarRowInfo? PipeNetSpec(Thing thing)
		{
			if (!MyModTemplateSettings.enablePipeNetBar)
			{
				return null;
			}
			ThingComp comp = InspectPanePatch.cachedPipeResource;
			float stored;
			float totalCapacity;
			if (comp == null || !PipeNetReflection.TryGetNetworkData(comp, out stored, out totalCapacity))
			{
				return null;
			}
			if (totalCapacity <= 0f)
			{
				return null;
			}
			float fill = Mathf.Clamp01(stored / totalCapacity);
			Color rc;
			Color color = (MyModTemplateSettings.useResourceColor && PipeNetReflection.TryGetResourceColor(comp, out rc) && rc.a > 0f) ? new Color(rc.r, rc.g, rc.b, 0.7f) : MyModTemplateSettings.pipeNetColor;
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.PipeNetLabel".Translate(), InspectPanePatch.GetPipeNetValueText(stored, totalCapacity, fill), fill, color, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.pipeNetBarHeightOffset), MyModTemplateSettings.pipeNetFontScale, MyModTemplateSettings.pipeNetBarSpan, MyModTemplateSettings.BarType.PipeNet, null, null));
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00009DA4 File Offset: 0x00007FA4
		private static InspectPanePatch.BarRowInfo? CooldownSpec(Thing thing)
		{
			if (!MyModTemplateSettings.enableCooldownBar)
			{
				return null;
			}
			Building_TurretGun turret = InspectPanePatch.cachedTurretGun;
			if (turret != null)
			{
				FieldInfo turretCooldownTicksField = InspectPanePatch.TurretCooldownTicksField;
				object obj = (turretCooldownTicksField != null) ? turretCooldownTicksField.GetValue(turret) : null;
				if (obj is int)
				{
					int cooldownLeft = (int)obj;
					int totalTicks = InspectPanePatch.GetTurretTotalCooldownTicks(turret);
					if (totalTicks >= Mathf.RoundToInt(MyModTemplateSettings.minCooldownSeconds * 60f) && (cooldownLeft > 0 || !MyModTemplateSettings.autoHideCooldownAtHundred))
					{
						float clampedLeft = (float)Math.Max(0, cooldownLeft);
						float fill = Mathf.Clamp01(1f - clampedLeft / (float)totalTicks);
						if (MyModTemplateSettings.invertCooldownFill)
						{
							fill = 1f - fill;
						}
						return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.CooldownLabel".Translate(), InspectPanePatch.GetCooldownValueText(Math.Max(0, cooldownLeft), fill), fill, MyModTemplateSettings.cooldownColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.cooldownBarHeightOffset), MyModTemplateSettings.cooldownFontScale, MyModTemplateSettings.cooldownBarSpan, MyModTemplateSettings.BarType.Cooldown, null, null));
					}
				}
			}
			float stored;
			float max;
			if (InspectPanePatch.cachedHeatsink != null && GravshipHeatsinkReflection.TryGetHeat(InspectPanePatch.cachedHeatsink, out stored, out max) && (stored > 0f || !MyModTemplateSettings.autoHideCooldownAtHundred))
			{
				float heatFill = Mathf.Clamp01(1f - Math.Max(0f, stored) / max);
				if (MyModTemplateSettings.invertCooldownFill)
				{
					heatFill = 1f - heatFill;
				}
				return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.CooldownLabel".Translate(), InspectPanePatch.GetHeatsinkValueText(Math.Max(0f, stored), max, heatFill), heatFill, MyModTemplateSettings.cooldownColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.cooldownBarHeightOffset), MyModTemplateSettings.cooldownFontScale, MyModTemplateSettings.cooldownBarSpan, MyModTemplateSettings.BarType.Cooldown, null, null));
			}
			return null;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00009F44 File Offset: 0x00008144
		private static int GetTurretTotalCooldownTicks(Building_TurretGun turret)
		{
			float seconds = (turret.def.building.turretBurstCooldownTime >= 0f) ? turret.def.building.turretBurstCooldownTime : turret.AttackVerb.verbProps.defaultCooldownTime;
			if (seconds <= 0f)
			{
				return 0;
			}
			return Mathf.RoundToInt(seconds * 60f);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00009FA4 File Offset: 0x000081A4
		private static InspectPanePatch.BarRowInfo? ChargeSpec(Thing thing)
		{
			if (!MyModTemplateSettings.enableChargeBar)
			{
				return null;
			}
			float fill;
			int remainingTicks;
			if (!InspectPanePatch.TryGetChargeProgress(thing, out fill, out remainingTicks))
			{
				if (MyModTemplateSettings.autoHideChargeAtHundred || !InspectPanePatch.IsChargeSource(thing))
				{
					return null;
				}
				fill = 1f;
				remainingTicks = 0;
			}
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.ChargeLabel".Translate(), InspectPanePatch.GetChargeValueText(remainingTicks, fill), fill, MyModTemplateSettings.chargeColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.chargeBarHeightOffset), MyModTemplateSettings.chargeFontScale, MyModTemplateSettings.chargeBarSpan, MyModTemplateSettings.BarType.Charge, null, null));
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000A030 File Offset: 0x00008230
		private static bool TryGetChargeProgress(Thing thing, out float fill, out int remainingTicks)
		{
			fill = 0f;
			remainingTicks = 0;
			if (InspectPanePatch.cachedHibernatable != null && InspectPanePatch.cachedHibernatable.parent == thing && InspectPanePatch.cachedHibernatable.State == HibernatableStateDefOf.Starting)
			{
				FieldInfo hibernatableEndStartupTickField = InspectPanePatch.HibernatableEndStartupTickField;
				object obj = (hibernatableEndStartupTickField != null) ? hibernatableEndStartupTickField.GetValue(InspectPanePatch.cachedHibernatable) : null;
				if (obj is int)
				{
					int endStartupTick = (int)obj;
					float totalTicks = InspectPanePatch.cachedHibernatable.Props.startupDays * 60000f;
					int remaining = endStartupTick - Find.TickManager.TicksGame;
					if (totalTicks > 0f && remaining >= 0)
					{
						fill = Mathf.Clamp01(1f - (float)remaining / totalTicks);
						remainingTicks = remaining;
						return true;
					}
					return false;
				}
			}
			if (InspectPanePatch.cachedSpawnerPawn != null && InspectPanePatch.cachedSpawnerPawn.parent == thing && InspectPanePatch.cachedSpawnerPawn.Active && InspectPanePatch.cachedSpawnerPawn.nextPawnSpawnTick > 0)
			{
				int remaining2 = InspectPanePatch.cachedSpawnerPawn.nextPawnSpawnTick - Find.TickManager.TicksGame;
				float baseTicks;
				if (remaining2 > 0 && InspectPanePatch.TrackChargeBase(thing, (float)remaining2, out baseTicks) && baseTicks > 0f)
				{
					fill = Mathf.Clamp01(1f - (float)remaining2 / baseTicks);
					remainingTicks = remaining2;
					return true;
				}
				return false;
			}
			else if (InspectPanePatch.cachedCountdown != null && InspectPanePatch.cachedCountdown.parent == thing && InspectPanePatch.cachedCountdown.ticksLeft > 0)
			{
				int remaining3 = InspectPanePatch.cachedCountdown.ticksLeft;
				float baseTicks2;
				if (InspectPanePatch.TrackChargeBase(thing, (float)remaining3, out baseTicks2) && baseTicks2 > 0f)
				{
					fill = Mathf.Clamp01(1f - (float)remaining3 / baseTicks2);
					remainingTicks = remaining3;
					return true;
				}
				return false;
			}
			else
			{
				if (InspectPanePatch.cachedPollutionPump != null && InspectPanePatch.cachedPollutionPump.parent == thing && InspectPanePatch.PumpPowerOn())
				{
					FieldInfo pollutionPumpTicksUntilPumpField = InspectPanePatch.PollutionPumpTicksUntilPumpField;
					object obj = (pollutionPumpTicksUntilPumpField != null) ? pollutionPumpTicksUntilPumpField.GetValue(InspectPanePatch.cachedPollutionPump) : null;
					if (obj is int)
					{
						int pumpTicksLeft = (int)obj;
						int intervalTicks = InspectPanePatch.cachedPollutionPump.Props.intervalTicks;
						if (intervalTicks > 0 && pumpTicksLeft > 0)
						{
							fill = Mathf.Clamp01(1f - (float)pumpTicksLeft / (float)intervalTicks);
							remainingTicks = pumpTicksLeft;
							return true;
						}
						return false;
					}
				}
				if (InspectPanePatch.cachedTerrainPumpDry != null && InspectPanePatch.cachedTerrainPumpDry.parent == thing && InspectPanePatch.PumpPowerOn())
				{
					FieldInfo terrainPumpProgressTicksField = InspectPanePatch.TerrainPumpProgressTicksField;
					object obj = (terrainPumpProgressTicksField != null) ? terrainPumpProgressTicksField.GetValue(InspectPanePatch.cachedTerrainPumpDry) : null;
					if (obj is int)
					{
						int progress = (int)obj;
						int daysToRadius = Mathf.RoundToInt(((CompProperties_TerrainPump)InspectPanePatch.cachedTerrainPumpDry.props).daysToRadius);
						if (daysToRadius > 0)
						{
							int totalTicks2 = daysToRadius * 60000;
							if (progress > 0 && progress < totalTicks2)
							{
								fill = Mathf.Clamp01((float)progress / (float)totalTicks2);
								remainingTicks = totalTicks2 - progress;
								return true;
							}
						}
						return false;
					}
				}
				if (InspectPanePatch.cachedGravEngine != null)
				{
					int remaining4 = InspectPanePatch.cachedGravEngine.cooldownCompleteTick - Find.TickManager.TicksGame;
					float baseTicks3;
					if (remaining4 > 0 && InspectPanePatch.TrackChargeBase(thing, (float)remaining4, out baseTicks3) && baseTicks3 > 0f)
					{
						fill = Mathf.Clamp01(1f - (float)remaining4 / baseTicks3);
						remainingTicks = remaining4;
						return true;
					}
					return false;
				}
				else
				{
					if (InspectPanePatch.cachedPilotConsole != null && InspectPanePatch.cachedPilotConsole.parent == thing)
					{
						Building_GravEngine engine = InspectPanePatch.cachedPilotConsole.engine;
						if (engine != null)
						{
							int remaining5 = engine.cooldownCompleteTick - Find.TickManager.TicksGame;
							float baseTicks4;
							if (remaining5 > 0 && InspectPanePatch.TrackChargeBase(thing, (float)remaining5, out baseTicks4) && baseTicks4 > 0f)
							{
								fill = Mathf.Clamp01(1f - (float)remaining5 / baseTicks4);
								remainingTicks = remaining5;
								return true;
							}
						}
						return false;
					}
					if (InspectPanePatch.cachedInterceptor == null || InspectPanePatch.cachedInterceptor.ChargingTicksLeft <= 0)
					{
						return false;
					}
					int total = InspectPanePatch.cachedInterceptor.Props.chargeDurationTicks;
					int remaining6 = InspectPanePatch.cachedInterceptor.ChargingTicksLeft;
					if (total > 0)
					{
						fill = Mathf.Clamp01(1f - (float)remaining6 / (float)total);
						remainingTicks = remaining6;
						return true;
					}
					return false;
				}
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000A3D8 File Offset: 0x000085D8
		private static bool PumpPowerOn()
		{
			CompPowerTrader trader = InspectPanePatch.cachedPower as CompPowerTrader;
			return trader == null || trader.PowerOn;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000A3FC File Offset: 0x000085FC
		private static bool IsChargeSource(Thing thing)
		{
			return (InspectPanePatch.cachedHibernatable != null && InspectPanePatch.cachedHibernatable.parent == thing) || (InspectPanePatch.cachedSpawnerPawn != null && InspectPanePatch.cachedSpawnerPawn.parent == thing) || (InspectPanePatch.cachedCountdown != null && InspectPanePatch.cachedCountdown.parent == thing) || (InspectPanePatch.cachedPollutionPump != null && InspectPanePatch.cachedPollutionPump.parent == thing) || (InspectPanePatch.cachedTerrainPumpDry != null && InspectPanePatch.cachedTerrainPumpDry.parent == thing) || InspectPanePatch.cachedGravEngine != null || (InspectPanePatch.cachedPilotConsole != null && InspectPanePatch.cachedPilotConsole.parent == thing && InspectPanePatch.cachedPilotConsole.engine != null);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000A499 File Offset: 0x00008699
		private static bool TrackChargeBase(Thing thing, float remaining, out float baseTicks)
		{
			if (InspectPanePatch.cachedChargeOwner != thing)
			{
				InspectPanePatch.cachedChargeOwner = thing;
				InspectPanePatch.cachedChargeTotal = remaining;
			}
			else if (remaining > InspectPanePatch.cachedChargeTotal)
			{
				InspectPanePatch.cachedChargeTotal = remaining;
			}
			baseTicks = InspectPanePatch.cachedChargeTotal;
			return baseTicks > 0f;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000A4D0 File Offset: 0x000086D0
		private static List<InspectPanePatch.BarRowInfo> CollectWorldObjectBars(WorldObject wo)
		{
			InspectPanePatch.BeginEaseFrame(wo);
			List<InspectPanePatch.BarRowInfo> list = InspectPanePatch.CollectSpecs(MyModTemplateSettings.worldObjectBarOrder, (MyModTemplateSettings.BarType type) => InspectPanePatch.WorldObjectBarSpec(type, wo));
			InspectPanePatch.EaseCollectedBars(list);
			return list;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000A514 File Offset: 0x00008714
		private static InspectPanePatch.BarRowInfo? WorldObjectBarSpec(MyModTemplateSettings.BarType type, WorldObject wo)
		{
			if (type == MyModTemplateSettings.BarType.TimeRemaining)
			{
				return InspectPanePatch.TimeRemainingSpec(wo);
			}
			if (type == MyModTemplateSettings.BarType.FactionRelation)
			{
				return InspectPanePatch.FactionRelationSpec(wo);
			}
			if (type != MyModTemplateSettings.BarType.Strength)
			{
				return null;
			}
			return InspectPanePatch.StrengthSpec(wo);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000A550 File Offset: 0x00008750
		private static InspectPanePatch.BarRowInfo? TimeRemainingSpec(WorldObject wo)
		{
			if (!MyModTemplateSettings.enableTimeRemainingBar)
			{
				return null;
			}
			TimeoutComp timeout = wo.GetComponent<TimeoutComp>();
			if (timeout == null || !timeout.Active)
			{
				return null;
			}
			if (MyModTemplateSettings.autoHideTimeRemainingAtZero && timeout.TicksLeft <= 0)
			{
				return null;
			}
			int ticksLeft = Math.Max(0, timeout.TicksLeft);
			long total = (long)ticksLeft + (long)(Find.TickManager.TicksGame - wo.creationGameTicks);
			float fill = (total > 0L) ? Mathf.Clamp01((float)ticksLeft / (float)total) : 1f;
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.TimeRemainingLabel".Translate(), InspectPanePatch.FormatValueText(MyModTemplateSettings.timeRemainingValueStyle, ticksLeft.ToStringTicksToPeriod(true, false, true, true, false), fill, false), fill, MyModTemplateSettings.timeRemainingColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.timeRemainingBarHeightOffset), MyModTemplateSettings.timeRemainingFontScale, MyModTemplateSettings.timeRemainingBarSpan, MyModTemplateSettings.BarType.TimeRemaining, null, null));
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000A630 File Offset: 0x00008830
		private static InspectPanePatch.BarRowInfo? FactionRelationSpec(WorldObject wo)
		{
			if (!MyModTemplateSettings.enableFactionRelationBar)
			{
				return null;
			}
			Faction faction = wo.Faction;
			if (faction == null || faction == Faction.OfPlayer || !faction.HasGoodwill)
			{
				return null;
			}
			int naturalGoodwill = faction.NaturalGoodwill;
			int goodwill = faction.PlayerGoodwill;
			Color color = (goodwill < 0) ? ColoredText.FactionColor_Hostile : ((goodwill > 0) ? ColoredText.FactionColor_Ally : ColoredText.FactionColor_Neutral);
			float cap = 75f;
			Action<Rect> onBarDrawn = null;
			if (MyModTemplateSettings.showRelationThresholdMarker)
			{
				int wd2Cap;
				cap = (WorldDominationReflection.TryGetGoodwillCap(out wd2Cap) ? ((float)wd2Cap) : 100f);
				if (MyModTemplateSettings.enableThresholdMarkers && cap > 75f)
				{
					float markerFraction = 75f / cap;
					onBarDrawn = delegate(Rect barRect)
					{
						InspectPanePatch.DrawThresholdMarker(barRect, markerFraction);
					};
				}
			}
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.FactionRelationLabel".Translate(), InspectPanePatch.FormatValueText(MyModTemplateSettings.factionRelationValueStyle, goodwill.ToString(), Mathf.Clamp((float)goodwill / cap, -1f, 1f), true), Mathf.Clamp01((float)Mathf.Abs(goodwill) / cap), color, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.factionRelationBarHeightOffset), MyModTemplateSettings.factionRelationFontScale, MyModTemplateSettings.factionRelationBarSpan, MyModTemplateSettings.BarType.FactionRelation, onBarDrawn, null));
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000A758 File Offset: 0x00008958
		private static InspectPanePatch.BarRowInfo? StrengthSpec(WorldObject wo)
		{
			if (!MyModTemplateSettings.enableStrengthBar)
			{
				return null;
			}
			WorldObjectComp comp = WorldDominationReflection.FindComp(wo);
			float current;
			float max;
			if (comp != null && WorldDominationReflection.TryGetStrength(comp, out current, out max))
			{
				return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildStrengthBar(current, max));
			}
			float tCurrent;
			float tMax;
			if (WorldDominationReflection.TryGetTravelerStrength(wo, out tCurrent, out tMax))
			{
				return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildStrengthBar(tCurrent, tMax));
			}
			return null;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000A7C0 File Offset: 0x000089C0
		private static InspectPanePatch.BarRowInfo BuildStrengthBar(float current, float max)
		{
			float fill = Mathf.Clamp01(current / max);
			string label = "BetterInspectPane.StrengthLabel".Translate();
			MyModTemplateSettings.ValueDisplayStyle strengthValueStyle = MyModTemplateSettings.strengthValueStyle;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendFormatted<int>(Mathf.RoundToInt(current));
			defaultInterpolatedStringHandler.AppendLiteral(" / ");
			defaultInterpolatedStringHandler.AppendFormatted<int>(Mathf.RoundToInt(max));
			return InspectPanePatch.BuildBar(label, InspectPanePatch.FormatValueText(strengthValueStyle, defaultInterpolatedStringHandler.ToStringAndClear(), fill, false), fill, MyModTemplateSettings.strengthColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.strengthBarHeightOffset), MyModTemplateSettings.strengthFontScale, MyModTemplateSettings.strengthBarSpan, MyModTemplateSettings.BarType.Strength, null, null);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000A84C File Offset: 0x00008A4C
		private static List<InspectPanePatch.BarRowInfo> CollectZoneBars(Zone zone)
		{
			InspectPanePatch.BeginEaseFrame(zone);
			List<InspectPanePatch.BarRowInfo> list = InspectPanePatch.CollectSpecs(MyModTemplateSettings.zoneBarOrder, (MyModTemplateSettings.BarType type) => InspectPanePatch.ZoneBarSpec(type, zone));
			InspectPanePatch.EaseCollectedBars(list);
			return list;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000A890 File Offset: 0x00008A90
		private static InspectPanePatch.BarRowInfo? ZoneBarSpec(MyModTemplateSettings.BarType type, Zone zone)
		{
			switch (type)
			{
			case MyModTemplateSettings.BarType.Growing:
				return InspectPanePatch.GrowingSpec(zone);
			case MyModTemplateSettings.BarType.ZoneGrowth:
				return InspectPanePatch.ZoneGrowthSpec(zone);
			case MyModTemplateSettings.BarType.Storage:
				return InspectPanePatch.StorageSpec(zone);
			case MyModTemplateSettings.BarType.Fishing:
				return InspectPanePatch.FishingSpec(zone);
			default:
				return null;
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000A8DC File Offset: 0x00008ADC
		private static InspectPanePatch.BarRowInfo? GrowingSpec(Zone zone)
		{
			if (!MyModTemplateSettings.enableGrowingBar || !InspectPanePatch.IsGrowingZone(zone) || InspectPanePatch.cachedGrowingTotal <= 0)
			{
				return null;
			}
			float fill = Mathf.Clamp01((float)InspectPanePatch.cachedGrowingPlanted / (float)InspectPanePatch.cachedGrowingTotal);
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.GrowingLabel".Translate(), InspectPanePatch.GetGrowingValueText(fill), fill, MyModTemplateSettings.growingColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.growingBarHeightOffset), MyModTemplateSettings.growingFontScale, MyModTemplateSettings.growingBarSpan, MyModTemplateSettings.BarType.Growing, null, null));
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000A95C File Offset: 0x00008B5C
		private static InspectPanePatch.BarRowInfo? ZoneGrowthSpec(Zone zone)
		{
			if (!MyModTemplateSettings.enableZoneGrowthBar || !InspectPanePatch.IsGrowingZone(zone) || InspectPanePatch.cachedZoneGrowthCount <= 0)
			{
				return null;
			}
			float fill = Mathf.Clamp01(InspectPanePatch.cachedZoneGrowth);
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.ZoneGrowthLabel".Translate(), InspectPanePatch.GetZoneGrowthValueText(InspectPanePatch.GetZonePlantDef(zone), fill), fill, MyModTemplateSettings.zoneGrowthColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.zoneGrowthBarHeightOffset), MyModTemplateSettings.zoneGrowthFontScale, MyModTemplateSettings.zoneGrowthBarSpan, MyModTemplateSettings.BarType.ZoneGrowth, null, null));
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000A9D8 File Offset: 0x00008BD8
		private static InspectPanePatch.BarRowInfo? StorageSpec(ISelectable sel)
		{
			if (!MyModTemplateSettings.enableStorageBar)
			{
				return null;
			}
			ThingComp pipeComp = InspectPanePatch.cachedPipeResource;
			Thing pipeThing = sel as Thing;
			float pipeStored;
			float pipeCapacity;
			if (pipeThing != null && pipeComp != null && pipeComp.parent == pipeThing && PipeNetReflection.TryGetContainerData(pipeComp, out pipeStored, out pipeCapacity) && pipeCapacity > 0f)
			{
				float pipeFill = Mathf.Clamp01(pipeStored / pipeCapacity);
				Color rc;
				Color pipeColor = (MyModTemplateSettings.useResourceColor && PipeNetReflection.TryGetResourceColor(pipeComp, out rc) && rc.a > 0f) ? rc : MyModTemplateSettings.storageColor;
				return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.StorageLabel".Translate(), InspectPanePatch.GetPipeContainerValueText(pipeStored, pipeCapacity, pipeFill), pipeFill, pipeColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.storageBarHeightOffset), MyModTemplateSettings.storageFontScale, MyModTemplateSettings.storageBarSpan, MyModTemplateSettings.BarType.Storage, null, null));
			}
			if ((!(sel is Zone_Stockpile) && !(sel is Building_Storage) && !(sel is Building_Bookcase)) || InspectPanePatch.cachedStorageTotal <= 0)
			{
				return null;
			}
			float fill = Mathf.Clamp01((float)InspectPanePatch.cachedStorageUsed / (float)InspectPanePatch.cachedStorageTotal);
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.StorageLabel".Translate(), InspectPanePatch.GetStorageValueText(fill), fill, MyModTemplateSettings.storageColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.storageBarHeightOffset), MyModTemplateSettings.storageFontScale, MyModTemplateSettings.storageBarSpan, MyModTemplateSettings.BarType.Storage, null, null));
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000AB24 File Offset: 0x00008D24
		private static InspectPanePatch.BarRowInfo? FishingSpec(Zone zone)
		{
			if (MyModTemplateSettings.enableFishingBar)
			{
				Zone_Fishing fishing = zone as Zone_Fishing;
				if (fishing != null && InspectPanePatch.cachedFishingTarget > 0)
				{
					float fill = Mathf.Clamp01((float)InspectPanePatch.cachedFishingRemaining / (float)InspectPanePatch.cachedFishingTarget);
					Action<Rect> onBarDrawn = MyModTemplateSettings.showFishingTargetPctMarker ? delegate(Rect barRect)
					{
						InspectPanePatch.DrawThresholdMarker(barRect, fishing.targetPopulationPct);
					} : null;
					return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.FishingLabel".Translate(), InspectPanePatch.GetFishingValueText(fill), fill, MyModTemplateSettings.fishingColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.fishingBarHeightOffset), MyModTemplateSettings.fishingFontScale, MyModTemplateSettings.fishingBarSpan, MyModTemplateSettings.BarType.Fishing, onBarDrawn, null));
				}
			}
			return null;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000ABCB File Offset: 0x00008DCB
		private static bool TryGetWorkProgress(Thing thing, out float workLeft, out float totalWork, out bool buildingSource)
		{
			if (InspectPanePatch.TryGetCraftingWorkProgress(thing, out workLeft, out totalWork))
			{
				buildingSource = false;
				return true;
			}
			buildingSource = true;
			return InspectPanePatch.TryGetBuildingWorkProgress(thing, out workLeft, out totalWork);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000ABE8 File Offset: 0x00008DE8
		private static bool IsWorkSource(Thing thing)
		{
			return thing is Building_GeneAssembler || thing is Building_FermentingBarrel || thing is Building_MechGestator || thing is Building_SubcoreScanner || thing is Building_GrowthVat || thing is Building_GeneExtractor || InspectPanePatch.cachedScanner != null || InspectPanePatch.cachedVefProcessor != null || InspectPanePatch.cachedDeepDrill != null || InspectPanePatch.cachedBiosculpter != null || InspectPanePatch.cachedAtomizer != null || FortifiedWorkTableReflection.IsAutonomousWorkTable(thing);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000AC50 File Offset: 0x00008E50
		private static bool TryGetCraftingWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			workLeft = 0f;
			totalWork = 0f;
			UnfinishedThing uft = thing as UnfinishedThing;
			if (uft != null && uft.Initialized && uft.Recipe != null)
			{
				totalWork = uft.Recipe.WorkAmountTotal(uft);
				if (totalWork > 0f)
				{
					workLeft = uft.workLeft;
					return true;
				}
			}
			Frame frame = thing as Frame;
			if (frame != null)
			{
				totalWork = frame.WorkToBuild;
				if (totalWork > 0f)
				{
					workLeft = frame.WorkLeft;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000ACCC File Offset: 0x00008ECC
		private static bool TryGetBuildingWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			return InspectPanePatch.TryGetGeneAssemblerWorkProgress(thing, out workLeft, out totalWork) || InspectPanePatch.TryGetFermentingWorkProgress(thing, out workLeft, out totalWork) || InspectPanePatch.TryGetScannerWorkProgress(thing, out workLeft, out totalWork) || InspectPanePatch.TryGetVefWorkProgress(thing, out workLeft, out totalWork) || InspectPanePatch.TryGetDeepDrillWorkProgress(thing, out workLeft, out totalWork) || InspectPanePatch.TryGetBiosculpterWorkProgress(thing, out workLeft, out totalWork) || InspectPanePatch.TryGetGestatorWorkProgress(thing, out workLeft, out totalWork) || InspectPanePatch.TryGetAutonomousWorkProgress(thing, out workLeft, out totalWork) || InspectPanePatch.TryGetSubcoreWorkProgress(thing, out workLeft, out totalWork) || InspectPanePatch.TryGetGrowthVatWorkProgress(thing, out workLeft, out totalWork) || InspectPanePatch.TryGetAtomizerWorkProgress(thing, out workLeft, out totalWork) || InspectPanePatch.TryGetGeneExtractorWorkProgress(thing, out workLeft, out totalWork);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000AD51 File Offset: 0x00008F51
		private static void EmitBuildingProgress(float fill, out float workLeft, out float totalWork)
		{
			totalWork = 100f;
			workLeft = Mathf.Max(0f, (1f - fill) * 100f);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000AD74 File Offset: 0x00008F74
		private static bool TryGetGeneAssemblerWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			workLeft = 0f;
			totalWork = 0f;
			Building_GeneAssembler geneAssembler = thing as Building_GeneAssembler;
			if (geneAssembler != null && geneAssembler.Working)
			{
				InspectPanePatch.EmitBuildingProgress(geneAssembler.ProgressPercent, out workLeft, out totalWork);
				return true;
			}
			return false;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000ADB4 File Offset: 0x00008FB4
		private static bool TryGetFermentingWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			workLeft = 0f;
			totalWork = 0f;
			Building_FermentingBarrel barrel = thing as Building_FermentingBarrel;
			if (barrel != null && !barrel.Fermented && barrel.SpaceLeftForWort < 25)
			{
				InspectPanePatch.EmitBuildingProgress(barrel.Progress, out workLeft, out totalWork);
				return true;
			}
			return false;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000ADFC File Offset: 0x00008FFC
		private static bool TryGetScannerWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			workLeft = 0f;
			totalWork = 0f;
			float scannerFill;
			if (InspectPanePatch.cachedScanner != null && InspectPanePatch.TryGetScannerProgress(InspectPanePatch.cachedScanner, out scannerFill))
			{
				InspectPanePatch.EmitBuildingProgress(scannerFill, out workLeft, out totalWork);
				return true;
			}
			return false;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000AE38 File Offset: 0x00009038
		private static bool TryGetVefWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			workLeft = 0f;
			totalWork = 0f;
			float processorFill;
			if (InspectPanePatch.cachedVefProcessor != null && VEFProcessorReflection.TryGetProgress(InspectPanePatch.cachedVefProcessor, out processorFill))
			{
				InspectPanePatch.EmitBuildingProgress(processorFill, out workLeft, out totalWork);
				return true;
			}
			return false;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000AE73 File Offset: 0x00009073
		private static bool TryGetDeepDrillWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			workLeft = 0f;
			totalWork = 0f;
			if (InspectPanePatch.cachedDeepDrill != null && InspectPanePatch.cachedDeepDrill.ValuableResourcesPresent())
			{
				InspectPanePatch.EmitBuildingProgress(Mathf.Clamp01(InspectPanePatch.cachedDeepDrill.ProgressToNextPortionPercent), out workLeft, out totalWork);
				return true;
			}
			return false;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000AEB0 File Offset: 0x000090B0
		private static bool TryGetBiosculpterWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			workLeft = 0f;
			totalWork = 0f;
			if (InspectPanePatch.cachedBiosculpter != null && InspectPanePatch.cachedBiosculpter.State == BiosculpterPodState.Occupied && InspectPanePatch.cachedBiosculpter.CurrentCycle != null && InspectPanePatch.BiosculpterTicksRemainingField != null)
			{
				float totalTicks = InspectPanePatch.cachedBiosculpter.CurrentCycle.Props.durationDays * 60000f;
				FieldInfo biosculpterTicksRemainingField = InspectPanePatch.BiosculpterTicksRemainingField;
				object obj = (biosculpterTicksRemainingField != null) ? biosculpterTicksRemainingField.GetValue(InspectPanePatch.cachedBiosculpter) : null;
				if (obj is float)
				{
					float ticksRemaining = (float)obj;
					if (totalTicks > 0f)
					{
						InspectPanePatch.EmitBuildingProgress(Mathf.Clamp01(1f - ticksRemaining / totalTicks), out workLeft, out totalWork);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000AF5C File Offset: 0x0000915C
		private static bool TryGetGestatorWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			workLeft = 0f;
			totalWork = 0f;
			Building_MechGestator gestator = thing as Building_MechGestator;
			Bill_Mech mechBill;
			bool flag;
			if (gestator != null)
			{
				mechBill = gestator.ActiveMechBill;
				flag = (mechBill != null);
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				FormingState state = mechBill.State;
				bool flag3 = state - FormingState.Preparing <= 1;
				flag2 = flag3;
			}
			if (flag2 && mechBill.recipe != null)
			{
				float cycleTicks = (float)mechBill.recipe.formingTicks;
				if (mechBill.recipe.gestationCycles > 0 && cycleTicks > 0f)
				{
					float currentCycleFill = Mathf.Clamp01(1f - mechBill.formingTicks / cycleTicks);
					InspectPanePatch.EmitBuildingProgress(Mathf.Clamp01(((float)mechBill.GestationCyclesCompleted + currentCycleFill) / (float)mechBill.recipe.gestationCycles), out workLeft, out totalWork);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000B018 File Offset: 0x00009218
		private static bool TryGetAutonomousWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			workLeft = 0f;
			totalWork = 0f;
			float autoRemaining;
			if (!FortifiedWorkTableReflection.IsAutonomousWorkTable(thing) || !FortifiedWorkTableReflection.TryGetWorkRemaining(thing, out autoRemaining))
			{
				return false;
			}
			if (InspectPanePatch.cachedAutoWorkOwner != thing)
			{
				InspectPanePatch.cachedAutoWorkOwner = thing;
				InspectPanePatch.cachedAutoWorkTotal = autoRemaining;
			}
			else if (autoRemaining > InspectPanePatch.cachedAutoWorkTotal)
			{
				InspectPanePatch.cachedAutoWorkTotal = autoRemaining;
			}
			if (InspectPanePatch.cachedAutoWorkTotal > 0f && autoRemaining > 0f)
			{
				InspectPanePatch.EmitBuildingProgress(Mathf.Clamp01(1f - autoRemaining / InspectPanePatch.cachedAutoWorkTotal), out workLeft, out totalWork);
				return true;
			}
			return false;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000B09C File Offset: 0x0000929C
		private static bool TryGetSubcoreWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			workLeft = 0f;
			totalWork = 0f;
			Building_SubcoreScanner subcoreScanner = thing as Building_SubcoreScanner;
			if (subcoreScanner != null && subcoreScanner.State == SubcoreScannerState.Occupied && InspectPanePatch.SubcoreScannerFabricationTicksField != null && subcoreScanner.def.building.subcoreScannerTicks > 0)
			{
				float totalTicks = (float)subcoreScanner.def.building.subcoreScannerTicks;
				FieldInfo subcoreScannerFabricationTicksField = InspectPanePatch.SubcoreScannerFabricationTicksField;
				object obj = (subcoreScannerFabricationTicksField != null) ? subcoreScannerFabricationTicksField.GetValue(subcoreScanner) : null;
				float num;
				if (obj is int)
				{
					int ticksLeft = (int)obj;
					num = Mathf.Clamp01(1f - (float)ticksLeft / totalTicks);
				}
				else
				{
					num = 0f;
				}
				float subcoreFill = num;
				if (subcoreFill > 0f)
				{
					InspectPanePatch.EmitBuildingProgress(subcoreFill, out workLeft, out totalWork);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000B154 File Offset: 0x00009354
		private static bool TryGetGrowthVatWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			workLeft = 0f;
			totalWork = 0f;
			Building_GrowthVat vat = thing as Building_GrowthVat;
			if (vat != null && vat.Working)
			{
				if (vat.selectedEmbryo != null)
				{
					InspectPanePatch.EmitBuildingProgress(vat.EmbryoGestationPct, out workLeft, out totalWork);
					return true;
				}
				Pawn child = vat.SelectedPawn;
				if (child != null)
				{
					InspectPanePatch.EmitBuildingProgress(Mathf.Clamp01(child.ageTracker.AgeBiologicalYearsFloat / 18f), out workLeft, out totalWork);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000B1C4 File Offset: 0x000093C4
		private static bool TryGetAtomizerWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			workLeft = 0f;
			totalWork = 0f;
			if (InspectPanePatch.cachedAtomizer != null && !InspectPanePatch.cachedAtomizer.Empty)
			{
				int total = InspectPanePatch.cachedAtomizer.TotalStackCount * InspectPanePatch.cachedAtomizer.TicksPerAtomize;
				if (total > 0)
				{
					InspectPanePatch.EmitBuildingProgress(Mathf.Clamp01(1f - (float)InspectPanePatch.cachedAtomizer.TicksLeftUntilAllAtomized / (float)total), out workLeft, out totalWork);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000B230 File Offset: 0x00009430
		private static bool TryGetGeneExtractorWorkProgress(Thing thing, out float workLeft, out float totalWork)
		{
			workLeft = 0f;
			totalWork = 0f;
			Building_GeneExtractor extractor = thing as Building_GeneExtractor;
			if (extractor != null && extractor.Working && InspectPanePatch.GeneExtractorTicksRemainingField != null)
			{
				object value = InspectPanePatch.GeneExtractorTicksRemainingField.GetValue(extractor);
				if (value is int)
				{
					int ticksRemaining = (int)value;
					if (ticksRemaining >= 0)
					{
						InspectPanePatch.EmitBuildingProgress(Mathf.Clamp01(1f - (float)ticksRemaining / 30000f), out workLeft, out totalWork);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000B2A8 File Offset: 0x000094A8
		private static bool TryGetScannerProgress(CompScanner scanner, out float fill)
		{
			fill = 0f;
			FieldInfo scannerDaysWorkedField = InspectPanePatch.ScannerDaysWorkedField;
			object obj = (scannerDaysWorkedField != null) ? scannerDaysWorkedField.GetValue(scanner) : null;
			if (!(obj is float))
			{
				return false;
			}
			float daysWorked = (float)obj;
			float guaranteedDays = scanner.Props.scanFindGuaranteedDays;
			if (guaranteedDays <= 0f)
			{
				return false;
			}
			fill = Mathf.Clamp01(daysWorked / guaranteedDays);
			return true;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000B304 File Offset: 0x00009504
		private static void AddProgressSample(ref InspectPanePatch.ProgressSample s, Thing thing, float left, bool resetOnOwnerChange = true, float minDeltaFraction = 0f, int maxWindowTicks = 0, int smoothTicks = 30)
		{
			int ticks = Find.TickManager.TicksGame;
			s.raiseConfirmTicks = Mathf.Max(90, smoothTicks);
			if (resetOnOwnerChange && s.owner != thing)
			{
				s.owner = thing;
				s.lastTick = ticks;
				s.lastLeft = left;
				s.segTick = ticks;
				s.segLeft = left;
				s.progTick = ticks;
				s.lastGap = 0;
				s.segValid = false;
				s.activeTicks = 0;
				s.shownTicks = -1;
				s.raiseSinceTick = 0;
				s.avgRate = 0f;
				return;
			}
			if (s.lastTick == ticks)
			{
				s.lastLeft = left;
				return;
			}
			s.lastTick = ticks;
			s.lastLeft = left;
			if (left <= 0f || left > s.segLeft)
			{
				s.segTick = ticks;
				s.segLeft = left;
				s.progTick = ticks;
				s.segValid = false;
				s.shownTicks = -1;
				s.raiseSinceTick = 0;
				return;
			}
			if (left >= s.segLeft)
			{
				return;
			}
			int gap = ticks - s.progTick;
			s.progTick = ticks;
			if (s.lastGap > 0 && gap > Mathf.Max(30, s.lastGap * 3))
			{
				s.segTick = ticks;
				s.segLeft = left;
				s.segValid = true;
				return;
			}
			s.lastGap = gap;
			if (!s.segValid)
			{
				s.segTick = ticks;
				s.segLeft = left;
				s.segValid = true;
				return;
			}
			int span = ticks - s.segTick;
			float delta = s.segLeft - left;
			if (minDeltaFraction > 0f && delta < s.segLeft * minDeltaFraction && (maxWindowTicks <= 0 || span < maxWindowTicks))
			{
				return;
			}
			if (span > 0)
			{
				float instRate = delta / (float)span;
				s.activeTicks = Mathf.Min(s.activeTicks + span, smoothTicks);
				float alpha = Mathf.Clamp01((float)span / (float)Mathf.Max(1, s.activeTicks));
				s.avgRate += (instRate - s.avgRate) * alpha;
			}
			s.segTick = ticks;
			s.segLeft = left;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000B4F8 File Offset: 0x000096F8
		private static int EstimateRemainingTicks(ref InspectPanePatch.ProgressSample s, float left)
		{
			if (left <= 0f || s.avgRate <= 0f)
			{
				return -1;
			}
			float remainingTicks = left / s.avgRate;
			if (remainingTicks < 0f || remainingTicks > 2.1474836E+09f || float.IsNaN(remainingTicks))
			{
				return -1;
			}
			return Mathf.RoundToInt(remainingTicks);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000B548 File Offset: 0x00009748
		private static int UpdateShownRemaining(ref InspectPanePatch.ProgressSample s, int raw)
		{
			int ticks = Find.TickManager.TicksGame;
			if (ticks - s.progTick > Mathf.Max(30, s.lastGap * 3))
			{
				s.raiseSinceTick = 0;
				return -1;
			}
			if (raw < 0)
			{
				return s.shownTicks;
			}
			if (s.shownTicks < 0 || raw <= s.shownTicks)
			{
				s.shownTicks = raw;
				s.raiseSinceTick = 0;
				return s.shownTicks;
			}
			if (s.raiseSinceTick == 0)
			{
				s.raiseSinceTick = ticks;
			}
			else if (ticks - s.raiseSinceTick >= Mathf.Max(1, s.raiseConfirmTicks))
			{
				s.shownTicks = raw;
				s.raiseSinceTick = 0;
			}
			return s.shownTicks;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000B5F0 File Offset: 0x000097F0
		private static List<InspectPanePatch.BarRowInfo> CollectPawnBars(Pawn pawn)
		{
			InspectPanePatch.BeginEaseFrame(pawn);
			List<InspectPanePatch.BarRowInfo> list = InspectPanePatch.CollectSpecs(MyModTemplateSettings.pawnBarOrder, (MyModTemplateSettings.BarType type) => InspectPanePatch.PawnBarSpec(type, pawn));
			InspectPanePatch.EaseCollectedBars(list);
			return list;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000B634 File Offset: 0x00009834
		private static InspectPanePatch.BarRowInfo? PawnBarSpec(MyModTemplateSettings.BarType type, Pawn pawn)
		{
			if (!BoundedRationalityReflection.IsPawnBarKnown(type, pawn))
			{
				return null;
			}
			if (type == MyModTemplateSettings.BarType.Health)
			{
				return new InspectPanePatch.BarRowInfo?(InspectPanePatch.PawnHealthSpec(pawn));
			}
			switch (type)
			{
			case MyModTemplateSettings.BarType.Bleed:
				return InspectPanePatch.BloodSpec(pawn);
			case MyModTemplateSettings.BarType.Mood:
				return InspectPanePatch.MoodSpec(pawn);
			case MyModTemplateSettings.BarType.Food:
				return InspectPanePatch.FoodSpec(pawn);
			case MyModTemplateSettings.BarType.Rest:
				return InspectPanePatch.RestSpec(pawn);
			case MyModTemplateSettings.BarType.Joy:
				return InspectPanePatch.JoySpec(pawn);
			case MyModTemplateSettings.BarType.MechEnergy:
				return InspectPanePatch.MechEnergySpec(pawn);
			case MyModTemplateSettings.BarType.Milk:
				return InspectPanePatch.MilkSpec(pawn);
			case MyModTemplateSettings.BarType.Wool:
				return InspectPanePatch.WoolSpec(pawn);
			case MyModTemplateSettings.BarType.Breeding:
				return InspectPanePatch.BreedingSpec(pawn);
			case MyModTemplateSettings.BarType.Pain:
				return InspectPanePatch.PainSpec(pawn);
			case MyModTemplateSettings.BarType.Bladder:
				return InspectPanePatch.BladderSpec(pawn);
			case MyModTemplateSettings.BarType.Hygiene:
				return InspectPanePatch.HygieneSpec(pawn);
			case MyModTemplateSettings.BarType.Thirst:
				return InspectPanePatch.ThirstSpec(pawn);
			default:
				return null;
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000B708 File Offset: 0x00009908
		private static InspectPanePatch.BarRowInfo PawnHealthSpec(Pawn pawn)
		{
			float fill = Mathf.Clamp01(pawn.health.summaryHealth.SummaryHealthPercent);
			return InspectPanePatch.BuildBar("BetterInspectPane.PawnHealthLabel".Translate(), InspectPanePatch.FormatValueText(MyModTemplateSettings.pawnHealthValueStyle, InspectPanePatch.FormatPercentText(fill, 0, false), fill, false), fill, InspectPanePatch.GetHealthColor(fill), MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.pawnHealthBarHeightOffset), MyModTemplateSettings.pawnHealthFontScale, MyModTemplateSettings.pawnHealthBarSpan, MyModTemplateSettings.BarType.Health, null, null);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000B774 File Offset: 0x00009974
		private static InspectPanePatch.BarRowInfo? BloodSpec(Pawn pawn)
		{
			if (!MyModTemplateSettings.enableBloodBar || !pawn.health.CanBleed)
			{
				return null;
			}
			Hediff bloodLoss = pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss, false);
			float fill = Mathf.Clamp01(1f - ((bloodLoss != null) ? bloodLoss.Severity : 0f));
			if (fill >= 1f && MyModTemplateSettings.autoHideBloodAtFull)
			{
				return null;
			}
			string numericText = fill.ToStringPercent();
			if (MyModTemplateSettings.bloodValueStyle == MyModTemplateSettings.ValueDisplayStyle.Numeric)
			{
				int deathTicks = HealthUtility.TicksUntilDeathDueToBloodLoss(pawn);
				if (deathTicks != 2147483647)
				{
					numericText = deathTicks.ToStringTicksToPeriod(true, false, true, true, false);
				}
			}
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.BloodLabel".Translate(), InspectPanePatch.FormatValueText(MyModTemplateSettings.bloodValueStyle, numericText, fill, false), fill, MyModTemplateSettings.bloodColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.bloodBarHeightOffset), MyModTemplateSettings.bloodFontScale, MyModTemplateSettings.bloodBarSpan, MyModTemplateSettings.BarType.Bleed, delegate(Rect barRect)
			{
				InspectPanePatch.DrawBleedThresholdMarkers(barRect);
			}, null));
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000B87C File Offset: 0x00009A7C
		[NullableContext(2)]
		private static InspectPanePatch.BarRowInfo? PawnNeedSpec(bool barEnabled, [Nullable(1)] string labelKey, Need need, float heightOffset, float fontScale, Color color, MyModTemplateSettings.BarSpan span, MyModTemplateSettings.ValueDisplayStyle style, MyModTemplateSettings.BarType type, Action<Rect> onBarDrawn = null)
		{
			if (!barEnabled || need == null)
			{
				return null;
			}
			float fill = Mathf.Clamp01(need.CurLevelPercentage);
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar(labelKey.Translate(), InspectPanePatch.FormatValueText(style, fill.ToStringPercent(), fill, false), fill, color, MyModTemplateSettings.BarHeightFor(heightOffset), fontScale, span, type, onBarDrawn, need));
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000B8DC File Offset: 0x00009ADC
		private static InspectPanePatch.BarRowInfo? MoodSpec(Pawn pawn)
		{
			Pawn_NeedsTracker needs = pawn.needs;
			Need mood = (needs != null) ? needs.mood : null;
			return InspectPanePatch.PawnNeedSpec(MyModTemplateSettings.enableMoodBar, "BetterInspectPane.MoodLabel".Translate(), mood, MyModTemplateSettings.moodBarHeightOffset, MyModTemplateSettings.moodFontScale, MyModTemplateSettings.moodColor, MyModTemplateSettings.moodBarSpan, MyModTemplateSettings.moodValueStyle, MyModTemplateSettings.BarType.Mood, (mood != null) ? delegate(Rect barRect)
			{
				InspectPanePatch.DrawMoodThresholdMarkers(barRect, pawn);
			} : null);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000B958 File Offset: 0x00009B58
		private static InspectPanePatch.BarRowInfo? FoodSpec(Pawn pawn)
		{
			bool enableFoodBar = MyModTemplateSettings.enableFoodBar;
			string labelKey = "BetterInspectPane.FoodLabel";
			Pawn_NeedsTracker needs = pawn.needs;
			return InspectPanePatch.PawnNeedSpec(enableFoodBar, labelKey, (needs != null) ? needs.food : null, MyModTemplateSettings.foodBarHeightOffset, MyModTemplateSettings.foodFontScale, MyModTemplateSettings.foodColor, MyModTemplateSettings.foodBarSpan, MyModTemplateSettings.foodValueStyle, MyModTemplateSettings.BarType.Food, null);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000B9A4 File Offset: 0x00009BA4
		private static InspectPanePatch.BarRowInfo? RestSpec(Pawn pawn)
		{
			bool enableRestBar = MyModTemplateSettings.enableRestBar;
			string labelKey = "BetterInspectPane.RestLabel";
			Pawn_NeedsTracker needs = pawn.needs;
			return InspectPanePatch.PawnNeedSpec(enableRestBar, labelKey, (needs != null) ? needs.rest : null, MyModTemplateSettings.restBarHeightOffset, MyModTemplateSettings.restFontScale, MyModTemplateSettings.restColor, MyModTemplateSettings.restBarSpan, MyModTemplateSettings.restValueStyle, MyModTemplateSettings.BarType.Rest, null);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000B9F0 File Offset: 0x00009BF0
		private static InspectPanePatch.BarRowInfo? JoySpec(Pawn pawn)
		{
			bool enableJoyBar = MyModTemplateSettings.enableJoyBar;
			string labelKey = "BetterInspectPane.JoyLabel";
			Pawn_NeedsTracker needs = pawn.needs;
			return InspectPanePatch.PawnNeedSpec(enableJoyBar, labelKey, (needs != null) ? needs.joy : null, MyModTemplateSettings.joyBarHeightOffset, MyModTemplateSettings.joyFontScale, MyModTemplateSettings.joyColor, MyModTemplateSettings.joyBarSpan, MyModTemplateSettings.joyValueStyle, MyModTemplateSettings.BarType.Joy, null);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000BA3C File Offset: 0x00009C3C
		private static InspectPanePatch.BarRowInfo? MechEnergySpec(Pawn pawn)
		{
			bool enableMechEnergyBar = MyModTemplateSettings.enableMechEnergyBar;
			string labelKey = "BetterInspectPane.MechEnergyLabel";
			Pawn_NeedsTracker needs = pawn.needs;
			return InspectPanePatch.PawnNeedSpec(enableMechEnergyBar, labelKey, (needs != null) ? needs.energy : null, MyModTemplateSettings.mechEnergyBarHeightOffset, MyModTemplateSettings.mechEnergyFontScale, MyModTemplateSettings.mechEnergyColor, MyModTemplateSettings.mechEnergyBarSpan, MyModTemplateSettings.mechEnergyValueStyle, MyModTemplateSettings.BarType.MechEnergy, null);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000BA88 File Offset: 0x00009C88
		private static InspectPanePatch.BarRowInfo? MilkSpec(Pawn pawn)
		{
			if (!MyModTemplateSettings.enableMilkBar || InspectPanePatch.cachedMilkable == null || InspectPanePatch.cachedMilkable.parent != pawn)
			{
				return null;
			}
			float fill = Mathf.Clamp01(InspectPanePatch.cachedMilkable.Fullness);
			if (fill <= 0f)
			{
				return null;
			}
			int milkTicks;
			int remainingTicks = InspectPanePatch.TryGetMilkRemainingTicks(pawn, InspectPanePatch.cachedMilkable, out milkTicks) ? milkTicks : -1;
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.MilkLabel".Translate(), InspectPanePatch.GetMilkValueText(fill, remainingTicks), fill, MyModTemplateSettings.milkColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.milkBarHeightOffset), MyModTemplateSettings.milkFontScale, MyModTemplateSettings.milkBarSpan, MyModTemplateSettings.BarType.Milk, null, null));
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000BB30 File Offset: 0x00009D30
		private static InspectPanePatch.BarRowInfo? WoolSpec(Pawn pawn)
		{
			if (!MyModTemplateSettings.enableWoolBar || InspectPanePatch.cachedShearable == null || InspectPanePatch.cachedShearable.parent != pawn)
			{
				return null;
			}
			float fill = Mathf.Clamp01(InspectPanePatch.cachedShearable.Fullness);
			if (fill <= 0f)
			{
				return null;
			}
			int woolTicks;
			int remainingTicks = InspectPanePatch.TryGetWoolRemainingTicks(pawn, InspectPanePatch.cachedShearable, out woolTicks) ? woolTicks : -1;
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.WoolLabel".Translate(), InspectPanePatch.GetWoolValueText(fill, remainingTicks), fill, MyModTemplateSettings.woolColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.woolBarHeightOffset), MyModTemplateSettings.woolFontScale, MyModTemplateSettings.woolBarSpan, MyModTemplateSettings.BarType.Wool, null, null));
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000BBD8 File Offset: 0x00009DD8
		private static InspectPanePatch.BarRowInfo? BreedingSpec(Pawn pawn)
		{
			if (!MyModTemplateSettings.enableBreedingBar)
			{
				return null;
			}
			float fill = 0f;
			int remainingTicks = -1;
			if (InspectPanePatch.cachedEggLayer != null && InspectPanePatch.cachedEggLayer.parent == pawn)
			{
				if (InspectPanePatch.EggLayerProgressField != null)
				{
					object value = InspectPanePatch.EggLayerProgressField.GetValue(InspectPanePatch.cachedEggLayer);
					if (value is float)
					{
						float eggProgress = (float)value;
						fill = Mathf.Clamp01(eggProgress);
						int eggTicks;
						if (InspectPanePatch.TryGetEggRemainingTicks(eggProgress, out eggTicks))
						{
							remainingTicks = eggTicks;
						}
					}
				}
			}
			else
			{
				Hediff_Pregnant hp = pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Pregnant, false) as Hediff_Pregnant;
				if (hp != null)
				{
					fill = Mathf.Clamp01(hp.GestationProgress);
					int pregTicks;
					if (InspectPanePatch.TryGetPregnancyRemainingTicks(pawn, hp, out pregTicks))
					{
						remainingTicks = pregTicks;
					}
				}
			}
			if (fill <= 0f)
			{
				return null;
			}
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar("BetterInspectPane.BreedingLabel".Translate(), InspectPanePatch.GetBreedingValueText(fill, remainingTicks), fill, MyModTemplateSettings.breedingColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.breedingBarHeightOffset), MyModTemplateSettings.breedingFontScale, MyModTemplateSettings.breedingBarSpan, MyModTemplateSettings.BarType.Breeding, null, null));
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000BCE4 File Offset: 0x00009EE4
		private static InspectPanePatch.BarRowInfo? PainSpec(Pawn pawn)
		{
			if (!MyModTemplateSettings.enablePainBar || !pawn.RaceProps.IsFlesh)
			{
				return null;
			}
			float pain = Mathf.Max(0f, pawn.health.hediffSet.PainTotal);
			if (pain <= 0f && MyModTemplateSettings.autoHidePainAtZero)
			{
				return null;
			}
			float fill = Mathf.Clamp01(pain);
			if (MyModTemplateSettings.invertPainFill)
			{
				fill = 1f - fill;
			}
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar((MyModTemplateSettings.invertPainFill ? "BetterInspectPane.PainToleranceLabel" : "BetterInspectPane.PainLabel").Translate(), InspectPanePatch.FormatValueText(MyModTemplateSettings.painValueStyle, Mathf.RoundToInt(pain * 100f).ToString() + "%", fill, false), fill, MyModTemplateSettings.painColor, MyModTemplateSettings.BarHeightFor(MyModTemplateSettings.painBarHeightOffset), MyModTemplateSettings.painFontScale, MyModTemplateSettings.painBarSpan, MyModTemplateSettings.BarType.Pain, delegate(Rect barRect)
			{
				InspectPanePatch.DrawPainThresholdMarkers(barRect, pawn, MyModTemplateSettings.invertPainFill);
			}, null));
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000BDEC File Offset: 0x00009FEC
		private static InspectPanePatch.BarRowInfo? DbhNeedSpec(bool barEnabled, string labelKey, [Nullable(2)] Need need, bool invert, float heightOffset, float fontScale, Color color, MyModTemplateSettings.BarSpan span, MyModTemplateSettings.ValueDisplayStyle style, MyModTemplateSettings.BarType type)
		{
			if (!barEnabled || need == null)
			{
				return null;
			}
			float fill = Mathf.Clamp01(need.CurLevelPercentage);
			if (invert)
			{
				fill = 1f - fill;
			}
			return new InspectPanePatch.BarRowInfo?(InspectPanePatch.BuildBar(labelKey.Translate(), InspectPanePatch.FormatValueText(style, fill.ToStringPercent(), fill, false), fill, color, MyModTemplateSettings.BarHeightFor(heightOffset), fontScale, span, type, null, need));
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000BE58 File Offset: 0x0000A058
		private static InspectPanePatch.BarRowInfo? BladderSpec(Pawn pawn)
		{
			return InspectPanePatch.DbhNeedSpec(MyModTemplateSettings.enableBladderBar, "BetterInspectPane.BladderLabel", InspectPanePatch.cachedBladderNeed, MyModTemplateSettings.invertBladderFill, MyModTemplateSettings.bladderBarHeightOffset, MyModTemplateSettings.bladderFontScale, MyModTemplateSettings.bladderColor, MyModTemplateSettings.bladderBarSpan, MyModTemplateSettings.bladderValueStyle, MyModTemplateSettings.BarType.Bladder);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000BE9C File Offset: 0x0000A09C
		private static InspectPanePatch.BarRowInfo? HygieneSpec(Pawn pawn)
		{
			return InspectPanePatch.DbhNeedSpec(MyModTemplateSettings.enableHygieneBar, "BetterInspectPane.HygieneLabel", InspectPanePatch.cachedHygieneNeed, false, MyModTemplateSettings.hygieneBarHeightOffset, MyModTemplateSettings.hygieneFontScale, MyModTemplateSettings.hygieneColor, MyModTemplateSettings.hygieneBarSpan, MyModTemplateSettings.hygieneValueStyle, MyModTemplateSettings.BarType.Hygiene);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000BEDC File Offset: 0x0000A0DC
		private static InspectPanePatch.BarRowInfo? ThirstSpec(Pawn pawn)
		{
			return InspectPanePatch.DbhNeedSpec(MyModTemplateSettings.enableThirstBar, "BetterInspectPane.ThirstLabel", InspectPanePatch.cachedThirstNeed, MyModTemplateSettings.invertThirstFill, MyModTemplateSettings.thirstBarHeightOffset, MyModTemplateSettings.thirstFontScale, MyModTemplateSettings.thirstColor, MyModTemplateSettings.thirstBarSpan, MyModTemplateSettings.thirstValueStyle, MyModTemplateSettings.BarType.Thirst);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000BF1D File Offset: 0x0000A11D
		private static string FormatValueText(MyModTemplateSettings.ValueDisplayStyle style, string numericText, float fill, bool negative = false)
		{
			switch (style)
			{
			case MyModTemplateSettings.ValueDisplayStyle.Numeric:
				return numericText;
			case MyModTemplateSettings.ValueDisplayStyle.Percent:
				return InspectPanePatch.FormatPercentText(fill, 0, negative);
			case MyModTemplateSettings.ValueDisplayStyle.PercentOneDecimal:
				return InspectPanePatch.FormatPercentText(fill, 1, negative);
			case MyModTemplateSettings.ValueDisplayStyle.PercentTwoDecimals:
				return InspectPanePatch.FormatPercentText(fill, 2, negative);
			default:
				return "";
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000BF5C File Offset: 0x0000A15C
		private static string FormatPercentText(float fill, int decimals, bool negative = false)
		{
			float pct = negative ? (Mathf.Clamp(fill, -1f, 1f) * 100f) : (Mathf.Clamp01(fill) * 100f);
			if (decimals <= 0)
			{
				return Mathf.RoundToInt(pct).ToString() + "%";
			}
			return pct.ToString("F" + decimals.ToString()) + "%";
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000BFD0 File Offset: 0x0000A1D0
		private static string GetHealthValueText(Thing thing, float fillPct)
		{
			string text;
			if (thing.MaxHitPoints <= 9999)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler.AppendFormatted<int>(thing.HitPoints);
				defaultInterpolatedStringHandler.AppendLiteral(" / ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(thing.MaxHitPoints);
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(0, 1);
				defaultInterpolatedStringHandler2.AppendFormatted<int>(thing.HitPoints);
				text = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			string numericText = text;
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.healthValueStyle, numericText, fillPct, false);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000C050 File Offset: 0x0000A250
		private static string GetAmmoValueText(float fuel, float capacity, float fill)
		{
			string numericText = (capacity > 9999f) ? (fuel.ToStringDecimalIfSmall() ?? "") : (fuel.ToStringDecimalIfSmall() + " / " + capacity.ToStringDecimalIfSmall());
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.ammoValueStyle, numericText, fill, false);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000C09C File Offset: 0x0000A29C
		private static string GetFreshnessValueText(CompRottable rottable, float fill)
		{
			string numericText = (GenTemperature.RotRateAtTemperature((float)Mathf.RoundToInt(rottable.parent.AmbientTemperature)) < 0.001f) ? "CurrentlyFrozen".Translate() : rottable.TicksUntilRotAtCurrentTemp.ToStringTicksToPeriod(true, false, true, true, false);
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.freshnessValueStyle, numericText, fill, false);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000C0F8 File Offset: 0x0000A2F8
		[NullableContext(2)]
		private static bool TryGetFermentingTicksLeft(Thing thing, out int ticksLeft)
		{
			ticksLeft = 0;
			if (!(InspectPanePatch.FermentingBarrelEstimatedTicksProp == null))
			{
				Building_FermentingBarrel barrel = thing as Building_FermentingBarrel;
				if (barrel != null)
				{
					PropertyInfo fermentingBarrelEstimatedTicksProp = InspectPanePatch.FermentingBarrelEstimatedTicksProp;
					object obj = (fermentingBarrelEstimatedTicksProp != null) ? fermentingBarrelEstimatedTicksProp.GetValue(barrel) : null;
					if (obj is int)
					{
						int i = (int)obj;
						return (ticksLeft = i) >= 0;
					}
					return false;
				}
			}
			return false;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000C154 File Offset: 0x0000A354
		[NullableContext(2)]
		private static bool TryGetGestatorRemainingTicks(Thing thing, out int ticks)
		{
			ticks = 0;
			Building_MechGestator gestator = thing as Building_MechGestator;
			Bill_Mech bill;
			bool flag;
			if (gestator != null)
			{
				bill = gestator.ActiveMechBill;
				flag = (bill != null);
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				FormingState state = bill.State;
				bool flag3 = state - FormingState.Preparing <= 1;
				flag2 = flag3;
			}
			if (flag2 && bill.recipe != null)
			{
				int totalCycles = bill.recipe.gestationCycles;
				float cycleTicks = (float)bill.recipe.formingTicks;
				float speedMul = bill.WorkSpeedMultiplier;
				if (totalCycles > 0 && cycleTicks > 0f && speedMul > 0f)
				{
					float remaining = (bill.formingTicks + (float)Mathf.Max(0, totalCycles - bill.GestationCyclesCompleted - 1) * cycleTicks) / speedMul;
					ticks = Mathf.Max(0, Mathf.RoundToInt(remaining));
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000C210 File Offset: 0x0000A410
		[NullableContext(2)]
		private static bool TryGetGrowthVatRemainingTicks(Thing thing, out int ticks)
		{
			ticks = 0;
			Building_GrowthVat vat = thing as Building_GrowthVat;
			if (vat != null && vat.Working && vat.selectedEmbryo != null && vat.EmbryoGestationTicksRemaining >= 0)
			{
				ticks = vat.EmbryoGestationTicksRemaining;
				return true;
			}
			return false;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000C250 File Offset: 0x0000A450
		[NullableContext(2)]
		private static bool TryGetAtomizerRemainingTicks(Thing thing, out int ticks)
		{
			ticks = 0;
			CompAtomizer a = InspectPanePatch.cachedAtomizer;
			if (a != null && InspectPanePatch.cachedAtomizer.parent == thing && !a.Empty)
			{
				ticks = Mathf.Max(0, a.TicksLeftUntilAllAtomized);
				return true;
			}
			return false;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000C290 File Offset: 0x0000A490
		[NullableContext(2)]
		private static bool TryGetGeneExtractorRemainingTicks(Thing thing, out int ticks)
		{
			ticks = 0;
			Building_GeneExtractor ex = thing as Building_GeneExtractor;
			if (ex != null && ex.Working && InspectPanePatch.GeneExtractorTicksRemainingField != null)
			{
				object value = InspectPanePatch.GeneExtractorTicksRemainingField.GetValue(ex);
				if (value is int)
				{
					int v = (int)value;
					if (v >= 0)
					{
						ticks = v;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000C2E4 File Offset: 0x0000A4E4
		private static string GetWorkValueText(float workLeft, float fill, bool buildingSource)
		{
			int processorTicksLeft;
			if (InspectPanePatch.cachedVefProcessor != null && InspectPanePatch.IsVefProcessorSource(InspectPanePatch.workSample.owner) && VEFProcessorReflection.TryGetRemainingTicks(InspectPanePatch.cachedVefProcessor, out processorTicksLeft))
			{
				return InspectPanePatch.FormatValueText(MyModTemplateSettings.workValueStyle, processorTicksLeft.ToStringTicksToPeriod(true, false, true, true, false), fill, false);
			}
			Thing autoThing = InspectPanePatch.workSample.owner;
			int autoTicksLeft;
			if (autoThing != null && FortifiedWorkTableReflection.IsAutonomousWorkTable(autoThing) && FortifiedWorkTableReflection.TryGetRemainingTicks(autoThing, out autoTicksLeft))
			{
				return InspectPanePatch.FormatValueText(MyModTemplateSettings.workValueStyle, autoTicksLeft.ToStringTicksToPeriod(true, false, true, true, false), fill, false);
			}
			int barrelTicksLeft;
			if (InspectPanePatch.TryGetFermentingTicksLeft(InspectPanePatch.workSample.owner, out barrelTicksLeft))
			{
				return InspectPanePatch.FormatValueText(MyModTemplateSettings.workValueStyle, barrelTicksLeft.ToStringTicksToPeriod(true, false, true, true, false), fill, false);
			}
			int gestatorTicksLeft;
			if (InspectPanePatch.TryGetGestatorRemainingTicks(InspectPanePatch.workSample.owner, out gestatorTicksLeft))
			{
				return InspectPanePatch.FormatValueText(MyModTemplateSettings.workValueStyle, gestatorTicksLeft.ToStringTicksToPeriod(true, false, true, true, false), fill, false);
			}
			int growthVatTicksLeft;
			if (InspectPanePatch.TryGetGrowthVatRemainingTicks(InspectPanePatch.workSample.owner, out growthVatTicksLeft))
			{
				return InspectPanePatch.FormatValueText(MyModTemplateSettings.workValueStyle, growthVatTicksLeft.ToStringTicksToPeriod(true, false, true, true, false), fill, false);
			}
			int atomizerTicksLeft;
			if (InspectPanePatch.TryGetAtomizerRemainingTicks(InspectPanePatch.workSample.owner, out atomizerTicksLeft))
			{
				return InspectPanePatch.FormatValueText(MyModTemplateSettings.workValueStyle, atomizerTicksLeft.ToStringTicksToPeriod(true, false, true, true, false), fill, false);
			}
			int geneExtractorTicksLeft;
			if (InspectPanePatch.TryGetGeneExtractorRemainingTicks(InspectPanePatch.workSample.owner, out geneExtractorTicksLeft))
			{
				return InspectPanePatch.FormatValueText(MyModTemplateSettings.workValueStyle, geneExtractorTicksLeft.ToStringTicksToPeriod(true, false, true, true, false), fill, false);
			}
			int shownTicks = InspectPanePatch.UpdateShownRemaining(ref InspectPanePatch.workSample, InspectPanePatch.EstimateRemainingTicks(ref InspectPanePatch.workSample, workLeft));
			string numericText;
			if (shownTicks >= 0)
			{
				numericText = shownTicks.ToStringTicksToPeriod(true, false, true, true, false);
			}
			else if (buildingSource)
			{
				numericText = Mathf.CeilToInt(fill * 100f).ToString() + "%";
			}
			else
			{
				numericText = workLeft.ToStringWorkAmount();
			}
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.workValueStyle, numericText, fill, false);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000C4AA File Offset: 0x0000A6AA
		[NullableContext(2)]
		private static bool IsVefProcessorSource(Thing thing)
		{
			return InspectPanePatch.cachedVefProcessor != null && InspectPanePatch.cachedVefProcessor.parent == thing;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000C4C4 File Offset: 0x0000A6C4
		private static string GetResearchValueText(float left, float fill, float max)
		{
			int shownTicks = InspectPanePatch.UpdateShownRemaining(ref InspectPanePatch.researchSample, InspectPanePatch.EstimateRemainingTicks(ref InspectPanePatch.researchSample, left));
			float done = max - left;
			string numericText = (shownTicks >= 0) ? shownTicks.ToStringTicksToPeriod(true, false, true, true, false) : ((max > 9999f) ? done.ToStringDecimalIfSmall() : (done.ToStringDecimalIfSmall() + " / " + max.ToString("F0")));
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.researchValueStyle, numericText, fill, false);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000C538 File Offset: 0x0000A738
		private static string GetGrowthValueText(Plant plant, float fill)
		{
			if (fill >= 1f)
			{
				return "BetterInspectPane.Mature".Translate();
			}
			int remainingTicks = Mathf.RoundToInt((1f - fill) * plant.def.plant.growDays * 60000f);
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.growthValueStyle, remainingTicks.ToStringTicksToPeriod(true, false, true, true, false), fill, false);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000C598 File Offset: 0x0000A798
		private static string GetCocoonGrowthValueText(int remainingTicks, float fill)
		{
			if (remainingTicks <= 0)
			{
				return "BetterInspectPane.Mature".Translate();
			}
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.growthValueStyle, remainingTicks.ToStringTicksToPeriod(true, false, true, true, false), fill, false);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000C5C8 File Offset: 0x0000A7C8
		private static string GetGrowingValueText(float fill)
		{
			string text;
			if (InspectPanePatch.cachedGrowingTotal <= 9999)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler.AppendFormatted<int>(InspectPanePatch.cachedGrowingPlanted);
				defaultInterpolatedStringHandler.AppendLiteral(" / ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(InspectPanePatch.cachedGrowingTotal);
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(0, 1);
				defaultInterpolatedStringHandler2.AppendFormatted<int>(InspectPanePatch.cachedGrowingPlanted);
				text = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			string numericText = text;
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.growingValueStyle, numericText, fill, false);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000C644 File Offset: 0x0000A844
		private static string GetZoneGrowthValueText(ThingDef plantDef, float fill)
		{
			if (fill >= 1f)
			{
				return "BetterInspectPane.Mature".Translate();
			}
			int remainingTicks = Mathf.RoundToInt((1f - fill) * plantDef.plant.growDays * 60000f);
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.zoneGrowthValueStyle, remainingTicks.ToStringTicksToPeriod(true, false, true, true, false), fill, false);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000C6A0 File Offset: 0x0000A8A0
		private static string GetStorageValueText(float fill)
		{
			string text;
			if (InspectPanePatch.cachedStorageTotal <= 9999)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler.AppendFormatted<int>(InspectPanePatch.cachedStorageUsed);
				defaultInterpolatedStringHandler.AppendLiteral(" / ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(InspectPanePatch.cachedStorageTotal);
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(0, 1);
				defaultInterpolatedStringHandler2.AppendFormatted<int>(InspectPanePatch.cachedStorageUsed);
				text = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			string numericText = text;
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.storageValueStyle, numericText, fill, false);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000C71C File Offset: 0x0000A91C
		private static string GetPipeContainerValueText(float stored, float capacity, float fill)
		{
			string numericText = (capacity > 9999f) ? (stored.ToString("F0") ?? "") : (stored.ToString("F0") + " / " + capacity.ToString("F0"));
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.storageValueStyle, numericText, fill, false);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000C778 File Offset: 0x0000A978
		private static string GetPipeNetValueText(float stored, float capacity, float fill)
		{
			string numericText = (capacity > 9999f) ? (stored.ToString("F0") ?? "") : (stored.ToString("F0") + " / " + capacity.ToString("F0"));
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.pipeNetValueStyle, numericText, fill, false);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000C7D4 File Offset: 0x0000A9D4
		private static string GetCooldownValueText(int cooldownLeft, float fill)
		{
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.cooldownValueStyle, cooldownLeft.ToStringTicksToPeriod(true, false, true, true, false), fill, false);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000C7F0 File Offset: 0x0000A9F0
		private static string GetHeatsinkValueText(float stored, float max, float fill)
		{
			string numericText = (max > 999f) ? stored.ToString("F1") : (stored.ToString("F1") + " / " + max.ToString("F1"));
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.cooldownValueStyle, numericText, fill, false);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000C843 File Offset: 0x0000AA43
		private static string GetChargeValueText(int remainingTicks, float fill)
		{
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.chargeValueStyle, remainingTicks.ToStringTicksToPeriod(true, false, true, true, false), fill, false);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000C85C File Offset: 0x0000AA5C
		private static string GetBatteryValueText(CompPowerBattery battery, float fill)
		{
			string numericText = (battery.Props.storedEnergyMax > 9999f) ? (battery.StoredEnergy.ToString("F0") ?? "") : (battery.StoredEnergy.ToString("F0") + " / " + battery.Props.storedEnergyMax.ToString("F0"));
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.batteryValueStyle, numericText, fill, false);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000C8DC File Offset: 0x0000AADC
		private static string GetPowerGridValueText(float fill)
		{
			string numericText = (InspectPanePatch.cachedGridMax > 9999f) ? (InspectPanePatch.cachedGridStored.ToString("F0") ?? "") : (InspectPanePatch.cachedGridStored.ToString("F0") + " / " + InspectPanePatch.cachedGridMax.ToString("F0"));
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.powerGridValueStyle, numericText, fill, false);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000C945 File Offset: 0x0000AB45
		private static string GetMaintenanceValueText(float fill)
		{
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.maintenanceValueStyle, fill.ToStringPercent("F2"), fill, false);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000C960 File Offset: 0x0000AB60
		private static string GetFishingValueText(float fill)
		{
			string text;
			if (InspectPanePatch.cachedFishingTarget <= 9999)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler.AppendFormatted<int>(InspectPanePatch.cachedFishingRemaining);
				defaultInterpolatedStringHandler.AppendLiteral(" / ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(InspectPanePatch.cachedFishingTarget);
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(0, 1);
				defaultInterpolatedStringHandler2.AppendFormatted<int>(InspectPanePatch.cachedFishingRemaining);
				text = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			string numericText = text;
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.fishingValueStyle, numericText, fill, false);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000C9DC File Offset: 0x0000ABDC
		private static string GetMilkValueText(float fill, int remainingTicks)
		{
			string numericText = fill.ToStringPercent();
			if (remainingTicks > 0)
			{
				numericText = remainingTicks.ToStringTicksToPeriod(true, false, true, true, false);
			}
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.milkValueStyle, numericText, fill, false);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000CA10 File Offset: 0x0000AC10
		private static string GetWoolValueText(float fill, int remainingTicks)
		{
			string numericText = fill.ToStringPercent();
			if (remainingTicks > 0)
			{
				numericText = remainingTicks.ToStringTicksToPeriod(true, false, true, true, false);
			}
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.woolValueStyle, numericText, fill, false);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000CA44 File Offset: 0x0000AC44
		private static string GetBreedingValueText(float fill, int remainingTicks)
		{
			string numericText = fill.ToStringPercent();
			if (remainingTicks > 0)
			{
				numericText = remainingTicks.ToStringTicksToPeriod(true, false, true, true, false);
			}
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.breedingValueStyle, numericText, fill, false);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000CA75 File Offset: 0x0000AC75
		private static bool TryGetMilkRemainingTicks(Pawn pawn, CompMilkable comp, out int ticks)
		{
			return InspectPanePatch.TryGetBodyResourceRemainingTicks(pawn, (float)comp.Props.milkIntervalDays, comp.Fullness, out ticks);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000CA90 File Offset: 0x0000AC90
		private static bool TryGetWoolRemainingTicks(Pawn pawn, CompShearable comp, out int ticks)
		{
			return InspectPanePatch.TryGetBodyResourceRemainingTicks(pawn, (float)comp.Props.shearIntervalDays, comp.Fullness, out ticks);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000CAAC File Offset: 0x0000ACAC
		private static bool TryGetBodyResourceRemainingTicks(Pawn pawn, float intervalDays, float fullness, out int ticks)
		{
			ticks = 0;
			if (intervalDays <= 0f || fullness >= 1f)
			{
				return false;
			}
			float periodTicks = intervalDays * 60000f;
			float growthSpeed = PawnUtility.BodyResourceGrowthSpeed(pawn);
			if (growthSpeed <= 0f)
			{
				return false;
			}
			ticks = Mathf.RoundToInt((1f - fullness) * periodTicks / growthSpeed);
			return true;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000CAFC File Offset: 0x0000ACFC
		private static bool TryGetEggRemainingTicks(float eggProgress, out int ticks)
		{
			ticks = 0;
			CompEggLayer egg = InspectPanePatch.cachedEggLayer;
			if (egg == null || eggProgress >= 1f)
			{
				return false;
			}
			if (egg.Props.eggProgressUnfertilizedMax < 1f && eggProgress >= egg.Props.eggProgressUnfertilizedMax)
			{
				return false;
			}
			Pawn pawn = egg.parent as Pawn;
			return pawn != null && InspectPanePatch.TryGetBodyResourceRemainingTicks(pawn, egg.Props.eggLayIntervalDays, eggProgress, out ticks);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000CB68 File Offset: 0x0000AD68
		private static bool TryGetPregnancyRemainingTicks(Pawn pawn, Hediff_Pregnant pregnant, out int ticks)
		{
			ticks = 0;
			if (pawn.RaceProps.gestationPeriodDays <= 0f || pregnant.GestationProgress >= 1f)
			{
				return false;
			}
			float growthSpeed = PawnUtility.BodyResourceGrowthSpeed(pawn);
			if (growthSpeed <= 0f)
			{
				return false;
			}
			ticks = Mathf.RoundToInt((1f - pregnant.GestationProgress) * pawn.RaceProps.gestationPeriodDays * 60000f / growthSpeed);
			return true;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000CBD4 File Offset: 0x0000ADD4
		private static float GetShieldFillPercent()
		{
			CompProjectileInterceptor interceptor = InspectPanePatch.cachedInterceptor;
			if (interceptor == null || !interceptor.Active)
			{
				return 0f;
			}
			int maxHP = interceptor.HitPointsMax;
			if (maxHP <= 0)
			{
				return InspectPanePatch.GetInterceptorTimeFraction(interceptor);
			}
			int curHP = interceptor.currentHitPoints;
			if (curHP < 0)
			{
				curHP = maxHP;
			}
			return Mathf.Clamp01((float)curHP / (float)maxHP);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000CC24 File Offset: 0x0000AE24
		private static float GetInterceptorTimeFraction(CompProjectileInterceptor interceptor)
		{
			CompProperties_ProjectileInterceptor props = interceptor.Props;
			int ticksGame = Find.TickManager.TicksGame;
			if (props.activated)
			{
				FieldInfo activatedTickField = InspectPanePatch.ActivatedTickField;
				object obj = (activatedTickField != null) ? activatedTickField.GetValue(interceptor) : null;
				if (!(obj is int))
				{
					return 0f;
				}
				int activatedTick = (int)obj;
				int remaining = activatedTick + props.activeDuration - ticksGame;
				if (remaining <= 0 || props.activeDuration <= 0)
				{
					return 0f;
				}
				return Mathf.Clamp01((float)remaining / (float)props.activeDuration);
			}
			else if (props.chargeIntervalTicks > 0)
			{
				int remaining2 = interceptor.ChargeCycleStartTick - ticksGame;
				int activeDuration = props.chargeIntervalTicks - props.chargeDurationTicks;
				if (remaining2 <= 0 || activeDuration <= 0)
				{
					return 0f;
				}
				return Mathf.Clamp01((float)remaining2 / (float)activeDuration);
			}
			else
			{
				int burnoutRemaining;
				int burnoutTotal;
				if (InspectPanePatch.TryGetShieldSelfDestruct(out burnoutRemaining, out burnoutTotal))
				{
					return Mathf.Clamp01((float)burnoutRemaining / (float)burnoutTotal);
				}
				if (interceptor.HitPointsMax <= 0)
				{
					return 0f;
				}
				return 1f;
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000CD14 File Offset: 0x0000AF14
		private static bool TryGetShieldSelfDestruct(out int remainingTicks, out int totalTicks)
		{
			remainingTicks = 0;
			totalTicks = 0;
			CompDestroyAfterDelay destroyDelay = InspectPanePatch.cachedDestroyAfterDelay;
			if (destroyDelay == null || destroyDelay.Props.delayTicks <= 0)
			{
				return false;
			}
			int ticksLeft = destroyDelay.TicksLeft;
			if (ticksLeft <= 0)
			{
				return false;
			}
			totalTicks = destroyDelay.Props.delayTicks;
			remainingTicks = ticksLeft;
			return true;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000CD60 File Offset: 0x0000AF60
		private static string GetShieldValueText(float shieldFill)
		{
			string hpText = InspectPanePatch.GetShieldHitPointsText();
			string numericText;
			if (hpText != null)
			{
				numericText = hpText;
			}
			else
			{
				int remaining = InspectPanePatch.GetShieldChargeRemainingTicks();
				int burnoutTicks;
				int num;
				if (remaining < 0 && InspectPanePatch.TryGetShieldSelfDestruct(out burnoutTicks, out num))
				{
					remaining = burnoutTicks;
				}
				numericText = ((remaining >= 0) ? remaining.ToStringTicksToPeriod(true, false, true, true, false) : InspectPanePatch.FormatPercentText(shieldFill, 0, false));
			}
			return InspectPanePatch.FormatValueText(MyModTemplateSettings.shieldValueStyle, numericText, shieldFill, false);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000CDB8 File Offset: 0x0000AFB8
		[NullableContext(2)]
		private static string GetShieldHitPointsText()
		{
			CompProjectileInterceptor interceptor = InspectPanePatch.cachedInterceptor;
			if (interceptor == null || !interceptor.Active)
			{
				return null;
			}
			int maxHP = interceptor.HitPointsMax;
			if (maxHP <= 0)
			{
				return null;
			}
			int curHP = interceptor.currentHitPoints;
			if (curHP < 0)
			{
				curHP = maxHP;
			}
			if (maxHP <= 9999)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
				defaultInterpolatedStringHandler.AppendFormatted<int>(curHP);
				defaultInterpolatedStringHandler.AppendLiteral(" / ");
				defaultInterpolatedStringHandler.AppendFormatted<int>(maxHP);
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(0, 1);
			defaultInterpolatedStringHandler2.AppendFormatted<int>(curHP);
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000CE40 File Offset: 0x0000B040
		private static int GetShieldChargeRemainingTicks()
		{
			CompProjectileInterceptor interceptor = InspectPanePatch.cachedInterceptor;
			if (interceptor == null || !interceptor.Active || interceptor.HitPointsMax > 0)
			{
				return -1;
			}
			CompProperties_ProjectileInterceptor props = interceptor.Props;
			int ticksGame = Find.TickManager.TicksGame;
			if (props.activated)
			{
				if (props.activeDuration > 0)
				{
					FieldInfo activatedTickField = InspectPanePatch.ActivatedTickField;
					object obj = (activatedTickField != null) ? activatedTickField.GetValue(interceptor) : null;
					if (obj is int)
					{
						int activatedTick = (int)obj;
						return Mathf.Max(0, activatedTick + props.activeDuration - ticksGame);
					}
				}
				return -1;
			}
			if (props.chargeIntervalTicks <= 0)
			{
				return -1;
			}
			int remaining = interceptor.ChargeCycleStartTick - ticksGame;
			if (remaining <= 0)
			{
				return -1;
			}
			return remaining;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000CEE4 File Offset: 0x0000B0E4
		private static void BeginEaseFrame(object owner)
		{
			if (InspectPanePatch.lastEasedOwner != owner)
			{
				InspectPanePatch.lastEasedOwner = owner;
				Array.Clear(InspectPanePatch.barEaseStates, 0, InspectPanePatch.barEaseStates.Length);
				Array.Clear(InspectPanePatch.barEaseStateValid, 0, InspectPanePatch.barEaseStateValid.Length);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000CF18 File Offset: 0x0000B118
		private static void EaseCollectedBars(List<InspectPanePatch.BarRowInfo> bars)
		{
			bool enable = MyModTemplateSettings.enableEaseEffect;
			for (int i = 0; i < bars.Count; i++)
			{
				InspectPanePatch.BarRowInfo bar = bars[i];
				MyModTemplateSettings.BarType type = bar.type;
				int slot = (int)type;
				if (!InspectPanePatch.barEaseStateValid[slot])
				{
					InspectPanePatch.barEaseStateValid[slot] = true;
					InspectPanePatch.barEaseStates[slot].Set(bar.fill);
					bar.eased = bar.fill;
					bars[i] = bar;
				}
				else
				{
					InspectPanePatch.EaseState state = InspectPanePatch.barEaseStates[slot];
					bool flag = !enable;
					if (!flag)
					{
						bool flag2 = type == MyModTemplateSettings.BarType.Work || type == MyModTemplateSettings.BarType.Cooldown;
						flag = flag2;
					}
					if (flag)
					{
						state.Set(bar.fill);
					}
					else
					{
						state.DoEase(bar.fill);
					}
					bar.eased = state.easedValue;
					InspectPanePatch.barEaseStates[slot] = state;
					bars[i] = bar;
				}
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000D006 File Offset: 0x0000B206
		private static float GetStoredEased(MyModTemplateSettings.BarType type)
		{
			if (!InspectPanePatch.barEaseStateValid[(int)type])
			{
				return 0f;
			}
			return InspectPanePatch.barEaseStates[(int)type].easedValue;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000D028 File Offset: 0x0000B228
		private static int GetExplosiveThreshold()
		{
			if (InspectPanePatch.cachedExplosiveThreshold >= 0)
			{
				return InspectPanePatch.cachedExplosiveThreshold;
			}
			InspectPanePatch.cachedExplosiveThreshold = 0;
			CompExplosive explosive = InspectPanePatch.cachedExplosive;
			if (explosive != null)
			{
				CompProperties_Explosive props = explosive.Props;
				if (props != null && props.startWickHitPointsPercent > 0f)
				{
					InspectPanePatch.cachedExplosiveThreshold = Mathf.RoundToInt(props.startWickHitPointsPercent * (float)explosive.parent.MaxHitPoints);
				}
			}
			return InspectPanePatch.cachedExplosiveThreshold;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000D08C File Offset: 0x0000B28C
		private static bool ObjDestroyed(object o)
		{
			Thing t = o as Thing;
			if (t == null)
			{
				WorldObject w = o as WorldObject;
				return w != null && w.Destroyed;
			}
			return t.Destroyed;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000D0BC File Offset: 0x0000B2BC
		private static bool ObjSelected(object o)
		{
			Thing t = o as Thing;
			bool result;
			if (t == null)
			{
				Zone z = o as Zone;
				if (z == null)
				{
					WorldObject w = o as WorldObject;
					result = (w != null && Find.WorldSelector.IsSelected(w));
				}
				else
				{
					result = Find.Selector.IsSelected(z);
				}
			}
			else
			{
				result = Find.Selector.IsSelected(t);
			}
			return result;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000D118 File Offset: 0x0000B318
		private static void SelectObj(object o, bool playSound, bool forceDeselect)
		{
			Thing t = o as Thing;
			if (t != null)
			{
				Find.Selector.Select(t, playSound, forceDeselect);
				return;
			}
			Zone z = o as Zone;
			if (z != null)
			{
				Find.Selector.Select(z, playSound, forceDeselect);
				return;
			}
			WorldObject w = o as WorldObject;
			if (w != null)
			{
				Find.WorldSelector.Select(w, playSound);
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000D16C File Offset: 0x0000B36C
		private static void DeselectObj(object o)
		{
			Thing t = o as Thing;
			if (t != null)
			{
				Find.Selector.Deselect(t);
				return;
			}
			Zone z = o as Zone;
			if (z != null)
			{
				Find.Selector.Deselect(z);
				return;
			}
			WorldObject w = o as WorldObject;
			if (w != null)
			{
				Find.WorldSelector.Deselect(w);
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000D1BA File Offset: 0x0000B3BA
		private static void ClearSceneSelection(InspectPanePatch.MultiSelectScene scene)
		{
			if (scene == InspectPanePatch.MultiSelectScene.World)
			{
				Find.WorldSelector.ClearSelection();
				return;
			}
			Find.Selector.ClearSelection();
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000D1D8 File Offset: 0x0000B3D8
		private static int ObjUniqueId(object o)
		{
			Thing t = o as Thing;
			int result;
			if (t == null)
			{
				Zone z = o as Zone;
				if (z == null)
				{
					WorldObject w = o as WorldObject;
					if (w == null)
					{
						result = o.GetHashCode();
					}
					else
					{
						result = w.ID;
					}
				}
				else
				{
					result = z.ID;
				}
			}
			else
			{
				result = t.thingIDNumber;
			}
			return result;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000D228 File Offset: 0x0000B428
		private static void ClearInteractionState()
		{
			InspectPanePatch.ctrlMarkedForRemoval.Clear();
			InspectPanePatch.shiftSelectedThings.Clear();
			InspectPanePatch.ClearHoveredGridCellCache();
			InspectPanePatch.multiSelectDrag.Reset();
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000D24D File Offset: 0x0000B44D
		private static bool ShouldShowTitleLineSettingsButton()
		{
			return MyModTemplateSettings.enabled && InspectPanePatch.GetMultiSelectScene() > InspectPanePatch.MultiSelectScene.None;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000D260 File Offset: 0x0000B460
		private static Rect FullPaneHoverRect(Rect rect)
		{
			float i = MyModTemplateSettings.overrideInspectPane ? MyModTemplateSettings.paneMargin : 12f;
			return new Rect(-i, -i - 6f, rect.width + 2f * i, rect.height + 2f * i + 6f);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000D2B4 File Offset: 0x0000B4B4
		private static void DrawMapIndicator(Thing t)
		{
			if (t == null || t.Destroyed || !t.Spawned || t.MapHeld != Find.CurrentMap)
			{
				return;
			}
			GenDraw.DrawArrowPointingAt(t.DrawPos, false);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000D2E4 File Offset: 0x0000B4E4
		private static InspectPanePatch.MultiSelectScene GetMultiSelectScene()
		{
			if (!MyModTemplateSettings.enabled)
			{
				InspectPanePatch.sceneCacheFrame = Time.frameCount;
				InspectPanePatch.sceneCacheValue = InspectPanePatch.MultiSelectScene.None;
				return InspectPanePatch.MultiSelectScene.None;
			}
			if (!(Find.UIRoot is UIRoot_Play))
			{
				InspectPanePatch.sceneCacheFrame = Time.frameCount;
				InspectPanePatch.sceneCacheValue = InspectPanePatch.MultiSelectScene.None;
				return InspectPanePatch.MultiSelectScene.None;
			}
			int frame = Time.frameCount;
			if (InspectPanePatch.sceneCacheFrame == frame)
			{
				return InspectPanePatch.sceneCacheValue;
			}
			List<object> selected = Find.Selector.SelectedObjects;
			if (selected.Count <= 1)
			{
				InspectPanePatch.sceneCacheFrame = frame;
				InspectPanePatch.sceneCacheValue = InspectPanePatch.MultiSelectScene.None;
				return InspectPanePatch.MultiSelectScene.None;
			}
			bool allThings = true;
			bool allZones = true;
			for (int i = 0; i < selected.Count; i++)
			{
				object obj = selected[i];
				if (!(obj is Thing))
				{
					allThings = false;
				}
				if (!(obj is Zone))
				{
					allZones = false;
				}
				if (!allThings && !allZones)
				{
					break;
				}
			}
			InspectPanePatch.MultiSelectScene scene;
			if (allThings && MyModTemplateSettings.enableMultiSelectGrid && !InspectPanePatch.IsStorageGroupMultiSelect(selected))
			{
				scene = InspectPanePatch.MultiSelectScene.Things;
			}
			else if (allZones && MyModTemplateSettings.enableMultiSelectGrid && MyModTemplateSettings.enableMultiSelectGridZones)
			{
				scene = InspectPanePatch.MultiSelectScene.Zones;
			}
			else
			{
				scene = InspectPanePatch.MultiSelectScene.None;
			}
			InspectPanePatch.sceneCacheFrame = frame;
			InspectPanePatch.sceneCacheValue = scene;
			return scene;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000D3D7 File Offset: 0x0000B5D7
		internal static bool IsMultiSelectGridActive()
		{
			return InspectPanePatch.GetMultiSelectScene() > InspectPanePatch.MultiSelectScene.None;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000D3E1 File Offset: 0x0000B5E1
		internal static bool IsWorldMultiSelectGridActive()
		{
			return MyModTemplateSettings.enabled && MyModTemplateSettings.enableMultiSelectGrid && MyModTemplateSettings.enableMultiSelectGridWorldObjects && Find.WorldSelector.NumSelectedObjects > 1;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000D408 File Offset: 0x0000B608
		private static bool TryGetMultiSelectThings(out List<Thing> things)
		{
			things = null;
			if (InspectPanePatch.GetMultiSelectScene() != InspectPanePatch.MultiSelectScene.Things)
			{
				return false;
			}
			List<object> selected = Find.Selector.SelectedObjects;
			List<Thing> list = InspectPanePatch.multiSelectThingsScratch;
			list.Clear();
			for (int i = 0; i < selected.Count; i++)
			{
				Thing t = selected[i] as Thing;
				if (t == null)
				{
					return false;
				}
				list.Add(t);
			}
			things = list;
			return true;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000D468 File Offset: 0x0000B668
		private static bool TryGetMultiSelectZones(out List<Zone> zones)
		{
			zones = null;
			if (InspectPanePatch.GetMultiSelectScene() != InspectPanePatch.MultiSelectScene.Zones)
			{
				return false;
			}
			List<object> selected = Find.Selector.SelectedObjects;
			List<Zone> list = InspectPanePatch.multiSelectZonesScratch;
			list.Clear();
			for (int i = 0; i < selected.Count; i++)
			{
				Zone z = selected[i] as Zone;
				if (z == null)
				{
					return false;
				}
				list.Add(z);
			}
			zones = list;
			return true;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000D4C8 File Offset: 0x0000B6C8
		private static bool IsStorageGroupMultiSelect(List<object> selected)
		{
			StorageGroup group = null;
			for (int i = 0; i < selected.Count; i++)
			{
				IStorageGroupMember j = selected[i] as IStorageGroupMember;
				if (j == null)
				{
					return false;
				}
				if (group == null)
				{
					group = j.Group;
				}
				if (j.Group != group || j.Group == null)
				{
					return false;
				}
			}
			return group != null;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000D51C File Offset: 0x0000B71C
		internal static float MultiSelectGridRequiredPaneHeight()
		{
			float sep = MyModTemplateSettings.showSeparators ? MyModTemplateSettings.separatorHeight : 0f;
			float num = MyModTemplateSettings.rowSpacing + sep + MyModTemplateSettings.rowSpacing;
			float gridH = (float)MyModTemplateSettings.multiSelectGridRows * (MyModTemplateSettings.multiSelectGridCellSize + MyModTemplateSettings.multiSelectCellGap);
			float contentH = num + gridH;
			if (MyModTemplateSettings.overrideInspectPane)
			{
				float titleH = Mathf.Max(50f, MyModTemplateSettings.LineHeightForSize(MyModTemplateSettings.titleFontSize) + 24f);
				return contentH + (titleH - 24f) + 2f * MyModTemplateSettings.paneMargin;
			}
			return contentH + 40f;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000D5A0 File Offset: 0x0000B7A0
		private static List<InspectPanePatch.GridCell> BuildZoneCells(List<Zone> zones)
		{
			if (MyModTemplateSettings.expandSingleGroupNonThing && zones.Count > 1 && InspectPanePatch.AllSameZoneType(zones))
			{
				List<InspectPanePatch.GridCell> expanded = new List<InspectPanePatch.GridCell>(zones.Count);
				for (int i = 0; i < zones.Count; i++)
				{
					expanded.Add(InspectPanePatch.MakeSingleEntityCell(zones[i]));
				}
				return expanded;
			}
			List<InspectPanePatch.GridCell> cells = new List<InspectPanePatch.GridCell>();
			Dictionary<Type, InspectPanePatch.GridCell> groups = new Dictionary<Type, InspectPanePatch.GridCell>();
			for (int j = 0; j < zones.Count; j++)
			{
				Zone zone = zones[j];
				Type key = zone.GetType();
				InspectPanePatch.GridCell cell;
				if (groups.TryGetValue(key, out cell))
				{
					cell.members.Add(zone);
					groups[key] = cell;
				}
				else
				{
					InspectPanePatch.GridCell newCell = new InspectPanePatch.GridCell
					{
						representative = zone,
						members = new List<object>
						{
							zone
						},
						isColonist = false
					};
					groups.Add(key, newCell);
					cells.Add(newCell);
				}
			}
			InspectPanePatch.FinishGroupCounts(cells);
			return cells;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000D6A0 File Offset: 0x0000B8A0
		private static bool AllSameZoneType(List<Zone> zones)
		{
			Type first = zones[0].GetType();
			for (int i = 1; i < zones.Count; i++)
			{
				if (zones[i].GetType() != first)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000D6E4 File Offset: 0x0000B8E4
		private static List<InspectPanePatch.GridCell> BuildWorldCells(List<WorldObject> wos)
		{
			if (MyModTemplateSettings.expandSingleGroupNonThing && wos.Count > 1 && InspectPanePatch.AllSameWorldGroup(wos))
			{
				List<InspectPanePatch.GridCell> expanded = new List<InspectPanePatch.GridCell>(wos.Count);
				for (int i = 0; i < wos.Count; i++)
				{
					expanded.Add(InspectPanePatch.MakeSingleEntityCell(wos[i]));
				}
				return expanded;
			}
			List<InspectPanePatch.GridCell> cells = new List<InspectPanePatch.GridCell>();
			Dictionary<ValueTuple<WorldObjectDef, Faction>, InspectPanePatch.GridCell> groups = new Dictionary<ValueTuple<WorldObjectDef, Faction>, InspectPanePatch.GridCell>();
			for (int j = 0; j < wos.Count; j++)
			{
				WorldObject wo = wos[j];
				ValueTuple<WorldObjectDef, Faction> key = new ValueTuple<WorldObjectDef, Faction>(wo.def, wo.Faction);
				InspectPanePatch.GridCell cell;
				if (groups.TryGetValue(key, out cell))
				{
					cell.members.Add(wo);
					groups[key] = cell;
				}
				else
				{
					InspectPanePatch.GridCell newCell = new InspectPanePatch.GridCell
					{
						representative = wo,
						members = new List<object>
						{
							wo
						},
						isColonist = false
					};
					groups.Add(key, newCell);
					cells.Add(newCell);
				}
			}
			InspectPanePatch.FinishGroupCounts(cells);
			return cells;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000D7F0 File Offset: 0x0000B9F0
		private static bool AllSameWorldGroup(List<WorldObject> wos)
		{
			ValueTuple<WorldObjectDef, Faction> first = new ValueTuple<WorldObjectDef, Faction>(wos[0].def, wos[0].Faction);
			for (int i = 1; i < wos.Count; i++)
			{
				WorldObjectDef def = wos[i].def;
				Faction faction = wos[i].Faction;
				ValueTuple<WorldObjectDef, Faction> valueTuple = first;
				WorldObjectDef item = valueTuple.Item1;
				Faction item2 = valueTuple.Item2;
				if (def != item || faction != item2)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000D860 File Offset: 0x0000BA60
		private static List<InspectPanePatch.GridCell> GetOrBuildZoneCells(List<Zone> zones)
		{
			if (InspectPanePatch.cachedZoneCells != null && InspectPanePatch.cachedZoneSnapshotCount == zones.Count && InspectPanePatch.cachedZoneSnapshotExpand == MyModTemplateSettings.expandSingleGroupNonThing && InspectPanePatch.ZoneSnapshotMatches(zones))
			{
				return InspectPanePatch.cachedZoneCells;
			}
			InspectPanePatch.cachedZoneCells = InspectPanePatch.BuildZoneCells(zones);
			if (InspectPanePatch.cachedZoneSnapshotIds.Length < zones.Count)
			{
				InspectPanePatch.cachedZoneSnapshotIds = new int[Math.Max(8, zones.Count)];
			}
			for (int i = 0; i < zones.Count; i++)
			{
				InspectPanePatch.cachedZoneSnapshotIds[i] = zones[i].ID;
			}
			InspectPanePatch.cachedZoneSnapshotCount = zones.Count;
			InspectPanePatch.cachedZoneSnapshotExpand = MyModTemplateSettings.expandSingleGroupNonThing;
			return InspectPanePatch.cachedZoneCells;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000D90C File Offset: 0x0000BB0C
		private static bool ZoneSnapshotMatches(List<Zone> zones)
		{
			for (int i = 0; i < zones.Count; i++)
			{
				if (InspectPanePatch.cachedZoneSnapshotIds[i] != zones[i].ID)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000D944 File Offset: 0x0000BB44
		private static List<InspectPanePatch.GridCell> GetOrBuildWorldCells(List<WorldObject> wos)
		{
			if (InspectPanePatch.cachedWorldCells != null && InspectPanePatch.cachedWorldSnapshotCount == wos.Count && InspectPanePatch.cachedWorldSnapshotExpand == MyModTemplateSettings.expandSingleGroupNonThing && InspectPanePatch.WorldSnapshotMatches(wos))
			{
				return InspectPanePatch.cachedWorldCells;
			}
			InspectPanePatch.cachedWorldCells = InspectPanePatch.BuildWorldCells(wos);
			if (InspectPanePatch.cachedWorldSnapshotIds.Length < wos.Count)
			{
				InspectPanePatch.cachedWorldSnapshotIds = new int[Math.Max(8, wos.Count)];
				InspectPanePatch.cachedWorldSnapshotFactionIds = new int[Math.Max(8, wos.Count)];
			}
			for (int i = 0; i < wos.Count; i++)
			{
				InspectPanePatch.cachedWorldSnapshotIds[i] = wos[i].ID;
				int[] array = InspectPanePatch.cachedWorldSnapshotFactionIds;
				int num = i;
				Faction faction = wos[i].Faction;
				array[num] = ((faction != null) ? faction.loadID : -1);
			}
			InspectPanePatch.cachedWorldSnapshotCount = wos.Count;
			InspectPanePatch.cachedWorldSnapshotExpand = MyModTemplateSettings.expandSingleGroupNonThing;
			return InspectPanePatch.cachedWorldCells;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000DA24 File Offset: 0x0000BC24
		private static bool WorldSnapshotMatches(List<WorldObject> wos)
		{
			int i = 0;
			while (i < wos.Count)
			{
				if (InspectPanePatch.cachedWorldSnapshotIds[i] == wos[i].ID)
				{
					int num = InspectPanePatch.cachedWorldSnapshotFactionIds[i];
					Faction faction = wos[i].Faction;
					if (num == ((faction != null) ? faction.loadID : -1))
					{
						i++;
						continue;
					}
				}
				return false;
			}
			return true;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000DA7C File Offset: 0x0000BC7C
		private static InspectPanePatch.GridCell MakeSingleEntityCell(object rep)
		{
			return new InspectPanePatch.GridCell
			{
				representative = rep,
				members = new List<object>
				{
					rep
				},
				isColonist = false,
				isSingle = true,
				count = 1
			};
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000DAC8 File Offset: 0x0000BCC8
		private static void FinishGroupCounts(List<InspectPanePatch.GridCell> cells)
		{
			for (int i = 0; i < cells.Count; i++)
			{
				InspectPanePatch.GridCell cell = cells[i];
				int j = cell.members.Count;
				cell.count = j;
				cell.isSingle = (j == 1);
				cells[i] = cell;
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000DB15 File Offset: 0x0000BD15
		private static List<InspectPanePatch.GridCell> GetOrBuildThingCells(List<Thing> things)
		{
			if (InspectPanePatch.GridSnapshotMatches(things))
			{
				return InspectPanePatch.cachedGridCells;
			}
			InspectPanePatch.cachedGridCells = InspectPanePatch.BuildThingCells(things);
			InspectPanePatch.UpdateGridSnapshot(things);
			InspectPanePatch.cellHealthEase.Clear();
			InspectPanePatch.cellHealthRefreshFrame = -1000;
			return InspectPanePatch.cachedGridCells;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000DB50 File Offset: 0x0000BD50
		private static List<InspectPanePatch.GridCell> BuildThingCells(List<Thing> things)
		{
			List<InspectPanePatch.GridCell> cells = new List<InspectPanePatch.GridCell>();
			for (int i = 0; i < things.Count; i++)
			{
				Pawn p = things[i] as Pawn;
				if (p != null && p.IsColonist)
				{
					cells.Add(InspectPanePatch.MakeSingleCell(things[i], true));
				}
			}
			HashSet<object> pawnKeys = new HashSet<object>();
			HashSet<object> thingKeys = new HashSet<object>();
			int nonColonistPawnCount = 0;
			int nonColonistThingCount = 0;
			for (int j = 0; j < things.Count; j++)
			{
				Thing t = things[j];
				Pawn pawn = t as Pawn;
				if (pawn == null || !pawn.IsColonist)
				{
					Pawn p2 = t as Pawn;
					if (p2 != null)
					{
						pawnKeys.Add(p2.kindDef);
						nonColonistPawnCount++;
					}
					else
					{
						thingKeys.Add(t.def);
						nonColonistThingCount++;
					}
				}
			}
			bool expandPawn = MyModTemplateSettings.expandSingleGroupPawn && pawnKeys.Count == 1 && nonColonistPawnCount > 1;
			bool expandThing = MyModTemplateSettings.expandSingleGroupNonPawn && thingKeys.Count == 1 && nonColonistThingCount > 1;
			Dictionary<object, InspectPanePatch.GridCell> groups = new Dictionary<object, InspectPanePatch.GridCell>();
			for (int k = 0; k < things.Count; k++)
			{
				Thing t2 = things[k];
				Pawn pawn2 = t2 as Pawn;
				if (pawn2 == null || !pawn2.IsColonist)
				{
					bool flag = t2 is Pawn;
					object key = flag ? ((Pawn)t2).kindDef : t2.def;
					InspectPanePatch.GridCell cell;
					if (flag ? expandPawn : expandThing)
					{
						cells.Add(InspectPanePatch.MakeSingleCell(t2, false));
					}
					else if (groups.TryGetValue(key, out cell))
					{
						cell.members.Add(t2);
						groups[key] = cell;
					}
					else
					{
						InspectPanePatch.GridCell newCell = new InspectPanePatch.GridCell
						{
							representative = t2,
							members = new List<object>
							{
								t2
							},
							isColonist = false
						};
						groups.Add(key, newCell);
						cells.Add(newCell);
					}
				}
			}
			for (int l = 0; l < cells.Count; l++)
			{
				InspectPanePatch.GridCell cell2 = cells[l];
				int m = 0;
				for (int n = 0; n < cell2.members.Count; n++)
				{
					Thing mt = cell2.members[n] as Thing;
					if (mt != null)
					{
						m += mt.stackCount;
					}
				}
				cell2.count = m;
				cells[l] = cell2;
			}
			return cells;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000DDBC File Offset: 0x0000BFBC
		private static bool GridSnapshotMatches(List<Thing> things)
		{
			int i = things.Count;
			if (InspectPanePatch.cachedGridCells == null || InspectPanePatch.cachedGridSnapshotCount != i)
			{
				return false;
			}
			for (int j = 0; j < i; j++)
			{
				if (InspectPanePatch.cachedGridSnapshotThingIds[j] != things[j].thingIDNumber || InspectPanePatch.cachedGridSnapshotStacks[j] != things[j].stackCount)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000DE1C File Offset: 0x0000C01C
		private static void UpdateGridSnapshot(List<Thing> things)
		{
			int i = things.Count;
			if (InspectPanePatch.cachedGridSnapshotThingIds.Length < i)
			{
				int num = Mathf.Max(8, i);
				InspectPanePatch.cachedGridSnapshotThingIds = new int[num];
				InspectPanePatch.cachedGridSnapshotStacks = new int[num];
			}
			for (int j = 0; j < i; j++)
			{
				InspectPanePatch.cachedGridSnapshotThingIds[j] = things[j].thingIDNumber;
				InspectPanePatch.cachedGridSnapshotStacks[j] = things[j].stackCount;
			}
			InspectPanePatch.cachedGridSnapshotCount = i;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000DE90 File Offset: 0x0000C090
		private static InspectPanePatch.GridCell MakeSingleCell(Thing thing, bool isColonist)
		{
			return new InspectPanePatch.GridCell
			{
				representative = thing,
				members = new List<object>
				{
					thing
				},
				isColonist = isColonist,
				isSingle = true
			};
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000DED4 File Offset: 0x0000C0D4
		private static void DrawSceneGrid(Rect rect, InspectPanePatch.MultiSelectScene scene, List<InspectPanePatch.GridCell> cells)
		{
			InspectPanePatch.ApplyPendingCtrlRemoval(scene);
			InspectPanePatch.ApplyPendingShiftSelection(scene);
			Widgets.BeginGroup(rect);
			try
			{
				float gridY = InspectPanePatch.DrawSeparator(rect.width, MyModTemplateSettings.rowSpacing) + MyModTemplateSettings.rowSpacing;
				float availableHeight = Mathf.Max(0f, rect.height - gridY);
				float cellSize = MyModTemplateSettings.multiSelectGridCellSize;
				float gap = MyModTemplateSettings.multiSelectCellGap;
				int columns = Mathf.Max(1, Mathf.FloorToInt((rect.width + gap) / (cellSize + gap)));
				int effectiveRows = Mathf.Min(MyModTemplateSettings.multiSelectGridRows, Mathf.Max(0, Mathf.FloorToInt((availableHeight + gap) / (cellSize + gap))));
				if (effectiveRows < 1)
				{
					effectiveRows = 1;
				}
				int capacity = columns * effectiveRows;
				Rect gridAreaRect = new Rect(0f, gridY, rect.width, availableHeight);
				Rect backgroundRect = gridAreaRect;
				if (MyModTemplateSettings.multiSelectGridBackgroundExact)
				{
					float gridWidth = (float)columns * (cellSize + gap) + gap;
					float gridHeight = (float)effectiveRows * (cellSize + gap) + gap;
					backgroundRect = new Rect(0f, gridY, gridWidth, gridHeight);
				}
				Widgets.DrawBoxSolid(backgroundRect, new Color(0f, 0f, 0f, 0.25f));
				bool overflow = cells.Count > capacity;
				int shown = overflow ? (capacity - 1) : Mathf.Min(capacity, cells.Count);
				if (scene == InspectPanePatch.MultiSelectScene.Things)
				{
					InspectPanePatch.UpdateHoveredGridCell(cells, shown, columns, cellSize, gap, gridY);
				}
				if (scene == InspectPanePatch.MultiSelectScene.Things && Time.frameCount - InspectPanePatch.cellHealthRefreshFrame >= 20)
				{
					for (int i = 0; i < shown; i++)
					{
						InspectPanePatch.GridCell cell = cells[i];
						cell.healthFill = InspectPanePatch.GetCellHealthFill(cell);
						cells[i] = cell;
					}
					InspectPanePatch.cellHealthRefreshFrame = Time.frameCount;
				}
				InspectPanePatch.gridCellVisuals.Clear();
				for (int j = 0; j < shown; j++)
				{
					try
					{
						InspectPanePatch.GridCellVisual visual;
						InspectPanePatch.PrepareGridCellVisual(InspectPanePatch.CellRect(gridY, columns, j, cellSize, gap), cells[j], scene, out visual);
						InspectPanePatch.gridCellVisuals.Add(visual);
					}
					catch (Exception ex)
					{
						string str = "BetterInspectPane: 准备多选单元格失败，已跳过该格：";
						Exception ex5 = ex;
						Log.Error(str + ((ex5 != null) ? ex5.ToString() : null));
					}
				}
				InspectPanePatch.DrawGridCellVisualLayers();
				for (int k = 0; k < InspectPanePatch.gridCellVisuals.Count; k++)
				{
					if (!InspectPanePatch.gridCellVisualFailed[k])
					{
						try
						{
							InspectPanePatch.HandleGridCellInteraction(InspectPanePatch.gridCellVisuals[k], scene);
						}
						catch (Exception ex2)
						{
							string str2 = "BetterInspectPane: 处理多选单元格交互失败，已跳过该格：";
							Exception ex6 = ex2;
							Log.Error(str2 + ((ex6 != null) ? ex6.ToString() : null));
						}
					}
				}
				if (overflow)
				{
					try
					{
						InspectPanePatch.DrawMoreCell(InspectPanePatch.CellRect(gridY, columns, capacity - 1, cellSize, gap), cells.Count - shown);
					}
					catch (Exception ex3)
					{
						string str3 = "BetterInspectPane: 绘制「+N 更多」溢出格失败：";
						Exception ex7 = ex3;
						Log.Error(str3 + ((ex7 != null) ? ex7.ToString() : null));
					}
				}
				if (scene == InspectPanePatch.MultiSelectScene.Things && InspectPanePatch.cellHealthEase.Count > shown)
				{
					List<int> stale = null;
					foreach (KeyValuePair<int, InspectPanePatch.EaseState> kvp in InspectPanePatch.cellHealthEase)
					{
						bool keep = false;
						for (int l = 0; l < shown; l++)
						{
							if (InspectPanePatch.ObjUniqueId(cells[l].representative) == kvp.Key)
							{
								keep = true;
								break;
							}
						}
						if (!keep)
						{
							if (stale == null)
							{
								stale = new List<int>();
							}
							stale.Add(kvp.Key);
						}
					}
					if (stale != null)
					{
						for (int m = 0; m < stale.Count; m++)
						{
							InspectPanePatch.cellHealthEase.Remove(stale[m]);
						}
					}
				}
				try
				{
					InspectPanePatch.HandleGridDrag(gridAreaRect, cells, shown, columns, cellSize, gap, gridY);
				}
				catch (Exception ex4)
				{
					string str4 = "BetterInspectPane: 处理多选拖拽选择失败：";
					Exception ex8 = ex4;
					Log.Error(str4 + ((ex8 != null) ? ex8.ToString() : null));
				}
			}
			finally
			{
				Widgets.EndGroup();
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000E300 File Offset: 0x0000C500
		private static Rect CellRect(float gridY, int columns, int index, float cellSize, float gap)
		{
			int col = index % columns;
			int row = index / columns;
			return new Rect(gap + (float)col * (cellSize + gap), gridY + (float)row * (cellSize + gap), cellSize, cellSize);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000E330 File Offset: 0x0000C530
		private static void UpdateHoveredGridCell(List<InspectPanePatch.GridCell> cells, int shown, int columns, float cellSize, float gap, float gridY)
		{
			if (!MyModTemplateSettings.enableMultiSelectMapIndicator)
			{
				InspectPanePatch.ClearHoveredGridCellCache();
				return;
			}
			int idx = InspectPanePatch.GridHitTest(Event.current.mousePosition, shown, columns, cellSize, gap, gridY);
			if (idx < 0)
			{
				InspectPanePatch.ClearHoveredGridCellCache();
				return;
			}
			InspectPanePatch.GridCell gc = cells[idx];
			if (idx == InspectPanePatch.hoveredGridCellIndex && cells == InspectPanePatch.hoveredGridCellSource && gc.members.Count == InspectPanePatch.hoveredGridCellMemberCount)
			{
				return;
			}
			InspectPanePatch.hoveredGridMembers.Clear();
			for (int i = 0; i < gc.members.Count; i++)
			{
				Thing t = gc.members[i] as Thing;
				if (t != null && !t.Destroyed)
				{
					InspectPanePatch.hoveredGridMembers.Add(t);
				}
			}
			InspectPanePatch.hoveredGridCellIndex = idx;
			InspectPanePatch.hoveredGridCellSource = cells;
			InspectPanePatch.hoveredGridCellMemberCount = gc.members.Count;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000E3FA File Offset: 0x0000C5FA
		private static void ClearHoveredGridCellCache()
		{
			InspectPanePatch.hoveredGridMembers.Clear();
			InspectPanePatch.hoveredGridCellIndex = -1;
			InspectPanePatch.hoveredGridCellSource = null;
			InspectPanePatch.hoveredGridCellMemberCount = -1;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000E418 File Offset: 0x0000C618
		private static void PrepareGridCellVisual(Rect rect, InspectPanePatch.GridCell gc, InspectPanePatch.MultiSelectScene scene, out InspectPanePatch.GridCellVisual visual)
		{
			visual = default(InspectPanePatch.GridCellVisual);
			visual.rect = rect;
			visual.cell = gc;
			object rep = gc.representative;
			visual.shiftSelected = InspectPanePatch.shiftSelectedThings.Contains(rep);
			visual.ctrlMarked = InspectPanePatch.ctrlMarkedForRemoval.Contains(rep);
			visual.destroyed = InspectPanePatch.ObjDestroyed(rep);
			if (scene == InspectPanePatch.MultiSelectScene.Things && InspectPanePatch.IsThingCell(gc))
			{
				float healthFill = gc.healthFill;
				int healthKey = InspectPanePatch.ObjUniqueId(rep);
				InspectPanePatch.EaseState ease;
				if (!InspectPanePatch.cellHealthEase.TryGetValue(healthKey, out ease))
				{
					ease.Set(healthFill);
				}
				else if (MyModTemplateSettings.enableEaseEffect)
				{
					ease.DoEase(healthFill);
				}
				else
				{
					ease.Set(healthFill);
				}
				InspectPanePatch.cellHealthEase[healthKey] = ease;
				visual.easedHealth = ease.easedValue;
				visual.showHealth = InspectPanePatch.ShouldShowCellHealthBar(gc, healthFill);
			}
			if (!gc.isColonist && gc.count > 1)
			{
				InspectPanePatch.BadgeTextInfo badgeText = InspectPanePatch.GetBadgeTextInfo(gc.count);
				visual.hasBadge = true;
				visual.badgeText = badgeText.text;
				using (new FontSizeScope(MyModTemplateSettings.multiSelectBadgeFontSize, false))
				{
					float scale = MyModTemplateSettings.multiSelectBadgeScale;
					float badgeWidth = InspectPanePatch.MultiSelectBadgeWidthFor(badgeText.digitCount) * scale;
					if (MyModTemplateSettings.multiSelectBadgeShowX)
					{
						badgeWidth += InspectPanePatch.MultiSelectBadgeXWidth() * scale;
					}
					float badgeHeight = 14f * scale;
					int borderWidth = MyModTemplateSettings.multiSelectCellBorderWidth;
					visual.badgeRect = new Rect(rect.xMax - (float)borderWidth - badgeWidth, rect.yMax - (float)borderWidth - badgeHeight, badgeWidth, badgeHeight);
				}
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000E5B0 File Offset: 0x0000C7B0
		private static void DrawGridCellVisualLayers()
		{
			int count = InspectPanePatch.gridCellVisuals.Count;
			if (InspectPanePatch.gridCellVisualFailed.Length < count)
			{
				InspectPanePatch.gridCellVisualFailed = new bool[Math.Max(8, count)];
			}
			Array.Clear(InspectPanePatch.gridCellVisualFailed, 0, count);
			for (int layer = 0; layer < InspectPanePatch.gridCellDrawLayers.Length; layer++)
			{
				Action<InspectPanePatch.GridCellVisual> draw = InspectPanePatch.gridCellDrawLayers[layer];
				for (int i = 0; i < count; i++)
				{
					if (!InspectPanePatch.gridCellVisualFailed[i])
					{
						try
						{
							draw(InspectPanePatch.gridCellVisuals[i]);
						}
						catch (Exception ex)
						{
							InspectPanePatch.gridCellVisualFailed[i] = true;
							string str = "BetterInspectPane: 绘制多选单元格失败，已跳过该格：";
							Exception ex2 = ex;
							Log.Error(str + ((ex2 != null) ? ex2.ToString() : null));
						}
					}
				}
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000E66C File Offset: 0x0000C86C
		private static void DrawGridCellBase(InspectPanePatch.GridCellVisual visual)
		{
			Rect cell = visual.rect;
			if (visual.showHealth && MyModTemplateSettings.useHealthBackgroundInsteadOfBar)
			{
				InspectPanePatch.DrawCellHealthBackground(cell, visual.easedHealth);
			}
			if (Mouse.IsOver(cell))
			{
				Widgets.DrawBoxSolid(cell, new Color(1f, 1f, 1f, 0.4f));
			}
			if (visual.shiftSelected)
			{
				Widgets.DrawBoxSolid(cell, InspectPanePatch.MultiSelectShiftFill);
			}
			else if (visual.ctrlMarked)
			{
				Widgets.DrawBoxSolid(cell, InspectPanePatch.MultiSelectCtrlFill);
			}
			if (!visual.destroyed)
			{
				Zone zone = visual.cell.representative as Zone;
				if (zone != null)
				{
					Color c = zone.color;
					Widgets.DrawBoxSolid(cell, new Color(c.r, c.g, c.b, 0.45f));
				}
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000E730 File Offset: 0x0000C930
		private static void DrawGridCellGraphics(InspectPanePatch.GridCellVisual visual)
		{
			if (visual.destroyed)
			{
				return;
			}
			Rect cell = visual.rect;
			object rep = visual.cell.representative;
			Thing t = rep as Thing;
			if (t != null)
			{
				Pawn pawn = t as Pawn;
				if (pawn == null)
				{
					Widgets.ThingIcon(cell, t, 1f, null, false, 1f, false);
					return;
				}
				RenderTexture tex = PortraitsCache.Get(pawn, new Vector2(cell.width, cell.height), Rot4.South, default(Vector3), 1f, true, true, true, true, null, null, false, null);
				if (tex != null)
				{
					GUI.DrawTexture(cell, tex);
					return;
				}
			}
			else
			{
				WorldObject wo = rep as WorldObject;
				if (wo != null)
				{
					Texture2D icon = wo.ExpandingIcon;
					if (icon != null)
					{
						Color color = GUI.color;
						GUI.color = wo.ExpandingIconColor;
						GUI.DrawTexture(cell, icon);
						GUI.color = color;
					}
				}
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000E828 File Offset: 0x0000CA28
		private static void DrawGridCellContentText(InspectPanePatch.GridCellVisual visual)
		{
			if (visual.destroyed)
			{
				return;
			}
			Rect cell = visual.rect;
			object rep = visual.cell.representative;
			Zone zone = rep as Zone;
			if (zone != null)
			{
				string initial = zone.InspectLabel;
				if (string.IsNullOrEmpty(initial))
				{
					return;
				}
				char last = initial[initial.Length - 1];
				bool singleDigitEnd = last >= '0' && last <= '9' && (initial.Length < 2 || initial[initial.Length - 2] < '0' || initial[initial.Length - 2] > '9');
				int labelLen = (!singleDigitEnd && initial.Length >= 2 && last >= '0' && last <= '9' && initial[initial.Length - 2] >= '0' && initial[initial.Length - 2] <= '9' && (initial.Length < 3 || initial[initial.Length - 3] < '0' || initial[initial.Length - 3] > '9')) ? 2 : ((singleDigitEnd > false) ? 1 : 0);
				if (labelLen > 0)
				{
					int keep = Math.Max(0, 3 - labelLen);
					if (keep > 0 && keep >= initial.Length - labelLen)
					{
						keep = initial.Length - labelLen;
					}
					initial = initial.Substring(0, keep) + initial.Substring(initial.Length - labelLen, labelLen);
				}
				else if (initial.Length > 3)
				{
					initial = initial.Substring(0, 3);
				}
				using (new WordWrapScope(false))
				{
					using (new FontSizeScope(MyModTemplateSettings.multiSelectBadgeFontSize, false))
					{
						using (new AnchorScope(TextAnchor.MiddleCenter))
						{
							Widgets.Label(cell, initial);
							return;
						}
					}
				}
			}
			WorldObject wo = rep as WorldObject;
			if (wo != null && wo.ExpandingIcon == null)
			{
				using (new WordWrapScope(false))
				{
					using (new FontSizeScope(MyModTemplateSettings.multiSelectBadgeFontSize, false))
					{
						using (new AnchorScope(TextAnchor.MiddleCenter))
						{
							Widgets.Label(cell, wo.LabelShortCap);
						}
					}
				}
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000EAB0 File Offset: 0x0000CCB0
		private static void DrawGridCellBorder(InspectPanePatch.GridCellVisual visual)
		{
			if (visual.shiftSelected)
			{
				InspectPanePatch.DrawRectOutline(visual.rect, InspectPanePatch.MultiSelectShiftBorder);
				return;
			}
			if (visual.ctrlMarked)
			{
				InspectPanePatch.DrawRectOutline(visual.rect, InspectPanePatch.MultiSelectCtrlBorder);
				return;
			}
			InspectPanePatch.DrawRectOutline(visual.rect, MyModTemplateSettings.multiSelectCellBorderColor);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000EAFF File Offset: 0x0000CCFF
		private static void DrawGridCellHealthBarLayer(InspectPanePatch.GridCellVisual visual)
		{
			if (visual.showHealth && !MyModTemplateSettings.useHealthBackgroundInsteadOfBar)
			{
				InspectPanePatch.DrawCellHealthBar(visual.rect, visual.easedHealth);
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000EB21 File Offset: 0x0000CD21
		private static void DrawGridCellBadgeBackground(InspectPanePatch.GridCellVisual visual)
		{
			if (!visual.hasBadge)
			{
				return;
			}
			Widgets.DrawBoxSolid(visual.badgeRect, new Color(0f, 0f, 0f, 0.6f));
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000EB50 File Offset: 0x0000CD50
		private static void DrawGridCellBadgeText(InspectPanePatch.GridCellVisual visual)
		{
			if (!visual.hasBadge || visual.badgeText == null)
			{
				return;
			}
			using (new WordWrapScope(false))
			{
				using (new FontSizeScope(MyModTemplateSettings.multiSelectBadgeFontSize, false))
				{
					using (new AnchorScope(TextAnchor.MiddleRight))
					{
						Widgets.Label(visual.badgeRect, visual.badgeText);
					}
				}
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000EBF0 File Offset: 0x0000CDF0
		private static void HandleGridCellInteraction(InspectPanePatch.GridCellVisual visual, InspectPanePatch.MultiSelectScene scene)
		{
			Rect cell = visual.rect;
			InspectPanePatch.GridCell gc = visual.cell;
			if (Mouse.IsOver(cell) || DebugViewSettings.drawTooltipEdges)
			{
				TooltipHandler.TipRegion(cell, gc.isSingle ? (() => InspectPanePatch.PersonalLabel(gc.representative)) : (() => "BetterInspectPane.MultiSelectGroupTip".Translate(InspectPanePatch.GetGroupLabel(gc), gc.count)), InspectPanePatch.ObjUniqueId(gc.representative));
			}
			if (!InspectPanePatch.multiSelectDrag.GestureIsDrag(Event.current.mousePosition) && Event.current.type == EventType.mouseUp && cell.Contains(Event.current.mousePosition))
			{
				if (Event.current.button == 0)
				{
					InspectPanePatch.HandleCellClick(scene, gc);
					return;
				}
				if (Event.current.button == 1 && !InspectPanePatch.MultiSelectModifierDragActive())
				{
					InspectPanePatch.HandleCellRightClick(scene, gc);
				}
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000ECD1 File Offset: 0x0000CED1
		private static bool IsThingCell(InspectPanePatch.GridCell gc)
		{
			return gc.representative is Thing;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000ECE1 File Offset: 0x0000CEE1
		private static void DrawRectOutline(Rect r, Color color)
		{
			if (InspectPanePatch.multiSelectBorderTex == null)
			{
				InspectPanePatch.RebakeMultiSelectBorderTexture();
			}
			Color color2 = GUI.color;
			GUI.color = color;
			GUI.DrawTexture(r, InspectPanePatch.multiSelectBorderTex, ScaleMode.StretchToFill);
			GUI.color = color2;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000ED14 File Offset: 0x0000CF14
		public static void RebakeMultiSelectBorderTexture()
		{
			int size = Mathf.Max(1, Mathf.RoundToInt(MyModTemplateSettings.multiSelectGridCellSize));
			int thickness = Mathf.Clamp(MyModTemplateSettings.multiSelectCellBorderWidth, 1, size / 2);
			if (InspectPanePatch.multiSelectBorderTex != null && InspectPanePatch.multiSelectBorderTexSize == size && InspectPanePatch.multiSelectBorderTexWidth == thickness)
			{
				return;
			}
			if (InspectPanePatch.multiSelectBorderTex != null)
			{
				Object.Destroy(InspectPanePatch.multiSelectBorderTex);
			}
			InspectPanePatch.multiSelectBorderTex = new Texture2D(size, size, TextureFormat.RGBA32, false)
			{
				filterMode = FilterMode.Point,
				wrapMode = TextureWrapMode.Clamp
			};
			Color[] pixels = new Color[size * size];
			Color white = Color.white;
			for (int i = 0; i < pixels.Length; i++)
			{
				pixels[i] = new Color(0f, 0f, 0f, 0f);
			}
			for (int x = 0; x < size; x++)
			{
				for (int y = 0; y < thickness; y++)
				{
					pixels[y * size + x] = white;
					pixels[(size - 1 - y) * size + x] = white;
				}
			}
			for (int y2 = 0; y2 < size; y2++)
			{
				for (int x2 = 0; x2 < thickness; x2++)
				{
					pixels[y2 * size + x2] = white;
					pixels[y2 * size + (size - 1 - x2)] = white;
				}
			}
			InspectPanePatch.multiSelectBorderTex.SetPixels(pixels);
			InspectPanePatch.multiSelectBorderTex.Apply();
			InspectPanePatch.multiSelectBorderTexSize = size;
			InspectPanePatch.multiSelectBorderTexWidth = thickness;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000EE78 File Offset: 0x0000D078
		private static string GetGroupLabel(InspectPanePatch.GridCell gc)
		{
			object rep = gc.representative;
			Pawn pawn = rep as Pawn;
			if (pawn != null)
			{
				return pawn.kindDef.label.CapitalizeFirst();
			}
			Thing t = rep as Thing;
			if (t != null)
			{
				return t.def.label.CapitalizeFirst();
			}
			Zone z = rep as Zone;
			if (z != null)
			{
				return z.InspectLabel.CapitalizeFirst();
			}
			WorldObject w = rep as WorldObject;
			if (w != null)
			{
				return w.LabelCap;
			}
			return "";
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000EEF4 File Offset: 0x0000D0F4
		private static string PersonalLabel(object o)
		{
			Thing t = o as Thing;
			string result;
			if (t == null)
			{
				Zone z = o as Zone;
				if (z == null)
				{
					WorldObject w = o as WorldObject;
					if (w == null)
					{
						result = (((o != null) ? o.ToString() : null) ?? "");
					}
					else
					{
						result = w.LabelCap;
					}
				}
				else
				{
					result = z.InspectLabel.CapitalizeFirst();
				}
			}
			else
			{
				result = t.LabelCap;
			}
			return result;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000EF58 File Offset: 0x0000D158
		private static float MultiSelectBadgeWidthFor(int charCount)
		{
			int fontSize = MyModTemplateSettings.multiSelectBadgeFontSize;
			if (fontSize != InspectPanePatch.multiSelectBadgeWidthCacheFontSize)
			{
				Array.Clear(InspectPanePatch.multiSelectBadgeWidthCached, 0, InspectPanePatch.multiSelectBadgeWidthCached.Length);
				InspectPanePatch.multiSelectBadgeWidthCacheFontSize = fontSize;
			}
			if (charCount < 0 || charCount >= InspectPanePatch.multiSelectBadgeWidthCache.Length)
			{
				return Mathf.Max(8f, Text.CalcSize(new string('0', charCount)).x);
			}
			if (!InspectPanePatch.multiSelectBadgeWidthCached[charCount])
			{
				InspectPanePatch.multiSelectBadgeWidthCache[charCount] = Text.CalcSize(new string('0', charCount)).x;
				InspectPanePatch.multiSelectBadgeWidthCached[charCount] = true;
			}
			return Mathf.Max(8f, InspectPanePatch.multiSelectBadgeWidthCache[charCount]);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000EFF4 File Offset: 0x0000D1F4
		private static float MultiSelectBadgeXWidth()
		{
			int fontSize = MyModTemplateSettings.multiSelectBadgeFontSize;
			if (InspectPanePatch.multiSelectBadgeXWidthFontSize != fontSize)
			{
				InspectPanePatch.multiSelectBadgeXWidth = Text.CalcSize("×").x;
				InspectPanePatch.multiSelectBadgeXWidthFontSize = fontSize;
			}
			return InspectPanePatch.multiSelectBadgeXWidth;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000F030 File Offset: 0x0000D230
		private static string FormatCountText(int count)
		{
			if (count < 1000 || !MyModTemplateSettings.multiSelectCountAbbreviation)
			{
				return count.ToString();
			}
			return ((float)count / 1000f).ToString("0.#", CultureInfo.InvariantCulture) + "k";
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000F078 File Offset: 0x0000D278
		private static InspectPanePatch.BadgeTextInfo GetBadgeTextInfo(int count)
		{
			ValueTuple<int, bool, bool> key = new ValueTuple<int, bool, bool>(count, MyModTemplateSettings.multiSelectBadgeShowX, MyModTemplateSettings.multiSelectCountAbbreviation);
			InspectPanePatch.BadgeTextInfo cached;
			if (InspectPanePatch.badgeTextCache.TryGetValue(key, out cached))
			{
				return cached;
			}
			string digits = InspectPanePatch.FormatCountText(count);
			InspectPanePatch.BadgeTextInfo info = new InspectPanePatch.BadgeTextInfo
			{
				text = (MyModTemplateSettings.multiSelectBadgeShowX ? ("×" + digits) : digits),
				digitCount = digits.Length
			};
			if (InspectPanePatch.badgeTextCache.Count >= 512)
			{
				InspectPanePatch.badgeTextCache.Clear();
			}
			InspectPanePatch.badgeTextCache[key] = info;
			return info;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000F10C File Offset: 0x0000D30C
		private static void DrawMoreCell(Rect cell, int moreCount)
		{
			bool mouseOver = Mouse.IsOver(cell);
			if (mouseOver)
			{
				Widgets.DrawHighlight(cell);
			}
			Widgets.DrawBoxSolid(cell, new Color(0f, 0f, 0f, 0.4f));
			Widgets.DrawBox(cell, MyModTemplateSettings.multiSelectCellBorderWidth, null);
			Color prevColor = GUI.color;
			GUI.color = Color.gray;
			try
			{
				using (new FontSizeScope(12, false))
				{
					using (new AnchorScope(TextAnchor.MiddleCenter))
					{
						Widgets.Label(cell, "+" + moreCount.ToString());
					}
				}
			}
			finally
			{
				GUI.color = prevColor;
			}
			if (mouseOver)
			{
				TooltipHandler.TipRegion(cell, "BetterInspectPane.MultiSelectMore".Translate(moreCount));
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000F1F8 File Offset: 0x0000D3F8
		private static float GetThingHealthFill(Thing t)
		{
			Pawn pawn = t as Pawn;
			if (pawn != null)
			{
				return Mathf.Clamp01(pawn.health.summaryHealth.SummaryHealthPercent);
			}
			if (t != null)
			{
				ThingDef def = t.def;
				if (def != null && def.useHitPoints && t.MaxHitPoints > 0)
				{
					return Mathf.Clamp01((float)t.HitPoints / (float)t.MaxHitPoints);
				}
			}
			return 0f;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000F260 File Offset: 0x0000D460
		private static float GetCellHealthFill(InspectPanePatch.GridCell gc)
		{
			if (gc.isSingle)
			{
				Thing repThing = gc.representative as Thing;
				if (repThing == null)
				{
					return 0f;
				}
				return InspectPanePatch.GetThingHealthFill(repThing);
			}
			else
			{
				float sum = 0f;
				int i = 0;
				for (int j = 0; j < gc.members.Count; j++)
				{
					Thing t = gc.members[j] as Thing;
					if (t != null && !t.Destroyed)
					{
						sum += InspectPanePatch.GetThingHealthFill(t);
						i++;
					}
				}
				if (i <= 0)
				{
					return 0f;
				}
				return Mathf.Clamp01(sum / (float)i);
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000F2F0 File Offset: 0x0000D4F0
		private static bool ThingUsesHealth(Thing t)
		{
			return t is Pawn || (t.def.useHitPoints && t.MaxHitPoints > 0);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000F314 File Offset: 0x0000D514
		private static bool ShouldShowCellHealthBar(InspectPanePatch.GridCell gc, float targetFill)
		{
			Thing thing = gc.representative as Thing;
			return thing != null && InspectPanePatch.ThingUsesHealth(thing) && MyModTemplateSettings.enableMultiSelectHealthBar && (!((gc.representative is Pawn) ? MyModTemplateSettings.hideMultiSelectFullHealthBarPawn : MyModTemplateSettings.hideMultiSelectFullHealthBarNonPawn) || targetFill < 0.999f);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000F36C File Offset: 0x0000D56C
		private static void DrawCellHealthBar(Rect cell, float easedFill)
		{
			int border = Mathf.Max(1, MyModTemplateSettings.multiSelectCellBorderWidth);
			float h = MyModTemplateSettings.multiSelectHealthBarHeight;
			if (h <= 0f)
			{
				return;
			}
			Rect rect = new Rect(cell.x + (float)border, cell.y + (float)border, cell.width - 2f * (float)border, h);
			Widgets.DrawBoxSolid(rect, MyModTemplateSettings.emptyColor);
			InspectPanePatch.DrawBarFill(rect, easedFill, InspectPanePatch.GetHealthColor(easedFill));
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000F3D8 File Offset: 0x0000D5D8
		private static void DrawCellHealthBackground(Rect cell, float easedFill)
		{
			int border = Mathf.Max(1, MyModTemplateSettings.multiSelectCellBorderWidth);
			Rect area = new Rect(cell.x + (float)border, cell.y + (float)border, cell.width - 2f * (float)border, cell.height - 2f * (float)border);
			float fill = Mathf.Clamp01(easedFill);
			if (MyModTemplateSettings.invertHealthBackground)
			{
				fill = 1f - fill;
			}
			float fillPx = area.height * fill;
			if (fillPx <= 0f)
			{
				return;
			}
			Widgets.DrawBoxSolid(MyModTemplateSettings.invertHealthBackground ? new Rect(area.x, area.y, area.width, fillPx) : new Rect(area.x, area.yMax - fillPx, area.width, fillPx), MyModTemplateSettings.healthBackgroundColor);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000F4A0 File Offset: 0x0000D6A0
		private static void HandleGridDrag(Rect gridRect, List<InspectPanePatch.GridCell> cells, int shown, int columns, float cellSize, float gap, float gridY)
		{
			Vector2 mouse = Event.current.mousePosition;
			InspectPanePatch.DragInputs inputs = InspectPanePatch.ComputeDragInputs();
			bool anyDown = Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1);
			if (InspectPanePatch.multiSelectDrag.primary == InspectPanePatch.MultiSelectDragKind.None && anyDown)
			{
				InspectPanePatch.multiSelectDrag.Begin(mouse, gridRect.Contains(mouse) && inputs.Any);
			}
			InspectPanePatch.UpdatePrimaryDrag(inputs);
			bool bothButtons = Input.GetMouseButton(0) && Input.GetMouseButton(1);
			bool eraseDuringBuild = InspectPanePatch.multiSelectDrag.primary == InspectPanePatch.MultiSelectDragKind.Build && bothButtons;
			bool eraseDuringRemoval = InspectPanePatch.multiSelectDrag.primary == InspectPanePatch.MultiSelectDragKind.Removal && bothButtons;
			if (!inputs.Any)
			{
				InspectPanePatch.multiSelectDrag.dragging = false;
				InspectPanePatch.multiSelectDrag.lockedRep = null;
				return;
			}
			if (!InspectPanePatch.multiSelectDrag.dragging && (mouse - InspectPanePatch.multiSelectDrag.startPos).magnitude > 4f)
			{
				InspectPanePatch.multiSelectDrag.dragging = true;
				InspectPanePatch.multiSelectDrag.dragPerformed = true;
				object startRep = InspectPanePatch.FindCellRepresentative(cells, shown, columns, cellSize, gap, gridY, InspectPanePatch.multiSelectDrag.startPos);
				InspectPanePatch.multiSelectDrag.shiftAdds = (startRep == null || !InspectPanePatch.shiftSelectedThings.Contains(startRep));
				InspectPanePatch.multiSelectDrag.ctrlAdds = (startRep == null || !InspectPanePatch.ctrlMarkedForRemoval.Contains(startRep));
			}
			if (!InspectPanePatch.multiSelectDrag.dragging)
			{
				return;
			}
			InspectPanePatch.ApplyDragToCell(mouse, cells, shown, columns, cellSize, gap, gridY, eraseDuringBuild, eraseDuringRemoval);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000F61C File Offset: 0x0000D81C
		private static InspectPanePatch.DragInputs ComputeDragInputs()
		{
			bool multiSelectTriggerIsShift = InspectPanePatch.MultiSelectTriggerIsShift;
			bool useCtrl = InspectPanePatch.MultiCancelTriggerIsCtrl;
			bool leftHeld = Input.GetMouseButton(0);
			bool rightHeld = Input.GetMouseButton(1);
			bool buildActive = multiSelectTriggerIsShift ? ((leftHeld || rightHeld) && InspectPanePatch.MultiSelectShiftHeld()) : (leftHeld && !InspectPanePatch.MultiSelectShiftHeld() && !InspectPanePatch.MultiSelectCtrlHeld());
			bool removalActive = useCtrl ? ((leftHeld || rightHeld) && InspectPanePatch.MultiSelectCtrlHeld()) : rightHeld;
			return new InspectPanePatch.DragInputs(buildActive, removalActive);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000F684 File Offset: 0x0000D884
		private static void UpdatePrimaryDrag(InspectPanePatch.DragInputs inputs)
		{
			if (InspectPanePatch.multiSelectDrag.primary == InspectPanePatch.MultiSelectDragKind.Build && !inputs.buildActive)
			{
				InspectPanePatch.multiSelectDrag.primary = InspectPanePatch.MultiSelectDragKind.None;
			}
			else if (InspectPanePatch.multiSelectDrag.primary == InspectPanePatch.MultiSelectDragKind.Removal && !inputs.removalActive)
			{
				InspectPanePatch.multiSelectDrag.primary = InspectPanePatch.MultiSelectDragKind.None;
			}
			if (InspectPanePatch.multiSelectDrag.primary != InspectPanePatch.MultiSelectDragKind.None)
			{
				return;
			}
			if (inputs.buildActive && !inputs.removalActive)
			{
				InspectPanePatch.multiSelectDrag.primary = InspectPanePatch.MultiSelectDragKind.Build;
				return;
			}
			if (inputs.removalActive && !inputs.buildActive)
			{
				InspectPanePatch.multiSelectDrag.primary = InspectPanePatch.MultiSelectDragKind.Removal;
				return;
			}
			if (inputs.buildActive && inputs.removalActive)
			{
				InspectPanePatch.multiSelectDrag.primary = InspectPanePatch.MultiSelectDragKind.Build;
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000F734 File Offset: 0x0000D934
		private static void ApplyDragToCell(Vector2 mouse, List<InspectPanePatch.GridCell> cells, int shown, int columns, float cellSize, float gap, float gridY, bool eraseDuringBuild, bool eraseDuringRemoval)
		{
			int idx = InspectPanePatch.GridHitTest(mouse, shown, columns, cellSize, gap, gridY);
			if (idx < 0)
			{
				return;
			}
			InspectPanePatch.GridCell cell = cells[idx];
			object curRep = cell.representative;
			if (curRep != InspectPanePatch.multiSelectDrag.lockedRep)
			{
				InspectPanePatch.multiSelectDrag.lockedRep = null;
			}
			bool lockedOut = curRep == InspectPanePatch.multiSelectDrag.lockedRep;
			if (eraseDuringBuild)
			{
				InspectPanePatch.RemoveSetMembers(InspectPanePatch.shiftSelectedThings, cell);
				InspectPanePatch.multiSelectDrag.lockedRep = curRep;
			}
			else if (InspectPanePatch.multiSelectDrag.primary == InspectPanePatch.MultiSelectDragKind.Build)
			{
				InspectPanePatch.ApplyDragDirection(InspectPanePatch.multiSelectDrag.shiftAdds, lockedOut, InspectPanePatch.shiftSelectedThings, cell);
			}
			if (eraseDuringRemoval)
			{
				InspectPanePatch.RemoveSetMembers(InspectPanePatch.ctrlMarkedForRemoval, cell);
				InspectPanePatch.multiSelectDrag.lockedRep = curRep;
				return;
			}
			if (InspectPanePatch.multiSelectDrag.primary == InspectPanePatch.MultiSelectDragKind.Removal)
			{
				InspectPanePatch.ApplyDragDirection(InspectPanePatch.multiSelectDrag.ctrlAdds, lockedOut, InspectPanePatch.ctrlMarkedForRemoval, cell);
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000F807 File Offset: 0x0000DA07
		private static void ApplyDragDirection(bool adds, bool lockedOut, HashSet<object> set, InspectPanePatch.GridCell cell)
		{
			if (adds)
			{
				if (!lockedOut)
				{
					InspectPanePatch.AddSetMembers(set, cell);
					return;
				}
			}
			else
			{
				InspectPanePatch.RemoveSetMembers(set, cell);
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000F820 File Offset: 0x0000DA20
		private static int GridHitTest(Vector2 pos, int shown, int columns, float cellSize, float gap, float gridY)
		{
			for (int i = 0; i < shown; i++)
			{
				if (InspectPanePatch.CellRect(gridY, columns, i, cellSize, gap).Contains(pos))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000F854 File Offset: 0x0000DA54
		[return: Nullable(2)]
		private static object FindCellRepresentative(List<InspectPanePatch.GridCell> cells, int shown, int columns, float cellSize, float gap, float gridY, Vector2 pos)
		{
			int idx = InspectPanePatch.GridHitTest(pos, shown, columns, cellSize, gap, gridY);
			if (idx < 0)
			{
				return null;
			}
			return cells[idx].representative;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000F882 File Offset: 0x0000DA82
		private static bool MultiSelectCtrlHeld()
		{
			return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000F89C File Offset: 0x0000DA9C
		private static bool MultiSelectShiftHeld()
		{
			return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0000F8B6 File Offset: 0x0000DAB6
		private static bool MultiSelectTriggerIsShift
		{
			get
			{
				return MyModTemplateSettings.useShiftKeyForMultiSelect;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0000F8BD File Offset: 0x0000DABD
		private static bool MultiCancelTriggerIsCtrl
		{
			get
			{
				return MyModTemplateSettings.useCtrlKeyForMultiCancel;
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000F8C4 File Offset: 0x0000DAC4
		private static bool MultiSelectModifierDragActive()
		{
			if (MyModTemplateSettings.useShiftKeyForMultiSelect)
			{
				return InspectPanePatch.multiSelectDrag.primary == InspectPanePatch.MultiSelectDragKind.Build || InspectPanePatch.MultiSelectShiftHeld();
			}
			return MyModTemplateSettings.useCtrlKeyForMultiCancel && (InspectPanePatch.multiSelectDrag.primary == InspectPanePatch.MultiSelectDragKind.Removal || InspectPanePatch.MultiSelectCtrlHeld());
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000F8FF File Offset: 0x0000DAFF
		private static bool MultiSelectApplyReady()
		{
			if (!InspectPanePatch.MultiSelectTriggerIsShift)
			{
				return !Input.GetMouseButton(0);
			}
			return !InspectPanePatch.MultiSelectShiftHeld();
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000F91A File Offset: 0x0000DB1A
		private static bool MultiCancelApplyReady()
		{
			if (!InspectPanePatch.MultiCancelTriggerIsCtrl)
			{
				return !Input.GetMouseButton(1);
			}
			return !InspectPanePatch.MultiSelectCtrlHeld();
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000F938 File Offset: 0x0000DB38
		private static void AddSetMembers(HashSet<object> set, InspectPanePatch.GridCell gc)
		{
			for (int i = 0; i < gc.members.Count; i++)
			{
				object o = gc.members[i];
				if (!InspectPanePatch.ObjDestroyed(o))
				{
					set.Add(o);
				}
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000F978 File Offset: 0x0000DB78
		private static void RemoveSetMembers(HashSet<object> set, InspectPanePatch.GridCell gc)
		{
			for (int i = 0; i < gc.members.Count; i++)
			{
				object o = gc.members[i];
				if (!InspectPanePatch.ObjDestroyed(o))
				{
					set.Remove(o);
				}
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000F9B8 File Offset: 0x0000DBB8
		private static void CancelGroup(InspectPanePatch.MultiSelectScene scene, InspectPanePatch.GridCell gc)
		{
			for (int i = 0; i < gc.members.Count; i++)
			{
				object o = gc.members[i];
				if (!InspectPanePatch.ObjDestroyed(o) && InspectPanePatch.ObjSelected(o))
				{
					InspectPanePatch.DeselectObj(o);
				}
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000FA00 File Offset: 0x0000DC00
		private static void SingleSelectGroup(InspectPanePatch.MultiSelectScene scene, InspectPanePatch.GridCell gc)
		{
			InspectPanePatch.ctrlMarkedForRemoval.Clear();
			InspectPanePatch.shiftSelectedThings.Clear();
			InspectPanePatch.ClearSceneSelection(scene);
			if (gc.isColonist)
			{
				InspectPanePatch.SelectObj(gc.representative, true, false);
				return;
			}
			for (int i = 0; i < gc.members.Count; i++)
			{
				object o = gc.members[i];
				if (!InspectPanePatch.ObjDestroyed(o))
				{
					InspectPanePatch.SelectObj(o, i == 0, false);
				}
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000FA73 File Offset: 0x0000DC73
		private static void HandleCellRightClick(InspectPanePatch.MultiSelectScene scene, InspectPanePatch.GridCell gc)
		{
			InspectPanePatch.ApplyClickIntent(scene, gc, InspectPanePatch.GetClickIntent(true));
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000FA84 File Offset: 0x0000DC84
		private static InspectPanePatch.MultiSelectClickIntent GetClickIntent(bool isRightButton)
		{
			bool useShiftForMultiSelect = InspectPanePatch.MultiSelectTriggerIsShift;
			bool useCtrlForMultiCancel = InspectPanePatch.MultiCancelTriggerIsCtrl;
			if (isRightButton)
			{
				if (!useCtrlForMultiCancel && !InspectPanePatch.MultiSelectCtrlHeld())
				{
					return InspectPanePatch.MultiSelectClickIntent.MarkRemovalToggle;
				}
				return InspectPanePatch.MultiSelectClickIntent.CancelGroup;
			}
			else if (InspectPanePatch.MultiSelectCtrlHeld())
			{
				if (!useCtrlForMultiCancel)
				{
					return InspectPanePatch.MultiSelectClickIntent.CancelGroup;
				}
				return InspectPanePatch.MultiSelectClickIntent.MarkRemovalToggle;
			}
			else if (InspectPanePatch.MultiSelectShiftHeld())
			{
				if (!useShiftForMultiSelect)
				{
					return InspectPanePatch.MultiSelectClickIntent.SingleSelect;
				}
				return InspectPanePatch.MultiSelectClickIntent.MultiSelectToggle;
			}
			else
			{
				if (!useShiftForMultiSelect)
				{
					return InspectPanePatch.MultiSelectClickIntent.MultiSelectToggle;
				}
				return InspectPanePatch.MultiSelectClickIntent.SingleSelect;
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000FAD0 File Offset: 0x0000DCD0
		private static void ApplyClickIntent(InspectPanePatch.MultiSelectScene scene, InspectPanePatch.GridCell gc, InspectPanePatch.MultiSelectClickIntent intent)
		{
			switch (intent)
			{
			case InspectPanePatch.MultiSelectClickIntent.MultiSelectToggle:
				InspectPanePatch.ToggleSetMembers(InspectPanePatch.shiftSelectedThings, gc.members);
				return;
			case InspectPanePatch.MultiSelectClickIntent.SingleSelect:
				InspectPanePatch.SingleSelectGroup(scene, gc);
				return;
			case InspectPanePatch.MultiSelectClickIntent.CancelGroup:
				InspectPanePatch.CancelGroup(scene, gc);
				return;
			case InspectPanePatch.MultiSelectClickIntent.MarkRemovalToggle:
				InspectPanePatch.ToggleSetMembers(InspectPanePatch.ctrlMarkedForRemoval, gc.members);
				return;
			default:
				return;
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000FB25 File Offset: 0x0000DD25
		private static void HandleCellClick(InspectPanePatch.MultiSelectScene scene, InspectPanePatch.GridCell gc)
		{
			InspectPanePatch.ApplyClickIntent(scene, gc, InspectPanePatch.GetClickIntent(false));
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000FB34 File Offset: 0x0000DD34
		private static void ToggleSetMembers(HashSet<object> set, List<object> members)
		{
			bool add = !set.Contains(members[0]);
			for (int i = 0; i < members.Count; i++)
			{
				object o = members[i];
				if (!InspectPanePatch.ObjDestroyed(o))
				{
					if (add)
					{
						set.Add(o);
					}
					else
					{
						set.Remove(o);
					}
				}
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000FB88 File Offset: 0x0000DD88
		private static void ApplyPendingCtrlRemoval(InspectPanePatch.MultiSelectScene scene)
		{
			if (InspectPanePatch.ctrlMarkedForRemoval.Count == 0 || !InspectPanePatch.MultiCancelApplyReady())
			{
				return;
			}
			foreach (object o in InspectPanePatch.ctrlMarkedForRemoval)
			{
				if (!InspectPanePatch.ObjDestroyed(o) && InspectPanePatch.ObjSelected(o))
				{
					InspectPanePatch.DeselectObj(o);
				}
			}
			InspectPanePatch.ctrlMarkedForRemoval.Clear();
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000FC08 File Offset: 0x0000DE08
		private static void ApplyPendingShiftSelection(InspectPanePatch.MultiSelectScene scene)
		{
			if (InspectPanePatch.shiftSelectedThings.Count == 0 || !InspectPanePatch.MultiSelectApplyReady())
			{
				return;
			}
			if (scene == InspectPanePatch.MultiSelectScene.World)
			{
				List<WorldObject> wos = Find.WorldSelector.SelectedObjects;
				for (int i = wos.Count - 1; i >= 0; i--)
				{
					if (!InspectPanePatch.shiftSelectedThings.Contains(wos[i]))
					{
						Find.WorldSelector.Deselect(wos[i]);
					}
				}
			}
			else
			{
				List<object> selected = Find.Selector.SelectedObjects;
				for (int j = selected.Count - 1; j >= 0; j--)
				{
					object o = selected[j];
					if (!InspectPanePatch.shiftSelectedThings.Contains(o))
					{
						InspectPanePatch.DeselectObj(o);
					}
				}
			}
			InspectPanePatch.shiftSelectedThings.Clear();
		}

		// Token: 0x0400008C RID: 140
		private static readonly Color SeparatorColor = new Color(0.4f, 0.4f, 0.4f);

		// Token: 0x0400008D RID: 141
		private const float SettingsButtonMargin = 2f;

		// Token: 0x0400008E RID: 142
		private const float SettingsButtonHeight = 16f;

		// Token: 0x0400008F RID: 143
		private const float JobAreaBottomPadding = 2f;

		// Token: 0x04000090 RID: 144
		[Nullable(2)]
		private static Texture2D SettingsIconTex = ContentFinder<Texture2D>.Get("UI/Icons/Options/OptionsGeneral", true);

		// Token: 0x04000091 RID: 145
		private static int cachedExplosiveThreshold = -1;

		// Token: 0x04000092 RID: 146
		[Nullable(2)]
		private static readonly FieldInfo ActivatedTickField = typeof(CompProjectileInterceptor).GetField("activatedTick", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x04000093 RID: 147
		[Nullable(2)]
		private static readonly FieldInfo ScannerDaysWorkedField = typeof(CompScanner).GetField("daysWorkingSinceLastFinding", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x04000094 RID: 148
		[Nullable(2)]
		private static readonly PropertyInfo FermentingBarrelEstimatedTicksProp = typeof(Building_FermentingBarrel).GetProperty("EstimatedTicksLeft", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x04000095 RID: 149
		[Nullable(2)]
		private static readonly FieldInfo BiosculpterTicksRemainingField = typeof(CompBiosculpterPod).GetField("currentCycleTicksRemaining", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x04000096 RID: 150
		[Nullable(2)]
		private static readonly FieldInfo SubcoreScannerFabricationTicksField = typeof(Building_SubcoreScanner).GetField("fabricationTicksLeft", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x04000097 RID: 151
		[Nullable(2)]
		private static readonly FieldInfo GeneExtractorTicksRemainingField = typeof(Building_GeneExtractor).GetField("ticksRemaining", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x04000098 RID: 152
		[Nullable(2)]
		private static readonly FieldInfo TurretCooldownTicksField = typeof(Building_TurretGun).GetField("burstCooldownTicksLeft", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x04000099 RID: 153
		[Nullable(2)]
		private static readonly FieldInfo DryadHolderTickCompleteField = typeof(CompDryadHolder).GetField("tickComplete", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0400009A RID: 154
		[Nullable(2)]
		private static readonly FieldInfo EggLayerProgressField = typeof(CompEggLayer).GetField("eggProgress", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0400009B RID: 155
		[Nullable(2)]
		private static readonly FieldInfo HibernatableEndStartupTickField = typeof(CompHibernatable).GetField("endStartupTick", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0400009C RID: 156
		[Nullable(2)]
		private static readonly FieldInfo PollutionPumpTicksUntilPumpField = typeof(CompPollutionPump).GetField("ticksUntilPump", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0400009D RID: 157
		[Nullable(2)]
		private static readonly FieldInfo TerrainPumpProgressTicksField = typeof(CompTerrainPump).GetField("progressTicks", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0400009E RID: 158
		[Nullable(2)]
		internal static readonly FieldInfo InspectStringScrollPosField = typeof(InspectPaneFiller).GetField("inspectStringScrollPos", BindingFlags.Static | BindingFlags.NonPublic);

		// Token: 0x0400009F RID: 159
		[Nullable(2)]
		private static MainButtonDef cachedScheduleTab;

		// Token: 0x040000A0 RID: 160
		[Nullable(2)]
		private static Pawn cachedPolicyRowPawn;

		// Token: 0x040000A1 RID: 161
		private static int cachedPolicyRowRefreshFrame = -1000;

		// Token: 0x040000A2 RID: 162
		[Nullable(2)]
		private static MechanitorControlGroup cachedPolicyRowControlGroup;

		// Token: 0x040000A3 RID: 163
		[Nullable(2)]
		private static string cachedPolicyRowTrainingLabel;

		// Token: 0x040000A4 RID: 164
		[Nullable(2)]
		private static Thing cachedCompOwner;

		// Token: 0x040000A5 RID: 165
		[Nullable(2)]
		private static CompProjectileInterceptor cachedInterceptor;

		// Token: 0x040000A6 RID: 166
		[Nullable(2)]
		private static CompDestroyAfterDelay cachedDestroyAfterDelay;

		// Token: 0x040000A7 RID: 167
		[Nullable(2)]
		private static CompRefuelable cachedRefuelable;

		// Token: 0x040000A8 RID: 168
		[Nullable(2)]
		private static CompRottable cachedRottable;

		// Token: 0x040000A9 RID: 169
		[Nullable(2)]
		private static CompExplosive cachedExplosive;

		// Token: 0x040000AA RID: 170
		[Nullable(2)]
		private static CompPowerBattery cachedBattery;

		// Token: 0x040000AB RID: 171
		[Nullable(2)]
		private static CompPower cachedPower;

		// Token: 0x040000AC RID: 172
		[Nullable(2)]
		private static ThingComp cachedGravMaintainable;

		// Token: 0x040000AD RID: 173
		[Nullable(2)]
		private static ThingComp cachedVefProcessor;

		// Token: 0x040000AE RID: 174
		[Nullable(2)]
		private static ThingComp cachedPipeResource;

		// Token: 0x040000AF RID: 175
		[Nullable(2)]
		private static CompScanner cachedScanner;

		// Token: 0x040000B0 RID: 176
		[Nullable(2)]
		private static CompDeepDrill cachedDeepDrill;

		// Token: 0x040000B1 RID: 177
		[Nullable(2)]
		private static CompBiosculpterPod cachedBiosculpter;

		// Token: 0x040000B2 RID: 178
		[Nullable(2)]
		private static CompAtomizer cachedAtomizer;

		// Token: 0x040000B3 RID: 179
		[Nullable(2)]
		private static Building_TurretGun cachedTurretGun;

		// Token: 0x040000B4 RID: 180
		[Nullable(2)]
		private static CompHibernatable cachedHibernatable;

		// Token: 0x040000B5 RID: 181
		[Nullable(2)]
		private static CompSpawnerPawn cachedSpawnerPawn;

		// Token: 0x040000B6 RID: 182
		[Nullable(2)]
		private static CompSendSignalOnCountdown cachedCountdown;

		// Token: 0x040000B7 RID: 183
		[Nullable(2)]
		private static CompPollutionPump cachedPollutionPump;

		// Token: 0x040000B8 RID: 184
		[Nullable(2)]
		private static CompTerrainPumpDry cachedTerrainPumpDry;

		// Token: 0x040000B9 RID: 185
		[Nullable(2)]
		private static Building_GravEngine cachedGravEngine;

		// Token: 0x040000BA RID: 186
		[Nullable(2)]
		private static CompPilotConsole cachedPilotConsole;

		// Token: 0x040000BB RID: 187
		[Nullable(2)]
		private static ThingComp cachedHeatsink;

		// Token: 0x040000BC RID: 188
		[Nullable(2)]
		private static CompDryadHolder cachedDryadHolder;

		// Token: 0x040000BD RID: 189
		[Nullable(2)]
		private static CompMilkable cachedMilkable;

		// Token: 0x040000BE RID: 190
		[Nullable(2)]
		private static CompShearable cachedShearable;

		// Token: 0x040000BF RID: 191
		[Nullable(2)]
		private static CompEggLayer cachedEggLayer;

		// Token: 0x040000C0 RID: 192
		[Nullable(2)]
		private static Pawn cachedNeedOwner;

		// Token: 0x040000C1 RID: 193
		[Nullable(2)]
		private static Need cachedBladderNeed;

		// Token: 0x040000C2 RID: 194
		[Nullable(2)]
		private static Need cachedHygieneNeed;

		// Token: 0x040000C3 RID: 195
		[Nullable(2)]
		private static Need cachedThirstNeed;

		// Token: 0x040000C4 RID: 196
		[Nullable(2)]
		private static Thing cachedAutoWorkOwner;

		// Token: 0x040000C5 RID: 197
		private static float cachedAutoWorkTotal;

		// Token: 0x040000C6 RID: 198
		[Nullable(2)]
		private static Thing cachedChargeOwner;

		// Token: 0x040000C7 RID: 199
		private static float cachedChargeTotal;

		// Token: 0x040000C8 RID: 200
		private const int CacheRefreshIntervalFrames = 30;

		// Token: 0x040000C9 RID: 201
		private static int currentFrame;

		// Token: 0x040000CA RID: 202
		[Nullable(2)]
		private static Zone cachedZoneOwner;

		// Token: 0x040000CB RID: 203
		private static int cachedZoneRefreshFrame = -1000;

		// Token: 0x040000CC RID: 204
		private static int cachedGrowingPlanted;

		// Token: 0x040000CD RID: 205
		private static int cachedGrowingTotal;

		// Token: 0x040000CE RID: 206
		private static float cachedZoneGrowth = -1f;

		// Token: 0x040000CF RID: 207
		private static int cachedZoneGrowthCount;

		// Token: 0x040000D0 RID: 208
		private static int cachedFishingRemaining;

		// Token: 0x040000D1 RID: 209
		private static int cachedFishingTarget;

		// Token: 0x040000D2 RID: 210
		private static readonly HashSet<IntVec3> spacingBlockedCells = new HashSet<IntVec3>();

		// Token: 0x040000D3 RID: 211
		private static readonly Dictionary<IntVec3, bool> sowBlockMap = new Dictionary<IntVec3, bool>();

		// Token: 0x040000D4 RID: 212
		[Nullable(2)]
		private static ISelectable cachedStorageOwner;

		// Token: 0x040000D5 RID: 213
		private static int cachedStorageRefreshFrame = -1000;

		// Token: 0x040000D6 RID: 214
		private static int cachedStorageUsed;

		// Token: 0x040000D7 RID: 215
		private static int cachedStorageTotal;

		// Token: 0x040000D8 RID: 216
		[Nullable(2)]
		private static PowerNet cachedGridOwner;

		// Token: 0x040000D9 RID: 217
		private static int cachedGridRefreshFrame = -1000;

		// Token: 0x040000DA RID: 218
		private static float cachedGridStored;

		// Token: 0x040000DB RID: 219
		private static float cachedGridMax;

		// Token: 0x040000DC RID: 220
		private static InspectPanePatch.ProgressSample workSample;

		// Token: 0x040000DD RID: 221
		private static InspectPanePatch.ProgressSample researchSample;

		// Token: 0x040000DE RID: 222
		[Nullable(2)]
		private static ResearchProjectDef cachedResearchProject;

		// Token: 0x040000DF RID: 223
		[TupleElementNames(new string[]
		{
			"bar",
			"col",
			"width"
		})]
		[Nullable(new byte[]
		{
			1,
			0
		})]
		private static readonly List<ValueTuple<InspectPanePatch.BarRowInfo, int, int>> barGridRowScratch = new List<ValueTuple<InspectPanePatch.BarRowInfo, int, int>>();

		// Token: 0x040000E0 RID: 224
		private const int PawnJobRefreshIntervalFrames = 15;

		// Token: 0x040000E1 RID: 225
		[Nullable(2)]
		private static Pawn cachedJobPawn;

		// Token: 0x040000E2 RID: 226
		private static int cachedJobFrame = -1000;

		// Token: 0x040000E3 RID: 227
		private static bool cachedJobShowNext;

		// Token: 0x040000E4 RID: 228
		private static string cachedJobCurrentLine = "";

		// Token: 0x040000E5 RID: 229
		private static string cachedJobNextLine = "";

		// Token: 0x040000E6 RID: 230
		private static bool cachedJobHasContent;

		// Token: 0x040000E7 RID: 231
		[Nullable(2)]
		private static Pawn cachedJobLayoutPawn;

		// Token: 0x040000E8 RID: 232
		private static int cachedJobLayoutFrame = -1000;

		// Token: 0x040000E9 RID: 233
		private static float cachedJobLayoutWidth = -1f;

		// Token: 0x040000EA RID: 234
		private static int cachedJobLayoutFontSize;

		// Token: 0x040000EB RID: 235
		private static bool cachedJobLayoutReserveNext;

		// Token: 0x040000EC RID: 236
		private static InspectPanePatch.PawnJobLayout cachedJobLayout;

		// Token: 0x040000ED RID: 237
		private static readonly List<SkillDef> VanillaSkillDefs = new List<SkillDef>
		{
			SkillDefOf.Shooting,
			SkillDefOf.Melee,
			SkillDefOf.Construction,
			SkillDefOf.Mining,
			SkillDefOf.Cooking,
			SkillDefOf.Plants,
			SkillDefOf.Animals,
			SkillDefOf.Crafting,
			SkillDefOf.Artistic,
			SkillDefOf.Medicine,
			SkillDefOf.Social,
			SkillDefOf.Intellectual
		};

		// Token: 0x040000EE RID: 238
		private static readonly List<InspectPanePatch.SkillBarVisual> skillBarVisuals = new List<InspectPanePatch.SkillBarVisual>();

		// Token: 0x040000EF RID: 239
		private static readonly List<SkillRecord> vanillaSkillsScratch = new List<SkillRecord>(12);

		// Token: 0x040000F0 RID: 240
		private static readonly Action<InspectPanePatch.SkillBarVisual>[] skillBarDrawLayers = new Action<InspectPanePatch.SkillBarVisual>[]
		{
			new Action<InspectPanePatch.SkillBarVisual>(InspectPanePatch.DrawSkillBarBackground),
			new Action<InspectPanePatch.SkillBarVisual>(InspectPanePatch.DrawSkillBarLeftIcon),
			new Action<InspectPanePatch.SkillBarVisual>(InspectPanePatch.DrawSkillBarValueText),
			new Action<InspectPanePatch.SkillBarVisual>(InspectPanePatch.DrawSkillBarLabelText),
			new Action<InspectPanePatch.SkillBarVisual>(InspectPanePatch.DrawSkillBarRightIcon)
		};

		// Token: 0x040000F1 RID: 241
		[Nullable(2)]
		private static readonly MethodInfo SkillDescriptionMethod = AccessTools.Method(typeof(SkillUI), "GetSkillDescription", new Type[]
		{
			typeof(SkillRecord)
		}, null);

		// Token: 0x040000F2 RID: 242
		[TupleElementNames(new string[]
		{
			"def",
			"passion",
			"style"
		})]
		[Nullable(new byte[]
		{
			1,
			0,
			1,
			1
		})]
		private static readonly Dictionary<ValueTuple<SkillDef, Passion, MyModTemplateSettings.SkillPassionStyle>, string> skillLabelCache = new Dictionary<ValueTuple<SkillDef, Passion, MyModTemplateSettings.SkillPassionStyle>, string>();

		// Token: 0x040000F3 RID: 243
		[Nullable(2)]
		private static LoadedLanguage skillLabelCacheLanguage;

		// Token: 0x040000F4 RID: 244
		private static MyModTemplateSettings.SkillPassionStyle skillLabelCacheStyle;

		// Token: 0x040000F5 RID: 245
		private const int InspectStringCacheIntervalFrames = 15;

		// Token: 0x040000F6 RID: 246
		private const float ScrollbarSpaceWidth = 16f;

		// Token: 0x040000F7 RID: 247
		private const float AdaptiveHeightPadding = 2f;

		// Token: 0x040000F8 RID: 248
		private const float MaxAdaptivePaneHeight = 600f;

		// Token: 0x040000F9 RID: 249
		[Nullable(2)]
		private static ISelectable cachedInspectStringOwner;

		// Token: 0x040000FA RID: 250
		private static int cachedInspectStringFrame = -1000;

		// Token: 0x040000FB RID: 251
		private static float cachedInspectStringWidth = -1f;

		// Token: 0x040000FC RID: 252
		private static string cachedInspectString = "";

		// Token: 0x040000FD RID: 253
		private static float cachedInspectStringHeight;

		// Token: 0x040000FE RID: 254
		[Nullable(2)]
		private static ISelectable adaptiveHeightTarget;

		// Token: 0x040000FF RID: 255
		[Nullable(2)]
		private static ISelectable cachedExtraOwner;

		// Token: 0x04000100 RID: 256
		private static int cachedExtraTileId = -1;

		// Token: 0x04000101 RID: 257
		private static int cachedExtraFrame = -1000;

		// Token: 0x04000102 RID: 258
		private static string cachedExtraText = "";

		// Token: 0x04000103 RID: 259
		[Nullable(2)]
		private static ISelectable cachedFactionDefLabelOwner;

		// Token: 0x04000104 RID: 260
		private static int cachedFactionDefLabelFrame = -1000;

		// Token: 0x04000105 RID: 261
		private static string cachedFactionDefLabelText = "";

		// Token: 0x04000106 RID: 262
		[Nullable(2)]
		private static Thing cachedWeaponThing;

		// Token: 0x04000107 RID: 263
		private static bool cachedIsRanged;

		// Token: 0x04000108 RID: 264
		private static float cachedRangedDamagePerShot;

		// Token: 0x04000109 RID: 265
		private static float cachedRangedWarmup;

		// Token: 0x0400010A RID: 266
		private static float cachedRangedCooldown;

		// Token: 0x0400010B RID: 267
		private static float cachedRangedDps;

		// Token: 0x0400010C RID: 268
		private static float cachedRangedRange;

		// Token: 0x0400010D RID: 269
		private static float cachedMeleeCooldown;

		// Token: 0x0400010E RID: 270
		private static float cachedMeleeDps;

		// Token: 0x0400010F RID: 271
		private static float cachedRangedArmorPen;

		// Token: 0x04000110 RID: 272
		private static float cachedMeleeArmorPen;

		// Token: 0x04000111 RID: 273
		[Nullable(2)]
		private static readonly StatDef MeleeWeaponAverageArmorPenetrationStat = DefDatabase<StatDef>.GetNamedSilentFail("MeleeWeapon_AverageArmorPenetration");

		// Token: 0x04000112 RID: 274
		private static readonly List<InspectPanePatch.BarRowInfo> collectSpecsScratch = new List<InspectPanePatch.BarRowInfo>(32);

		// Token: 0x04000113 RID: 275
		private const int RateSmoothWindowTicks = 30;

		// Token: 0x04000114 RID: 276
		private const int RemainingRaiseConfirmTicks = 90;

		// Token: 0x04000115 RID: 277
		private const float ResearchMinDeltaFraction = 2.4E-05f;

		// Token: 0x04000116 RID: 278
		private const int ResearchMaxWindowTicks = 300;

		// Token: 0x04000117 RID: 279
		private const int ResearchSmoothTicks = 300;

		// Token: 0x04000118 RID: 280
		private static readonly InspectPanePatch.EaseState[] barEaseStates = new InspectPanePatch.EaseState[Enum.GetValues(typeof(MyModTemplateSettings.BarType)).Length];

		// Token: 0x04000119 RID: 281
		private static readonly bool[] barEaseStateValid = new bool[Enum.GetValues(typeof(MyModTemplateSettings.BarType)).Length];

		// Token: 0x0400011A RID: 282
		[Nullable(2)]
		private static object lastEasedOwner;

		// Token: 0x0400011B RID: 283
		private const int MultiSelectMoreFontSize = 12;

		// Token: 0x0400011C RID: 284
		private const float MultiSelectBadgeWidth = 8f;

		// Token: 0x0400011D RID: 285
		private const float MultiSelectBadgeHeight = 14f;

		// Token: 0x0400011E RID: 286
		private static readonly HashSet<object> shiftSelectedThings = new HashSet<object>();

		// Token: 0x0400011F RID: 287
		private static readonly HashSet<object> ctrlMarkedForRemoval = new HashSet<object>();

		// Token: 0x04000120 RID: 288
		private static readonly List<object> hoveredGridMembers = new List<object>();

		// Token: 0x04000121 RID: 289
		private static int hoveredGridCellIndex = -1;

		// Token: 0x04000122 RID: 290
		[Nullable(2)]
		private static List<InspectPanePatch.GridCell> hoveredGridCellSource;

		// Token: 0x04000123 RID: 291
		private static int hoveredGridCellMemberCount = -1;

		// Token: 0x04000124 RID: 292
		private static readonly Color MultiSelectShiftFill = new Color(1f, 0.92f, 0.45f, 0.4f);

		// Token: 0x04000125 RID: 293
		private static readonly Color MultiSelectShiftBorder = new Color(1f, 0.85f, 0f, 1f);

		// Token: 0x04000126 RID: 294
		private static readonly Color MultiSelectCtrlFill = new Color(1f, 0.6f, 0.1f, 0.4f);

		// Token: 0x04000127 RID: 295
		private static readonly Color MultiSelectCtrlBorder = new Color(1f, 0.4f, 0f, 1f);

		// Token: 0x04000128 RID: 296
		[Nullable(2)]
		private static Texture2D multiSelectBorderTex;

		// Token: 0x04000129 RID: 297
		private static int multiSelectBorderTexSize = -1;

		// Token: 0x0400012A RID: 298
		private static int multiSelectBorderTexWidth = -1;

		// Token: 0x0400012B RID: 299
		private static readonly float[] multiSelectBadgeWidthCache = new float[12];

		// Token: 0x0400012C RID: 300
		private static readonly bool[] multiSelectBadgeWidthCached = new bool[12];

		// Token: 0x0400012D RID: 301
		[TupleElementNames(new string[]
		{
			"count",
			"showX",
			"abbreviate"
		})]
		[Nullable(new byte[]
		{
			1,
			0
		})]
		private static readonly Dictionary<ValueTuple<int, bool, bool>, InspectPanePatch.BadgeTextInfo> badgeTextCache = new Dictionary<ValueTuple<int, bool, bool>, InspectPanePatch.BadgeTextInfo>();

		// Token: 0x0400012E RID: 302
		private static int multiSelectBadgeWidthCacheFontSize = -1;

		// Token: 0x0400012F RID: 303
		private static float multiSelectBadgeXWidth;

		// Token: 0x04000130 RID: 304
		private static int multiSelectBadgeXWidthFontSize = -1;

		// Token: 0x04000131 RID: 305
		private static int[] cachedGridSnapshotThingIds = new int[0];

		// Token: 0x04000132 RID: 306
		private static int[] cachedGridSnapshotStacks = new int[0];

		// Token: 0x04000133 RID: 307
		private static int cachedGridSnapshotCount = -1;

		// Token: 0x04000134 RID: 308
		[Nullable(2)]
		private static List<InspectPanePatch.GridCell> cachedGridCells;

		// Token: 0x04000135 RID: 309
		private static int[] cachedZoneSnapshotIds = new int[0];

		// Token: 0x04000136 RID: 310
		private static int cachedZoneSnapshotCount = -1;

		// Token: 0x04000137 RID: 311
		private static bool cachedZoneSnapshotExpand;

		// Token: 0x04000138 RID: 312
		[Nullable(2)]
		private static List<InspectPanePatch.GridCell> cachedZoneCells;

		// Token: 0x04000139 RID: 313
		private static int[] cachedWorldSnapshotIds = new int[0];

		// Token: 0x0400013A RID: 314
		private static int[] cachedWorldSnapshotFactionIds = new int[0];

		// Token: 0x0400013B RID: 315
		private static int cachedWorldSnapshotCount = -1;

		// Token: 0x0400013C RID: 316
		private static bool cachedWorldSnapshotExpand;

		// Token: 0x0400013D RID: 317
		[Nullable(2)]
		private static List<InspectPanePatch.GridCell> cachedWorldCells;

		// Token: 0x0400013E RID: 318
		private static readonly Dictionary<int, InspectPanePatch.EaseState> cellHealthEase = new Dictionary<int, InspectPanePatch.EaseState>();

		// Token: 0x0400013F RID: 319
		private const int CellHealthCacheFrames = 20;

		// Token: 0x04000140 RID: 320
		private static int cellHealthRefreshFrame = -1000;

		// Token: 0x04000141 RID: 321
		private static readonly List<InspectPanePatch.GridCellVisual> gridCellVisuals = new List<InspectPanePatch.GridCellVisual>();

		// Token: 0x04000142 RID: 322
		private static bool[] gridCellVisualFailed = new bool[0];

		// Token: 0x04000143 RID: 323
		private static readonly Action<InspectPanePatch.GridCellVisual>[] gridCellDrawLayers = new Action<InspectPanePatch.GridCellVisual>[]
		{
			new Action<InspectPanePatch.GridCellVisual>(InspectPanePatch.DrawGridCellBase),
			new Action<InspectPanePatch.GridCellVisual>(InspectPanePatch.DrawGridCellGraphics),
			new Action<InspectPanePatch.GridCellVisual>(InspectPanePatch.DrawGridCellContentText),
			new Action<InspectPanePatch.GridCellVisual>(InspectPanePatch.DrawGridCellBorder),
			new Action<InspectPanePatch.GridCellVisual>(InspectPanePatch.DrawGridCellHealthBarLayer),
			new Action<InspectPanePatch.GridCellVisual>(InspectPanePatch.DrawGridCellBadgeBackground),
			new Action<InspectPanePatch.GridCellVisual>(InspectPanePatch.DrawGridCellBadgeText)
		};

		// Token: 0x04000144 RID: 324
		private static InspectPanePatch.MultiSelectDragGesture multiSelectDrag;

		// Token: 0x04000145 RID: 325
		private static int sceneCacheFrame = -1;

		// Token: 0x04000146 RID: 326
		private static InspectPanePatch.MultiSelectScene sceneCacheValue = InspectPanePatch.MultiSelectScene.None;

		// Token: 0x04000147 RID: 327
		private static readonly List<Thing> multiSelectThingsScratch = new List<Thing>();

		// Token: 0x04000148 RID: 328
		private static readonly List<Zone> multiSelectZonesScratch = new List<Zone>();

		// Token: 0x04000149 RID: 329
		private const float MultiSelectDragThreshold = 4f;

		// Token: 0x02000022 RID: 34
		[NullableContext(0)]
		private struct ProgressSample
		{
			// Token: 0x04000341 RID: 833
			[Nullable(2)]
			public Thing owner;

			// Token: 0x04000342 RID: 834
			public int lastTick;

			// Token: 0x04000343 RID: 835
			public float lastLeft;

			// Token: 0x04000344 RID: 836
			public int segTick;

			// Token: 0x04000345 RID: 837
			public float segLeft;

			// Token: 0x04000346 RID: 838
			public int progTick;

			// Token: 0x04000347 RID: 839
			public int lastGap;

			// Token: 0x04000348 RID: 840
			public bool segValid;

			// Token: 0x04000349 RID: 841
			public int activeTicks;

			// Token: 0x0400034A RID: 842
			public int shownTicks;

			// Token: 0x0400034B RID: 843
			public int raiseSinceTick;

			// Token: 0x0400034C RID: 844
			public int raiseConfirmTicks;

			// Token: 0x0400034D RID: 845
			public float avgRate;
		}

		// Token: 0x02000023 RID: 35
		[Nullable(0)]
		private struct BarRowInfo
		{
			// Token: 0x0400034E RID: 846
			public string label;

			// Token: 0x0400034F RID: 847
			public string value;

			// Token: 0x04000350 RID: 848
			public float fill;

			// Token: 0x04000351 RID: 849
			public float eased;

			// Token: 0x04000352 RID: 850
			public float height;

			// Token: 0x04000353 RID: 851
			public float fontScale;

			// Token: 0x04000354 RID: 852
			public bool whiteFont;

			// Token: 0x04000355 RID: 853
			public Color color;

			// Token: 0x04000356 RID: 854
			public MyModTemplateSettings.BarSpan span;

			// Token: 0x04000357 RID: 855
			public MyModTemplateSettings.BarType type;

			// Token: 0x04000358 RID: 856
			[Nullable(2)]
			public Action<Rect> onBarDrawn;

			// Token: 0x04000359 RID: 857
			[Nullable(2)]
			public Need tooltipNeed;
		}

		// Token: 0x02000024 RID: 36
		[Nullable(0)]
		private struct PawnJobLayout
		{
			// Token: 0x0400035A RID: 858
			public bool hasContent;

			// Token: 0x0400035B RID: 859
			public string currentLine;

			// Token: 0x0400035C RID: 860
			public string nextLine;

			// Token: 0x0400035D RID: 861
			public float currentHeight;

			// Token: 0x0400035E RID: 862
			public float nextHeight;

			// Token: 0x0400035F RID: 863
			public float lineStep;

			// Token: 0x04000360 RID: 864
			public bool reserveNext;
		}

		// Token: 0x02000025 RID: 37
		[Nullable(0)]
		private struct SkillBarVisual
		{
			// Token: 0x04000361 RID: 865
			public Rect rect;

			// Token: 0x04000362 RID: 866
			public SkillRecord skill;

			// Token: 0x04000363 RID: 867
			public bool plainText;

			// Token: 0x04000364 RID: 868
			public bool useTinyFont;

			// Token: 0x04000365 RID: 869
			public float fill;

			// Token: 0x04000366 RID: 870
			public int size;

			// Token: 0x04000367 RID: 871
			public float textRectHeight;

			// Token: 0x04000368 RID: 872
			public float textRectY;

			// Token: 0x04000369 RID: 873
			public float inset;

			// Token: 0x0400036A RID: 874
			public float labelLeft;

			// Token: 0x0400036B RID: 875
			[Nullable(2)]
			public Texture2D passionIcon;

			// Token: 0x0400036C RID: 876
			public Rect leftIconRect;

			// Token: 0x0400036D RID: 877
			public Rect rightIconRect;

			// Token: 0x0400036E RID: 878
			public string valueText;

			// Token: 0x0400036F RID: 879
			public string labelText;

			// Token: 0x04000370 RID: 880
			public bool whiteFont;
		}

		// Token: 0x02000026 RID: 38
		[NullableContext(0)]
		private struct EaseState
		{
			// Token: 0x060001E9 RID: 489 RVA: 0x0001B6E3 File Offset: 0x000198E3
			public void Set(float target)
			{
				this.easedValue = target;
				this.startValue = target;
				this.currentTarget = target;
				this.elapsedTime = 0f;
			}

			// Token: 0x060001EA RID: 490 RVA: 0x0001B708 File Offset: 0x00019908
			public void DoEase(float target)
			{
				target = Mathf.Clamp01(target);
				float delta = this.currentTarget - target;
				if (delta > 1E-06f || delta < -1E-06f)
				{
					float valDelta = this.easedValue - target;
					if (valDelta > -0.002f && valDelta < 0.002f)
					{
						this.Set(target);
						return;
					}
					this.startValue = this.easedValue;
					this.currentTarget = target;
					this.elapsedTime = 0f;
				}
				float totalDelta = this.currentTarget - this.startValue;
				if (totalDelta > -1E-06f && totalDelta < 1E-06f)
				{
					this.easedValue = this.currentTarget;
					return;
				}
				this.elapsedTime += Time.deltaTime;
				float duration = Mathf.Abs(totalDelta) / MyModTemplateSettings.easeSpeed;
				if (this.elapsedTime >= duration)
				{
					this.easedValue = this.currentTarget;
					this.startValue = this.currentTarget;
					return;
				}
				float t = this.elapsedTime / duration;
				MyModTemplateSettings.EasingStyle easingStyle = MyModTemplateSettings.easingStyle;
				if (easingStyle != MyModTemplateSettings.EasingStyle.EaseIn)
				{
					if (easingStyle == MyModTemplateSettings.EasingStyle.EaseOut)
					{
						t = 1f - (1f - t) * (1f - t);
					}
				}
				else
				{
					t *= t;
				}
				this.easedValue = this.startValue + (this.currentTarget - this.startValue) * t;
			}

			// Token: 0x04000371 RID: 881
			public float easedValue;

			// Token: 0x04000372 RID: 882
			public float startValue;

			// Token: 0x04000373 RID: 883
			public float currentTarget;

			// Token: 0x04000374 RID: 884
			public float elapsedTime;
		}

		// Token: 0x02000027 RID: 39
		[NullableContext(0)]
		private enum MultiSelectScene
		{
			// Token: 0x04000376 RID: 886
			None,
			// Token: 0x04000377 RID: 887
			Things,
			// Token: 0x04000378 RID: 888
			Zones,
			// Token: 0x04000379 RID: 889
			World
		}

		// Token: 0x02000028 RID: 40
		[Nullable(0)]
		private struct GridCell
		{
			// Token: 0x0400037A RID: 890
			public object representative;

			// Token: 0x0400037B RID: 891
			public List<object> members;

			// Token: 0x0400037C RID: 892
			public bool isColonist;

			// Token: 0x0400037D RID: 893
			public bool isSingle;

			// Token: 0x0400037E RID: 894
			public int count;

			// Token: 0x0400037F RID: 895
			public float healthFill;
		}

		// Token: 0x02000029 RID: 41
		[NullableContext(0)]
		private struct BadgeTextInfo
		{
			// Token: 0x04000380 RID: 896
			[Nullable(1)]
			public string text;

			// Token: 0x04000381 RID: 897
			public int digitCount;
		}

		// Token: 0x0200002A RID: 42
		[NullableContext(0)]
		private struct GridCellVisual
		{
			// Token: 0x04000382 RID: 898
			public Rect rect;

			// Token: 0x04000383 RID: 899
			public InspectPanePatch.GridCell cell;

			// Token: 0x04000384 RID: 900
			public bool shiftSelected;

			// Token: 0x04000385 RID: 901
			public bool ctrlMarked;

			// Token: 0x04000386 RID: 902
			public bool destroyed;

			// Token: 0x04000387 RID: 903
			public float easedHealth;

			// Token: 0x04000388 RID: 904
			public bool showHealth;

			// Token: 0x04000389 RID: 905
			public bool hasBadge;

			// Token: 0x0400038A RID: 906
			public Rect badgeRect;

			// Token: 0x0400038B RID: 907
			[Nullable(2)]
			public string badgeText;
		}

		// Token: 0x0200002B RID: 43
		[NullableContext(0)]
		[HarmonyPatch(typeof(MainTabWindow_Inspect), "ShouldShowPaneContents", 1)]
		public static class MultiSelectShouldShowPaneContentsPatch
		{
			// Token: 0x060001EB RID: 491 RVA: 0x0001B838 File Offset: 0x00019A38
			private static void Postfix(ref bool __result)
			{
				if (__result)
				{
					return;
				}
				if (InspectPanePatch.GetMultiSelectScene() != InspectPanePatch.MultiSelectScene.None)
				{
					__result = true;
					return;
				}
				InspectPanePatch.ClearInteractionState();
			}
		}

		// Token: 0x0200002C RID: 44
		[NullableContext(0)]
		[HarmonyPatch(typeof(MainTabWindow_Inspect), "DoPaneContents")]
		public static class MultiSelectDoPaneContentsPatch
		{
			// Token: 0x060001EC RID: 492 RVA: 0x0001B850 File Offset: 0x00019A50
			private static bool Prefix(Rect rect)
			{
				InspectPanePatch.MultiSelectScene scene = InspectPanePatch.GetMultiSelectScene();
				if (scene == InspectPanePatch.MultiSelectScene.None)
				{
					InspectPanePatch.ClearInteractionState();
					return true;
				}
				if (scene == InspectPanePatch.MultiSelectScene.Zones)
				{
					List<Zone> zones;
					if (InspectPanePatch.TryGetMultiSelectZones(out zones))
					{
						InspectPanePatch.DrawSceneGrid(rect, InspectPanePatch.MultiSelectScene.Zones, InspectPanePatch.GetOrBuildZoneCells(zones));
						return false;
					}
					return true;
				}
				else
				{
					List<Thing> things;
					if (InspectPanePatch.TryGetMultiSelectThings(out things))
					{
						InspectPanePatch.DrawSceneGrid(rect, InspectPanePatch.MultiSelectScene.Things, InspectPanePatch.GetOrBuildThingCells(things));
						return false;
					}
					InspectPanePatch.ClearInteractionState();
					return true;
				}
			}
		}

		// Token: 0x0200002D RID: 45
		[NullableContext(0)]
		[HarmonyPatch(typeof(MainTabWindow_Inspect), "DoInspectPaneButtons")]
		public static class PaneTitleSettingsButtonPatch
		{
			// Token: 0x060001ED RID: 493 RVA: 0x0001B8AC File Offset: 0x00019AAC
			private static void Postfix(Rect rect, ref float lineEndWidth)
			{
				if (!Mouse.IsOver(InspectPanePatch.FullPaneHoverRect(rect)))
				{
					return;
				}
				if (!InspectPanePatch.ShouldShowTitleLineSettingsButton())
				{
					return;
				}
				float icpOffset = InfoCardPlusReflection.IsActive ? 30f : 0f;
				Rect rect2 = new Rect(rect.width - 16f - 2f - icpOffset, 0f, 16f, 16f);
				if (Widgets.ButtonImage(rect2, InspectPanePatch.SettingsIconTex, true, null))
				{
					Find.WindowStack.Add(new Dialog_MyModSettings());
				}
				TooltipHandler.TipRegionByKey(rect2, "BetterInspectPane.OpenSettingsTip");
				lineEndWidth += 16f;
			}
		}

		// Token: 0x0200002E RID: 46
		[NullableContext(0)]
		[HarmonyPatch(typeof(SelectionDrawer), "DrawSelectionOverlays")]
		public static class MultiSelectMapIndicatorPatch
		{
			// Token: 0x060001EE RID: 494 RVA: 0x0001B940 File Offset: 0x00019B40
			private static void Postfix()
			{
				if (!MyModTemplateSettings.enabled || !MyModTemplateSettings.enableMultiSelectMapIndicator)
				{
					return;
				}
				if (Find.ScreenshotModeHandler.Active || !InspectPanePatch.IsMultiSelectGridActive())
				{
					return;
				}
				for (int i = 0; i < InspectPanePatch.hoveredGridMembers.Count; i++)
				{
					Thing t = InspectPanePatch.hoveredGridMembers[i] as Thing;
					if (t != null)
					{
						InspectPanePatch.DrawMapIndicator(t);
					}
				}
				foreach (object obj in InspectPanePatch.shiftSelectedThings)
				{
					Thing t2 = obj as Thing;
					if (t2 != null)
					{
						InspectPanePatch.DrawMapIndicator(t2);
					}
				}
				foreach (object obj2 in InspectPanePatch.ctrlMarkedForRemoval)
				{
					Thing t3 = obj2 as Thing;
					if (t3 != null)
					{
						InspectPanePatch.DrawMapIndicator(t3);
					}
				}
			}
		}

		// Token: 0x0200002F RID: 47
		[NullableContext(0)]
		[HarmonyPatch(typeof(WorldInspectPane), "ShouldShowPaneContents", 1)]
		public static class WorldMultiSelectShouldShowPaneContentsPatch
		{
			// Token: 0x060001EF RID: 495 RVA: 0x0001BA38 File Offset: 0x00019C38
			private static void Postfix(ref bool __result)
			{
				if (__result)
				{
					return;
				}
				if (InspectPanePatch.IsWorldMultiSelectGridActive())
				{
					__result = true;
					return;
				}
				InspectPanePatch.ClearInteractionState();
			}
		}

		// Token: 0x02000030 RID: 48
		[NullableContext(0)]
		[HarmonyPatch(typeof(WorldInspectPane), "DoPaneContents")]
		public static class WorldMultiSelectDoPaneContentsPatch
		{
			// Token: 0x060001F0 RID: 496 RVA: 0x0001BA50 File Offset: 0x00019C50
			private static bool Prefix(Rect rect)
			{
				if (!InspectPanePatch.IsWorldMultiSelectGridActive())
				{
					InspectPanePatch.ClearInteractionState();
					return true;
				}
				List<WorldObject> wos = Find.WorldSelector.SelectedObjects;
				InspectPanePatch.DrawSceneGrid(rect, InspectPanePatch.MultiSelectScene.World, InspectPanePatch.GetOrBuildWorldCells(wos));
				return false;
			}
		}

		// Token: 0x02000031 RID: 49
		[NullableContext(0)]
		private enum MultiSelectDragKind
		{
			// Token: 0x0400038D RID: 909
			None,
			// Token: 0x0400038E RID: 910
			Build,
			// Token: 0x0400038F RID: 911
			Removal
		}

		// Token: 0x02000032 RID: 50
		[NullableContext(0)]
		private struct MultiSelectDragGesture
		{
			// Token: 0x060001F1 RID: 497 RVA: 0x0001BA84 File Offset: 0x00019C84
			public void Reset()
			{
				this.primary = InspectPanePatch.MultiSelectDragKind.None;
				this.dragging = false;
				this.dragPerformed = false;
				this.gestureActive = false;
				this.startPos = default(Vector2);
				this.lockedRep = null;
				this.shiftAdds = true;
				this.ctrlAdds = true;
			}

			// Token: 0x060001F2 RID: 498 RVA: 0x0001BAC3 File Offset: 0x00019CC3
			public void Begin(Vector2 pos, bool active)
			{
				this.dragging = false;
				this.dragPerformed = false;
				this.gestureActive = active;
				this.lockedRep = null;
				if (active)
				{
					this.startPos = pos;
				}
			}

			// Token: 0x060001F3 RID: 499 RVA: 0x0001BAEC File Offset: 0x00019CEC
			public bool GestureIsDrag(Vector2 mouse)
			{
				return this.dragging || this.dragPerformed || (this.gestureActive && (mouse - this.startPos).magnitude > 4f);
			}

			// Token: 0x04000390 RID: 912
			public InspectPanePatch.MultiSelectDragKind primary;

			// Token: 0x04000391 RID: 913
			public bool dragging;

			// Token: 0x04000392 RID: 914
			public bool dragPerformed;

			// Token: 0x04000393 RID: 915
			public bool gestureActive;

			// Token: 0x04000394 RID: 916
			public Vector2 startPos;

			// Token: 0x04000395 RID: 917
			[Nullable(2)]
			public object lockedRep;

			// Token: 0x04000396 RID: 918
			public bool shiftAdds;

			// Token: 0x04000397 RID: 919
			public bool ctrlAdds;
		}

		// Token: 0x02000033 RID: 51
		[NullableContext(0)]
		private readonly struct DragInputs
		{
			// Token: 0x060001F4 RID: 500 RVA: 0x0001BB30 File Offset: 0x00019D30
			public DragInputs(bool buildActive, bool removalActive)
			{
				this.buildActive = buildActive;
				this.removalActive = removalActive;
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x060001F5 RID: 501 RVA: 0x0001BB40 File Offset: 0x00019D40
			public bool Any
			{
				get
				{
					return this.buildActive || this.removalActive;
				}
			}

			// Token: 0x04000398 RID: 920
			public readonly bool buildActive;

			// Token: 0x04000399 RID: 921
			public readonly bool removalActive;
		}

		// Token: 0x02000034 RID: 52
		[NullableContext(0)]
		private enum MultiSelectClickIntent
		{
			// Token: 0x0400039B RID: 923
			MultiSelectToggle,
			// Token: 0x0400039C RID: 924
			SingleSelect,
			// Token: 0x0400039D RID: 925
			CancelGroup,
			// Token: 0x0400039E RID: 926
			MarkRemovalToggle
		}
	}
}
