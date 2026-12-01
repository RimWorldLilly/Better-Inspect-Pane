using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000009 RID: 9
	[NullableContext(1)]
	[Nullable(0)]
	public static class SurveillanceShiftReflection
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00003810 File Offset: 0x00001A10
		static SurveillanceShiftReflection()
		{
			if (!SurveillanceShiftReflection.ModActive)
			{
				return;
			}
			Type stripButtonsType = GenTypes.GetTypeInAnyAssembly("SurveillanceShift.InspectStripButtons", null);
			if (stripButtonsType == null)
			{
				return;
			}
			SurveillanceShiftReflection.ThreatButtonWantedMethod = stripButtonsType.GetMethod("ThreatButtonWanted", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(Pawn)
			}, null);
			SurveillanceShiftReflection.AlertButtonWantedMethod = stripButtonsType.GetMethod("AlertButtonWanted", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(Pawn)
			}, null);
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00003898 File Offset: 0x00001A98
		internal static bool IsActive
		{
			get
			{
				return SurveillanceShiftReflection.ModActive;
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000038A0 File Offset: 0x00001AA0
		[NullableContext(2)]
		internal static float ExtraStripGapWidth(Pawn pawn)
		{
			if (pawn == null || SurveillanceShiftReflection.ThreatButtonWantedMethod == null || SurveillanceShiftReflection.AlertButtonWantedMethod == null)
			{
				return 0f;
			}
			if (ModsConfig.IsActive("jaxe.rimhud"))
			{
				return 0f;
			}
			float result;
			try
			{
				if (SurveillanceShiftReflection.Wanted(SurveillanceShiftReflection.ThreatButtonWantedMethod, pawn) || SurveillanceShiftReflection.Wanted(SurveillanceShiftReflection.AlertButtonWantedMethod, pawn))
				{
					result = 24f;
				}
				else
				{
					result = 0f;
				}
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 调用 Surveillance Shift 图标判定失败，本次按无额外图标处理。ex=" + ex.Message, 81752344);
				result = 0f;
			}
			return result;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003944 File Offset: 0x00001B44
		private static bool Wanted(MethodInfo method, Pawn pawn)
		{
			object obj = method.Invoke(null, new object[]
			{
				pawn
			});
			bool wanted;
			bool flag;
			if (obj is bool)
			{
				wanted = (bool)obj;
				flag = true;
			}
			else
			{
				flag = false;
			}
			return flag && wanted;
		}

		// Token: 0x04000058 RID: 88
		private const string ModPackageId = "ferny.SurveillanceShift";

		// Token: 0x04000059 RID: 89
		private const string StripButtonsTypeFullName = "SurveillanceShift.InspectStripButtons";

		// Token: 0x0400005A RID: 90
		private const string RimHudPackageId = "jaxe.rimhud";

		// Token: 0x0400005B RID: 91
		internal const float StripGapWidth = 24f;

		// Token: 0x0400005C RID: 92
		private static readonly bool ModActive = ModsConfig.IsActive("ferny.SurveillanceShift");

		// Token: 0x0400005D RID: 93
		[Nullable(2)]
		private static readonly MethodInfo ThreatButtonWantedMethod;

		// Token: 0x0400005E RID: 94
		[Nullable(2)]
		private static readonly MethodInfo AlertButtonWantedMethod;
	}
}
