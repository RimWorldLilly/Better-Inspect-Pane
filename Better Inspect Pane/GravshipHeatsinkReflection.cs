using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000006 RID: 6
	[NullableContext(2)]
	[Nullable(0)]
	public static class GravshipHeatsinkReflection
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00002A28 File Offset: 0x00000C28
		static GravshipHeatsinkReflection()
		{
			if (!GravshipHeatsinkReflection.ModActive)
			{
				return;
			}
			GravshipHeatsinkReflection.CompType = GenTypes.GetTypeInAnyAssembly("VanillaGravshipExpanded.CompHeatsink", null);
			if (GravshipHeatsinkReflection.CompType == null)
			{
				return;
			}
			GravshipHeatsinkReflection.ActualStoredHeatProp = GravshipHeatsinkReflection.CompType.GetProperty("ActualStoredHeat");
			GravshipHeatsinkReflection.CachedStatsProp = GravshipHeatsinkReflection.CompType.GetProperty("CachedStats");
			PropertyInfo cachedStatsProp = GravshipHeatsinkReflection.CachedStatsProp;
			GravshipHeatsinkReflection.MaxHeatField = ((cachedStatsProp != null) ? cachedStatsProp.PropertyType.GetField("maxHeat") : null);
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002AB2 File Offset: 0x00000CB2
		private static bool Ready
		{
			get
			{
				return GravshipHeatsinkReflection.ModActive && GravshipHeatsinkReflection.CompType != null && GravshipHeatsinkReflection.ActualStoredHeatProp != null && GravshipHeatsinkReflection.CachedStatsProp != null && GravshipHeatsinkReflection.MaxHeatField != null;
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002AF0 File Offset: 0x00000CF0
		public static ThingComp FindComp(ThingWithComps twc)
		{
			if (!GravshipHeatsinkReflection.Ready || twc == null)
			{
				return null;
			}
			List<ThingComp> comps = twc.AllComps;
			for (int i = 0; i < comps.Count; i++)
			{
				if (comps[i].GetType() == GravshipHeatsinkReflection.CompType)
				{
					return comps[i];
				}
			}
			return null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002B44 File Offset: 0x00000D44
		[NullableContext(1)]
		public static bool TryGetHeat(ThingComp comp, out float stored, out float max)
		{
			stored = 0f;
			max = 0f;
			if (!GravshipHeatsinkReflection.Ready || comp == null)
			{
				return false;
			}
			object stats = GravshipHeatsinkReflection.CachedStatsProp.GetValue(comp);
			if (stats == null)
			{
				return false;
			}
			object s = GravshipHeatsinkReflection.ActualStoredHeatProp.GetValue(comp);
			object i = GravshipHeatsinkReflection.MaxHeatField.GetValue(stats);
			if (s is float)
			{
				float sf = (float)s;
				if (i is float)
				{
					float mf = (float)i;
					if (mf > 0f)
					{
						stored = sf;
						max = mf;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x04000028 RID: 40
		[Nullable(1)]
		private const string ModPackageId = "vanillaexpanded.gravship";

		// Token: 0x04000029 RID: 41
		[Nullable(1)]
		private const string CompTypeFullName = "VanillaGravshipExpanded.CompHeatsink";

		// Token: 0x0400002A RID: 42
		private static readonly bool ModActive = ModsConfig.IsActive("vanillaexpanded.gravship");

		// Token: 0x0400002B RID: 43
		private static readonly Type CompType;

		// Token: 0x0400002C RID: 44
		private static readonly PropertyInfo ActualStoredHeatProp;

		// Token: 0x0400002D RID: 45
		private static readonly PropertyInfo CachedStatsProp;

		// Token: 0x0400002E RID: 46
		private static readonly FieldInfo MaxHeatField;
	}
}
