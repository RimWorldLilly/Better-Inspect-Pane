using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000005 RID: 5
	[NullableContext(2)]
	[Nullable(0)]
	public static class GravMaintenanceReflection
	{
		// Token: 0x06000019 RID: 25 RVA: 0x000028D4 File Offset: 0x00000AD4
		static GravMaintenanceReflection()
		{
			if (!GravMaintenanceReflection.ModActive)
			{
				return;
			}
			GravMaintenanceReflection.CompType = GenTypes.GetTypeInAnyAssembly("VanillaGravshipExpanded.CompGravMaintainable", null);
			if (GravMaintenanceReflection.CompType == null)
			{
				return;
			}
			GravMaintenanceReflection.MaintenanceField = GravMaintenanceReflection.CompType.GetField("maintenance");
			GravMaintenanceReflection.MaintenanceFallsField = GravMaintenanceReflection.CompType.GetField("maintenanceFalls");
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000293E File Offset: 0x00000B3E
		private static bool Ready
		{
			get
			{
				return GravMaintenanceReflection.ModActive && GravMaintenanceReflection.CompType != null && GravMaintenanceReflection.MaintenanceField != null && GravMaintenanceReflection.MaintenanceFallsField != null;
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002970 File Offset: 0x00000B70
		public static ThingComp FindComp(ThingWithComps twc)
		{
			if (!GravMaintenanceReflection.Ready || twc == null)
			{
				return null;
			}
			List<ThingComp> comps = twc.AllComps;
			for (int i = 0; i < comps.Count; i++)
			{
				if (comps[i].GetType() == GravMaintenanceReflection.CompType)
				{
					return comps[i];
				}
			}
			return null;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000029C4 File Offset: 0x00000BC4
		[NullableContext(1)]
		public static bool TryGetMaintenance(ThingComp comp, out float maintenance, out bool maintenanceFalls)
		{
			maintenance = 0f;
			maintenanceFalls = false;
			if (!GravMaintenanceReflection.Ready || comp == null)
			{
				return false;
			}
			object i = GravMaintenanceReflection.MaintenanceField.GetValue(comp);
			object f = GravMaintenanceReflection.MaintenanceFallsField.GetValue(comp);
			if (i is float)
			{
				float mf = (float)i;
				if (f is bool)
				{
					bool bf = (bool)f;
					maintenance = mf;
					maintenanceFalls = bf;
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000022 RID: 34
		[Nullable(1)]
		private const string ModPackageId = "vanillaexpanded.gravship";

		// Token: 0x04000023 RID: 35
		[Nullable(1)]
		private const string CompTypeFullName = "VanillaGravshipExpanded.CompGravMaintainable";

		// Token: 0x04000024 RID: 36
		private static readonly bool ModActive = ModsConfig.IsActive("vanillaexpanded.gravship");

		// Token: 0x04000025 RID: 37
		private static readonly Type CompType;

		// Token: 0x04000026 RID: 38
		private static readonly FieldInfo MaintenanceField;

		// Token: 0x04000027 RID: 39
		private static readonly FieldInfo MaintenanceFallsField;
	}
}
