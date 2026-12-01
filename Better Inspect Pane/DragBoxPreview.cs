using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000016 RID: 22
	[NullableContext(1)]
	[Nullable(0)]
	public static class DragBoxPreview
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00010701 File Offset: 0x0000E901
		private static Material AddBracketMat
		{
			get
			{
				return DragBoxPreview.GetBracketMat(ref DragBoxPreview.addBracketMat, DragBoxPreview.AddColor);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00010712 File Offset: 0x0000E912
		private static Material ExcludeBracketMat
		{
			get
			{
				return DragBoxPreview.GetBracketMat(ref DragBoxPreview.excludeBracketMat, DragBoxPreview.ExcludeColor);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00010724 File Offset: 0x0000E924
		private static Material GetBracketMat([Nullable(2)] ref Material cache, Color color)
		{
			if (cache == null)
			{
				Material baseMat = MaterialPool.MatFrom("UI/Overlays/SelectionBracket", ShaderDatabase.MetaOverlay);
				cache = MaterialPool.MatFrom("UI/Overlays/SelectionBracket", ShaderDatabase.MetaOverlay, color, baseMat.renderQueue + 1);
			}
			return cache;
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00010767 File Offset: 0x0000E967
		private static bool Active
		{
			get
			{
				return MyModTemplateSettings.enabled && MyModTemplateSettings.enableDragBoxPreview;
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00010778 File Offset: 0x0000E978
		[NullableContext(2)]
		private static void EnsureMapPrediction(Selector sel)
		{
			int frame = Time.frameCount;
			if (DragBoxPreview.mapFrame == frame)
			{
				return;
			}
			DragBoxPreview.mapFrame = frame;
			DragBoxPreview.mapPredicted.Clear();
			DragBoxPreview.mapExcluded.Clear();
			DragBoxPreview.mapTotalCount = 0;
			DragBoxPreview.mapNewCount = 0;
			if (!DragBoxPreview.Active || sel == null || Find.CurrentMap == null)
			{
				return;
			}
			DragBox box = sel.dragBox;
			if (box == null || !box.IsValidAndActive)
			{
				return;
			}
			bool clearsSelection;
			try
			{
				clearsSelection = DragBoxPreview.PredictMap(sel, box.ScreenRect, DragBoxPreview.mapPredicted);
			}
			catch (Exception e)
			{
				DragBoxPreview.mapPredicted.Clear();
				string str = "ASQBetterInspectPane: 框选预览预测异常：";
				Exception ex = e;
				Log.ErrorOnce(str + ((ex != null) ? ex.ToString() : null), 95539393);
				return;
			}
			if (clearsSelection)
			{
				DragBoxPreview.TrimToLimit<object>(DragBoxPreview.mapPredicted, 0, MyModTemplateSettings.CurrentSelectionLimit, (object _) => false);
			}
			else
			{
				DragBoxPreview.TrimToLimit<object>(DragBoxPreview.mapPredicted, sel.NumSelected, MyModTemplateSettings.CurrentSelectionLimit, new Predicate<object>(sel.IsSelected));
			}
			DragBoxPreview.mapTotalCount = DragBoxPreview.mapPredicted.Count;
			DragBoxPreview.mapNewCount = DragBoxPreview.CountNotSelected<object>(DragBoxPreview.mapPredicted, new Predicate<object>(sel.IsSelected));
			if (clearsSelection)
			{
				DragBoxPreview.CollectExcluded<object>(sel.SelectedObjects, DragBoxPreview.mapPredicted, DragBoxPreview.tmpPredictedSet, DragBoxPreview.mapExcluded);
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000108D4 File Offset: 0x0000EAD4
		[NullableContext(2)]
		private static void EnsureWorldPrediction(WorldSelector sel)
		{
			int frame = Time.frameCount;
			if (DragBoxPreview.worldFrame == frame)
			{
				return;
			}
			DragBoxPreview.worldFrame = frame;
			DragBoxPreview.worldPredicted.Clear();
			DragBoxPreview.worldExcluded.Clear();
			DragBoxPreview.worldTotalCount = 0;
			DragBoxPreview.worldNewCount = 0;
			if (!DragBoxPreview.Active || sel == null)
			{
				return;
			}
			WorldDragBox box = sel.dragBox;
			if (box == null || !box.IsValidAndActive)
			{
				return;
			}
			try
			{
				DragBoxPreview.PredictWorld(sel, box.ScreenRect, DragBoxPreview.worldPredicted);
			}
			catch (Exception e)
			{
				DragBoxPreview.worldPredicted.Clear();
				string str = "ASQBetterInspectPane: 世界地图框选预览预测异常：";
				Exception ex = e;
				Log.ErrorOnce(str + ((ex != null) ? ex.ToString() : null), 95539394);
				return;
			}
			bool flag = !Selector.ShiftIsHeld;
			if (flag)
			{
				DragBoxPreview.TrimToLimit<WorldObject>(DragBoxPreview.worldPredicted, 0, 80, (WorldObject _) => false);
			}
			else
			{
				DragBoxPreview.TrimToLimit<WorldObject>(DragBoxPreview.worldPredicted, sel.NumSelectedObjects, 80, new Predicate<WorldObject>(sel.IsSelected));
			}
			DragBoxPreview.worldTotalCount = DragBoxPreview.worldPredicted.Count;
			DragBoxPreview.worldNewCount = DragBoxPreview.CountNotSelected<WorldObject>(DragBoxPreview.worldPredicted, new Predicate<WorldObject>(sel.IsSelected));
			if (flag)
			{
				DragBoxPreview.CollectExcluded<WorldObject>(sel.SelectedObjects, DragBoxPreview.worldPredicted, DragBoxPreview.tmpWorldPredictedSet, DragBoxPreview.worldExcluded);
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00010A28 File Offset: 0x0000EC28
		private static void TrimToLimit<[Nullable(2)] T>(List<T> list, int numSelected, int limit, Predicate<T> isSelected)
		{
			int added = 0;
			int free = Math.Max(0, limit - numSelected);
			int write = 0;
			for (int i = 0; i < list.Count; i++)
			{
				T item = list[i];
				if (isSelected(item))
				{
					list[write++] = item;
				}
				else if (added < free)
				{
					added++;
					list[write++] = item;
				}
			}
			if (write < list.Count)
			{
				list.RemoveRange(write, list.Count - write);
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00010AA4 File Offset: 0x0000ECA4
		private static int CountNotSelected<[Nullable(2)] T>(List<T> list, Predicate<T> isSelected)
		{
			int count = 0;
			for (int i = 0; i < list.Count; i++)
			{
				if (!isSelected(list[i]))
				{
					count++;
				}
			}
			return count;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00010AD8 File Offset: 0x0000ECD8
		private static void CollectExcluded<T>(List<T> selected, List<T> predicted, HashSet<T> predictedSet, List<T> excluded) where T : class
		{
			predictedSet.Clear();
			for (int i = 0; i < predicted.Count; i++)
			{
				predictedSet.Add(predicted[i]);
			}
			for (int j = 0; j < selected.Count; j++)
			{
				T obj = selected[j];
				if (obj != null && !predictedSet.Contains(obj))
				{
					excluded.Add(obj);
				}
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00010B3C File Offset: 0x0000ED3C
		private static bool PredictMap(Selector sel, Rect rect, List<object> outList)
		{
			if (Selector.ShiftIsHeld)
			{
				if (MyModTemplateSettings.enableImprovedShiftSelection)
				{
					DragBoxPreview.PredictImprovedShift(sel, rect, outList);
					if (sel.NumSelected > 0 && outList.Count > 0 && DragBoxPreview.SelectCategory(outList[0]) != DragBoxPreview.CurrentSelectionCategory(sel))
					{
						outList.Clear();
					}
					return false;
				}
				DragBoxPreview.PredictVanilla(rect, outList);
				return sel.NumSelected > 0 && outList.Count > 0 && DragBoxPreview.SelectCategory(outList[0]) != DragBoxPreview.CurrentSelectionCategory(sel);
			}
			else
			{
				if (DragBoxPreview.CtrlIsHeld && MyModTemplateSettings.enableCtrlSelection)
				{
					DragBoxPreview.PredictCtrlSelection(sel, rect, outList);
					return false;
				}
				DragBoxPreview.PredictVanilla(rect, outList);
				return true;
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00010BE0 File Offset: 0x0000EDE0
		private static int CurrentSelectionCategory(Selector sel)
		{
			if (sel.NumSelected == 0)
			{
				return -1;
			}
			return DragBoxPreview.SelectCategory(sel.SelectedObjects[0]);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00010BFD File Offset: 0x0000EDFD
		private static int SelectCategory(object o)
		{
			if (o is Zone)
			{
				return 1;
			}
			if (!(o is Plan))
			{
				return 0;
			}
			return 2;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00010C14 File Offset: 0x0000EE14
		private static void PredictVanilla(Rect rect, List<object> outList)
		{
			List<Thing> colonistBarThings = Find.ColonistBar.MapColonistsOrCorpsesInScreenRect(rect);
			if (colonistBarThings.Count > 0)
			{
				outList.AddRange(colonistBarThings);
				return;
			}
			if (Find.ColonistBar.CaravanMembersCaravansInScreenRect(rect).Count > 0)
			{
				return;
			}
			List<Thing> level = DragBoxPreview.PickPriorityLevel(DragBoxPreview.GetBoxThings(rect), null, false);
			if (level != null)
			{
				outList.AddRange(level);
				return;
			}
			outList.AddRange(ThingSelectionUtility.MultiSelectableZonesInScreenRectDistinct(rect, null));
			outList.AddRange(ThingSelectionUtility.MultiSelectablePlansInScreenRectDistinct(rect, null));
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00010C88 File Offset: 0x0000EE88
		private static void PredictImprovedShift(Selector sel, Rect rect, List<object> outList)
		{
			List<Thing> colonistBarThings = Find.ColonistBar.MapColonistsOrCorpsesInScreenRect(rect);
			if (colonistBarThings.Count > 0)
			{
				outList.AddRange(colonistBarThings);
				return;
			}
			if (Find.ColonistBar.CaravanMembersCaravansInScreenRect(rect).Count > 0)
			{
				return;
			}
			List<Thing> level = DragBoxPreview.PickPriorityLevel(DragBoxPreview.GetBoxThings(rect), sel, true);
			if (level != null)
			{
				outList.AddRange(level);
				return;
			}
			outList.AddRange(ThingSelectionUtility.MultiSelectableZonesInScreenRectDistinct(rect, null));
			outList.AddRange(ThingSelectionUtility.MultiSelectablePlansInScreenRectDistinct(rect, null));
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00010CFC File Offset: 0x0000EEFC
		private static void PredictCtrlSelection(Selector sel, Rect rect, List<object> outList)
		{
			List<Thing> boxThings = DragBoxPreview.GetBoxThings(rect);
			if (sel.NumSelected == 0)
			{
				List<Thing> picked = DragBoxPreview.Matches(boxThings, delegate(Thing t)
				{
					Pawn p = t as Pawn;
					return p != null && p.Faction == Faction.OfPlayer;
				});
				if (picked.Count == 0)
				{
					picked = DragBoxPreview.Matches(boxThings, (Thing t) => t is Building_Turret && t.Faction == Faction.OfPlayer);
				}
				if (picked.Count == 0)
				{
					picked = DragBoxPreview.Matches(boxThings, (Thing t) => t.def.category == ThingCategory.Building);
				}
				if (picked.Count > 0)
				{
					outList.AddRange(picked);
					return;
				}
				DragBoxPreview.PredictVanilla(rect, outList);
				return;
			}
			else
			{
				object baseObj = sel.SelectedObjects[0];
				if (DragBoxPreview.TryPredictSimilar(sel, baseObj, rect, boxThings, outList))
				{
					return;
				}
				DragBoxPreview.TryPredictByType(sel, baseObj, rect, boxThings, outList);
				return;
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00010DDC File Offset: 0x0000EFDC
		private static bool TryPredictSimilar(Selector sel, object baseObj, Rect rect, List<Thing> boxThings, List<object> outList)
		{
			Thing baseThing = baseObj as Thing;
			if (baseThing != null)
			{
				Thing baseInner = baseThing.GetInnerIfMinified();
				List<Thing> matched = new List<Thing>();
				bool anyNew = false;
				for (int i = 0; i < boxThings.Count; i++)
				{
					Thing t = boxThings[i];
					if (DragBoxPreview.IsSimilarThing(t, baseInner))
					{
						matched.Add(t);
						if (!sel.IsSelected(t))
						{
							anyNew = true;
						}
					}
				}
				if (anyNew)
				{
					outList.AddRange(matched);
					return true;
				}
				return false;
			}
			else
			{
				Zone baseZone = baseObj as Zone;
				if (baseZone == null)
				{
					Plan basePlan = baseObj as Plan;
					if (basePlan != null)
					{
						List<Plan> matched2 = new List<Plan>();
						bool anyNew2 = false;
						foreach (Plan p in ThingSelectionUtility.MultiSelectablePlansInScreenRectDistinct(rect, null))
						{
							if (p.Color == basePlan.Color)
							{
								matched2.Add(p);
								if (!sel.IsSelected(p))
								{
									anyNew2 = true;
								}
							}
						}
						if (anyNew2)
						{
							outList.AddRange(matched2);
							return true;
						}
					}
					return false;
				}
				List<Zone> matched3 = new List<Zone>();
				bool anyNew3 = false;
				foreach (Zone z in ThingSelectionUtility.MultiSelectableZonesInScreenRectDistinct(rect, null))
				{
					if (!(z.GetType() != baseZone.GetType()))
					{
						matched3.Add(z);
						if (!sel.IsSelected(z))
						{
							anyNew3 = true;
						}
					}
				}
				if (anyNew3)
				{
					outList.AddRange(matched3);
					return true;
				}
				return false;
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00010F68 File Offset: 0x0000F168
		private static bool TryPredictByType(Selector sel, object baseObj, Rect rect, List<Thing> boxThings, List<object> outList)
		{
			if (baseObj is Zone)
			{
				return DragBoxPreview.AppendIfAnyNew<Zone>(sel, ThingSelectionUtility.MultiSelectableZonesInScreenRectDistinct(rect, null).ToList<Zone>(), outList);
			}
			Pawn basePawn = baseObj as Pawn;
			if (basePawn != null)
			{
				return DragBoxPreview.AppendIfAnyNew<Thing>(sel, DragBoxPreview.Matches(boxThings, (Thing t) => t.def.category == ThingCategory.Pawn && t.Faction == basePawn.Faction), outList);
			}
			Thing baseBuilding = baseObj as Thing;
			if (baseBuilding != null && baseBuilding.def.category == ThingCategory.Building)
			{
				return DragBoxPreview.AppendIfAnyNew<Thing>(sel, DragBoxPreview.Matches(boxThings, (Thing t) => t.def.category == ThingCategory.Building && t.Faction == baseBuilding.Faction), outList);
			}
			Thing resourceBase = baseObj as Thing;
			if (resourceBase != null && resourceBase.def.CountAsResource)
			{
				return DragBoxPreview.AppendIfAnyNew<Thing>(sel, DragBoxPreview.Matches(boxThings, (Thing t) => t.def.CountAsResource), outList);
			}
			if (baseObj is Thing)
			{
				return DragBoxPreview.AppendIfAnyNew<Thing>(sel, DragBoxPreview.Matches(boxThings, (Thing t) => t.def.category != ThingCategory.Pawn && !t.def.CountAsResource && t.def.category != ThingCategory.Building), outList);
			}
			return false;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00011088 File Offset: 0x0000F288
		private static bool AppendIfAnyNew<T>(Selector sel, List<T> candidates, List<object> outList) where T : class
		{
			for (int i = 0; i < candidates.Count; i++)
			{
				if (!sel.IsSelected(candidates[i]))
				{
					outList.AddRange(candidates);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000110C4 File Offset: 0x0000F2C4
		private static List<Thing> GetBoxThings(Rect rect)
		{
			DragBoxPreview.tmpBoxThings.Clear();
			DragBoxPreview.tmpBoxThings.AddRange(ThingSelectionUtility.MultiSelectableThingsInScreenRectDistinct(rect));
			return DragBoxPreview.tmpBoxThings;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000110E8 File Offset: 0x0000F2E8
		[return: Nullable(new byte[]
		{
			2,
			1
		})]
		private static List<Thing> PickPriorityLevel(List<Thing> boxThings, [Nullable(2)] Selector sel, bool requireNew)
		{
			List<Thing> level;
			if (DragBoxPreview.TryLevel(boxThings, DragBoxPreview.IsColonist, sel, requireNew, out level))
			{
				SelectorUtility.SortInColonistBarOrder(level);
				return level;
			}
			if (DragBoxPreview.TryLevel(boxThings, DragBoxPreview.IsHumanlike, sel, requireNew, out level))
			{
				return level;
			}
			if (DragBoxPreview.TryLevel(boxThings, DragBoxPreview.IsResource, sel, requireNew, out level))
			{
				return level;
			}
			if (DragBoxPreview.TryLevel(boxThings, DragBoxPreview.IsPawn, sel, requireNew, out level))
			{
				return level;
			}
			if (!DragBoxPreview.TryLevel(boxThings, DragBoxPreview.IsSelectable, sel, requireNew, out level))
			{
				return null;
			}
			return level;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0001115C File Offset: 0x0000F35C
		private static bool TryLevel(List<Thing> boxThings, Predicate<Thing> predicate, [Nullable(2)] Selector sel, bool requireNew, [Nullable(new byte[]
		{
			2,
			1
		})] out List<Thing> matches)
		{
			matches = DragBoxPreview.Matches(boxThings, predicate);
			if (matches.Count == 0)
			{
				matches = null;
				return false;
			}
			if (!requireNew)
			{
				return true;
			}
			for (int i = 0; i < matches.Count; i++)
			{
				if (sel != null && !sel.IsSelected(matches[i]))
				{
					return true;
				}
			}
			matches = null;
			return false;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000111B8 File Offset: 0x0000F3B8
		private static List<Thing> Matches(List<Thing> source, Predicate<Thing> predicate)
		{
			List<Thing> result = new List<Thing>();
			for (int i = 0; i < source.Count; i++)
			{
				if (predicate(source[i]))
				{
					result.Add(source[i]);
				}
			}
			return result;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000111FC File Offset: 0x0000F3FC
		private static bool IsSimilarThing(Thing t, Thing baseInner)
		{
			Thing inner = t.GetInnerIfMinified();
			if (inner.Faction != baseInner.Faction)
			{
				return false;
			}
			Pawn pawn = baseInner as Pawn;
			if (pawn != null)
			{
				Pawn pawn2 = inner as Pawn;
				if (pawn2 != null)
				{
					if (pawn2.HostFaction != pawn.HostFaction)
					{
						return false;
					}
					Pawn_MutantTracker mutant = pawn2.mutant;
					MutantDef mutantDef = (mutant != null) ? mutant.Def : null;
					Pawn_MutantTracker mutant2 = pawn.mutant;
					return mutantDef == ((mutant2 != null) ? mutant2.Def : null) && SelectorUtility.IsEquivalentRace(pawn2, pawn);
				}
			}
			return inner.def == baseInner.def;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00011284 File Offset: 0x0000F484
		private static void PredictWorld(WorldSelector sel, Rect rect, List<WorldObject> outList)
		{
			if (Current.ProgramState == ProgramState.Playing)
			{
				List<Caravan> caravans = Find.ColonistBar.CaravanMembersCaravansInScreenRect(rect);
				if (caravans.Count > 0)
				{
					outList.AddRange(caravans);
					return;
				}
				if (Find.ColonistBar.MapColonistsOrCorpsesInScreenRect(rect).Count > 0)
				{
					return;
				}
			}
			List<WorldObject> objects = WorldObjectSelectionUtility.MultiSelectableWorldObjectsInScreenRectDistinct(rect).ToList<WorldObject>();
			if (objects.Any((WorldObject o) => o is Caravan))
			{
				objects.RemoveAll((WorldObject o) => !(o is Caravan));
				if (objects.Any((WorldObject o) => o.Faction == Faction.OfPlayer))
				{
					objects.RemoveAll((WorldObject o) => o.Faction != Faction.OfPlayer);
				}
			}
			outList.AddRange(objects);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00011378 File Offset: 0x0000F578
		private static void DrawMapPreview()
		{
			if (!DragBoxPreview.Active || Find.ScreenshotModeHandler.Active)
			{
				return;
			}
			Selector sel = Find.Selector;
			if (sel == null || !sel.dragBox.IsValidAndActive)
			{
				return;
			}
			DragBoxPreview.EnsureMapPrediction(sel);
			Map map = Find.CurrentMap;
			for (int i = 0; i < DragBoxPreview.mapPredicted.Count; i++)
			{
				object obj = DragBoxPreview.mapPredicted[i];
				if (!sel.IsSelected(obj))
				{
					DragBoxPreview.DrawMapObjectHighlight(obj, map, DragBoxPreview.AddColor, DragBoxPreview.AddBracketMat);
				}
			}
			for (int j = 0; j < DragBoxPreview.mapExcluded.Count; j++)
			{
				DragBoxPreview.DrawMapObjectHighlight(DragBoxPreview.mapExcluded[j], map, DragBoxPreview.ExcludeColor, DragBoxPreview.ExcludeBracketMat);
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0001142C File Offset: 0x0000F62C
		private static void DrawMapObjectHighlight(object obj, [Nullable(2)] Map map, Color color, Material bracketMat)
		{
			Thing t = obj as Thing;
			if (t == null)
			{
				Zone z = obj as Zone;
				if (z == null)
				{
					Plan p = obj as Plan;
					if (p == null)
					{
						return;
					}
					if (p.Map == map)
					{
						GenDraw.DrawFieldEdges(p.Cells, color, null, null, 2930);
					}
				}
				else if (z.Map == map)
				{
					GenDraw.DrawFieldEdges(z.Cells, color, null, null, 2930);
					return;
				}
			}
			else if (t.Spawned && t.MapHeld == map)
			{
				SelectionDrawer.DrawSelectionBracketFor(t, bracketMat);
				return;
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000114C0 File Offset: 0x0000F6C0
		private static void DrawWorldPreview()
		{
			if (!DragBoxPreview.Active || Find.ScreenshotModeHandler.Active)
			{
				return;
			}
			WorldSelector sel = Find.WorldSelector;
			if (sel == null || !sel.dragBox.IsValidAndActive)
			{
				return;
			}
			DragBoxPreview.EnsureWorldPrediction(sel);
			for (int i = 0; i < DragBoxPreview.worldPredicted.Count; i++)
			{
				WorldObject obj = DragBoxPreview.worldPredicted[i];
				if (!sel.IsSelected(obj))
				{
					DragBoxPreview.DrawWorldBracket(obj, DragBoxPreview.AddColor);
				}
			}
			for (int j = 0; j < DragBoxPreview.worldExcluded.Count; j++)
			{
				DragBoxPreview.DrawWorldBracket(DragBoxPreview.worldExcluded[j], DragBoxPreview.ExcludeColor);
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00011560 File Offset: 0x0000F760
		private static void DrawWorldBracket(WorldObject obj, Color color)
		{
			Vector2 screenPos = obj.ScreenPos();
			Vector2 texSize = new Vector2((float)SelectionDrawerUtility.SelectedTexGUI.width, (float)SelectionDrawerUtility.SelectedTexGUI.height) * 0.4f;
			SelectionDrawerUtility.CalculateSelectionBracketPositionsUI<WorldObject>(DragBoxPreview.worldBracketLocs, obj, new Rect(screenPos.x - 17.5f, screenPos.y - 17.5f, 35f, 35f), WorldSelectionDrawer.SelectTimes, texSize, 25f);
			Color oldColor = GUI.color;
			GUI.color = color;
			int angle = 90;
			for (int i = 0; i < 4; i++)
			{
				Widgets.DrawTextureRotated(DragBoxPreview.worldBracketLocs[i], SelectionDrawerUtility.SelectedTexGUI, (float)angle, 0.4f, null);
				angle += 90;
			}
			GUI.color = oldColor;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00011620 File Offset: 0x0000F820
		private static void DrawCountLabel(Rect boxRect, int total, int newCount)
		{
			if (!MyModTemplateSettings.dragBoxPreviewShowCount || total <= 0 || Find.ScreenshotModeHandler.Active)
			{
				return;
			}
			string text = (newCount >= total) ? "BetterInspectPane.DragBoxPreviewCount".Translate(total) : "BetterInspectPane.DragBoxPreviewCountNew".Translate(total, newCount);
			GameFont oldFont = Text.Font;
			TextAnchor oldAnchor = Text.Anchor;
			Color oldColor = GUI.color;
			try
			{
				Text.Font = GameFont.Small;
				Text.Anchor = TextAnchor.MiddleCenter;
				Vector2 vector = Text.CalcSize(text);
				float w = vector.x + 10f;
				float h = vector.y + 4f;
				Vector2 mousePositionOnUIInverted = UI.MousePositionOnUIInverted;
				float x = (mousePositionOnUIInverted.x < boxRect.center.x) ? (boxRect.xMax - w - 2f) : (boxRect.xMin + 2f);
				float y = (mousePositionOnUIInverted.y < boxRect.center.y) ? (boxRect.yMax - h - 2f) : (boxRect.yMin + 2f);
				x = Mathf.Clamp(x, 2f, (float)UI.screenWidth - w - 2f);
				y = Mathf.Clamp(y, 2f, (float)UI.screenHeight - h - 2f);
				Rect rect = new Rect(x, y, w, h);
				Widgets.DrawBoxSolid(rect, new Color(0f, 0f, 0f, 0.55f));
				GUI.color = DragBoxPreview.AddColor;
				Widgets.Label(rect, text);
			}
			finally
			{
				GUI.color = oldColor;
				Text.Font = oldFont;
				Text.Anchor = oldAnchor;
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000117CC File Offset: 0x0000F9CC
		private static void EnsureColonistBarState()
		{
			int frame = Time.frameCount;
			if (DragBoxPreview.barFrame == frame)
			{
				return;
			}
			DragBoxPreview.barFrame = frame;
			DragBoxPreview.barDragging = false;
			DragBoxPreview.barPredictedSet.Clear();
			DragBoxPreview.barExcludedSet.Clear();
			if (!DragBoxPreview.Active || Find.CurrentMap == null || !WorldRendererUtility.DrawingMap)
			{
				return;
			}
			Selector sel = Find.Selector;
			if (sel == null || !sel.dragBox.IsValidAndActive)
			{
				return;
			}
			DragBoxPreview.EnsureMapPrediction(sel);
			DragBoxPreview.barDragging = true;
			for (int i = 0; i < DragBoxPreview.mapPredicted.Count; i++)
			{
				DragBoxPreview.barPredictedSet.Add(DragBoxPreview.mapPredicted[i]);
			}
			for (int j = 0; j < DragBoxPreview.mapExcluded.Count; j++)
			{
				DragBoxPreview.barExcludedSet.Add(DragBoxPreview.mapExcluded[j]);
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00011898 File Offset: 0x0000FA98
		private static void DrawColonistBarEntryPreview(Rect entryRect, Pawn colonist)
		{
			if (!DragBoxPreview.Active || Find.ScreenshotModeHandler.Active)
			{
				return;
			}
			DragBoxPreview.EnsureColonistBarState();
			if (!DragBoxPreview.barDragging)
			{
				return;
			}
			Thing target = colonist.Dead ? colonist.Corpse : colonist;
			if (target == null)
			{
				return;
			}
			bool willSelect = DragBoxPreview.barPredictedSet.Contains(target);
			bool willExclude = DragBoxPreview.barExcludedSet.Contains(target);
			if (!willSelect && !willExclude)
			{
				return;
			}
			if (willSelect && Find.Selector.IsSelected(target))
			{
				return;
			}
			Color color = willSelect ? DragBoxPreview.AddColor : DragBoxPreview.ExcludeColor;
			color.a *= Find.ColonistBar.GetEntryRectAlpha(entryRect);
			Color color2 = GUI.color;
			GUI.color = color;
			SelectionDrawerUtility.DrawSelectionOverlayOnGUI(target, entryRect.ContractedBy(-2f * Find.ColonistBar.Scale), 0.4f * Find.ColonistBar.Scale, 20f * Find.ColonistBar.Scale);
			GUI.color = color2;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0001197E File Offset: 0x0000FB7E
		private static bool CtrlIsHeld
		{
			get
			{
				return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
			}
		}

		// Token: 0x04000150 RID: 336
		public static readonly Color AddColor = new Color(0.35f, 0.92f, 1f);

		// Token: 0x04000151 RID: 337
		public static readonly Color ExcludeColor = new Color(1f, 0.64f, 0.2f);

		// Token: 0x04000152 RID: 338
		private const float WorldBracketHalfSize = 17.5f;

		// Token: 0x04000153 RID: 339
		private const float WorldBracketTexScale = 0.4f;

		// Token: 0x04000154 RID: 340
		private const int PreviewFieldEdgeRenderQueue = 2930;

		// Token: 0x04000155 RID: 341
		private const string BracketTexPath = "UI/Overlays/SelectionBracket";

		// Token: 0x04000156 RID: 342
		private static readonly Vector2[] worldBracketLocs = new Vector2[4];

		// Token: 0x04000157 RID: 343
		[Nullable(2)]
		private static Material addBracketMat;

		// Token: 0x04000158 RID: 344
		[Nullable(2)]
		private static Material excludeBracketMat;

		// Token: 0x04000159 RID: 345
		private static int mapFrame = -1;

		// Token: 0x0400015A RID: 346
		private static int worldFrame = -1;

		// Token: 0x0400015B RID: 347
		private static readonly List<object> mapPredicted = new List<object>();

		// Token: 0x0400015C RID: 348
		private static readonly List<WorldObject> worldPredicted = new List<WorldObject>();

		// Token: 0x0400015D RID: 349
		private static readonly List<object> mapExcluded = new List<object>();

		// Token: 0x0400015E RID: 350
		private static readonly List<WorldObject> worldExcluded = new List<WorldObject>();

		// Token: 0x0400015F RID: 351
		private static readonly HashSet<object> tmpPredictedSet = new HashSet<object>();

		// Token: 0x04000160 RID: 352
		private static readonly HashSet<WorldObject> tmpWorldPredictedSet = new HashSet<WorldObject>();

		// Token: 0x04000161 RID: 353
		private static int mapTotalCount;

		// Token: 0x04000162 RID: 354
		private static int mapNewCount;

		// Token: 0x04000163 RID: 355
		private static int worldTotalCount;

		// Token: 0x04000164 RID: 356
		private static int worldNewCount;

		// Token: 0x04000165 RID: 357
		private static readonly List<Thing> tmpBoxThings = new List<Thing>();

		// Token: 0x04000166 RID: 358
		private static readonly Predicate<Thing> IsColonist = (Thing t) => t.def.category == ThingCategory.Pawn && (((Pawn)t).RaceProps.Humanlike || (ModsConfig.BiotechActive && ((Pawn)t).RaceProps.IsMechanoid)) && t.Faction == Faction.OfPlayer;

		// Token: 0x04000167 RID: 359
		private static readonly Predicate<Thing> IsHumanlike = (Thing t) => t.def.category == ThingCategory.Pawn && ((Pawn)t).RaceProps.Humanlike;

		// Token: 0x04000168 RID: 360
		private static readonly Predicate<Thing> IsResource = (Thing t) => t.def.CountAsResource;

		// Token: 0x04000169 RID: 361
		private static readonly Predicate<Thing> IsPawn = (Thing t) => t.def.category == ThingCategory.Pawn;

		// Token: 0x0400016A RID: 362
		private static readonly Predicate<Thing> IsSelectable = (Thing t) => t.def.selectable;

		// Token: 0x0400016B RID: 363
		private static int barFrame = -1;

		// Token: 0x0400016C RID: 364
		private static bool barDragging;

		// Token: 0x0400016D RID: 365
		private static readonly HashSet<object> barPredictedSet = new HashSet<object>();

		// Token: 0x0400016E RID: 366
		private static readonly HashSet<object> barExcludedSet = new HashSet<object>();

		// Token: 0x0200004D RID: 77
		[NullableContext(0)]
		[HarmonyPatch(typeof(SelectionDrawer), "DrawSelectionOverlays")]
		public static class MapPreviewDrawPatch
		{
			// Token: 0x0600022A RID: 554 RVA: 0x0001C123 File Offset: 0x0001A323
			private static void Postfix()
			{
				DragBoxPreview.DrawMapPreview();
			}
		}

		// Token: 0x0200004E RID: 78
		[NullableContext(0)]
		[HarmonyPatch(typeof(DragBox), "DragBoxOnGUI")]
		public static class MapPreviewCountPatch
		{
			// Token: 0x0600022B RID: 555 RVA: 0x0001C12A File Offset: 0x0001A32A
			[NullableContext(1)]
			private static void Postfix(DragBox __instance)
			{
				if (!DragBoxPreview.Active || !__instance.IsValidAndActive)
				{
					return;
				}
				DragBoxPreview.EnsureMapPrediction(Find.Selector);
				DragBoxPreview.DrawCountLabel(__instance.ScreenRect, DragBoxPreview.mapTotalCount, DragBoxPreview.mapNewCount);
			}
		}

		// Token: 0x0200004F RID: 79
		[NullableContext(0)]
		[HarmonyPatch(typeof(WorldSelectionDrawer), "SelectionOverlaysOnGUI")]
		public static class WorldPreviewDrawPatch
		{
			// Token: 0x0600022C RID: 556 RVA: 0x0001C15B File Offset: 0x0001A35B
			private static void Postfix()
			{
				DragBoxPreview.DrawWorldPreview();
			}
		}

		// Token: 0x02000050 RID: 80
		[NullableContext(0)]
		[HarmonyPatch(typeof(WorldDragBox), "DragBoxOnGUI")]
		public static class WorldPreviewCountPatch
		{
			// Token: 0x0600022D RID: 557 RVA: 0x0001C162 File Offset: 0x0001A362
			[NullableContext(1)]
			private static void Postfix(WorldDragBox __instance)
			{
				if (!DragBoxPreview.Active || !__instance.IsValidAndActive)
				{
					return;
				}
				DragBoxPreview.EnsureWorldPrediction(Find.WorldSelector);
				DragBoxPreview.DrawCountLabel(__instance.ScreenRect, DragBoxPreview.worldTotalCount, DragBoxPreview.worldNewCount);
			}
		}

		// Token: 0x02000051 RID: 81
		[NullableContext(0)]
		[HarmonyPatch(typeof(ColonistBarColonistDrawer), "DrawColonist")]
		public static class ColonistBarPreviewPatch
		{
			// Token: 0x0600022E RID: 558 RVA: 0x0001C193 File Offset: 0x0001A393
			[NullableContext(1)]
			private static void Postfix(Rect rect, Pawn colonist)
			{
				DragBoxPreview.DrawColonistBarEntryPreview(rect, colonist);
			}
		}
	}
}
