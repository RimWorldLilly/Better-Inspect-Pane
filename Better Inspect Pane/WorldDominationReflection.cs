using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using RimWorld.Planet;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x0200000C RID: 12
	[NullableContext(2)]
	[Nullable(0)]
	public static class WorldDominationReflection
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00003E40 File Offset: 0x00002040
		static WorldDominationReflection()
		{
			if (!WorldDominationReflection.ModActive)
			{
				return;
			}
			WorldDominationReflection.CompType = GenTypes.GetTypeInAnyAssembly("TSA_WorldDomination.CompViralSpread", null);
			if (WorldDominationReflection.CompType == null)
			{
				return;
			}
			WorldDominationReflection.OffensiveStrengthField = WorldDominationReflection.CompType.GetField("offensiveStrength", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			WorldDominationReflection.DefensiveStrengthField = WorldDominationReflection.CompType.GetField("defensiveStrength", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			WorldDominationReflection.GetMaxOffensiveStrengthMethod = WorldDominationReflection.CompType.GetMethod("GetMaxOffensiveStrength", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
			WorldDominationReflection.GetBaseDefensiveStrengthMethod = WorldDominationReflection.CompType.GetMethod("GetBaseDefensiveStrength", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
			WorldDominationReflection.TravelerType = GenTypes.GetTypeInAnyAssembly("TSA_WorldDomination.WorldObject_Traveler", null);
			Type travelerType = WorldDominationReflection.TravelerType;
			WorldDominationReflection.TravelerStrengthField = ((travelerType != null) ? travelerType.GetField("travelerStrength", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) : null);
			Type travelerType2 = WorldDominationReflection.TravelerType;
			WorldDominationReflection.TravelerInitialStrengthField = ((travelerType2 != null) ? travelerType2.GetField("initialStrength", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) : null);
			Type typeInAnyAssembly = GenTypes.GetTypeInAnyAssembly("TSA_WorldDomination.GoodwillCapUtility", null);
			WorldDominationReflection.MaxGoodwillCapMethod = ((typeInAnyAssembly != null) ? typeInAnyAssembly.GetMethod("MaxGoodwillCap", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null) : null);
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003F5C File Offset: 0x0000215C
		private static bool Ready
		{
			get
			{
				return WorldDominationReflection.ModActive && WorldDominationReflection.CompType != null && WorldDominationReflection.OffensiveStrengthField != null && WorldDominationReflection.DefensiveStrengthField != null && WorldDominationReflection.GetMaxOffensiveStrengthMethod != null && WorldDominationReflection.GetBaseDefensiveStrengthMethod != null;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00003FB1 File Offset: 0x000021B1
		internal static bool IsActive
		{
			get
			{
				return WorldDominationReflection.ModActive && WorldDominationReflection.CompType != null;
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003FC8 File Offset: 0x000021C8
		public static WorldObjectComp FindComp(WorldObject wo)
		{
			if (!WorldDominationReflection.Ready || wo == null)
			{
				return null;
			}
			WorldObjectComp result;
			try
			{
				result = wo.GetComponent(WorldDominationReflection.CompType);
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 查找 World Domination 2 组件失败，已忽略。ex=" + ex.Message, 61802389);
				result = null;
			}
			return result;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00004020 File Offset: 0x00002220
		[NullableContext(1)]
		public static bool TryGetStrength(WorldObjectComp comp, out float current, out float max)
		{
			current = 0f;
			max = 0f;
			if (!WorldDominationReflection.Ready || comp == null || comp.GetType() != WorldDominationReflection.CompType)
			{
				return false;
			}
			bool result;
			try
			{
				object obj = WorldDominationReflection.OffensiveStrengthField.GetValue(comp);
				float num;
				if (obj is float)
				{
					float o = (float)obj;
					num = o;
				}
				else
				{
					num = 0f;
				}
				float offensive = num;
				obj = WorldDominationReflection.DefensiveStrengthField.GetValue(comp);
				float num2;
				if (obj is float)
				{
					float d = (float)obj;
					num2 = d;
				}
				else
				{
					num2 = 0f;
				}
				float defensive = num2;
				obj = WorldDominationReflection.GetMaxOffensiveStrengthMethod.Invoke(comp, null);
				float num3;
				if (obj is float)
				{
					float mo = (float)obj;
					num3 = mo;
				}
				else
				{
					num3 = 0f;
				}
				float maxOffensive = num3;
				obj = WorldDominationReflection.GetBaseDefensiveStrengthMethod.Invoke(comp, null);
				float num4;
				if (obj is float)
				{
					float bd = (float)obj;
					num4 = bd;
				}
				else
				{
					num4 = 0f;
				}
				float baseDefensive = num4;
				current = Math.Max(0f, offensive + defensive);
				max = Math.Max(0f, maxOffensive + baseDefensive);
				if (max <= 0f || !float.IsFinite(max) || max > 100000000f)
				{
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 读取 World Domination 2 强度失败，已忽略。ex=" + ex.Message, 61802390);
				result = false;
			}
			return result;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00004180 File Offset: 0x00002380
		[NullableContext(1)]
		public static bool TryGetTravelerStrength(WorldObject wo, out float current, out float max)
		{
			current = 0f;
			max = 0f;
			if (!WorldDominationReflection.ModActive || WorldDominationReflection.TravelerType == null || WorldDominationReflection.TravelerStrengthField == null || WorldDominationReflection.TravelerInitialStrengthField == null || wo == null || !WorldDominationReflection.TravelerType.IsInstanceOfType(wo))
			{
				return false;
			}
			bool result;
			try
			{
				float val = 0f;
				object value = WorldDominationReflection.TravelerStrengthField.GetValue(wo);
				float val2;
				if (value is float)
				{
					float c = (float)value;
					val2 = c;
				}
				else
				{
					val2 = 0f;
				}
				current = Math.Max(val, val2);
				value = WorldDominationReflection.TravelerInitialStrengthField.GetValue(wo);
				float num;
				if (value is float)
				{
					float i = (float)value;
					num = i;
				}
				else
				{
					num = 0f;
				}
				max = num;
				if (max <= 0f || !float.IsFinite(max))
				{
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 读取 World Domination 2 商队强度失败，已忽略。ex=" + ex.Message, 61802391);
				result = false;
			}
			return result;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00004280 File Offset: 0x00002480
		internal static bool GoodwillCapReady
		{
			get
			{
				return WorldDominationReflection.ModActive && WorldDominationReflection.MaxGoodwillCapMethod != null;
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00004298 File Offset: 0x00002498
		internal static bool TryGetGoodwillCap(out int cap)
		{
			cap = 0;
			if (!WorldDominationReflection.GoodwillCapReady)
			{
				return false;
			}
			bool result;
			try
			{
				object obj = WorldDominationReflection.MaxGoodwillCapMethod.Invoke(null, null);
				int num;
				if (obj is int)
				{
					int c = (int)obj;
					num = c;
				}
				else
				{
					num = 0;
				}
				cap = num;
				result = (cap > 0);
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 读取 World Domination 2 关系上限失败，已忽略。ex=" + ex.Message, 61802392);
				result = false;
			}
			return result;
		}

		// Token: 0x04000073 RID: 115
		[Nullable(1)]
		private const string ModPackageId = "TSA.WorldDominationExperimental";

		// Token: 0x04000074 RID: 116
		[Nullable(1)]
		private const string CompTypeFullName = "TSA_WorldDomination.CompViralSpread";

		// Token: 0x04000075 RID: 117
		[Nullable(1)]
		private const string TravelerTypeFullName = "TSA_WorldDomination.WorldObject_Traveler";

		// Token: 0x04000076 RID: 118
		private static readonly bool ModActive = ModsConfig.IsActive("TSA.WorldDominationExperimental");

		// Token: 0x04000077 RID: 119
		private static readonly Type CompType;

		// Token: 0x04000078 RID: 120
		private static readonly FieldInfo OffensiveStrengthField;

		// Token: 0x04000079 RID: 121
		private static readonly FieldInfo DefensiveStrengthField;

		// Token: 0x0400007A RID: 122
		private static readonly MethodInfo GetMaxOffensiveStrengthMethod;

		// Token: 0x0400007B RID: 123
		private static readonly MethodInfo GetBaseDefensiveStrengthMethod;

		// Token: 0x0400007C RID: 124
		private static readonly Type TravelerType;

		// Token: 0x0400007D RID: 125
		private static readonly FieldInfo TravelerStrengthField;

		// Token: 0x0400007E RID: 126
		private static readonly FieldInfo TravelerInitialStrengthField;

		// Token: 0x0400007F RID: 127
		private static readonly MethodInfo MaxGoodwillCapMethod;
	}
}
