using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000010 RID: 16
	[HarmonyPatch(typeof(InspectPaneFiller), "DrawInspectString")]
	internal static class DrawInspectStringPatch
	{
		// Token: 0x06000180 RID: 384 RVA: 0x0001028C File Offset: 0x0000E48C
		[NullableContext(1)]
		private static bool Prefix(string str, Rect rect)
		{
			object obj;
			if (!WorldRendererUtility.WorldSelected)
			{
				obj = InspectPanePatch.GetCurrentSelected();
			}
			else
			{
				ISelectable firstSelectedObject = Find.WorldSelector.FirstSelectedObject;
				obj = firstSelectedObject;
			}
			object sel = obj;
			string extra = InspectPanePatch.GetExtraText(sel);
			HashSet<StatDef> hashSet;
			string pinned = InfoCardPlusReflection.GetPinnedText(sel, out hashSet);
			string pre = InspectPanePatch.GetFactionDefLabelText(sel);
			str = InspectPanePatch.AssembleInspectString(sel, str, extra, pinned, pre);
			Thing thing;
			WorldObject worldObject;
			Zone zone;
			if (!InspectPanePatch.ShouldDrawCustomPane(sel, out thing, out worldObject, out zone) && extra.NullOrEmpty() && pinned.NullOrEmpty())
			{
				return true;
			}
			InspectPanePatch.DrawInspectStringText(str, rect);
			return false;
		}
	}
}
