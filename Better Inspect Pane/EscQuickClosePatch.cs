using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x0200000D RID: 13
	[NullableContext(1)]
	[Nullable(0)]
	[HarmonyPatch(typeof(WindowStack), "HandleEventsHighPriority")]
	public static class EscQuickClosePatch
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00004310 File Offset: 0x00002510
		public static bool Prefix(WindowStack __instance)
		{
			if (!MyModTemplateSettings.enableEscQuickClose)
			{
				return true;
			}
			Event current = Event.current;
			if (current == null || current.type != EventType.keyDown || current.keyCode != KeyCode.Escape)
			{
				return true;
			}
			if (!__instance.AnySearchWidgetFocused)
			{
				return true;
			}
			if (!EscQuickClosePatch.AnyCancelableWindow(__instance))
			{
				return true;
			}
			__instance.Notify_PressedCancel();
			current.Use();
			return true;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00004368 File Offset: 0x00002568
		private static bool AnyCancelableWindow(WindowStack stack)
		{
			IList<Window> windows = stack.Windows;
			for (int i = windows.Count - 1; i >= 0; i--)
			{
				Window window = windows[i];
				if ((window.closeOnCancel || window.forceCatchAcceptAndCancelEventEvenIfUnfocused) && stack.GetsInput(window))
				{
					return true;
				}
			}
			return false;
		}
	}
}
