using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000003 RID: 3
	[NullableContext(2)]
	[Nullable(0)]
	public static class CombatExtendedHeightReflection
	{
		// Token: 0x06000010 RID: 16 RVA: 0x000025C0 File Offset: 0x000007C0
		static CombatExtendedHeightReflection()
		{
			if (!CombatExtendedHeightReflection.ModActive)
			{
				return;
			}
			CombatExtendedHeightReflection.CollisionVerticalType = GenTypes.GetTypeInAnyAssembly("CombatExtended.CollisionVertical", null);
			if (CombatExtendedHeightReflection.CollisionVerticalType == null)
			{
				return;
			}
			CombatExtendedHeightReflection.MaxProp = CombatExtendedHeightReflection.CollisionVerticalType.GetProperty("Max");
			Type typeInAnyAssembly = GenTypes.GetTypeInAnyAssembly("CombatExtended.CE_Utility", null);
			CombatExtendedHeightReflection.MetersPerCellHeightField = ((typeInAnyAssembly != null) ? typeInAnyAssembly.GetField("MetersPerCellHeight", BindingFlags.Static | BindingFlags.Public) : null);
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002639 File Offset: 0x00000839
		private static bool Ready
		{
			get
			{
				return CombatExtendedHeightReflection.ModActive && CombatExtendedHeightReflection.CollisionVerticalType != null && CombatExtendedHeightReflection.MaxProp != null;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000012 RID: 18 RVA: 0x0000265C File Offset: 0x0000085C
		private static float MetersPerCellHeight
		{
			get
			{
				float result;
				try
				{
					float num;
					if (CombatExtendedHeightReflection.MetersPerCellHeightField != null)
					{
						object value = CombatExtendedHeightReflection.MetersPerCellHeightField.GetValue(null);
						if (value is float)
						{
							float f = (float)value;
							if (f > 0f)
							{
								num = f;
								goto IL_38;
							}
						}
					}
					num = 1.75f;
					IL_38:
					result = num;
				}
				catch (Exception)
				{
					result = 1.75f;
				}
				return result;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000026C0 File Offset: 0x000008C0
		public static bool TryGetHeight(Thing thing, out float height)
		{
			height = 0f;
			if (!CombatExtendedHeightReflection.Ready || thing == null)
			{
				return false;
			}
			bool result;
			try
			{
				object cv = Activator.CreateInstance(CombatExtendedHeightReflection.CollisionVerticalType, new object[]
				{
					thing
				});
				if (cv != null)
				{
					object value = CombatExtendedHeightReflection.MaxProp.GetValue(cv);
					if (value is float)
					{
						float f = (float)value;
						if (f > 0f)
						{
							height = f * CombatExtendedHeightReflection.MetersPerCellHeight;
							return true;
						}
					}
				}
				result = false;
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 读取 Combat Extended 高度失败，已忽略。ex=" + ex.Message, 51239077);
				result = false;
			}
			return result;
		}

		// Token: 0x04000013 RID: 19
		[Nullable(1)]
		private const string ModPackageId = "CETeam.CombatExtended";

		// Token: 0x04000014 RID: 20
		[Nullable(1)]
		private const string CollisionVerticalTypeFullName = "CombatExtended.CollisionVertical";

		// Token: 0x04000015 RID: 21
		[Nullable(1)]
		private const string CE_UtilityTypeFullName = "CombatExtended.CE_Utility";

		// Token: 0x04000016 RID: 22
		private const float MetersPerCellHeightFallback = 1.75f;

		// Token: 0x04000017 RID: 23
		private static readonly bool ModActive = ModsConfig.IsActive("CETeam.CombatExtended");

		// Token: 0x04000018 RID: 24
		private static readonly Type CollisionVerticalType;

		// Token: 0x04000019 RID: 25
		private static readonly PropertyInfo MaxProp;

		// Token: 0x0400001A RID: 26
		private static readonly FieldInfo MetersPerCellHeightField;
	}
}
