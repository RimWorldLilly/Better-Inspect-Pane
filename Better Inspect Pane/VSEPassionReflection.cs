using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using RimWorld;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x0200000B RID: 11
	[NullableContext(2)]
	[Nullable(0)]
	public static class VSEPassionReflection
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00003B54 File Offset: 0x00001D54
		static VSEPassionReflection()
		{
			if (!VSEPassionReflection.ModActive)
			{
				return;
			}
			Type managerType = GenTypes.GetTypeInAnyAssembly("VSE.Passions.PassionManager", null);
			if (managerType == null)
			{
				return;
			}
			foreach (MethodInfo method in managerType.GetMethods(BindingFlags.Static | BindingFlags.Public))
			{
				if (!(method.Name != "PassionToDef"))
				{
					ParameterInfo[] parameters = method.GetParameters();
					if (parameters.Length == 1 && parameters[0].ParameterType == typeof(Passion))
					{
						VSEPassionReflection.PassionToDefMethod = method;
						break;
					}
				}
			}
			if (VSEPassionReflection.PassionToDefMethod == null)
			{
				return;
			}
			Type returnType = VSEPassionReflection.PassionToDefMethod.ReturnType;
			VSEPassionReflection.IconProp = returnType.GetProperty("Icon", BindingFlags.Instance | BindingFlags.Public);
			VSEPassionReflection.IndicatorProp = returnType.GetProperty("Indicator", BindingFlags.Instance | BindingFlags.Public);
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00003C81 File Offset: 0x00001E81
		internal static bool Ready
		{
			get
			{
				return VSEPassionReflection.PassionToDefMethod != null;
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003C90 File Offset: 0x00001E90
		internal static bool TryGetIcon(Passion passion, out Texture2D icon)
		{
			if (!VSEPassionReflection.IconResolved[(int)passion])
			{
				VSEPassionReflection.IconResolved[(int)passion] = true;
				object def = VSEPassionReflection.ResolveDef(passion);
				if (def != null && VSEPassionReflection.IconProp != null)
				{
					try
					{
						VSEPassionReflection.CachedIcons[(int)passion] = (VSEPassionReflection.IconProp.GetValue(def) as Texture2D);
					}
					catch (Exception ex)
					{
						Log.WarningOnce("ASQBetterInspectPane: 读取 Vanilla Skills Expanded 激情图标失败，本次回退原版图标。ex=" + ex.Message, 81752345);
					}
				}
			}
			icon = VSEPassionReflection.CachedIcons[(int)passion];
			return icon != null;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003D20 File Offset: 0x00001F20
		internal static bool TryGetIndicator(Passion passion, out string indicator)
		{
			if (!VSEPassionReflection.IndicatorResolved[(int)passion])
			{
				VSEPassionReflection.IndicatorResolved[(int)passion] = true;
				object def = VSEPassionReflection.ResolveDef(passion);
				if (def != null && VSEPassionReflection.IndicatorProp != null)
				{
					try
					{
						VSEPassionReflection.CachedIndicators[(int)passion] = (VSEPassionReflection.IndicatorProp.GetValue(def) as string);
					}
					catch (Exception ex)
					{
						Log.WarningOnce("ASQBetterInspectPane: 读取 Vanilla Skills Expanded 激情文本失败，本次回退原版文本。ex=" + ex.Message, 81752346);
					}
				}
			}
			indicator = VSEPassionReflection.CachedIndicators[(int)passion];
			return !string.IsNullOrEmpty(indicator);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003DB0 File Offset: 0x00001FB0
		private static object ResolveDef(Passion passion)
		{
			if (VSEPassionReflection.PassionToDefMethod == null)
			{
				return null;
			}
			if (VSEPassionReflection.DefResolved[(int)passion])
			{
				return VSEPassionReflection.CachedDefs[(int)passion];
			}
			VSEPassionReflection.DefResolved[(int)passion] = true;
			try
			{
				VSEPassionReflection.CachedDefs[(int)passion] = VSEPassionReflection.PassionToDefMethod.Invoke(null, new object[]
				{
					passion
				});
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 调用 Vanilla Skills Expanded 激情判定失败，本次回退原版图标/文本。ex=" + ex.Message, 81752344);
			}
			return VSEPassionReflection.CachedDefs[(int)passion];
		}

		// Token: 0x04000066 RID: 102
		[Nullable(1)]
		private const string ModPackageId = "vanillaexpanded.skills";

		// Token: 0x04000067 RID: 103
		[Nullable(1)]
		private const string PassionManagerTypeFullName = "VSE.Passions.PassionManager";

		// Token: 0x04000068 RID: 104
		private static readonly bool ModActive = ModsConfig.IsActive("vanillaexpanded.skills");

		// Token: 0x04000069 RID: 105
		private static readonly MethodInfo PassionToDefMethod;

		// Token: 0x0400006A RID: 106
		private static readonly PropertyInfo IconProp;

		// Token: 0x0400006B RID: 107
		private static readonly PropertyInfo IndicatorProp;

		// Token: 0x0400006C RID: 108
		private const int PassionCacheSize = 256;

		// Token: 0x0400006D RID: 109
		[Nullable(new byte[]
		{
			1,
			2
		})]
		private static readonly object[] CachedDefs = new object[256];

		// Token: 0x0400006E RID: 110
		[Nullable(1)]
		private static readonly bool[] DefResolved = new bool[256];

		// Token: 0x0400006F RID: 111
		[Nullable(new byte[]
		{
			1,
			2
		})]
		private static readonly Texture2D[] CachedIcons = new Texture2D[256];

		// Token: 0x04000070 RID: 112
		[Nullable(1)]
		private static readonly bool[] IconResolved = new bool[256];

		// Token: 0x04000071 RID: 113
		[Nullable(new byte[]
		{
			1,
			2
		})]
		private static readonly string[] CachedIndicators = new string[256];

		// Token: 0x04000072 RID: 114
		[Nullable(1)]
		private static readonly bool[] IndicatorResolved = new bool[256];
	}
}
