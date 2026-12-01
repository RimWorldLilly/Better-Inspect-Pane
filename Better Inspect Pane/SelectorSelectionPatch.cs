using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000017 RID: 23
	public static class SelectorSelectionPatch
	{
		// Token: 0x02000054 RID: 84
		[HarmonyPatch(typeof(Selector), "SelectInternal")]
		public static class SelectionLimitPatch
		{
			// Token: 0x06000244 RID: 580 RVA: 0x0001C374 File Offset: 0x0001A574
			[NullableContext(1)]
			private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase __originalMethod)
			{
				MethodInfo limitGetter = AccessTools.PropertyGetter(typeof(MyModTemplateSettings), "CurrentSelectionLimit");
				List<CodeInstruction> codes = new List<CodeInstruction>(instructions);
				bool replaced = false;
				for (int i = 0; i < codes.Count; i++)
				{
					if (!replaced && codes[i].opcode == OpCodes.Ldc_I4)
					{
						object operand = codes[i].operand;
						if (operand is int)
						{
							int j = (int)operand;
							if (j == 200)
							{
								codes[i] = new CodeInstruction(OpCodes.Call, limitGetter);
								replaced = true;
							}
						}
					}
				}
				if (!replaced)
				{
					string msg = "ASQBetterInspectPane: 未在 " + GeneralExtensions.FullDescription(__originalMethod) + " 中找到常量 200，选择数量上限修改未生效。";
					if (MyModTemplateSettings.enableSelectionLimitModify)
					{
						Log.Error(msg);
					}
					else
					{
						Log.Message(msg);
					}
				}
				return codes;
			}
		}

		// Token: 0x02000055 RID: 85
		[NullableContext(1)]
		[Nullable(0)]
		[HarmonyPatch(typeof(Selector), "SelectInternal")]
		public static class ImprovedShiftTypeGuardPatch
		{
			// Token: 0x06000245 RID: 581 RVA: 0x0001C43C File Offset: 0x0001A63C
			private static bool Prefix(Selector __instance, object obj)
			{
				if (!MyModTemplateSettings.enabled || !MyModTemplateSettings.enableImprovedShiftSelection)
				{
					return true;
				}
				if (!Selector.ShiftIsHeld || obj == null)
				{
					return true;
				}
				if (__instance.NumSelected == 0 || __instance.IsSelected(obj))
				{
					return true;
				}
				int cat = SelectorSelectionPatch.ImprovedShiftTypeGuardPatch.SelectCategory(obj);
				using (List<object>.Enumerator enumerator = __instance.SelectedObjects.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (SelectorSelectionPatch.ImprovedShiftTypeGuardPatch.SelectCategory(enumerator.Current) == cat)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06000246 RID: 582 RVA: 0x0001C4CC File Offset: 0x0001A6CC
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
		}

		// Token: 0x02000056 RID: 86
		[HarmonyPatch(typeof(Selector), "SelectInsideDragBox")]
		public static class ImprovedShiftDragBoxPatch
		{
			// Token: 0x06000247 RID: 583 RVA: 0x0001C4E4 File Offset: 0x0001A6E4
			[NullableContext(1)]
			private static bool Prefix(Selector __instance)
			{
				SelectorSelectionPatch.ImprovedShiftDragBoxPatch.<>c__DisplayClass1_0 CS$<>8__locals1;
				CS$<>8__locals1.__instance = __instance;
				if (!MyModTemplateSettings.enabled || !MyModTemplateSettings.enableImprovedShiftSelection)
				{
					return true;
				}
				if (!Selector.ShiftIsHeld)
				{
					return true;
				}
				CS$<>8__locals1.selectedSomething = false;
				foreach (Thing t2 in Find.ColonistBar.MapColonistsOrCorpsesInScreenRect(CS$<>8__locals1.__instance.dragBox.ScreenRect))
				{
					CS$<>8__locals1.selectedSomething = true;
					CS$<>8__locals1.__instance.Select(t2, true, true);
				}
				if (CS$<>8__locals1.selectedSomething)
				{
					return false;
				}
				foreach (Caravan c in Find.ColonistBar.CaravanMembersCaravansInScreenRect(CS$<>8__locals1.__instance.dragBox.ScreenRect))
				{
					if (!CS$<>8__locals1.selectedSomething)
					{
						CameraJumper.TryJumpAndSelect(c, CameraJumper.MovementMode.Pan);
						CS$<>8__locals1.selectedSomething = true;
					}
					else
					{
						Find.WorldSelector.Select(c, true);
					}
				}
				if (CS$<>8__locals1.selectedSomething)
				{
					return false;
				}
				CS$<>8__locals1.boxThings = ThingSelectionUtility.MultiSelectableThingsInScreenRectDistinct(CS$<>8__locals1.__instance.dragBox.ScreenRect).ToList<Thing>();
				Predicate<Thing> predicate = new Predicate<Thing>(SelectorSelectionPatch.ImprovedShiftDragBoxPatch.<Prefix>g__IsColonist|1_1);
				Action<List<Thing>> postProcessor;
				if ((postProcessor = SelectorSelectionPatch.ImprovedShiftDragBoxPatch.<>O.<0>__SortInColonistBarOrder) == null)
				{
					postProcessor = (SelectorSelectionPatch.ImprovedShiftDragBoxPatch.<>O.<0>__SortInColonistBarOrder = new Action<List<Thing>>(SelectorUtility.SortInColonistBarOrder));
				}
				if (!SelectorSelectionPatch.ImprovedShiftDragBoxPatch.<Prefix>g__SelectWhere|1_5(predicate, postProcessor, ref CS$<>8__locals1) && !SelectorSelectionPatch.ImprovedShiftDragBoxPatch.<Prefix>g__SelectWhere|1_5(new Predicate<Thing>(SelectorSelectionPatch.ImprovedShiftDragBoxPatch.<Prefix>g__IsHumanlike|1_2), null, ref CS$<>8__locals1) && !SelectorSelectionPatch.ImprovedShiftDragBoxPatch.<Prefix>g__SelectWhere|1_5(new Predicate<Thing>(SelectorSelectionPatch.ImprovedShiftDragBoxPatch.<Prefix>g__IsResource|1_4), null, ref CS$<>8__locals1) && !SelectorSelectionPatch.ImprovedShiftDragBoxPatch.<Prefix>g__SelectWhere|1_5(new Predicate<Thing>(SelectorSelectionPatch.ImprovedShiftDragBoxPatch.<Prefix>g__IsPawn|1_3), null, ref CS$<>8__locals1))
				{
					if (!SelectorSelectionPatch.ImprovedShiftDragBoxPatch.<Prefix>g__SelectWhere|1_5((Thing t) => t.def.selectable, null, ref CS$<>8__locals1))
					{
						foreach (Zone z in ThingSelectionUtility.MultiSelectableZonesInScreenRectDistinct(CS$<>8__locals1.__instance.dragBox.ScreenRect, null).ToList<Zone>())
						{
							CS$<>8__locals1.selectedSomething = true;
							CS$<>8__locals1.__instance.Select(z, true, true);
						}
						foreach (Plan p in ThingSelectionUtility.MultiSelectablePlansInScreenRectDistinct(CS$<>8__locals1.__instance.dragBox.ScreenRect, null).ToList<Plan>())
						{
							CS$<>8__locals1.selectedSomething = true;
							CS$<>8__locals1.__instance.Select(p, true, true);
						}
						if (!CS$<>8__locals1.selectedSomething)
						{
							MethodInfo selectUnderMouseMethod = SelectorSelectionPatch.ImprovedShiftDragBoxPatch.SelectUnderMouseMethod;
							if (selectUnderMouseMethod != null)
							{
								selectUnderMouseMethod.Invoke(CS$<>8__locals1.__instance, null);
							}
						}
						return false;
					}
				}
				return false;
			}

			// Token: 0x06000249 RID: 585 RVA: 0x0001C7E4 File Offset: 0x0001A9E4
			[NullableContext(1)]
			[CompilerGenerated]
			internal static bool <Prefix>g__IsColonist|1_1(Thing t)
			{
				return t.def.category == ThingCategory.Pawn && (((Pawn)t).RaceProps.Humanlike || (ModsConfig.BiotechActive && ((Pawn)t).RaceProps.IsMechanoid)) && t.Faction == Faction.OfPlayer;
			}

			// Token: 0x0600024A RID: 586 RVA: 0x0001C839 File Offset: 0x0001AA39
			[NullableContext(1)]
			[CompilerGenerated]
			internal static bool <Prefix>g__IsHumanlike|1_2(Thing t)
			{
				return t.def.category == ThingCategory.Pawn && ((Pawn)t).RaceProps.Humanlike;
			}

			// Token: 0x0600024B RID: 587 RVA: 0x0001C85B File Offset: 0x0001AA5B
			[NullableContext(1)]
			[CompilerGenerated]
			internal static bool <Prefix>g__IsPawn|1_3(Thing t)
			{
				return t.def.category == ThingCategory.Pawn;
			}

			// Token: 0x0600024C RID: 588 RVA: 0x0001C86B File Offset: 0x0001AA6B
			[NullableContext(1)]
			[CompilerGenerated]
			internal static bool <Prefix>g__IsResource|1_4(Thing t)
			{
				return t.def.CountAsResource;
			}

			// Token: 0x0600024D RID: 589 RVA: 0x0001C878 File Offset: 0x0001AA78
			[NullableContext(1)]
			[CompilerGenerated]
			internal static bool <Prefix>g__SelectWhere|1_5(Predicate<Thing> predicate, [Nullable(new byte[]
			{
				2,
				1,
				1
			})] Action<List<Thing>> postProcessor, ref SelectorSelectionPatch.ImprovedShiftDragBoxPatch.<>c__DisplayClass1_0 A_2)
			{
				List<Thing> matches = (from t in A_2.boxThings
				where predicate(t)
				select t).ToList<Thing>();
				if (matches.Count == 0)
				{
					return false;
				}
				A_2.selectedSomething = true;
				if (postProcessor != null)
				{
					postProcessor(matches);
				}
				bool addedNew = false;
				foreach (Thing t2 in matches)
				{
					if (!A_2.__instance.IsSelected(t2))
					{
						addedNew = true;
					}
					A_2.__instance.Select(t2, true, true);
				}
				return addedNew;
			}

			// Token: 0x040003D0 RID: 976
			[Nullable(2)]
			private static readonly MethodInfo SelectUnderMouseMethod = typeof(Selector).GetMethod("SelectUnderMouse", BindingFlags.Instance | BindingFlags.NonPublic);

			// Token: 0x0200006D RID: 109
			[CompilerGenerated]
			private static class <>O
			{
				// Token: 0x04000503 RID: 1283
				[Nullable(new byte[]
				{
					0,
					1,
					1
				})]
				public static Action<List<Thing>> <0>__SortInColonistBarOrder;
			}
		}

		// Token: 0x02000057 RID: 87
		[NullableContext(1)]
		[Nullable(0)]
		[HarmonyPatch(typeof(Selector), "SelectInsideDragBox")]
		public static class CtrlSelectionDragBoxPatch
		{
			// Token: 0x17000029 RID: 41
			// (get) Token: 0x0600024E RID: 590 RVA: 0x0001C928 File Offset: 0x0001AB28
			private static bool CtrlIsHeld
			{
				get
				{
					return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
				}
			}

			// Token: 0x0600024F RID: 591 RVA: 0x0001C944 File Offset: 0x0001AB44
			private static bool Prefix(Selector __instance)
			{
				if (!MyModTemplateSettings.enabled || !MyModTemplateSettings.enableCtrlSelection)
				{
					return true;
				}
				if (!SelectorSelectionPatch.CtrlSelectionDragBoxPatch.CtrlIsHeld || Selector.ShiftIsHeld)
				{
					return true;
				}
				List<Thing> boxThings = ThingSelectionUtility.MultiSelectableThingsInScreenRectDistinct(__instance.dragBox.ScreenRect).ToList<Thing>();
				if (__instance.NumSelected == 0)
				{
					return SelectorSelectionPatch.CtrlSelectionDragBoxPatch.SelectNothingSelected(__instance, boxThings);
				}
				return SelectorSelectionPatch.CtrlSelectionDragBoxPatch.SelectWithBase(__instance, __instance.SelectedObjects[0], boxThings);
			}

			// Token: 0x06000250 RID: 592 RVA: 0x0001C9AC File Offset: 0x0001ABAC
			private static bool SelectNothingSelected(Selector __instance, List<Thing> boxThings)
			{
				List<Thing> playerPawns = boxThings.Where(delegate(Thing t)
				{
					Pawn p = t as Pawn;
					return p != null && p.Faction == Faction.OfPlayer;
				}).ToList<Thing>();
				if (playerPawns.Count > 0)
				{
					foreach (Thing t4 in playerPawns)
					{
						__instance.Select(t4, true, true);
					}
					return false;
				}
				List<Thing> playerTurrets = (from t in boxThings
				where t is Building_Turret && t.Faction == Faction.OfPlayer
				select t).ToList<Thing>();
				if (playerTurrets.Count > 0)
				{
					foreach (Thing t2 in playerTurrets)
					{
						__instance.Select(t2, true, true);
					}
					return false;
				}
				List<Thing> buildings = (from t in boxThings
				where t.def.category == ThingCategory.Building
				select t).ToList<Thing>();
				if (buildings.Count > 0)
				{
					foreach (Thing t3 in buildings)
					{
						__instance.Select(t3, true, true);
					}
					return false;
				}
				return true;
			}

			// Token: 0x06000251 RID: 593 RVA: 0x0001CB24 File Offset: 0x0001AD24
			private static bool SelectWithBase(Selector __instance, object baseObj, List<Thing> boxThings)
			{
				if (SelectorSelectionPatch.CtrlSelectionDragBoxPatch.TrySelectSimilar(__instance, baseObj, boxThings))
				{
					return false;
				}
				SelectorSelectionPatch.CtrlSelectionDragBoxPatch.TrySelectByType(__instance, baseObj, boxThings);
				return false;
			}

			// Token: 0x06000252 RID: 594 RVA: 0x0001CB3C File Offset: 0x0001AD3C
			private static bool TrySelectSimilar(Selector __instance, object baseObj, List<Thing> boxThings)
			{
				bool anyNew = false;
				Thing baseThing = baseObj as Thing;
				if (baseThing != null)
				{
					Thing baseInner = baseThing.GetInnerIfMinified();
					foreach (Thing t in boxThings)
					{
						if (SelectorSelectionPatch.CtrlSelectionDragBoxPatch.IsSimilarThing(t, baseInner))
						{
							if (!__instance.IsSelected(t))
							{
								anyNew = true;
							}
							__instance.Select(t, true, true);
						}
					}
					return anyNew;
				}
				Zone baseZone = baseObj as Zone;
				if (baseZone != null)
				{
					foreach (Zone z in ThingSelectionUtility.MultiSelectableZonesInScreenRectDistinct(__instance.dragBox.ScreenRect, null).ToList<Zone>())
					{
						if (z.GetType() == baseZone.GetType())
						{
							if (!__instance.IsSelected(z))
							{
								anyNew = true;
							}
							__instance.Select(z, true, true);
						}
					}
					return anyNew;
				}
				Plan basePlan = baseObj as Plan;
				if (basePlan != null)
				{
					foreach (Plan p in ThingSelectionUtility.MultiSelectablePlansInScreenRectDistinct(__instance.dragBox.ScreenRect, null).ToList<Plan>())
					{
						if (p.Color == basePlan.Color)
						{
							if (!__instance.IsSelected(p))
							{
								anyNew = true;
							}
							__instance.Select(p, true, true);
						}
					}
					return anyNew;
				}
				return anyNew;
			}

			// Token: 0x06000253 RID: 595 RVA: 0x0001CCC0 File Offset: 0x0001AEC0
			private static bool TrySelectByType(Selector __instance, object baseObj, List<Thing> boxThings)
			{
				bool anyNew = false;
				if (baseObj is Zone)
				{
					foreach (Zone z in ThingSelectionUtility.MultiSelectableZonesInScreenRectDistinct(__instance.dragBox.ScreenRect, null).ToList<Zone>())
					{
						if (!__instance.IsSelected(z))
						{
							anyNew = true;
						}
						__instance.Select(z, true, true);
					}
					return anyNew;
				}
				Pawn basePawn = baseObj as Pawn;
				if (basePawn != null)
				{
					foreach (Thing t in boxThings)
					{
						if (t.def.category == ThingCategory.Pawn && t.Faction == basePawn.Faction)
						{
							if (!__instance.IsSelected(t))
							{
								anyNew = true;
							}
							__instance.Select(t, true, true);
						}
					}
					return anyNew;
				}
				Thing baseBuilding = baseObj as Thing;
				if (baseBuilding != null && baseBuilding.def.category == ThingCategory.Building)
				{
					foreach (Thing t2 in boxThings)
					{
						if (t2.def.category == ThingCategory.Building && t2.Faction == baseBuilding.Faction)
						{
							if (!__instance.IsSelected(t2))
							{
								anyNew = true;
							}
							__instance.Select(t2, true, true);
						}
					}
					return anyNew;
				}
				Thing baseThing = baseObj as Thing;
				if (baseThing != null && baseThing.def.CountAsResource)
				{
					foreach (Thing t3 in boxThings)
					{
						if (t3.def.CountAsResource)
						{
							if (!__instance.IsSelected(t3))
							{
								anyNew = true;
							}
							__instance.Select(t3, true, true);
						}
					}
					return anyNew;
				}
				if (baseObj is Thing)
				{
					foreach (Thing t4 in boxThings)
					{
						if (t4.def.category != ThingCategory.Pawn && !t4.def.CountAsResource && t4.def.category != ThingCategory.Building)
						{
							if (!__instance.IsSelected(t4))
							{
								anyNew = true;
							}
							__instance.Select(t4, true, true);
						}
					}
					return anyNew;
				}
				return anyNew;
			}

			// Token: 0x06000254 RID: 596 RVA: 0x0001CF38 File Offset: 0x0001B138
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
		}
	}
}
