using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000014 RID: 20
	public static class PaneLayoutPatch
	{
		// Token: 0x02000049 RID: 73
		[HarmonyPatch(typeof(InspectPaneUtility), "PaneWidthFor")]
		public static class PaneWidthForPatch
		{
			// Token: 0x06000226 RID: 550 RVA: 0x0001BFE4 File Offset: 0x0001A1E4
			[NullableContext(1)]
			private static void Postfix(ref float __result, IInspectPane pane)
			{
				if (pane is MainTabWindow_Inspect && InspectPanePatch.IsMultiSelectGridActive())
				{
					if (__result < MyModTemplateSettings.MultiSelectEffectiveMinWidth)
					{
						__result = MyModTemplateSettings.MultiSelectEffectiveMinWidth;
					}
					return;
				}
				if (__result < MyModTemplateSettings.EffectivePaneWidth)
				{
					__result = MyModTemplateSettings.EffectivePaneWidth;
				}
			}
		}

		// Token: 0x0200004A RID: 74
		[HarmonyPatch(typeof(MainTabWindow_Inspect), "PaneTopY", 1)]
		public static class PaneTopYPatch
		{
			// Token: 0x06000227 RID: 551 RVA: 0x0001C018 File Offset: 0x0001A218
			private static bool Prefix(ref float __result)
			{
				float height = Mathf.Max(165f, MyModTemplateSettings.CurrentEffectivePaneHeight);
				__result = (float)UI.screenHeight - height - 35f;
				return false;
			}
		}

		// Token: 0x0200004B RID: 75
		[HarmonyPatch(typeof(WorldInspectPane), "PaneTopY", 1)]
		public static class WorldPaneTopYPatch
		{
			// Token: 0x06000228 RID: 552 RVA: 0x0001C048 File Offset: 0x0001A248
			private static bool Prefix(ref float __result)
			{
				float effectiveHeight = InspectPanePatch.IsWorldMultiSelectGridActive() ? MyModTemplateSettings.MultiSelectEffectiveMinHeight : MyModTemplateSettings.EffectivePaneHeight;
				float height = Mathf.Max(165f, effectiveHeight);
				float num = (float)UI.screenHeight - height;
				if (Current.ProgramState == ProgramState.Playing)
				{
					num -= 35f;
				}
				__result = num;
				return false;
			}
		}

		// Token: 0x0200004C RID: 76
		[HarmonyPatch(typeof(WorldInspectPane), "DoWindowContents")]
		public static class WorldPaneResizePatch
		{
			// Token: 0x06000229 RID: 553 RVA: 0x0001C094 File Offset: 0x0001A294
			[NullableContext(1)]
			private static void Postfix(WorldInspectPane __instance)
			{
				Vector2 size = InspectPaneUtility.PaneSizeFor(__instance);
				Rect rect = __instance.windowRect;
				if (Mathf.Abs(rect.width - size.x) < 0.5f && Mathf.Abs(rect.height - size.y) < 0.5f)
				{
					return;
				}
				rect.width = size.x;
				rect.height = size.y;
				rect.x = 0f;
				rect.y = __instance.PaneTopY;
				__instance.windowRect = rect.Rounded();
			}
		}
	}
}
