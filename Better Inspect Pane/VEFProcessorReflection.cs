using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x0200000A RID: 10
	[NullableContext(2)]
	[Nullable(0)]
	public static class VEFProcessorReflection
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00003978 File Offset: 0x00001B78
		static VEFProcessorReflection()
		{
			if (!VEFProcessorReflection.ModActive)
			{
				return;
			}
			VEFProcessorReflection.CompType = GenTypes.GetTypeInAnyAssembly("PipeSystem.CompAdvancedResourceProcessor", null);
			if (VEFProcessorReflection.CompType == null)
			{
				return;
			}
			VEFProcessorReflection.ProcessProperty = VEFProcessorReflection.CompType.GetProperty("Process");
			if (VEFProcessorReflection.ProcessProperty == null)
			{
				return;
			}
			Type propertyType = VEFProcessorReflection.ProcessProperty.PropertyType;
			VEFProcessorReflection.ProgressProperty = ((propertyType != null) ? propertyType.GetProperty("Progress") : null);
			Type propertyType2 = VEFProcessorReflection.ProcessProperty.PropertyType;
			VEFProcessorReflection.TickLeftProperty = ((propertyType2 != null) ? propertyType2.GetProperty("TickLeft") : null);
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00003A1C File Offset: 0x00001C1C
		private static bool Ready
		{
			get
			{
				return VEFProcessorReflection.ModActive && VEFProcessorReflection.CompType != null && VEFProcessorReflection.ProcessProperty != null && VEFProcessorReflection.ProgressProperty != null && VEFProcessorReflection.TickLeftProperty != null;
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003A5C File Offset: 0x00001C5C
		public static ThingComp FindComp(ThingWithComps twc)
		{
			if (!VEFProcessorReflection.Ready || twc == null)
			{
				return null;
			}
			List<ThingComp> comps = twc.AllComps;
			for (int i = 0; i < comps.Count; i++)
			{
				if (comps[i].GetType() == VEFProcessorReflection.CompType)
				{
					return comps[i];
				}
			}
			return null;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003AB0 File Offset: 0x00001CB0
		[NullableContext(1)]
		public static bool TryGetProgress(ThingComp comp, out float progress)
		{
			progress = 0f;
			if (!VEFProcessorReflection.Ready || comp == null)
			{
				return false;
			}
			object process = VEFProcessorReflection.ProcessProperty.GetValue(comp);
			if (process == null)
			{
				return false;
			}
			object p = VEFProcessorReflection.ProgressProperty.GetValue(process);
			if (p is float)
			{
				float f = (float)p;
				progress = f;
				return true;
			}
			return false;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003B04 File Offset: 0x00001D04
		[NullableContext(1)]
		public static bool TryGetRemainingTicks(ThingComp comp, out int ticksLeft)
		{
			ticksLeft = 0;
			if (!VEFProcessorReflection.Ready || comp == null)
			{
				return false;
			}
			object process = VEFProcessorReflection.ProcessProperty.GetValue(comp);
			if (process == null)
			{
				return false;
			}
			object t = VEFProcessorReflection.TickLeftProperty.GetValue(process);
			if (t is int)
			{
				int i = (int)t;
				ticksLeft = i;
				return true;
			}
			return false;
		}

		// Token: 0x0400005F RID: 95
		[Nullable(1)]
		private const string ModPackageId = "OskarPotocki.VanillaFactionsExpanded.Core";

		// Token: 0x04000060 RID: 96
		[Nullable(1)]
		private const string CompTypeFullName = "PipeSystem.CompAdvancedResourceProcessor";

		// Token: 0x04000061 RID: 97
		private static readonly bool ModActive = ModsConfig.IsActive("OskarPotocki.VanillaFactionsExpanded.Core");

		// Token: 0x04000062 RID: 98
		private static readonly Type CompType;

		// Token: 0x04000063 RID: 99
		private static readonly PropertyInfo ProcessProperty;

		// Token: 0x04000064 RID: 100
		private static readonly PropertyInfo ProgressProperty;

		// Token: 0x04000065 RID: 101
		private static readonly PropertyInfo TickLeftProperty;
	}
}
