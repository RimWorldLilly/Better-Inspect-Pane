using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;

namespace ASQBetterInspectPane
{
	// Token: 0x02000015 RID: 21
	[HarmonyPatch(typeof(InspectPaneUtility), "PaneSizeFor")]
	public static class PaneSizeForPatch
	{
		// Token: 0x0600018D RID: 397 RVA: 0x00010664 File Offset: 0x0000E864
		[NullableContext(1)]
		private static void Postfix(ref Vector2 __result, IInspectPane pane)
		{
			bool flag = pane is MainTabWindow_Inspect && InspectPanePatch.IsMultiSelectGridActive();
			bool worldGrid = pane is WorldInspectPane && InspectPanePatch.IsWorldMultiSelectGridActive();
			if (flag || worldGrid)
			{
				if (__result.x < MyModTemplateSettings.MultiSelectEffectiveMinWidth)
				{
					__result.x = MyModTemplateSettings.MultiSelectEffectiveMinWidth;
				}
				if (__result.y < MyModTemplateSettings.MultiSelectEffectiveMinHeight)
				{
					__result.y = MyModTemplateSettings.MultiSelectEffectiveMinHeight;
				}
				return;
			}
			InspectPanePatch.SyncAdaptivePaneHeight(InspectPanePatch.GetCurrentSelected());
			if (__result.x < MyModTemplateSettings.EffectivePaneWidth)
			{
				__result.x = MyModTemplateSettings.EffectivePaneWidth;
			}
			if (__result.y < MyModTemplateSettings.EffectivePaneHeight)
			{
				__result.y = MyModTemplateSettings.EffectivePaneHeight;
			}
		}
	}
}
