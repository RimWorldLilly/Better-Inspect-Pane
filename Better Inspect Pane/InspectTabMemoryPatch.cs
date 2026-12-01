using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000011 RID: 17
	[NullableContext(1)]
	[Nullable(0)]
	[HarmonyPatch(typeof(InspectPaneUtility), "UpdateTabs")]
	public static class InspectTabMemoryPatch
	{
		// Token: 0x06000181 RID: 385 RVA: 0x00010300 File Offset: 0x0000E500
		public static bool Prefix(IInspectPane pane)
		{
			if (!MyModTemplateSettings.rememberOpenTab)
			{
				return true;
			}
			List<InspectTabBase> tabs = null;
			if (pane.CurTabs != null)
			{
				tabs = new List<InspectTabBase>(pane.CurTabs);
			}
			string typeKey = (tabs != null && tabs.Count > 0) ? InspectTabMemoryPatch.BuildTypeKey(tabs) : "";
			Type openTabType = pane.OpenTabType;
			if (openTabType != null)
			{
				if (InspectTabMemoryPatch.FindTab(tabs, openTabType) != null)
				{
					InspectTabMemoryPatch.Remember(typeKey, openTabType);
				}
				else if (InspectTabMemoryPatch.lastTypeKey.Length > 0)
				{
					InspectTabMemoryPatch.Remember(InspectTabMemoryPatch.lastTypeKey, openTabType);
				}
			}
			else
			{
				if (typeKey.Length > 0 && typeKey == InspectTabMemoryPatch.lastTypeKey && InspectTabMemoryPatch.lastOpenTabType != null)
				{
					InspectTabMemoryPatch.suppressedTypeKey = typeKey;
				}
				if (typeKey.Length > 0 && typeKey != InspectTabMemoryPatch.lastTypeKey)
				{
					InspectTabMemoryPatch.suppressedTypeKey = "";
					InspectTabMemoryPatch.Touch(typeKey);
				}
				Type remembered;
				InspectTabBase tab;
				if (typeKey.Length > 0 && InspectTabMemoryPatch.suppressedTypeKey != typeKey && InspectTabMemoryPatch.rememberedTab.TryGetValue(typeKey, out remembered) && remembered != null && InspectTabMemoryPatch.FindOpenableTab(tabs, remembered, out tab))
				{
					tab.OnOpen();
					pane.OpenTabType = remembered;
					InspectTabMemoryPatch.Touch(typeKey);
				}
			}
			InspectTabMemoryPatch.lastTypeKey = typeKey;
			InspectTabMemoryPatch.lastOpenTabType = pane.OpenTabType;
			return true;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00010439 File Offset: 0x0000E639
		private static void Remember(string typeKey, Type tabType)
		{
			if (typeKey.Length == 0 || tabType == null)
			{
				return;
			}
			InspectTabMemoryPatch.rememberedTab[typeKey] = tabType;
			InspectTabMemoryPatch.Touch(typeKey);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00010460 File Offset: 0x0000E660
		private static void Touch(string typeKey)
		{
			int capacity = Mathf.Clamp(2, 2, 10);
			InspectTabMemoryPatch.lruOrder.Remove(typeKey);
			InspectTabMemoryPatch.lruOrder.Insert(0, typeKey);
			while (InspectTabMemoryPatch.lruOrder.Count > capacity)
			{
				string evicted = InspectTabMemoryPatch.lruOrder[InspectTabMemoryPatch.lruOrder.Count - 1];
				InspectTabMemoryPatch.lruOrder.RemoveAt(InspectTabMemoryPatch.lruOrder.Count - 1);
				InspectTabMemoryPatch.rememberedTab.Remove(evicted);
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000104D8 File Offset: 0x0000E6D8
		private static string BuildTypeKey(List<InspectTabBase> tabs)
		{
			List<string> names = new List<string>(tabs.Count);
			for (int i = 0; i < tabs.Count; i++)
			{
				names.Add(tabs[i].GetType().FullName ?? tabs[i].GetType().Name);
			}
			names.Sort(StringComparer.Ordinal);
			return string.Join(",", names);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00010544 File Offset: 0x0000E744
		[return: Nullable(2)]
		private static InspectTabBase FindTab([Nullable(new byte[]
		{
			2,
			1
		})] List<InspectTabBase> tabs, Type type)
		{
			if (tabs == null || type == null)
			{
				return null;
			}
			for (int i = 0; i < tabs.Count; i++)
			{
				if (tabs[i].GetType() == type)
				{
					return tabs[i];
				}
			}
			return null;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00010590 File Offset: 0x0000E790
		private static bool FindOpenableTab([Nullable(new byte[]
		{
			2,
			1
		})] List<InspectTabBase> tabs, Type type, [Nullable(2)] out InspectTabBase tab)
		{
			tab = null;
			if (tabs == null || type == null)
			{
				return false;
			}
			for (int i = 0; i < tabs.Count; i++)
			{
				InspectTabBase t = tabs[i];
				if (t.GetType() == type && t.IsVisible)
				{
					tab = t;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400014A RID: 330
		private static readonly Dictionary<string, Type> rememberedTab = new Dictionary<string, Type>();

		// Token: 0x0400014B RID: 331
		private static readonly List<string> lruOrder = new List<string>();

		// Token: 0x0400014C RID: 332
		private static string lastTypeKey = "";

		// Token: 0x0400014D RID: 333
		[Nullable(2)]
		private static Type lastOpenTabType;

		// Token: 0x0400014E RID: 334
		private static string suppressedTypeKey = "";
	}
}
