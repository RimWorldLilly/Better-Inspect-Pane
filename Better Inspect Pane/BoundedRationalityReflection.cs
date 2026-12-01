using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using RimWorld;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000002 RID: 2
	[NullableContext(2)]
	[Nullable(0)]
	public static class BoundedRationalityReflection
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		static BoundedRationalityReflection()
		{
			if (!BoundedRationalityReflection.ModActive)
			{
				return;
			}
			Type utilityType = GenTypes.GetTypeInAnyAssembly("Lakuna.BoundedRationality.Utility.KnowledgeUtility", null);
			if (utilityType == null)
			{
				return;
			}
			foreach (MethodInfo method in utilityType.GetMethods(BindingFlags.Static | BindingFlags.Public))
			{
				ParameterInfo[] parameters = method.GetParameters();
				if (method.Name == "IsInformationKnownFor" && BoundedRationalityReflection.PawnKnownMethod == null && parameters.Length == 3 && parameters[0].ParameterType.IsEnum && parameters[2].ParameterType.IsEnum && parameters[1].ParameterType == typeof(Pawn))
				{
					BoundedRationalityReflection.PawnKnownMethod = method;
					BoundedRationalityReflection.InfoCategoryType = parameters[0].ParameterType;
					BoundedRationalityReflection.ControlCategoryType = parameters[2].ParameterType;
				}
				else if (method.Name == "IsTraitKnown" && BoundedRationalityReflection.TraitKnownMethod == null && parameters.Length == 1 && parameters[0].ParameterType == typeof(Trait))
				{
					BoundedRationalityReflection.TraitKnownMethod = method;
				}
				else if (method.Name == "IsSkillKnown" && BoundedRationalityReflection.SkillKnownMethod == null && parameters.Length == 1 && parameters[0].ParameterType == typeof(SkillRecord))
				{
					BoundedRationalityReflection.SkillKnownMethod = method;
				}
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002200 File Offset: 0x00000400
		internal static bool Ready
		{
			get
			{
				return BoundedRationalityReflection.PawnKnownMethod != null;
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002210 File Offset: 0x00000410
		internal static bool IsTraitKnown(Trait trait)
		{
			if (trait == null || BoundedRationalityReflection.TraitKnownMethod == null)
			{
				return true;
			}
			bool result;
			try
			{
				object obj = BoundedRationalityReflection.TraitKnownMethod.Invoke(null, new object[]
				{
					trait
				});
				bool known;
				bool flag;
				if (obj is bool)
				{
					known = (bool)obj;
					flag = true;
				}
				else
				{
					flag = false;
				}
				result = (flag && known);
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 调用 Bounded Rationality 特性判定失败，本次按已知处理。ex=" + ex.Message, 81752342);
				result = true;
			}
			return result;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002290 File Offset: 0x00000490
		internal static bool IsSkillKnown(SkillRecord skill)
		{
			if (skill == null || BoundedRationalityReflection.SkillKnownMethod == null)
			{
				return true;
			}
			Pawn owner = skill.Pawn;
			if (owner == null || BoundedRationalityReflection.cachedPawn != owner || Time.frameCount - BoundedRationalityReflection.cachedFrame >= 60)
			{
				if (owner != null)
				{
					BoundedRationalityReflection.RefreshCache(owner);
				}
				return BoundedRationalityReflection.IsSkillKnownDirect(skill);
			}
			bool known;
			if (BoundedRationalityReflection.cachedSkillKnown.TryGetValue(skill, out known))
			{
				return known;
			}
			known = BoundedRationalityReflection.IsSkillKnownDirect(skill);
			BoundedRationalityReflection.cachedSkillKnown[skill] = known;
			return known;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002308 File Offset: 0x00000508
		[NullableContext(1)]
		private static bool IsSkillKnownDirect(SkillRecord skill)
		{
			bool result;
			try
			{
				object obj = BoundedRationalityReflection.SkillKnownMethod.Invoke(null, new object[]
				{
					skill
				});
				bool known;
				bool flag;
				if (obj is bool)
				{
					known = (bool)obj;
					flag = true;
				}
				else
				{
					flag = false;
				}
				result = (flag && known);
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 调用 Bounded Rationality 技能判定失败，本次按已知处理。ex=" + ex.Message, 81752343);
				result = true;
			}
			return result;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002374 File Offset: 0x00000574
		internal static bool IsHealthKnown(Pawn pawn)
		{
			return BoundedRationalityReflection.IsKnownCached(BoundedRationalityReflection.BRInfoCategory.Health, pawn, BoundedRationalityReflection.BRControlCategory.Default);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000237E File Offset: 0x0000057E
		internal static bool IsNeedsKnown(Pawn pawn)
		{
			return BoundedRationalityReflection.IsKnownCached(BoundedRationalityReflection.BRInfoCategory.Needs, pawn, BoundedRationalityReflection.BRControlCategory.Default);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002388 File Offset: 0x00000588
		internal static bool IsBasicKnown(Pawn pawn)
		{
			return BoundedRationalityReflection.IsKnownCached(BoundedRationalityReflection.BRInfoCategory.Basic, pawn, BoundedRationalityReflection.BRControlCategory.Default);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002392 File Offset: 0x00000592
		internal static bool IsAreaKnown(Pawn pawn)
		{
			return BoundedRationalityReflection.IsKnownCached(BoundedRationalityReflection.BRInfoCategory.Basic, pawn, BoundedRationalityReflection.BRControlCategory.Control);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000239C File Offset: 0x0000059C
		internal static bool IsSkillsKnown(Pawn pawn)
		{
			return BoundedRationalityReflection.IsKnownCached(BoundedRationalityReflection.BRInfoCategory.Skills, pawn, BoundedRationalityReflection.BRControlCategory.Default);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000023A6 File Offset: 0x000005A6
		internal static bool IsInfoCardInfoKnown(Pawn pawn)
		{
			return BoundedRationalityReflection.IsKnownCached(BoundedRationalityReflection.BRInfoCategory.Meta, pawn, BoundedRationalityReflection.BRControlCategory.Control);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000023B4 File Offset: 0x000005B4
		[NullableContext(1)]
		internal static bool IsPawnBarKnown(MyModTemplateSettings.BarType type, Pawn pawn)
		{
			if (type != MyModTemplateSettings.BarType.Health)
			{
				switch (type)
				{
				case MyModTemplateSettings.BarType.Bleed:
				case MyModTemplateSettings.BarType.Pain:
					break;
				case MyModTemplateSettings.BarType.Mood:
				case MyModTemplateSettings.BarType.Food:
				case MyModTemplateSettings.BarType.Rest:
				case MyModTemplateSettings.BarType.Joy:
				case MyModTemplateSettings.BarType.MechEnergy:
				case MyModTemplateSettings.BarType.Bladder:
				case MyModTemplateSettings.BarType.Hygiene:
				case MyModTemplateSettings.BarType.Thirst:
					return BoundedRationalityReflection.IsNeedsKnown(pawn);
				case MyModTemplateSettings.BarType.Milk:
				case MyModTemplateSettings.BarType.Wool:
				case MyModTemplateSettings.BarType.Breeding:
					return BoundedRationalityReflection.IsBasicKnown(pawn);
				default:
					return true;
				}
			}
			return BoundedRationalityReflection.IsHealthKnown(pawn);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002424 File Offset: 0x00000624
		private static bool IsKnownCached(BoundedRationalityReflection.BRInfoCategory category, Pawn pawn, BoundedRationalityReflection.BRControlCategory control = BoundedRationalityReflection.BRControlCategory.Default)
		{
			if (pawn == null || BoundedRationalityReflection.PawnKnownMethod == null)
			{
				return true;
			}
			if (BoundedRationalityReflection.cachedPawn != pawn || Time.frameCount - BoundedRationalityReflection.cachedFrame >= 60)
			{
				BoundedRationalityReflection.RefreshCache(pawn);
			}
			switch (category)
			{
			case BoundedRationalityReflection.BRInfoCategory.Basic:
				return (control == BoundedRationalityReflection.BRControlCategory.Control) ? BoundedRationalityReflection.cachedArea : BoundedRationalityReflection.cachedBasic;
			case BoundedRationalityReflection.BRInfoCategory.Health:
				return BoundedRationalityReflection.cachedHealth;
			case BoundedRationalityReflection.BRInfoCategory.Needs:
				return BoundedRationalityReflection.cachedNeeds;
			case BoundedRationalityReflection.BRInfoCategory.Gear:
				break;
			case BoundedRationalityReflection.BRInfoCategory.Skills:
				return BoundedRationalityReflection.cachedSkills;
			default:
				if (category == BoundedRationalityReflection.BRInfoCategory.Meta)
				{
					return BoundedRationalityReflection.cachedInfoCard;
				}
				break;
			}
			return true;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000024B8 File Offset: 0x000006B8
		[NullableContext(1)]
		private static void RefreshCache(Pawn pawn)
		{
			BoundedRationalityReflection.cachedPawn = pawn;
			BoundedRationalityReflection.cachedFrame = Time.frameCount;
			BoundedRationalityReflection.cachedHealth = BoundedRationalityReflection.IsKnownDirect(BoundedRationalityReflection.BRInfoCategory.Health, pawn, BoundedRationalityReflection.BRControlCategory.Default);
			BoundedRationalityReflection.cachedNeeds = BoundedRationalityReflection.IsKnownDirect(BoundedRationalityReflection.BRInfoCategory.Needs, pawn, BoundedRationalityReflection.BRControlCategory.Default);
			BoundedRationalityReflection.cachedBasic = BoundedRationalityReflection.IsKnownDirect(BoundedRationalityReflection.BRInfoCategory.Basic, pawn, BoundedRationalityReflection.BRControlCategory.Default);
			BoundedRationalityReflection.cachedArea = BoundedRationalityReflection.IsKnownDirect(BoundedRationalityReflection.BRInfoCategory.Basic, pawn, BoundedRationalityReflection.BRControlCategory.Control);
			BoundedRationalityReflection.cachedSkills = BoundedRationalityReflection.IsKnownDirect(BoundedRationalityReflection.BRInfoCategory.Skills, pawn, BoundedRationalityReflection.BRControlCategory.Default);
			BoundedRationalityReflection.cachedInfoCard = BoundedRationalityReflection.IsKnownDirect(BoundedRationalityReflection.BRInfoCategory.Meta, pawn, BoundedRationalityReflection.BRControlCategory.Control);
			BoundedRationalityReflection.cachedSkillKnown.Clear();
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002530 File Offset: 0x00000730
		[NullableContext(1)]
		private static bool IsKnownDirect(BoundedRationalityReflection.BRInfoCategory category, Pawn pawn, BoundedRationalityReflection.BRControlCategory control)
		{
			bool result;
			try
			{
				object categoryValue = Enum.ToObject(BoundedRationalityReflection.InfoCategoryType, (int)category);
				object controlValue = Enum.ToObject(BoundedRationalityReflection.ControlCategoryType, (int)control);
				object obj = BoundedRationalityReflection.PawnKnownMethod.Invoke(null, new object[]
				{
					categoryValue,
					pawn,
					controlValue
				});
				bool known;
				bool flag;
				if (obj is bool)
				{
					known = (bool)obj;
					flag = true;
				}
				else
				{
					flag = false;
				}
				result = (flag && known);
			}
			catch (Exception ex)
			{
				Log.WarningOnce("ASQBetterInspectPane: 调用 Bounded Rationality 信息判定失败，本次按已知处理。ex=" + ex.Message, 81752341);
				result = true;
			}
			return result;
		}

		// Token: 0x04000001 RID: 1
		[Nullable(1)]
		private const string ModPackageId = "Lakuna.BoundedRationality";

		// Token: 0x04000002 RID: 2
		[Nullable(1)]
		private const string KnowledgeUtilityTypeFullName = "Lakuna.BoundedRationality.Utility.KnowledgeUtility";

		// Token: 0x04000003 RID: 3
		private const int CacheIntervalFrames = 60;

		// Token: 0x04000004 RID: 4
		private static readonly bool ModActive = ModsConfig.IsActive("Lakuna.BoundedRationality");

		// Token: 0x04000005 RID: 5
		private static readonly MethodInfo PawnKnownMethod;

		// Token: 0x04000006 RID: 6
		private static readonly Type InfoCategoryType;

		// Token: 0x04000007 RID: 7
		private static readonly Type ControlCategoryType;

		// Token: 0x04000008 RID: 8
		private static readonly MethodInfo TraitKnownMethod;

		// Token: 0x04000009 RID: 9
		private static readonly MethodInfo SkillKnownMethod;

		// Token: 0x0400000A RID: 10
		private static Pawn cachedPawn;

		// Token: 0x0400000B RID: 11
		private static int cachedFrame = -1000;

		// Token: 0x0400000C RID: 12
		private static bool cachedHealth = true;

		// Token: 0x0400000D RID: 13
		private static bool cachedNeeds = true;

		// Token: 0x0400000E RID: 14
		private static bool cachedBasic = true;

		// Token: 0x0400000F RID: 15
		private static bool cachedArea = true;

		// Token: 0x04000010 RID: 16
		private static bool cachedSkills = true;

		// Token: 0x04000011 RID: 17
		private static bool cachedInfoCard = true;

		// Token: 0x04000012 RID: 18
		[Nullable(1)]
		private static readonly Dictionary<SkillRecord, bool> cachedSkillKnown = new Dictionary<SkillRecord, bool>();

		// Token: 0x0200001F RID: 31
		[NullableContext(0)]
		internal enum BRInfoCategory
		{
			// Token: 0x0400032D RID: 813
			Basic,
			// Token: 0x0400032E RID: 814
			Health,
			// Token: 0x0400032F RID: 815
			Needs,
			// Token: 0x04000330 RID: 816
			Gear,
			// Token: 0x04000331 RID: 817
			Skills,
			// Token: 0x04000332 RID: 818
			Traits,
			// Token: 0x04000333 RID: 819
			Abilities,
			// Token: 0x04000334 RID: 820
			Backstory,
			// Token: 0x04000335 RID: 821
			Social,
			// Token: 0x04000336 RID: 822
			Ideoligion,
			// Token: 0x04000337 RID: 823
			Personal,
			// Token: 0x04000338 RID: 824
			Meta
		}

		// Token: 0x02000020 RID: 32
		[NullableContext(0)]
		internal enum BRControlCategory
		{
			// Token: 0x0400033A RID: 826
			Default,
			// Token: 0x0400033B RID: 827
			Control,
			// Token: 0x0400033C RID: 828
			TextMote,
			// Token: 0x0400033D RID: 829
			Message,
			// Token: 0x0400033E RID: 830
			Letter,
			// Token: 0x0400033F RID: 831
			Alert
		}
	}
}
