using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000007 RID: 7
	[NullableContext(1)]
	[Nullable(0)]
	public static class InfoCardPlusReflection
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00002BC8 File Offset: 0x00000DC8
		static InfoCardPlusReflection()
		{
			if (!InfoCardPlusReflection.ModActive)
			{
				return;
			}
			InfoCardPlusReflection.BetterInfoUIModType = GenTypes.GetTypeInAnyAssembly("BetterInfoUI.BetterInfoUIMod", null);
			if (InfoCardPlusReflection.BetterInfoUIModType == null)
			{
				return;
			}
			InfoCardPlusReflection.SettingsProp = InfoCardPlusReflection.BetterInfoUIModType.GetProperty("Settings", BindingFlags.Static | BindingFlags.Public);
			Type typeInAnyAssembly = GenTypes.GetTypeInAnyAssembly("BetterInfoUI.BetterInfoUISettings", null);
			InfoCardPlusReflection.PinsField = ((typeInAnyAssembly != null) ? typeInAnyAssembly.GetField("Pins", BindingFlags.Instance | BindingFlags.Public) : null);
			InfoCardPlusReflection.StatSubjectType = GenTypes.GetTypeInAnyAssembly("BetterInfoUI.StatSubject", null);
			Type statSubjectType = InfoCardPlusReflection.StatSubjectType;
			InfoCardPlusReflection.ThingField = ((statSubjectType != null) ? statSubjectType.GetField("thing", BindingFlags.Instance | BindingFlags.Public) : null);
			Type statSubjectType2 = InfoCardPlusReflection.StatSubjectType;
			InfoCardPlusReflection.EntriesProp = ((statSubjectType2 != null) ? statSubjectType2.GetProperty("Entries", BindingFlags.Instance | BindingFlags.Public) : null);
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002CB4 File Offset: 0x00000EB4
		private static bool Ready
		{
			get
			{
				return InfoCardPlusReflection.ModActive && InfoCardPlusReflection.SettingsProp != null && InfoCardPlusReflection.PinsField != null && InfoCardPlusReflection.StatSubjectType != null && InfoCardPlusReflection.ThingField != null && InfoCardPlusReflection.EntriesProp != null;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002D09 File Offset: 0x00000F09
		internal static bool IsActive
		{
			get
			{
				return InfoCardPlusReflection.ModActive;
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002D10 File Offset: 0x00000F10
		internal static string GetPinnedText([Nullable(2)] ISelectable sel, out HashSet<StatDef> pinnedStats)
		{
			pinnedStats = InfoCardPlusReflection.cachedPinStats;
			if (InfoCardPlusReflection.Ready && MyModTemplateSettings.enabled && MyModTemplateSettings.enableInfoCardPlusPins)
			{
				Thing thing = sel as Thing;
				if (thing != null && (!(thing is Pawn) || (MyModTemplateSettings.enableExtraPawnText && MyModTemplateSettings.enableInfoCardPlusPinsPawn)))
				{
					Pawn brPawn = thing as Pawn;
					if (brPawn == null || BoundedRationalityReflection.IsInfoCardInfoKnown(brPawn))
					{
						if (InfoCardPlusReflection.cachedSel == sel && Time.frameCount - InfoCardPlusReflection.cachedCheckFrame < 30)
						{
							return InfoCardPlusReflection.cachedPinText;
						}
						InfoCardPlusReflection.cachedCheckFrame = Time.frameCount;
						try
						{
							if (InfoCardPlusReflection.cachedSettingsInstance == null)
							{
								object settingsInstance = InfoCardPlusReflection.SettingsProp.GetValue(null);
								if (settingsInstance == null)
								{
									InfoCardPlusReflection.ResetPinnedCache();
									return InfoCardPlusReflection.cachedPinText;
								}
								InfoCardPlusReflection.cachedSettingsInstance = settingsInstance;
							}
							HashSet<string> pins = InfoCardPlusReflection.PinsField.GetValue(InfoCardPlusReflection.cachedSettingsInstance) as HashSet<string>;
							if (pins == null || pins.Count == 0)
							{
								InfoCardPlusReflection.cachedPinText = "";
								InfoCardPlusReflection.cachedPinStats.Clear();
								InfoCardPlusReflection.cachedPinCount = -1;
								InfoCardPlusReflection.cachedPinHash = 0;
								if (InfoCardPlusReflection.cachedSel != sel)
								{
									InfoCardPlusReflection.cachedSel = sel;
									InfoCardPlusReflection.cachedSubject = null;
								}
								return InfoCardPlusReflection.cachedPinText;
							}
							if (InfoCardPlusReflection.cachedSel != sel || InfoCardPlusReflection.cachedSubject == null)
							{
								object subject = Activator.CreateInstance(InfoCardPlusReflection.StatSubjectType);
								if (subject == null)
								{
									InfoCardPlusReflection.ResetPinnedCache();
									return InfoCardPlusReflection.cachedPinText;
								}
								InfoCardPlusReflection.ThingField.SetValue(subject, thing);
								InfoCardPlusReflection.cachedSubject = subject;
								InfoCardPlusReflection.cachedSel = sel;
								InfoCardPlusReflection.cachedPinCount = -1;
								InfoCardPlusReflection.cachedPinHash = 0;
							}
							int pinCount = pins.Count;
							int pinHash = InfoCardPlusReflection.ComputePinsFingerprint(pins);
							if (pinCount == InfoCardPlusReflection.cachedPinCount && pinHash == InfoCardPlusReflection.cachedPinHash)
							{
								return InfoCardPlusReflection.cachedPinText;
							}
							IEnumerable entries = InfoCardPlusReflection.EntriesProp.GetValue(InfoCardPlusReflection.cachedSubject) as IEnumerable;
							if (entries == null)
							{
								InfoCardPlusReflection.ResetPinnedCache();
								return InfoCardPlusReflection.cachedPinText;
							}
							InfoCardPlusReflection.RebuildPinnedText(entries, pins);
							InfoCardPlusReflection.cachedPinCount = pinCount;
							InfoCardPlusReflection.cachedPinHash = pinHash;
						}
						catch (Exception ex)
						{
							Log.WarningOnce("ASQBetterInspectPane: 生成 Info Card Plus 收藏统计失败，已忽略。ex=" + ex.Message, 61802378);
							InfoCardPlusReflection.ResetPinnedCache();
						}
						return InfoCardPlusReflection.cachedPinText;
					}
				}
			}
			InfoCardPlusReflection.ResetPinnedCache();
			return InfoCardPlusReflection.cachedPinText;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002F38 File Offset: 0x00001138
		private static void RebuildPinnedText(IEnumerable entries, HashSet<string> pins)
		{
			bool highlight = MyModTemplateSettings.enableInfoCardPlusPinsHighlight;
			StringBuilder sb = new StringBuilder();
			InfoCardPlusReflection.cachedPinStats.Clear();
			foreach (object obj in entries)
			{
				StatDrawEntry entry = obj as StatDrawEntry;
				if (entry != null)
				{
					string label;
					string value;
					try
					{
						label = entry.LabelCap;
						value = entry.ValueString;
					}
					catch (Exception ex)
					{
						Log.WarningOnce("ASQBetterInspectPane: 读取 Info Card Plus 收藏统计失败，已忽略。ex=" + ex.Message, 61802377);
						continue;
					}
					if (!label.NullOrEmpty() && !value.NullOrEmpty())
					{
						string category = (entry.category != null) ? entry.category.defName : "?";
						if (pins.Contains(category + "/" + label))
						{
							if (entry.stat != null)
							{
								InfoCardPlusReflection.cachedPinStats.Add(entry.stat);
							}
							InfoCardPlusReflection.AppendLineTo(sb, (highlight ? "BetterInspectPane.InfoCardPlusPinnedLineHighlight" : "BetterInspectPane.InfoCardPlusPinnedLine").Translate(label, value).RawText);
						}
					}
				}
			}
			InfoCardPlusReflection.cachedPinText = sb.ToString();
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003088 File Offset: 0x00001288
		private static void DumpPawnCombatDebug(Thing thing, HashSet<string> pins, IEnumerable entries)
		{
			if (InfoCardPlusReflection.pawnCombatDumped || !pins.Contains("PawnCombat/远程 DPS"))
			{
				return;
			}
			InfoCardPlusReflection.pawnCombatDumped = true;
			StringBuilder stringBuilder = new StringBuilder("ASQDBG pawn=").Append(thing.LabelCap).Append(" def=");
			ThingDef def = thing.def;
			StringBuilder stringBuilder2 = stringBuilder.Append((def != null) ? def.defName : null).Append(" hasGun=");
			Pawn p = thing as Pawn;
			StringBuilder sb = stringBuilder2.Append((p != null && p.equipment != null && p.equipment.Primary != null) ? p.equipment.Primary.def.defName : "no/melee");
			sb.Append("\npins:");
			foreach (string pin in pins)
			{
				sb.Append(" [").Append(pin).Append(']');
			}
			sb.Append("\nentries:");
			foreach (object o in entries)
			{
				StatDrawEntry e = o as StatDrawEntry;
				if (e == null)
				{
					sb.Append("\n  <non-StatDrawEntry ").Append((o != null) ? o.GetType().Name : null).Append('>');
				}
				else
				{
					sb.Append("\n  ").Append((e.category != null) ? e.category.defName : "NULLCAT").Append(" | ").Append(e.LabelCap).Append(" | stat=").Append((e.stat != null) ? e.stat.defName : "null");
					if (e.stat != null && e.stat.defName.Contains("DPS"))
					{
						sb.Append(" | value=[").Append(InfoCardPlusReflection.DebugValueString(e)).Append(']');
					}
				}
			}
			sb.Append("\ncachedPinText=[").Append(InfoCardPlusReflection.cachedPinText).Append(']');
			Log.Warning(sb.ToString());
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000330C File Offset: 0x0000150C
		private static string DebugValueString(StatDrawEntry e)
		{
			string result;
			try
			{
				result = e.ValueString;
			}
			catch (Exception ex)
			{
				result = "EX:" + ex.GetType().Name + ":" + ex.Message;
			}
			return result;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003358 File Offset: 0x00001558
		private static int ComputePinsFingerprint(HashSet<string> pins)
		{
			int hash = 17;
			foreach (string pin in pins)
			{
				hash = hash * 31 + ((pin != null) ? pin.GetHashCode() : 0);
			}
			return hash;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000033B8 File Offset: 0x000015B8
		private static void ResetPinnedCache()
		{
			InfoCardPlusReflection.cachedPinText = "";
			InfoCardPlusReflection.cachedPinStats.Clear();
			InfoCardPlusReflection.cachedSel = null;
			InfoCardPlusReflection.cachedSubject = null;
			InfoCardPlusReflection.cachedPinCount = -1;
			InfoCardPlusReflection.cachedPinHash = 0;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000033E6 File Offset: 0x000015E6
		[NullableContext(2)]
		internal static bool IsPinnedStat(StatDef stat)
		{
			return stat != null && InfoCardPlusReflection.cachedPinStats.Contains(stat);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000033F8 File Offset: 0x000015F8
		private static void AppendLineTo(StringBuilder sb, string text)
		{
			if (sb.Length > 0)
			{
				sb.Append('\n');
			}
			sb.Append(text);
		}

		// Token: 0x0400002F RID: 47
		private const string ModPackageId = "kaamalauppias.infocardplus";

		// Token: 0x04000030 RID: 48
		private const string BetterInfoUIModTypeFullName = "BetterInfoUI.BetterInfoUIMod";

		// Token: 0x04000031 RID: 49
		private const string BetterInfoUISettingsTypeFullName = "BetterInfoUI.BetterInfoUISettings";

		// Token: 0x04000032 RID: 50
		private const string StatSubjectTypeFullName = "BetterInfoUI.StatSubject";

		// Token: 0x04000033 RID: 51
		private const int PinTextCacheIntervalFrames = 30;

		// Token: 0x04000034 RID: 52
		private static readonly bool ModActive = ModsConfig.IsActive("kaamalauppias.infocardplus");

		// Token: 0x04000035 RID: 53
		[Nullable(2)]
		private static readonly Type BetterInfoUIModType;

		// Token: 0x04000036 RID: 54
		[Nullable(2)]
		private static readonly PropertyInfo SettingsProp;

		// Token: 0x04000037 RID: 55
		[Nullable(2)]
		private static readonly FieldInfo PinsField;

		// Token: 0x04000038 RID: 56
		[Nullable(2)]
		private static readonly Type StatSubjectType;

		// Token: 0x04000039 RID: 57
		[Nullable(2)]
		private static readonly FieldInfo ThingField;

		// Token: 0x0400003A RID: 58
		[Nullable(2)]
		private static readonly PropertyInfo EntriesProp;

		// Token: 0x0400003B RID: 59
		[Nullable(2)]
		private static ISelectable cachedSel;

		// Token: 0x0400003C RID: 60
		private static int cachedCheckFrame = -1000;

		// Token: 0x0400003D RID: 61
		private static string cachedPinText = "";

		// Token: 0x0400003E RID: 62
		private static readonly HashSet<StatDef> cachedPinStats = new HashSet<StatDef>();

		// Token: 0x0400003F RID: 63
		[Nullable(2)]
		private static object cachedSettingsInstance;

		// Token: 0x04000040 RID: 64
		[Nullable(2)]
		private static object cachedSubject;

		// Token: 0x04000041 RID: 65
		private static int cachedPinCount = -1;

		// Token: 0x04000042 RID: 66
		private static int cachedPinHash;

		// Token: 0x04000043 RID: 67
		private static bool pawnCombatDumped;
	}
}
