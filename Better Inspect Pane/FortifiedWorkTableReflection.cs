using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000004 RID: 4
	[NullableContext(2)]
	[Nullable(0)]
	public static class FortifiedWorkTableReflection
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002760 File Offset: 0x00000960
		static FortifiedWorkTableReflection()
		{
			if (!FortifiedWorkTableReflection.ModActive)
			{
				return;
			}
			FortifiedWorkTableReflection.BuildingType = GenTypes.GetTypeInAnyAssembly("Fortified.Building_WorkTableAutonomous", null);
			if (FortifiedWorkTableReflection.BuildingType == null)
			{
				return;
			}
			FortifiedWorkTableReflection.ActiveBillField = FortifiedWorkTableReflection.BuildingType.GetField("activeBill");
			FortifiedWorkTableReflection.CurWorkAmountField = FortifiedWorkTableReflection.BuildingType.GetField("curWorkAmount");
			FortifiedWorkTableReflection.TotalWorkAmountField = FortifiedWorkTableReflection.BuildingType.GetField("totalWorkAmount");
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000027DE File Offset: 0x000009DE
		private static bool Ready
		{
			get
			{
				return FortifiedWorkTableReflection.ModActive && FortifiedWorkTableReflection.BuildingType != null && FortifiedWorkTableReflection.ActiveBillField != null && FortifiedWorkTableReflection.CurWorkAmountField != null && FortifiedWorkTableReflection.TotalWorkAmountField != null;
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000281B File Offset: 0x00000A1B
		public static bool IsAutonomousWorkTable(Thing thing)
		{
			return FortifiedWorkTableReflection.Ready && thing != null && FortifiedWorkTableReflection.BuildingType.IsInstanceOfType(thing);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002834 File Offset: 0x00000A34
		[NullableContext(1)]
		public static bool TryGetWorkRemaining(Thing thing, out float remaining)
		{
			remaining = 0f;
			if (!FortifiedWorkTableReflection.IsAutonomousWorkTable(thing))
			{
				return false;
			}
			object cur = FortifiedWorkTableReflection.CurWorkAmountField.GetValue(thing);
			object total = FortifiedWorkTableReflection.TotalWorkAmountField.GetValue(thing);
			if (cur is float)
			{
				float c = (float)cur;
				if (total is float)
				{
					float t = (float)total;
					remaining = Mathf.Max(0f, c + t);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000289C File Offset: 0x00000A9C
		[NullableContext(1)]
		public static bool TryGetRemainingTicks(Thing thing, out int ticksLeft)
		{
			ticksLeft = 0;
			float remaining;
			if (!FortifiedWorkTableReflection.TryGetWorkRemaining(thing, out remaining))
			{
				return false;
			}
			if (remaining >= 2.1474836E+09f)
			{
				return false;
			}
			ticksLeft = Mathf.Max(0, Mathf.RoundToInt(remaining));
			return true;
		}

		// Token: 0x0400001B RID: 27
		[Nullable(1)]
		private const string ModPackageId = "AOBA.Framework";

		// Token: 0x0400001C RID: 28
		[Nullable(1)]
		private const string BuildingTypeFullName = "Fortified.Building_WorkTableAutonomous";

		// Token: 0x0400001D RID: 29
		private static readonly bool ModActive = ModsConfig.IsActive("AOBA.Framework");

		// Token: 0x0400001E RID: 30
		private static readonly Type BuildingType;

		// Token: 0x0400001F RID: 31
		private static readonly FieldInfo ActiveBillField;

		// Token: 0x04000020 RID: 32
		private static readonly FieldInfo CurWorkAmountField;

		// Token: 0x04000021 RID: 33
		private static readonly FieldInfo TotalWorkAmountField;
	}
}
