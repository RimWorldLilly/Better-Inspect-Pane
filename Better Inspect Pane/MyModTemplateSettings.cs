using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000018 RID: 24
	[NullableContext(1)]
	[Nullable(0)]
	public class MyModTemplateSettings : ModSettings
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00011AB7 File Offset: 0x0000FCB7
		public static float EffectivePaneHeight
		{
			get
			{
				if (!MyModTemplateSettings.overrideInspectString || !MyModTemplateSettings.adaptivePaneHeight)
				{
					return MyModTemplateSettings.paneHeight;
				}
				return Mathf.Max(MyModTemplateSettings.paneHeight, MyModTemplateSettings.requiredPaneHeight);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00011ADC File Offset: 0x0000FCDC
		public static float CurrentEffectivePaneHeight
		{
			get
			{
				if (!InspectPanePatch.IsMultiSelectGridActive())
				{
					return MyModTemplateSettings.EffectivePaneHeight;
				}
				return MyModTemplateSettings.MultiSelectEffectiveMinHeight;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00011AF0 File Offset: 0x0000FCF0
		public static float EffectivePaneWidth
		{
			get
			{
				if (!MyModTemplateSettings.overrideInspectPane || !MyModTemplateSettings.adaptivePaneWidth)
				{
					return MyModTemplateSettings.paneWidth;
				}
				return Mathf.Max(MyModTemplateSettings.paneWidth, MyModTemplateSettings.requiredPaneWidth);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00011B15 File Offset: 0x0000FD15
		public static float MultiSelectEffectiveMinWidth
		{
			get
			{
				if (!MyModTemplateSettings.multiSelectOverrideMinWidth)
				{
					return MyModTemplateSettings.paneWidth;
				}
				return MyModTemplateSettings.multiSelectMinWidth;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00011B2C File Offset: 0x0000FD2C
		public static float MultiSelectEffectiveMinHeight
		{
			get
			{
				float baseH = MyModTemplateSettings.multiSelectOverrideMinHeight ? MyModTemplateSettings.multiSelectMinHeight : MyModTemplateSettings.paneHeight;
				if (!MyModTemplateSettings.multiSelectAdaptiveHeight)
				{
					return baseH;
				}
				return Mathf.Max(baseH, InspectPanePatch.MultiSelectGridRequiredPaneHeight());
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00011B61 File Offset: 0x0000FD61
		public static int CurrentSelectionLimit
		{
			get
			{
				if (!MyModTemplateSettings.enableSelectionLimitModify)
				{
					return 200;
				}
				return MyModTemplateSettings.selectionLimit;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00011B78 File Offset: 0x0000FD78
		public static int LayoutColumns
		{
			get
			{
				int result;
				switch (MyModTemplateSettings.layoutMode)
				{
				case MyModTemplateSettings.LayoutMode.Two:
					result = 2;
					break;
				case MyModTemplateSettings.LayoutMode.Three:
					result = 3;
					break;
				case MyModTemplateSettings.LayoutMode.Four:
					result = 4;
					break;
				default:
					result = 1;
					break;
				}
				return result;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00011BB0 File Offset: 0x0000FDB0
		public static int PawnLayoutColumns
		{
			get
			{
				int result;
				switch (MyModTemplateSettings.pawnLayoutMode)
				{
				case MyModTemplateSettings.LayoutMode.Two:
					result = 2;
					break;
				case MyModTemplateSettings.LayoutMode.Three:
					result = 3;
					break;
				case MyModTemplateSettings.LayoutMode.Four:
					result = 4;
					break;
				default:
					result = 1;
					break;
				}
				return result;
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00011BE8 File Offset: 0x0000FDE8
		private static void ResetColorsToDefault()
		{
			for (int i = 0; i < MyModTemplateSettings.AllColorSettings.Length; i++)
			{
				MyModTemplateSettings.AllColorSettings[i].set(MyModTemplateSettings.AllColorSettings[i].defaultValue);
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00011C2C File Offset: 0x0000FE2C
		public override void ExposeData()
		{
			base.ExposeData();
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enabled, "enabled", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enablePawns, "enablePawns", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enablePawnPolicyRow, "enablePawnPolicyRow", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.overrideInspectPane, "overrideInspectPane", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableMultiSelectGrid, "enableMultiSelectGrid", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableMultiSelectGridZones, "enableMultiSelectGridZones", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableMultiSelectGridWorldObjects, "enableMultiSelectGridWorldObjects", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.multiSelectGridCellSize, "multiSelectGridCellSize", 48f, false);
			Scribe_Values.Look<int>(ref MyModTemplateSettings.multiSelectGridRows, "multiSelectGridRows", 2, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.multiSelectGridBackgroundExact, "multiSelectGridBackgroundExact", false, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.multiSelectCellGap, "multiSelectCellGap", 4f, false);
			Scribe_Values.Look<int>(ref MyModTemplateSettings.multiSelectCellBorderWidth, "multiSelectCellBorderWidth", 1, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.multiSelectCellBorderColor, "multiSelectCellBorderColor", MyModTemplateSettings.DefaultMultiSelectBorderColor);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.multiSelectCountAbbreviation, "multiSelectCountAbbreviation", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.multiSelectBadgeShowX, "multiSelectBadgeShowX", true, false);
			Scribe_Values.Look<int>(ref MyModTemplateSettings.multiSelectBadgeFontSize, "multiSelectBadgeFontSize", 11, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.multiSelectBadgeScale, "multiSelectBadgeScale", 1f, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.useShiftKeyForMultiSelect, "useShiftKeyForMultiSelect", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.useCtrlKeyForMultiCancel, "useCtrlKeyForMultiCancel", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.expandSingleGroupPawn, "expandSingleGroupPawn", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.expandSingleGroupNonPawn, "expandSingleGroupNonPawn", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.expandSingleGroupNonThing, "expandSingleGroupNonThing", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableMultiSelectHealthBar, "enableMultiSelectHealthBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.multiSelectHealthBarHeight, "multiSelectHealthBarHeight", 3f, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.hideMultiSelectFullHealthBarPawn, "hideMultiSelectFullHealthBarPawn", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.hideMultiSelectFullHealthBarNonPawn, "hideMultiSelectFullHealthBarNonPawn", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.useHealthBackgroundInsteadOfBar, "useHealthBackgroundInsteadOfBar", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.invertHealthBackground, "invertHealthBackground", true, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.healthBackgroundColor, "healthBackgroundColor", MyModTemplateSettings.DefaultHealthBackgroundColor);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableMultiSelectMapIndicator, "enableMultiSelectMapIndicator", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.multiSelectOverrideMinWidth, "multiSelectOverrideMinWidth", false, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.multiSelectMinWidth, "multiSelectMinWidth", 432f, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.multiSelectOverrideMinHeight, "multiSelectOverrideMinHeight", false, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.multiSelectMinHeight, "multiSelectMinHeight", 170f, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.multiSelectAdaptiveHeight, "multiSelectAdaptiveHeight", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableSelectionLimitModify, "enableSelectionLimitModify", false, false);
			Scribe_Values.Look<int>(ref MyModTemplateSettings.selectionLimit, "selectionLimit", 200, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableImprovedShiftSelection, "enableImprovedShiftSelection", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableCtrlSelection, "enableCtrlSelection", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableDragBoxPreview, "enableDragBoxPreview", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.dragBoxPreviewShowCount, "dragBoxPreviewShowCount", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.rememberOpenTab, "rememberOpenTab", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableEscQuickClose, "enableEscQuickClose", false, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.paneMargin, "paneMargin", 8f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.paneBottomMargin, "paneBottomMargin", 0f, false);
			Scribe_Values.Look<int>(ref MyModTemplateSettings.titleFontSize, "titleFontSize", 23, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnShowFullName, "pawnShowFullName", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnTitleRelationColor, "pawnTitleRelationColor", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnShowExtraButtons, "pawnShowExtraButtons", true, false);
			Scribe_Values.Look<int>(ref MyModTemplateSettings.pawnTitleFontSize, "pawnTitleFontSize", 23, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnBarTooltips, "pawnBarTooltips", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enablePawnJobArea, "enablePawnJobArea", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnJobShowNext, "pawnJobShowNext", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnJobReserveNextHeight, "pawnJobReserveNextHeight", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnJobAreaBelowInspectText, "pawnJobBelowInspectText", true, false);
			Scribe_Values.Look<int>(ref MyModTemplateSettings.pawnJobFontSize, "pawnJobFontSize", 14, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.pawnJobLineGap, "pawnJobLineGap", 0f, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnJobShowForAllies, "pawnJobShowForAllies", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnJobShowForEnemies, "pawnJobShowForEnemies", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnShowSkills, "pawnShowSkills", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnSkillSplitColumns, "pawnSkillSplitLayout", false, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.pawnSkillSplitRatio, "pawnSkillSplitRatio", 0.5f, false);
			Scribe_Values.Look<MyModTemplateSettings.PawnSkillColumns>(ref MyModTemplateSettings.pawnSkillColumns, "pawnSkillColumns", MyModTemplateSettings.PawnSkillColumns.Six, false);
			Scribe_Values.Look<int>(ref MyModTemplateSettings.pawnSkillFontSize, "pawnSkillFontSize", 12, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnSkillUseTinyFont, "pawnSkillUseTinyFont", false, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.pawnSkillBarHeight, "pawnSkillBarHeight", 13f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.pawnSkillColumnGap, "pawnSkillColumnGap", 1f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.pawnSkillRowGap, "pawnSkillRowGap", 1f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.pawnSkillSpacing, "pawnSkillSpacing", 2f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.pawnSkillColor, "pawnSkillColor", MyModTemplateSettings.DefaultSkillColor);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnSkillWhiteFont, "pawnSkillWhiteFont", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnSkillTotalProgress, "pawnSkillTotalProgress", false, false);
			Scribe_Values.Look<MyModTemplateSettings.SkillPassionStyle>(ref MyModTemplateSettings.pawnSkillPassionStyle, "pawnSkillPassionStyle", MyModTemplateSettings.SkillPassionStyle.Text, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnSkillPassionIconAfterName, "pawnSkillPassionIconAfterName", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnSkillPlainText, "pawnSkillPlainText", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnSkillShowProgressText, "pawnSkillShowProgressText", false, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.defaultBarHeight, "defaultBarHeight", 14f, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.showSeparators, "showSeparators", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.separatorHeight, "separatorHeight", 1f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.rowSpacing, "rowSpacing", 3f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.labelWidth, "labelWidth", 64f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.valueWidth, "valueWidth", 80f, false);
			Scribe_Values.Look<MyModTemplateSettings.LabelStyle>(ref MyModTemplateSettings.labelStyle, "labelStyle", MyModTemplateSettings.LabelStyle.Embedded, false);
			Scribe_Values.Look<MyModTemplateSettings.BarValueStyle>(ref MyModTemplateSettings.barValueStyle, "barValueStyle", MyModTemplateSettings.BarValueStyle.Embedded, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.embedInsetLabel, "embedInsetLabel", 4f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.embedInsetValue, "embedInsetValue", 4f, false);
			Scribe_Values.Look<int>(ref MyModTemplateSettings.labelFontSize, "labelFontSize", 14, false);
			Scribe_Values.Look<int>(ref MyModTemplateSettings.valueFontSize, "valueFontSize", 14, false);
			Scribe_Values.Look<int>(ref MyModTemplateSettings.infoFontSize, "infoFontSize", 14, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.barUseTinyFont, "barUseTinyFont", false, false);
			Scribe_Values.Look<int>(ref MyModTemplateSettings.policyRowFontSize, "policyRowFontSize", 14, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnPolicyRowUseTinyFont, "pawnPolicyRowUseTinyFont", false, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.policyRowHeight, "policyRowHeight", 16f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.paneWidth, "paneWidth", 432f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.paneHeight, "paneHeight", 170f, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.adaptivePaneWidth, "adaptivePaneWidth", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.overrideInspectString, "overrideInspectString", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.adaptivePaneHeight, "adaptivePaneHeight", true, false);
			Scribe_Values.Look<MyModTemplateSettings.LayoutMode>(ref MyModTemplateSettings.layoutMode, "layoutMode", MyModTemplateSettings.LayoutMode.Single, false);
			bool legacyTwoColumnLayout = false;
			Scribe_Values.Look<bool>(ref legacyTwoColumnLayout, "twoColumnLayout", false, false);
			if (legacyTwoColumnLayout && MyModTemplateSettings.layoutMode == MyModTemplateSettings.LayoutMode.Single)
			{
				MyModTemplateSettings.layoutMode = MyModTemplateSettings.LayoutMode.Two;
			}
			Scribe_Values.Look<float>(ref MyModTemplateSettings.columnGap, "columnGap", 4f, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.evenSplitTwoBarRows, "evenSplitTwoBarRows", false, false);
			Scribe_Values.Look<MyModTemplateSettings.LayoutMode>(ref MyModTemplateSettings.pawnLayoutMode, "pawnLayoutMode", MyModTemplateSettings.LayoutMode.Two, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.pawnColumnGap, "pawnColumnGap", 4f, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.pawnEvenSplitTwoBarRows, "pawnEvenSplitTwoBarRows", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableEaseEffect, "enableEaseEffect", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.easeSpeed, "easeSpeed", 0.2f, false);
			Scribe_Values.Look<MyModTemplateSettings.EasingStyle>(ref MyModTemplateSettings.easingStyle, "easingStyle", MyModTemplateSettings.EasingStyle.Linear, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.healthBarHeightOffset, "healthBarHeightOffset", 2f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.healthFontScale, "healthFontScale", 1f, false);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.healthBarSpan, "healthBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.healthValueStyle, "healthValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.showInfiniteDurabilityBar, "showInfiniteDurabilityBar", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableShieldBar, "enableShieldBar", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.autoHideShieldAtZero, "autoHideShieldAtZero", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.shieldBarHeightOffset, "shieldBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.shieldFontScale, "shieldFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.shieldColor, "shieldColor", MyModTemplateSettings.DefaultShieldColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.shieldBarSpan, "shieldBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.shieldValueStyle, "shieldValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableAmmoBar, "enableAmmoBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.ammoBarHeightOffset, "ammoBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.ammoFontScale, "ammoFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.ammoColor, "ammoColor", MyModTemplateSettings.DefaultAmmoColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.ammoBarSpan, "ammoBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.ammoValueStyle, "ammoValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableFreshnessBar, "enableFreshnessBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.freshnessBarHeightOffset, "freshnessBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.freshnessFontScale, "freshnessFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.freshnessColor, "freshnessColor", MyModTemplateSettings.DefaultFreshnessColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.freshnessBarSpan, "freshnessBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.freshnessValueStyle, "freshnessValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableWorkBar, "enableWorkBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.workBarHeightOffset, "workBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.workFontScale, "workFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.workColor, "workColor", MyModTemplateSettings.DefaultWorkColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.workBarSpan, "workBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.workValueStyle, "workValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableGrowthBar, "enableGrowthBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.growthBarHeightOffset, "growthBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.growthFontScale, "growthFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.growthColor, "growthColor", MyModTemplateSettings.DefaultGrowthColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.growthBarSpan, "growthBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.growthValueStyle, "growthValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableResearchBar, "enableResearchBar", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.autoHideResearchAtHundred, "autoHideResearchAtHundred", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.researchBarHeightOffset, "researchBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.researchFontScale, "researchFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.researchColor, "researchColor", MyModTemplateSettings.DefaultResearchColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.researchBarSpan, "researchBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.researchValueStyle, "researchValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableWorldObjects, "enableWorldObjects", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableTimeRemainingBar, "enableTimeRemainingBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.timeRemainingBarHeightOffset, "timeRemainingBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.timeRemainingFontScale, "timeRemainingFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.timeRemainingColor, "timeRemainingColor", MyModTemplateSettings.DefaultTimeRemainingColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.timeRemainingBarSpan, "timeRemainingBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.timeRemainingValueStyle, "timeRemainingValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableFactionRelationBar, "enableFactionRelationBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.factionRelationBarHeightOffset, "factionRelationBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.factionRelationFontScale, "factionRelationFontScale", 1f, false);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.factionRelationBarSpan, "factionRelationBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.factionRelationValueStyle, "factionRelationValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.showRelationThresholdMarker, "showRelationThresholdMarker", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableStrengthBar, "enableStrengthBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.strengthBarHeightOffset, "strengthBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.strengthFontScale, "strengthFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.strengthColor, "strengthColor", MyModTemplateSettings.DefaultStrengthColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.strengthBarSpan, "strengthBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.strengthValueStyle, "strengthValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableZones, "enableZones", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableGrowingBar, "enableGrowingBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.growingBarHeightOffset, "growingBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.growingFontScale, "growingFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.growingColor, "growingColor", MyModTemplateSettings.DefaultGrowingColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.growingBarSpan, "growingBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.growingValueStyle, "growingValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableZoneGrowthBar, "enableZoneGrowthBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.zoneGrowthBarHeightOffset, "zoneGrowthBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.zoneGrowthFontScale, "zoneGrowthFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.zoneGrowthColor, "zoneGrowthColor", MyModTemplateSettings.DefaultZoneGrowthColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.zoneGrowthBarSpan, "zoneGrowthBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.zoneGrowthValueStyle, "zoneGrowthValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableStorageBar, "enableStorageBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.storageBarHeightOffset, "storageBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.storageFontScale, "storageFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.storageColor, "storageColor", MyModTemplateSettings.DefaultStorageColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.storageBarSpan, "storageBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.storageValueStyle, "storageValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableFishingBar, "enableFishingBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.fishingBarHeightOffset, "fishingBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.fishingFontScale, "fishingFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.fishingColor, "fishingColor", MyModTemplateSettings.DefaultFishingColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.fishingBarSpan, "fishingBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.fishingValueStyle, "fishingValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.showFishingTargetPctMarker, "showFishingTargetPctMarker", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableBatteryBar, "enableBatteryBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.batteryBarHeightOffset, "batteryBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.batteryFontScale, "batteryFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.batteryColor, "batteryColor", MyModTemplateSettings.DefaultBatteryColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.batteryBarSpan, "batteryBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.batteryValueStyle, "batteryValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enablePowerGridBar, "enablePowerGridBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.powerGridBarHeightOffset, "powerGridBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.powerGridFontScale, "powerGridFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.powerGridColor, "powerGridColor", MyModTemplateSettings.DefaultPowerGridColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.powerGridBarSpan, "powerGridBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.powerGridValueStyle, "powerGridValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableMaintenanceBar, "enableMaintenanceBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.maintenanceBarHeightOffset, "maintenanceBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.maintenanceFontScale, "maintenanceFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.maintenanceColor, "maintenanceColor", MyModTemplateSettings.DefaultMaintenanceColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.maintenanceBarSpan, "maintenanceBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.maintenanceValueStyle, "maintenanceValueStyle", MyModTemplateSettings.ValueDisplayStyle.PercentTwoDecimals, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.useResourceColor, "useResourceColor", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enablePipeNetBar, "enablePipeNetBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.pipeNetBarHeightOffset, "pipeNetBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.pipeNetFontScale, "pipeNetFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.pipeNetColor, "pipeNetColor", MyModTemplateSettings.DefaultPipeNetColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.pipeNetBarSpan, "pipeNetBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.pipeNetValueStyle, "pipeNetValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableCooldownBar, "enableCooldownBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.cooldownBarHeightOffset, "cooldownBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.cooldownFontScale, "cooldownFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.cooldownColor, "cooldownColor", MyModTemplateSettings.DefaultCooldownColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.cooldownBarSpan, "cooldownBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.cooldownValueStyle, "cooldownValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.invertCooldownFill, "invertCooldownFill", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.autoHideCooldownAtHundred, "autoHideCooldownAtHundred", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.minCooldownSeconds, "minCooldownSeconds", 3f, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableChargeBar, "enableChargeBar", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.autoHideChargeAtHundred, "autoHideChargeAtHundred", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.chargeBarHeightOffset, "chargeBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.chargeFontScale, "chargeFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.chargeColor, "chargeColor", MyModTemplateSettings.DefaultChargeColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.chargeBarSpan, "chargeBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.chargeValueStyle, "chargeValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.pawnHealthBarHeightOffset, "pawnHealthBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.pawnHealthFontScale, "pawnHealthFontScale", 1f, false);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.pawnHealthBarSpan, "pawnHealthBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.pawnHealthValueStyle, "pawnHealthValueStyle", MyModTemplateSettings.ValueDisplayStyle.Percent, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableBloodBar, "enableBloodBar", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.autoHideBloodAtFull, "autoHideBloodAtFull", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.bloodBarHeightOffset, "bloodBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.bloodFontScale, "bloodFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.bloodColor, "bloodColor", MyModTemplateSettings.DefaultBloodColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.bloodBarSpan, "bloodBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.bloodValueStyle, "bloodValueStyle", MyModTemplateSettings.ValueDisplayStyle.Numeric, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableMoodBar, "enableMoodBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.moodBarHeightOffset, "moodBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.moodFontScale, "moodFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.moodColor, "moodColor", MyModTemplateSettings.DefaultMoodColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.moodBarSpan, "moodBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.moodValueStyle, "moodValueStyle", MyModTemplateSettings.ValueDisplayStyle.Percent, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableFoodBar, "enableFoodBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.foodBarHeightOffset, "foodBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.foodFontScale, "foodFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.foodColor, "foodColor", MyModTemplateSettings.DefaultFoodColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.foodBarSpan, "foodBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.foodValueStyle, "foodValueStyle", MyModTemplateSettings.ValueDisplayStyle.Percent, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableRestBar, "enableRestBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.restBarHeightOffset, "restBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.restFontScale, "restFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.restColor, "restColor", MyModTemplateSettings.DefaultRestColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.restBarSpan, "restBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.restValueStyle, "restValueStyle", MyModTemplateSettings.ValueDisplayStyle.Percent, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableJoyBar, "enableJoyBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.joyBarHeightOffset, "joyBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.joyFontScale, "joyFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.joyColor, "joyColor", MyModTemplateSettings.DefaultJoyColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.joyBarSpan, "joyBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.joyValueStyle, "joyValueStyle", MyModTemplateSettings.ValueDisplayStyle.Percent, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableMechEnergyBar, "enableMechEnergyBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.mechEnergyBarHeightOffset, "mechEnergyBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.mechEnergyFontScale, "mechEnergyFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.mechEnergyColor, "mechEnergyColor", MyModTemplateSettings.DefaultMechEnergyColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.mechEnergyBarSpan, "mechEnergyBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.mechEnergyValueStyle, "mechEnergyValueStyle", MyModTemplateSettings.ValueDisplayStyle.Percent, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableMilkBar, "enableMilkBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.milkBarHeightOffset, "milkBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.milkFontScale, "milkFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.milkColor, "milkColor", MyModTemplateSettings.DefaultMilkColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.milkBarSpan, "milkBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.milkValueStyle, "milkValueStyle", MyModTemplateSettings.ValueDisplayStyle.Percent, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableWoolBar, "enableWoolBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.woolBarHeightOffset, "woolBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.woolFontScale, "woolFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.woolColor, "woolColor", MyModTemplateSettings.DefaultWoolColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.woolBarSpan, "woolBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.woolValueStyle, "woolValueStyle", MyModTemplateSettings.ValueDisplayStyle.Percent, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableBreedingBar, "enableBreedingBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.breedingBarHeightOffset, "breedingBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.breedingFontScale, "breedingFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.breedingColor, "breedingColor", MyModTemplateSettings.DefaultBreedingColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.breedingBarSpan, "breedingBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.breedingValueStyle, "breedingValueStyle", MyModTemplateSettings.ValueDisplayStyle.Percent, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enablePainBar, "enablePainBar", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.autoHidePainAtZero, "autoHidePainAtZero", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.invertPainFill, "invertPainFill", false, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.painBarHeightOffset, "painBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.painFontScale, "painFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.painColor, "painColor", MyModTemplateSettings.DefaultPainColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.painBarSpan, "painBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.painValueStyle, "painValueStyle", MyModTemplateSettings.ValueDisplayStyle.Percent, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableBladderBar, "enableBladderBar", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.invertBladderFill, "invertBladderFill", false, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.bladderBarHeightOffset, "bladderBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.bladderFontScale, "bladderFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.bladderColor, "bladderColor", MyModTemplateSettings.DefaultBladderColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.bladderBarSpan, "bladderBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.bladderValueStyle, "bladderValueStyle", MyModTemplateSettings.ValueDisplayStyle.Percent, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableHygieneBar, "enableHygieneBar", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.hygieneBarHeightOffset, "hygieneBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.hygieneFontScale, "hygieneFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.hygieneColor, "hygieneColor", MyModTemplateSettings.DefaultHygieneColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.hygieneBarSpan, "hygieneBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.hygieneValueStyle, "hygieneValueStyle", MyModTemplateSettings.ValueDisplayStyle.Percent, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableThirstBar, "enableThirstBar", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.invertThirstFill, "invertThirstFill", false, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.thirstBarHeightOffset, "thirstBarHeightOffset", 0f, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.thirstFontScale, "thirstFontScale", 1f, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.thirstColor, "thirstColor", MyModTemplateSettings.DefaultThirstColor);
			Scribe_Values.Look<MyModTemplateSettings.BarSpan>(ref MyModTemplateSettings.thirstBarSpan, "thirstBarSpan", MyModTemplateSettings.BarSpan.Column, false);
			Scribe_Values.Look<MyModTemplateSettings.ValueDisplayStyle>(ref MyModTemplateSettings.thirstValueStyle, "thirstValueStyle", MyModTemplateSettings.ValueDisplayStyle.Percent, false);
			Scribe_Collections.Look<MyModTemplateSettings.BarType>(ref MyModTemplateSettings.mainBarOrder, "mainBarOrder", LookMode.Value, Array.Empty<object>());
			if (MyModTemplateSettings.mainBarOrder == null)
			{
				MyModTemplateSettings.mainBarOrder = new List<MyModTemplateSettings.BarType>();
			}
			Scribe_Collections.Look<MyModTemplateSettings.BarType>(ref MyModTemplateSettings.worldObjectBarOrder, "worldObjectBarOrder", LookMode.Value, Array.Empty<object>());
			if (MyModTemplateSettings.worldObjectBarOrder == null)
			{
				MyModTemplateSettings.worldObjectBarOrder = new List<MyModTemplateSettings.BarType>();
			}
			Scribe_Collections.Look<MyModTemplateSettings.BarType>(ref MyModTemplateSettings.zoneBarOrder, "zoneBarOrder", LookMode.Value, Array.Empty<object>());
			if (MyModTemplateSettings.zoneBarOrder == null)
			{
				MyModTemplateSettings.zoneBarOrder = new List<MyModTemplateSettings.BarType>();
			}
			Scribe_Collections.Look<MyModTemplateSettings.BarType>(ref MyModTemplateSettings.pawnBarOrder, "pawnBarOrder", LookMode.Value, Array.Empty<object>());
			if (MyModTemplateSettings.pawnBarOrder == null)
			{
				MyModTemplateSettings.pawnBarOrder = new List<MyModTemplateSettings.BarType>();
			}
			MyModTemplateSettings.EnsureOrderListValid(MyModTemplateSettings.mainBarOrder, MyModTemplateSettings.DefaultMainBarOrder);
			MyModTemplateSettings.EnsureOrderListValid(MyModTemplateSettings.worldObjectBarOrder, MyModTemplateSettings.DefaultWorldObjectBarOrder);
			MyModTemplateSettings.EnsureOrderListValid(MyModTemplateSettings.zoneBarOrder, MyModTemplateSettings.DefaultZoneBarOrder);
			MyModTemplateSettings.EnsureOrderListValid(MyModTemplateSettings.pawnBarOrder, MyModTemplateSettings.DefaultPawnBarOrder);
			Scribe_Collections.Look<MyModTemplateSettings.BarType>(ref MyModTemplateSettings.barWhiteFont, "barWhiteFont", LookMode.Value);
			MyModTemplateSettings.EnsureWhiteFontReady();
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableThresholdMarkers, "enableThresholdMarkers", true, false);
			Scribe_Values.Look<float>(ref MyModTemplateSettings.thresholdMarkerHeight, "thresholdMarkerHeight", 3f, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExplosiveThreshold, "enableExplosiveThreshold", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.thinExplosiveMarker, "thinExplosiveMarker", false, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.explosiveColor, "explosiveColor", MyModTemplateSettings.DefaultExplosiveColor);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraNormalObjectText, "enableExtraNormalObjectText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraFactionText, "enableExtraFactionText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.hideFactionPlayerText, "hideFactionPlayerText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.hideFactionNoneText, "hideFactionNoneText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraNaturalGoodwillText, "enableExtraNaturalGoodwillText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraFactionDefLabelText, "enableExtraFactionDefLabelText", false, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraMarketValueText, "enableExtraMarketValueText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraWeaponText, "enableExtraWeaponText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraWeaponDamageText, "enableExtraWeaponDamageText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraWeaponRangeText, "enableExtraWeaponRangeText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraWeaponCooldownText, "enableExtraWeaponCooldownText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraWeaponDpsText, "enableExtraWeaponDpsText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraWeaponArmorPenText, "enableExtraWeaponArmorPenText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraApparelText, "enableExtraApparelText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraApparelLayerText, "enableExtraApparelLayerText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraApparelSharpArmorText, "enableExtraApparelSharpArmorText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraApparelBluntArmorText, "enableExtraApparelBluntArmorText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraApparelHeatArmorText, "enableExtraApparelHeatArmorText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraNutritionText, "enableExtraNutritionText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraBeautyText, "enableExtraBeautyText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraComfortText, "enableExtraComfortText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraCeHeightText, "enableExtraCeHeightText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraPawnText, "enableExtraPawnText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraPawnTraitText, "enableExtraPawnTraitText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraButcherText, "enableExtraButcherText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraCeHeightPawnText, "enableExtraCeHeightPawnText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableExtraMapTileText, "enableExtraMapTileText", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableInfoCardPlusPins, "enableInfoCardPlusPins", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableInfoCardPlusPinsPawn, "enableInfoCardPlusPinsPawn", true, false);
			Scribe_Values.Look<bool>(ref MyModTemplateSettings.enableInfoCardPlusPinsHighlight, "enableInfoCardPlusPinsHighlight", true, false);
			Scribe_Values.Look<MyModTemplateSettings.InfoCardPlusPinnedPosition>(ref MyModTemplateSettings.infoCardPlusPinnedPosition, "infoCardPlusPinnedPosition", MyModTemplateSettings.InfoCardPlusPinnedPosition.Before, false);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.fullColor, "fullColor", MyModTemplateSettings.DefaultFullColor);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.midColor, "midColor", MyModTemplateSettings.DefaultMidColor);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.lowColor, "lowColor", MyModTemplateSettings.DefaultLowColor);
			MyModTemplateSettings.LookColor(ref MyModTemplateSettings.emptyColor, "emptyColor", MyModTemplateSettings.DefaultEmptyColor);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0001376C File Offset: 0x0001196C
		private static void LookColor(ref Color color, string label, Color defaultColor)
		{
			string text = "#" + ColorUtility.ToHtmlStringRGBA(color);
			Scribe_Values.Look<string>(ref text, label, "#" + ColorUtility.ToHtmlStringRGBA(defaultColor), false);
			Color parsed;
			if (ColorUtility.TryParseHtmlString(text, out parsed))
			{
				color = parsed;
				return;
			}
			color = defaultColor;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000137C4 File Offset: 0x000119C4
		public void DoSettingsWindowContents(Rect inRect)
		{
			float tabHeight = 32f;
			MyModTemplateSettings.DoPageTabs(new Rect(inRect.x, inRect.y + tabHeight, inRect.width, tabHeight));
			Rect contentRect = new Rect(inRect.x, inRect.y + tabHeight + 6f, inRect.width, inRect.height - tabHeight - 6f);
			switch (MyModTemplateSettings.currentPage)
			{
			case MyModTemplateSettings.SettingsPage.General:
				this.DoGeneralPage(contentRect);
				return;
			case MyModTemplateSettings.SettingsPage.Bars:
				this.DoBarsPage(contentRect);
				return;
			case MyModTemplateSettings.SettingsPage.MultiSelect:
				this.DoMultiSelectPage(contentRect);
				return;
			case MyModTemplateSettings.SettingsPage.Colors:
				this.DoColorsPage(contentRect);
				return;
			case MyModTemplateSettings.SettingsPage.Effects:
				this.DoEffectsPage(contentRect);
				return;
			default:
				return;
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00013874 File Offset: 0x00011A74
		private static void DoPageTabs(Rect baseRect)
		{
			string[] labels = new string[]
			{
				"BetterInspectPane.PageGeneral".Translate(),
				"BetterInspectPane.PageBars".Translate(),
				"BetterInspectPane.PageMultiSelect".Translate(),
				"BetterInspectPane.PageColors".Translate(),
				"BetterInspectPane.PageEffects".Translate()
			};
			List<TabRecord> tabs = new List<TabRecord>(labels.Length);
			for (int i = 0; i < labels.Length; i++)
			{
				MyModTemplateSettings.SettingsPage page = (MyModTemplateSettings.SettingsPage)i;
				tabs.Add(new TabRecord(labels[i], delegate()
				{
					MyModTemplateSettings.currentPage = page;
				}, () => MyModTemplateSettings.currentPage == page));
			}
			TabDrawer.DrawTabs<TabRecord>(baseRect, tabs, 200f);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0001393C File Offset: 0x00011B3C
		private static Rect BeginPageScroll(Rect inRect, MyModTemplateSettings.SettingsPage page, out float x, out float y, out float width)
		{
			x = 0f;
			y = 4f;
			Rect viewRect = new Rect(0f, 0f, inRect.width - 16f, MyModTemplateSettings.pageContentHeights[(int)page]);
			Widgets.BeginScrollView(inRect, ref MyModTemplateSettings.pageScrollPositions[(int)page], viewRect, true);
			width = viewRect.width;
			return viewRect;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0001399A File Offset: 0x00011B9A
		private static void EndPageScroll(MyModTemplateSettings.SettingsPage page, float contentBottomY)
		{
			MyModTemplateSettings.pageContentHeights[(int)page] = contentBottomY + 26f;
			Widgets.EndScrollView();
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000139B0 File Offset: 0x00011BB0
		private void DoGeneralPage(Rect inRect)
		{
			float x;
			float y;
			float width;
			MyModTemplateSettings.BeginPageScroll(inRect, MyModTemplateSettings.SettingsPage.General, out x, out y, out width);
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.EnableRedraw".Translate(), ref MyModTemplateSettings.enabled, false, null, null, false, false);
			y += 26f;
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.OverrideInspectPane".Translate(), ref MyModTemplateSettings.overrideInspectPane, false, null, null, false, false);
			y += 26f;
			if (MyModTemplateSettings.overrideInspectPane)
			{
				MyModTemplateSettings.paneMargin = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), MyModTemplateSettings.paneMargin, 0f, 30f, false, "BetterInspectPane.PaneMargin".Translate(Mathf.RoundToInt(MyModTemplateSettings.paneMargin)), null, null, 1f);
				y += 42f;
				MyModTemplateSettings.paneBottomMargin = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), MyModTemplateSettings.paneBottomMargin, 0f, 30f, false, "BetterInspectPane.PaneBottomMargin".Translate(Mathf.RoundToInt(MyModTemplateSettings.paneBottomMargin)), null, null, 1f);
				y += 42f;
				MyModTemplateSettings.titleFontSize = Mathf.RoundToInt(MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), (float)MyModTemplateSettings.titleFontSize, 8f, 32f, false, "BetterInspectPane.TitleFontSize".Translate(MyModTemplateSettings.titleFontSize), null, null, 1f));
				y += 42f;
			}
			y += 4f;
			Rect rect = new Rect(x, y, width, 24f);
			Widgets.CheckboxLabeled(rect, "BetterInspectPane.EnablePawns".Translate(), ref MyModTemplateSettings.enablePawns, false, null, null, false, false);
			TooltipHandler.TipRegion(rect, "BetterInspectPane.EnablePawns_Tip".Translate());
			y += 26f;
			if (MyModTemplateSettings.enablePawns && MyModTemplateSettings.overrideInspectPane)
			{
				float indent = 20f;
				MyModTemplateSettings.pawnTitleFontSize = Mathf.RoundToInt(MyModTemplateSettings.HorizontalSlider(new Rect(x + indent, y, width - indent, 40f), (float)MyModTemplateSettings.pawnTitleFontSize, 8f, 32f, false, "BetterInspectPane.PawnTitleFontSize".Translate(MyModTemplateSettings.pawnTitleFontSize), null, null, 1f));
				y += 42f;
				Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.PawnShowFullName".Translate(), ref MyModTemplateSettings.pawnShowFullName, false, null, null, false, false);
				y += 26f;
				Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.PawnTitleRelationColor".Translate(), ref MyModTemplateSettings.pawnTitleRelationColor, false, null, null, false, false);
				y += 26f;
				Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.PawnShowExtraButtons".Translate(), ref MyModTemplateSettings.pawnShowExtraButtons, false, null, null, false, false);
				y += 26f;
			}
			MyModTemplateSettings.infoFontSize = Mathf.RoundToInt(MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), (float)MyModTemplateSettings.infoFontSize, 8f, 24f, false, "BetterInspectPane.InfoFontSize".Translate(MyModTemplateSettings.infoFontSize), null, null, 1f));
			y += 42f;
			MyModTemplateSettings.paneWidth = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), MyModTemplateSettings.paneWidth, 432f, 800f, false, "BetterInspectPane.PaneWidth".Translate(Mathf.RoundToInt(MyModTemplateSettings.paneWidth)), null, null, 1f);
			y += 42f;
			MyModTemplateSettings.paneHeight = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), MyModTemplateSettings.paneHeight, 165f, 600f, false, "BetterInspectPane.PaneHeight".Translate(Mathf.RoundToInt(MyModTemplateSettings.paneHeight)), null, null, 1f);
			y += 42f;
			if (MyModTemplateSettings.overrideInspectPane)
			{
				Rect rect2 = new Rect(x, y, width, 24f);
				Widgets.CheckboxLabeled(rect2, "BetterInspectPane.AdaptivePaneWidth".Translate(), ref MyModTemplateSettings.adaptivePaneWidth, false, null, null, false, false);
				TooltipHandler.TipRegion(rect2, "BetterInspectPane.AdaptivePaneWidth_Tip".Translate());
				y += 26f;
			}
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.OverrideInspectString".Translate(), ref MyModTemplateSettings.overrideInspectString, false, null, null, false, false);
			y += 26f;
			if (MyModTemplateSettings.overrideInspectString)
			{
				Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.AdaptivePaneHeight".Translate(), ref MyModTemplateSettings.adaptivePaneHeight, false, null, null, false, false);
				y += 26f;
			}
			MyModTemplateSettings.EndPageScroll(MyModTemplateSettings.SettingsPage.General, y);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00013E60 File Offset: 0x00012060
		private void DoBarsPage(Rect inRect)
		{
			float x;
			float y;
			float width;
			MyModTemplateSettings.BeginPageScroll(inRect, MyModTemplateSettings.SettingsPage.Bars, out x, out y, out width);
			Widgets.Label(new Rect(x, y, width, 24f), "BetterInspectPane.BarAppearanceSection".Translate());
			y += 26f;
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.ShowSeparators".Translate(), ref MyModTemplateSettings.showSeparators, false, null, null, false, false);
			y += 26f;
			float colW = (width - 4f) / 2f;
			MyModTemplateSettings.separatorHeight = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, colW, 40f), MyModTemplateSettings.separatorHeight, 0f, 4f, false, "BetterInspectPane.SeparatorHeight".Translate(Mathf.RoundToInt(MyModTemplateSettings.separatorHeight)), null, null, 1f);
			MyModTemplateSettings.rowSpacing = MyModTemplateSettings.HorizontalSlider(new Rect(x + colW + 4f, y, colW, 40f), MyModTemplateSettings.rowSpacing, 0f, 8f, false, "BetterInspectPane.RowSpacing".Translate(Mathf.RoundToInt(MyModTemplateSettings.rowSpacing)), null, null, 1f);
			y += 42f;
			MyModTemplateSettings.defaultBarHeight = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), MyModTemplateSettings.defaultBarHeight, 4f, 32f, false, "BetterInspectPane.DefaultBarHeight".Translate(Mathf.RoundToInt(MyModTemplateSettings.defaultBarHeight)), null, null, 1f);
			y += 42f;
			float colW2 = (width - 4f) / 2f;
			MyModTemplateSettings.labelWidth = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, colW2, 40f), MyModTemplateSettings.labelWidth, 40f, 200f, false, "BetterInspectPane.LabelWidth".Translate(Mathf.RoundToInt(MyModTemplateSettings.labelWidth)), null, null, 1f);
			MyModTemplateSettings.valueWidth = MyModTemplateSettings.HorizontalSlider(new Rect(x + colW2 + 4f, y, colW2, 40f), MyModTemplateSettings.valueWidth, 40f, 200f, false, "BetterInspectPane.ValueWidth".Translate(Mathf.RoundToInt(MyModTemplateSettings.valueWidth)), null, null, 1f);
			y += 42f;
			float colW3 = (width - 12f) / 2f;
			float labelStyleLabelW = Text.CalcSize("BetterInspectPane.LabelStyleLabel".Translate()).x;
			Widgets.Label(new Rect(x, y, labelStyleLabelW, 24f), "BetterInspectPane.LabelStyleLabel".Translate());
			MyModTemplateSettings.DoEnumDropdown<MyModTemplateSettings.LabelStyle>(x + labelStyleLabelW + 4f, y - 3f, colW3 - labelStyleLabelW - 4f, 24f, "BetterInspectPane.LabelStyleLabel".Translate(), true, MyModTemplateSettings.labelStyle, delegate(MyModTemplateSettings.LabelStyle v)
			{
				MyModTemplateSettings.labelStyle = v;
			}, (MyModTemplateSettings.LabelStyle v) => ("BetterInspectPane.LabelStyle_" + v.ToString()).Translate());
			float valueStyleLabelW = Text.CalcSize("BetterInspectPane.BarValueStyleLabel".Translate()).x;
			Widgets.Label(new Rect(x + colW3 + 12f, y, valueStyleLabelW, 24f), "BetterInspectPane.BarValueStyleLabel".Translate());
			MyModTemplateSettings.DoEnumDropdown<MyModTemplateSettings.BarValueStyle>(x + colW3 + 12f + valueStyleLabelW + 4f, y - 3f, colW3 - valueStyleLabelW - 4f, 24f, "BetterInspectPane.BarValueStyleLabel".Translate(), true, MyModTemplateSettings.barValueStyle, delegate(MyModTemplateSettings.BarValueStyle v)
			{
				MyModTemplateSettings.barValueStyle = v;
			}, (MyModTemplateSettings.BarValueStyle v) => ("BetterInspectPane.BarValueStyle_" + v.ToString()).Translate());
			y += 26f;
			bool embedLabelShown = MyModTemplateSettings.labelStyle == MyModTemplateSettings.LabelStyle.Embedded;
			bool embedValueShown = MyModTemplateSettings.barValueStyle == MyModTemplateSettings.BarValueStyle.Embedded;
			if (embedLabelShown || embedValueShown)
			{
				float colW4 = (width - 4f) / 2f;
				if (embedLabelShown)
				{
					MyModTemplateSettings.embedInsetLabel = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, embedValueShown ? colW4 : width, 40f), MyModTemplateSettings.embedInsetLabel, 0f, 30f, false, "BetterInspectPane.EmbedInsetLabel".Translate(Mathf.RoundToInt(MyModTemplateSettings.embedInsetLabel)), null, null, 1f);
				}
				if (embedValueShown)
				{
					MyModTemplateSettings.embedInsetValue = MyModTemplateSettings.HorizontalSlider(new Rect(embedLabelShown ? (x + colW4 + 4f) : x, y, embedLabelShown ? colW4 : width, 40f), MyModTemplateSettings.embedInsetValue, 0f, 30f, false, "BetterInspectPane.EmbedInsetValue".Translate(Mathf.RoundToInt(MyModTemplateSettings.embedInsetValue)), null, null, 1f);
				}
				y += 42f;
			}
			Rect rect = new Rect(x, y, width, 24f);
			Widgets.CheckboxLabeled(rect, "BetterInspectPane.BarUseTinyFont".Translate(), ref MyModTemplateSettings.barUseTinyFont, false, null, null, false, false);
			TooltipHandler.TipRegion(rect, "BetterInspectPane.BarUseTinyFontTip".Translate());
			y += 26f;
			float colW5 = (width - 4f) / 2f;
			Rect rect2 = new Rect(x, y, colW5, 40f);
			MyModTemplateSettings.labelFontSize = Mathf.RoundToInt(MyModTemplateSettings.HorizontalSlider(rect2, (float)MyModTemplateSettings.labelFontSize, 8f, 24f, false, "BetterInspectPane.LabelFontSize".Translate(MyModTemplateSettings.labelFontSize), null, null, 1f));
			TooltipHandler.TipRegion(rect2, "BetterInspectPane.BarFontSizeTip".Translate());
			Rect rect3 = new Rect(x + colW5 + 4f, y, colW5, 40f);
			MyModTemplateSettings.valueFontSize = Mathf.RoundToInt(MyModTemplateSettings.HorizontalSlider(rect3, (float)MyModTemplateSettings.valueFontSize, 8f, 24f, false, "BetterInspectPane.ValueFontSize".Translate(MyModTemplateSettings.valueFontSize), null, null, 1f));
			TooltipHandler.TipRegion(rect3, "BetterInspectPane.BarFontSizeTip".Translate());
			y += 42f;
			y += 8f;
			Widgets.DrawLineHorizontal(x, y, width, new Color(0.4f, 0.4f, 0.4f));
			y += 8f;
			Widgets.Label(new Rect(x, y, width, 24f), "BetterInspectPane.BarLayoutSection".Translate());
			y += 26f;
			y = MyModTemplateSettings.DoLayoutRow(x, y, width, MyModTemplateSettings.layoutMode, delegate(MyModTemplateSettings.LayoutMode v)
			{
				MyModTemplateSettings.layoutMode = v;
			}, MyModTemplateSettings.columnGap, delegate(float v)
			{
				MyModTemplateSettings.columnGap = v;
			}, MyModTemplateSettings.evenSplitTwoBarRows, delegate(bool v)
			{
				MyModTemplateSettings.evenSplitTwoBarRows = v;
			});
			Dictionary<MyModTemplateSettings.BarType, MyModTemplateSettings.BarSetting> dictionary = new Dictionary<MyModTemplateSettings.BarType, MyModTemplateSettings.BarSetting>();
			dictionary.Add(MyModTemplateSettings.BarType.Health, new MyModTemplateSettings.BarSetting("BetterInspectPane.HealthLabel".Translate(), true, null, null, MyModTemplateSettings.healthBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.healthBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.healthFontScale, delegate(float v)
			{
				MyModTemplateSettings.healthFontScale = v;
			}, MyModTemplateSettings.healthValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.healthValueStyle = v;
			}, MyModTemplateSettings.healthBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.healthBarSpan = v;
			}, MyModTemplateSettings.BarType.Health, null, null, null, null));
			dictionary.Add(MyModTemplateSettings.BarType.Shield, new MyModTemplateSettings.BarSetting("BetterInspectPane.ShieldLabel".Translate(), MyModTemplateSettings.enableShieldBar, delegate(bool v)
			{
				MyModTemplateSettings.enableShieldBar = v;
			}, "BetterInspectPane.EnableShieldBar", MyModTemplateSettings.shieldBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.shieldBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.shieldFontScale, delegate(float v)
			{
				MyModTemplateSettings.shieldFontScale = v;
			}, MyModTemplateSettings.shieldValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.shieldValueStyle = v;
			}, MyModTemplateSettings.shieldBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.shieldBarSpan = v;
			}, MyModTemplateSettings.BarType.Shield, new bool?(MyModTemplateSettings.autoHideShieldAtZero), delegate(bool v)
			{
				MyModTemplateSettings.autoHideShieldAtZero = v;
			}, "0%", "BetterInspectPane.AutoHideBarTip"));
			dictionary.Add(MyModTemplateSettings.BarType.Ammo, new MyModTemplateSettings.BarSetting("BetterInspectPane.AmmoLabel".Translate(), MyModTemplateSettings.enableAmmoBar, delegate(bool v)
			{
				MyModTemplateSettings.enableAmmoBar = v;
			}, "BetterInspectPane.EnableAmmoBar", MyModTemplateSettings.ammoBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.ammoBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.ammoFontScale, delegate(float v)
			{
				MyModTemplateSettings.ammoFontScale = v;
			}, MyModTemplateSettings.ammoValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.ammoValueStyle = v;
			}, MyModTemplateSettings.ammoBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.ammoBarSpan = v;
			}, MyModTemplateSettings.BarType.Ammo, null, null, null, null));
			dictionary.Add(MyModTemplateSettings.BarType.Freshness, new MyModTemplateSettings.BarSetting("BetterInspectPane.FreshnessLabel".Translate(), MyModTemplateSettings.enableFreshnessBar, delegate(bool v)
			{
				MyModTemplateSettings.enableFreshnessBar = v;
			}, "BetterInspectPane.EnableFreshnessBar", MyModTemplateSettings.freshnessBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.freshnessBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.freshnessFontScale, delegate(float v)
			{
				MyModTemplateSettings.freshnessFontScale = v;
			}, MyModTemplateSettings.freshnessValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.freshnessValueStyle = v;
			}, MyModTemplateSettings.freshnessBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.freshnessBarSpan = v;
			}, MyModTemplateSettings.BarType.Freshness, null, null, null, null));
			dictionary.Add(MyModTemplateSettings.BarType.Work, new MyModTemplateSettings.BarSetting("BetterInspectPane.WorkLabel".Translate(), MyModTemplateSettings.enableWorkBar, delegate(bool v)
			{
				MyModTemplateSettings.enableWorkBar = v;
			}, "BetterInspectPane.EnableWorkBar", MyModTemplateSettings.workBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.workBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.workFontScale, delegate(float v)
			{
				MyModTemplateSettings.workFontScale = v;
			}, MyModTemplateSettings.workValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.workValueStyle = v;
			}, MyModTemplateSettings.workBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.workBarSpan = v;
			}, MyModTemplateSettings.BarType.Work, new bool?(MyModTemplateSettings.autoHideWorkAtHundred), delegate(bool v)
			{
				MyModTemplateSettings.autoHideWorkAtHundred = v;
			}, "100%", "BetterInspectPane.AutoHideBarTip"));
			dictionary.Add(MyModTemplateSettings.BarType.Research, new MyModTemplateSettings.BarSetting("BetterInspectPane.ResearchLabel".Translate(), MyModTemplateSettings.enableResearchBar, delegate(bool v)
			{
				MyModTemplateSettings.enableResearchBar = v;
			}, "BetterInspectPane.EnableResearchBar", MyModTemplateSettings.researchBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.researchBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.researchFontScale, delegate(float v)
			{
				MyModTemplateSettings.researchFontScale = v;
			}, MyModTemplateSettings.researchValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.researchValueStyle = v;
			}, MyModTemplateSettings.researchBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.researchBarSpan = v;
			}, MyModTemplateSettings.BarType.Research, new bool?(MyModTemplateSettings.autoHideResearchAtHundred), delegate(bool v)
			{
				MyModTemplateSettings.autoHideResearchAtHundred = v;
			}, "100%", "BetterInspectPane.AutoHideBarTip"));
			dictionary.Add(MyModTemplateSettings.BarType.Growth, new MyModTemplateSettings.BarSetting("BetterInspectPane.GrowthLabel".Translate(), MyModTemplateSettings.enableGrowthBar, delegate(bool v)
			{
				MyModTemplateSettings.enableGrowthBar = v;
			}, "BetterInspectPane.EnableGrowthBar", MyModTemplateSettings.growthBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.growthBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.growthFontScale, delegate(float v)
			{
				MyModTemplateSettings.growthFontScale = v;
			}, MyModTemplateSettings.growthValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.growthValueStyle = v;
			}, MyModTemplateSettings.growthBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.growthBarSpan = v;
			}, MyModTemplateSettings.BarType.Growth, null, null, null, null));
			dictionary.Add(MyModTemplateSettings.BarType.Storage, new MyModTemplateSettings.BarSetting("BetterInspectPane.StorageLabel".Translate(), MyModTemplateSettings.enableStorageBar, delegate(bool v)
			{
				MyModTemplateSettings.enableStorageBar = v;
			}, "BetterInspectPane.EnableStorageBar", MyModTemplateSettings.storageBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.storageBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.storageFontScale, delegate(float v)
			{
				MyModTemplateSettings.storageFontScale = v;
			}, MyModTemplateSettings.storageValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.storageValueStyle = v;
			}, MyModTemplateSettings.storageBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.storageBarSpan = v;
			}, MyModTemplateSettings.BarType.Storage, null, null, null, null));
			dictionary.Add(MyModTemplateSettings.BarType.Battery, new MyModTemplateSettings.BarSetting("BetterInspectPane.BatteryLabel".Translate(), MyModTemplateSettings.enableBatteryBar, delegate(bool v)
			{
				MyModTemplateSettings.enableBatteryBar = v;
			}, "BetterInspectPane.EnableBatteryBar", MyModTemplateSettings.batteryBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.batteryBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.batteryFontScale, delegate(float v)
			{
				MyModTemplateSettings.batteryFontScale = v;
			}, MyModTemplateSettings.batteryValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.batteryValueStyle = v;
			}, MyModTemplateSettings.batteryBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.batteryBarSpan = v;
			}, MyModTemplateSettings.BarType.Battery, null, null, null, null));
			dictionary.Add(MyModTemplateSettings.BarType.PowerGrid, new MyModTemplateSettings.BarSetting("BetterInspectPane.PowerGridLabel".Translate(), MyModTemplateSettings.enablePowerGridBar, delegate(bool v)
			{
				MyModTemplateSettings.enablePowerGridBar = v;
			}, "BetterInspectPane.EnablePowerGridBar", MyModTemplateSettings.powerGridBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.powerGridBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.powerGridFontScale, delegate(float v)
			{
				MyModTemplateSettings.powerGridFontScale = v;
			}, MyModTemplateSettings.powerGridValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.powerGridValueStyle = v;
			}, MyModTemplateSettings.powerGridBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.powerGridBarSpan = v;
			}, MyModTemplateSettings.BarType.PowerGrid, null, null, null, null));
			dictionary.Add(MyModTemplateSettings.BarType.Maintenance, new MyModTemplateSettings.BarSetting("BetterInspectPane.MaintenanceLabel".Translate(), MyModTemplateSettings.enableMaintenanceBar, delegate(bool v)
			{
				MyModTemplateSettings.enableMaintenanceBar = v;
			}, "BetterInspectPane.EnableMaintenanceBar", MyModTemplateSettings.maintenanceBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.maintenanceBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.maintenanceFontScale, delegate(float v)
			{
				MyModTemplateSettings.maintenanceFontScale = v;
			}, MyModTemplateSettings.maintenanceValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.maintenanceValueStyle = v;
			}, MyModTemplateSettings.maintenanceBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.maintenanceBarSpan = v;
			}, MyModTemplateSettings.BarType.Maintenance, null, null, null, null));
			dictionary.Add(MyModTemplateSettings.BarType.PipeNet, new MyModTemplateSettings.BarSetting("BetterInspectPane.PipeNetLabel".Translate(), MyModTemplateSettings.enablePipeNetBar, delegate(bool v)
			{
				MyModTemplateSettings.enablePipeNetBar = v;
			}, "BetterInspectPane.EnablePipeNetBar", MyModTemplateSettings.pipeNetBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.pipeNetBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.pipeNetFontScale, delegate(float v)
			{
				MyModTemplateSettings.pipeNetFontScale = v;
			}, MyModTemplateSettings.pipeNetValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.pipeNetValueStyle = v;
			}, MyModTemplateSettings.pipeNetBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.pipeNetBarSpan = v;
			}, MyModTemplateSettings.BarType.PipeNet, null, null, null, null));
			dictionary.Add(MyModTemplateSettings.BarType.Cooldown, new MyModTemplateSettings.BarSetting("BetterInspectPane.CooldownLabel".Translate(), MyModTemplateSettings.enableCooldownBar, delegate(bool v)
			{
				MyModTemplateSettings.enableCooldownBar = v;
			}, "BetterInspectPane.EnableCooldownBar", MyModTemplateSettings.cooldownBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.cooldownBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.cooldownFontScale, delegate(float v)
			{
				MyModTemplateSettings.cooldownFontScale = v;
			}, MyModTemplateSettings.cooldownValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.cooldownValueStyle = v;
			}, MyModTemplateSettings.cooldownBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.cooldownBarSpan = v;
			}, MyModTemplateSettings.BarType.Cooldown, new bool?(MyModTemplateSettings.autoHideCooldownAtHundred), delegate(bool v)
			{
				MyModTemplateSettings.autoHideCooldownAtHundred = v;
			}, "100%", "BetterInspectPane.AutoHideBarTip"));
			dictionary.Add(MyModTemplateSettings.BarType.Charge, new MyModTemplateSettings.BarSetting("BetterInspectPane.ChargeLabel".Translate(), MyModTemplateSettings.enableChargeBar, delegate(bool v)
			{
				MyModTemplateSettings.enableChargeBar = v;
			}, "BetterInspectPane.EnableChargeBar", MyModTemplateSettings.chargeBarHeightOffset, delegate(float v)
			{
				MyModTemplateSettings.chargeBarHeightOffset = v;
			}, -6f, 14f, MyModTemplateSettings.chargeFontScale, delegate(float v)
			{
				MyModTemplateSettings.chargeFontScale = v;
			}, MyModTemplateSettings.chargeValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
			{
				MyModTemplateSettings.chargeValueStyle = v;
			}, MyModTemplateSettings.chargeBarSpan, delegate(MyModTemplateSettings.BarSpan v)
			{
				MyModTemplateSettings.chargeBarSpan = v;
			}, MyModTemplateSettings.BarType.Charge, new bool?(MyModTemplateSettings.autoHideChargeAtHundred), delegate(bool v)
			{
				MyModTemplateSettings.autoHideChargeAtHundred = v;
			}, "100%", "BetterInspectPane.AutoHideBarTip"));
			Dictionary<MyModTemplateSettings.BarType, MyModTemplateSettings.BarSetting> mainBars = dictionary;
			y = MyModTemplateSettings.DoBarSettingsRows(x, y, width, MyModTemplateSettings.mainBarOrder, mainBars, MyModTemplateSettings.layoutMode > MyModTemplateSettings.LayoutMode.Single);
			Rect rect4 = new Rect(x, y, width, 24f);
			Widgets.CheckboxLabeled(rect4, "BetterInspectPane.ShowInfiniteDurabilityBar".Translate(), ref MyModTemplateSettings.showInfiniteDurabilityBar, false, null, null, false, false);
			TooltipHandler.TipRegion(rect4, "BetterInspectPane.ShowInfiniteDurabilityBar_Tip".Translate());
			y += 26f;
			y += 4f;
			if (MyModTemplateSettings.enablePipeNetBar)
			{
				Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.UseResourceColor".Translate(), ref MyModTemplateSettings.useResourceColor, false, null, null, false, false);
				y += 26f;
			}
			if (MyModTemplateSettings.enableCooldownBar)
			{
				Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.InvertCooldownFill".Translate(), ref MyModTemplateSettings.invertCooldownFill, false, null, null, false, false);
				y += 26f;
				MyModTemplateSettings.minCooldownSeconds = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), MyModTemplateSettings.minCooldownSeconds, 0f, 10f, false, "BetterInspectPane.MinCooldownSeconds".Translate(MyModTemplateSettings.minCooldownSeconds.ToString("0.#")), null, null, 0.5f);
				y += 42f;
			}
			y += 8f;
			Widgets.DrawLineHorizontal(x, y, width, new Color(0.4f, 0.4f, 0.4f));
			y += 8f;
			y += 4f;
			if (MyModTemplateSettings.enablePawns)
			{
				Widgets.Label(new Rect(x, y, width, 24f), "BetterInspectPane.PawnSection".Translate());
				y += 26f;
				Rect rect5 = new Rect(x, y, width, 24f);
				Widgets.CheckboxLabeled(rect5, "BetterInspectPane.PawnBarTooltips".Translate(), ref MyModTemplateSettings.pawnBarTooltips, false, null, null, false, false);
				TooltipHandler.TipRegion(rect5, "BetterInspectPane.PawnBarTooltipsTip".Translate());
				y += 26f;
				Rect rect6 = new Rect(x, y, width, 24f);
				Widgets.CheckboxLabeled(rect6, "BetterInspectPane.EnableThresholdMarkers".Translate(), ref MyModTemplateSettings.enableThresholdMarkers, false, null, null, false, false);
				TooltipHandler.TipRegion(rect6, "BetterInspectPane.EnableThresholdMarkers_Tip".Translate());
				y += 26f;
				if (MyModTemplateSettings.enableThresholdMarkers)
				{
					MyModTemplateSettings.thresholdMarkerHeight = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), MyModTemplateSettings.thresholdMarkerHeight, 1f, 20f, false, "BetterInspectPane.ThresholdMarkerHeight".Translate(MyModTemplateSettings.thresholdMarkerHeight.ToString("0.#")), null, null, 1f);
					y += 42f;
				}
				y = MyModTemplateSettings.DoLayoutRow(x, y, width, MyModTemplateSettings.pawnLayoutMode, delegate(MyModTemplateSettings.LayoutMode v)
				{
					MyModTemplateSettings.pawnLayoutMode = v;
				}, MyModTemplateSettings.pawnColumnGap, delegate(float v)
				{
					MyModTemplateSettings.pawnColumnGap = v;
				}, MyModTemplateSettings.pawnEvenSplitTwoBarRows, delegate(bool v)
				{
					MyModTemplateSettings.pawnEvenSplitTwoBarRows = v;
				});
				Dictionary<MyModTemplateSettings.BarType, MyModTemplateSettings.BarSetting> dictionary2 = new Dictionary<MyModTemplateSettings.BarType, MyModTemplateSettings.BarSetting>();
				dictionary2.Add(MyModTemplateSettings.BarType.Health, new MyModTemplateSettings.BarSetting("BetterInspectPane.PawnHealthLabel".Translate(), true, null, null, MyModTemplateSettings.pawnHealthBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.pawnHealthBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.pawnHealthFontScale, delegate(float v)
				{
					MyModTemplateSettings.pawnHealthFontScale = v;
				}, MyModTemplateSettings.pawnHealthValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.pawnHealthValueStyle = v;
				}, MyModTemplateSettings.pawnHealthBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.pawnHealthBarSpan = v;
				}, MyModTemplateSettings.BarType.Health, null, null, null, null));
				dictionary2.Add(MyModTemplateSettings.BarType.Bleed, new MyModTemplateSettings.BarSetting("BetterInspectPane.BloodLabel".Translate(), MyModTemplateSettings.enableBloodBar, delegate(bool v)
				{
					MyModTemplateSettings.enableBloodBar = v;
				}, "BetterInspectPane.EnableBloodBar", MyModTemplateSettings.bloodBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.bloodBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.bloodFontScale, delegate(float v)
				{
					MyModTemplateSettings.bloodFontScale = v;
				}, MyModTemplateSettings.bloodValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.bloodValueStyle = v;
				}, MyModTemplateSettings.bloodBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.bloodBarSpan = v;
				}, MyModTemplateSettings.BarType.Bleed, new bool?(MyModTemplateSettings.autoHideBloodAtFull), delegate(bool v)
				{
					MyModTemplateSettings.autoHideBloodAtFull = v;
				}, "100%", "BetterInspectPane.AutoHideBarTip"));
				dictionary2.Add(MyModTemplateSettings.BarType.Mood, new MyModTemplateSettings.BarSetting("BetterInspectPane.MoodLabel".Translate(), MyModTemplateSettings.enableMoodBar, delegate(bool v)
				{
					MyModTemplateSettings.enableMoodBar = v;
				}, "BetterInspectPane.EnableMoodBar", MyModTemplateSettings.moodBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.moodBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.moodFontScale, delegate(float v)
				{
					MyModTemplateSettings.moodFontScale = v;
				}, MyModTemplateSettings.moodValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.moodValueStyle = v;
				}, MyModTemplateSettings.moodBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.moodBarSpan = v;
				}, MyModTemplateSettings.BarType.Mood, null, null, null, null));
				dictionary2.Add(MyModTemplateSettings.BarType.Food, new MyModTemplateSettings.BarSetting("BetterInspectPane.FoodLabel".Translate(), MyModTemplateSettings.enableFoodBar, delegate(bool v)
				{
					MyModTemplateSettings.enableFoodBar = v;
				}, "BetterInspectPane.EnableFoodBar", MyModTemplateSettings.foodBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.foodBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.foodFontScale, delegate(float v)
				{
					MyModTemplateSettings.foodFontScale = v;
				}, MyModTemplateSettings.foodValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.foodValueStyle = v;
				}, MyModTemplateSettings.foodBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.foodBarSpan = v;
				}, MyModTemplateSettings.BarType.Food, null, null, null, null));
				dictionary2.Add(MyModTemplateSettings.BarType.Rest, new MyModTemplateSettings.BarSetting("BetterInspectPane.RestLabel".Translate(), MyModTemplateSettings.enableRestBar, delegate(bool v)
				{
					MyModTemplateSettings.enableRestBar = v;
				}, "BetterInspectPane.EnableRestBar", MyModTemplateSettings.restBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.restBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.restFontScale, delegate(float v)
				{
					MyModTemplateSettings.restFontScale = v;
				}, MyModTemplateSettings.restValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.restValueStyle = v;
				}, MyModTemplateSettings.restBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.restBarSpan = v;
				}, MyModTemplateSettings.BarType.Rest, null, null, null, null));
				dictionary2.Add(MyModTemplateSettings.BarType.Joy, new MyModTemplateSettings.BarSetting("BetterInspectPane.JoyLabel".Translate(), MyModTemplateSettings.enableJoyBar, delegate(bool v)
				{
					MyModTemplateSettings.enableJoyBar = v;
				}, "BetterInspectPane.EnableJoyBar", MyModTemplateSettings.joyBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.joyBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.joyFontScale, delegate(float v)
				{
					MyModTemplateSettings.joyFontScale = v;
				}, MyModTemplateSettings.joyValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.joyValueStyle = v;
				}, MyModTemplateSettings.joyBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.joyBarSpan = v;
				}, MyModTemplateSettings.BarType.Joy, null, null, null, null));
				dictionary2.Add(MyModTemplateSettings.BarType.MechEnergy, new MyModTemplateSettings.BarSetting("BetterInspectPane.MechEnergyLabel".Translate(), MyModTemplateSettings.enableMechEnergyBar, delegate(bool v)
				{
					MyModTemplateSettings.enableMechEnergyBar = v;
				}, "BetterInspectPane.EnableMechEnergyBar", MyModTemplateSettings.mechEnergyBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.mechEnergyBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.mechEnergyFontScale, delegate(float v)
				{
					MyModTemplateSettings.mechEnergyFontScale = v;
				}, MyModTemplateSettings.mechEnergyValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.mechEnergyValueStyle = v;
				}, MyModTemplateSettings.mechEnergyBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.mechEnergyBarSpan = v;
				}, MyModTemplateSettings.BarType.MechEnergy, null, null, null, null));
				dictionary2.Add(MyModTemplateSettings.BarType.Milk, new MyModTemplateSettings.BarSetting("BetterInspectPane.MilkLabel".Translate(), MyModTemplateSettings.enableMilkBar, delegate(bool v)
				{
					MyModTemplateSettings.enableMilkBar = v;
				}, "BetterInspectPane.EnableMilkBar", MyModTemplateSettings.milkBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.milkBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.milkFontScale, delegate(float v)
				{
					MyModTemplateSettings.milkFontScale = v;
				}, MyModTemplateSettings.milkValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.milkValueStyle = v;
				}, MyModTemplateSettings.milkBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.milkBarSpan = v;
				}, MyModTemplateSettings.BarType.Milk, null, null, null, null));
				dictionary2.Add(MyModTemplateSettings.BarType.Wool, new MyModTemplateSettings.BarSetting("BetterInspectPane.WoolLabel".Translate(), MyModTemplateSettings.enableWoolBar, delegate(bool v)
				{
					MyModTemplateSettings.enableWoolBar = v;
				}, "BetterInspectPane.EnableWoolBar", MyModTemplateSettings.woolBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.woolBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.woolFontScale, delegate(float v)
				{
					MyModTemplateSettings.woolFontScale = v;
				}, MyModTemplateSettings.woolValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.woolValueStyle = v;
				}, MyModTemplateSettings.woolBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.woolBarSpan = v;
				}, MyModTemplateSettings.BarType.Wool, null, null, null, null));
				dictionary2.Add(MyModTemplateSettings.BarType.Breeding, new MyModTemplateSettings.BarSetting("BetterInspectPane.BreedingLabel".Translate(), MyModTemplateSettings.enableBreedingBar, delegate(bool v)
				{
					MyModTemplateSettings.enableBreedingBar = v;
				}, "BetterInspectPane.EnableBreedingBar", MyModTemplateSettings.breedingBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.breedingBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.breedingFontScale, delegate(float v)
				{
					MyModTemplateSettings.breedingFontScale = v;
				}, MyModTemplateSettings.breedingValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.breedingValueStyle = v;
				}, MyModTemplateSettings.breedingBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.breedingBarSpan = v;
				}, MyModTemplateSettings.BarType.Breeding, null, null, null, null));
				dictionary2.Add(MyModTemplateSettings.BarType.Pain, new MyModTemplateSettings.BarSetting("BetterInspectPane.PainLabel".Translate(), MyModTemplateSettings.enablePainBar, delegate(bool v)
				{
					MyModTemplateSettings.enablePainBar = v;
				}, "BetterInspectPane.EnablePainBar", MyModTemplateSettings.painBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.painBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.painFontScale, delegate(float v)
				{
					MyModTemplateSettings.painFontScale = v;
				}, MyModTemplateSettings.painValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.painValueStyle = v;
				}, MyModTemplateSettings.painBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.painBarSpan = v;
				}, MyModTemplateSettings.BarType.Pain, new bool?(MyModTemplateSettings.autoHidePainAtZero), delegate(bool v)
				{
					MyModTemplateSettings.autoHidePainAtZero = v;
				}, "0%", "BetterInspectPane.AutoHideBarTip"));
				dictionary2.Add(MyModTemplateSettings.BarType.Bladder, new MyModTemplateSettings.BarSetting("BetterInspectPane.BladderLabel".Translate(), MyModTemplateSettings.enableBladderBar, delegate(bool v)
				{
					MyModTemplateSettings.enableBladderBar = v;
				}, "BetterInspectPane.EnableBladderBar", MyModTemplateSettings.bladderBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.bladderBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.bladderFontScale, delegate(float v)
				{
					MyModTemplateSettings.bladderFontScale = v;
				}, MyModTemplateSettings.bladderValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.bladderValueStyle = v;
				}, MyModTemplateSettings.bladderBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.bladderBarSpan = v;
				}, MyModTemplateSettings.BarType.Bladder, null, null, null, null));
				dictionary2.Add(MyModTemplateSettings.BarType.Hygiene, new MyModTemplateSettings.BarSetting("BetterInspectPane.HygieneLabel".Translate(), MyModTemplateSettings.enableHygieneBar, delegate(bool v)
				{
					MyModTemplateSettings.enableHygieneBar = v;
				}, "BetterInspectPane.EnableHygieneBar", MyModTemplateSettings.hygieneBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.hygieneBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.hygieneFontScale, delegate(float v)
				{
					MyModTemplateSettings.hygieneFontScale = v;
				}, MyModTemplateSettings.hygieneValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.hygieneValueStyle = v;
				}, MyModTemplateSettings.hygieneBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.hygieneBarSpan = v;
				}, MyModTemplateSettings.BarType.Hygiene, null, null, null, null));
				dictionary2.Add(MyModTemplateSettings.BarType.Thirst, new MyModTemplateSettings.BarSetting("BetterInspectPane.ThirstLabel".Translate(), MyModTemplateSettings.enableThirstBar, delegate(bool v)
				{
					MyModTemplateSettings.enableThirstBar = v;
				}, "BetterInspectPane.EnableThirstBar", MyModTemplateSettings.thirstBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.thirstBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.thirstFontScale, delegate(float v)
				{
					MyModTemplateSettings.thirstFontScale = v;
				}, MyModTemplateSettings.thirstValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.thirstValueStyle = v;
				}, MyModTemplateSettings.thirstBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.thirstBarSpan = v;
				}, MyModTemplateSettings.BarType.Thirst, null, null, null, null));
				Dictionary<MyModTemplateSettings.BarType, MyModTemplateSettings.BarSetting> pawnBars = dictionary2;
				y = MyModTemplateSettings.DoBarSettingsRows(x, y, width, MyModTemplateSettings.pawnBarOrder, pawnBars, MyModTemplateSettings.pawnLayoutMode > MyModTemplateSettings.LayoutMode.Single);
				if (MyModTemplateSettings.enableBladderBar)
				{
					Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.InvertBladderFill".Translate(), ref MyModTemplateSettings.invertBladderFill, false, null, null, false, false);
					y += 26f;
				}
				if (MyModTemplateSettings.enableThirstBar)
				{
					Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.InvertThirstFill".Translate(), ref MyModTemplateSettings.invertThirstFill, false, null, null, false, false);
					y += 26f;
				}
				if (MyModTemplateSettings.enablePainBar)
				{
					Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.InvertPainFill".Translate(), ref MyModTemplateSettings.invertPainFill, false, null, null, false, false);
					y += 26f;
				}
			}
			if (MyModTemplateSettings.enablePawns)
			{
				Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.EnablePawnPolicyRow".Translate(), ref MyModTemplateSettings.enablePawnPolicyRow, false, null, null, false, false);
				y += 26f;
				if (MyModTemplateSettings.enablePawnPolicyRow)
				{
					Rect rect7 = new Rect(x, y, width, 24f);
					Widgets.CheckboxLabeled(rect7, "BetterInspectPane.PawnPolicyRowUseTinyFont".Translate(), ref MyModTemplateSettings.pawnPolicyRowUseTinyFont, false, null, null, false, false);
					TooltipHandler.TipRegion(rect7, "BetterInspectPane.PawnPolicyRowUseTinyFontTip".Translate());
					y += 26f;
					float colW6 = (width - 4f) / 2f;
					MyModTemplateSettings.policyRowFontSize = Mathf.RoundToInt(MyModTemplateSettings.HorizontalSlider(new Rect(x, y, colW6, 40f), (float)MyModTemplateSettings.policyRowFontSize, 8f, 24f, false, "BetterInspectPane.PolicyRowFontSize".Translate(MyModTemplateSettings.policyRowFontSize), null, null, 1f));
					MyModTemplateSettings.policyRowHeight = MyModTemplateSettings.HorizontalSlider(new Rect(x + colW6 + 4f, y, colW6, 40f), MyModTemplateSettings.policyRowHeight, 12f, 40f, false, "BetterInspectPane.PolicyRowHeight".Translate(Mathf.RoundToInt(MyModTemplateSettings.policyRowHeight)), null, null, 1f);
					y += 42f;
				}
			}
			if (MyModTemplateSettings.enablePawns)
			{
				Rect rect8 = new Rect(x, y, width, 24f);
				Widgets.CheckboxLabeled(rect8, "BetterInspectPane.EnablePawnJobArea".Translate(), ref MyModTemplateSettings.enablePawnJobArea, false, null, null, false, false);
				TooltipHandler.TipRegion(rect8, "BetterInspectPane.EnablePawnJobAreaTip".Translate());
				y += 26f;
				if (MyModTemplateSettings.enablePawnJobArea)
				{
					float indent = 20f;
					Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.PawnJobShowNext".Translate(), ref MyModTemplateSettings.pawnJobShowNext, false, null, null, false, false);
					y += 26f;
					if (MyModTemplateSettings.pawnJobShowNext)
					{
						Rect rect9 = new Rect(x + indent, y, width - indent, 24f);
						Widgets.CheckboxLabeled(rect9, "BetterInspectPane.PawnJobReserveNextHeight".Translate(), ref MyModTemplateSettings.pawnJobReserveNextHeight, false, null, null, false, false);
						TooltipHandler.TipRegion(rect9, "BetterInspectPane.PawnJobReserveNextHeightTip".Translate());
						y += 26f;
					}
					Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.PawnJobAreaBelow".Translate(), ref MyModTemplateSettings.pawnJobAreaBelowInspectText, false, null, null, false, false);
					y += 26f;
					float colW7 = (width - indent - 4f) / 2f;
					MyModTemplateSettings.pawnJobFontSize = Mathf.RoundToInt(MyModTemplateSettings.HorizontalSlider(new Rect(x + indent, y, colW7, 40f), (float)MyModTemplateSettings.pawnJobFontSize, 8f, 24f, false, "BetterInspectPane.PawnJobFontSize".Translate(MyModTemplateSettings.pawnJobFontSize), null, null, 1f));
					MyModTemplateSettings.pawnJobLineGap = MyModTemplateSettings.HorizontalSlider(new Rect(x + indent + colW7 + 4f, y, colW7, 40f), MyModTemplateSettings.pawnJobLineGap, 0f, 12f, false, "BetterInspectPane.PawnJobLineGap".Translate(Mathf.RoundToInt(MyModTemplateSettings.pawnJobLineGap)), null, null, 1f);
					y += 42f;
					Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.PawnJobShowForAllies".Translate(), ref MyModTemplateSettings.pawnJobShowForAllies, false, null, null, false, false);
					y += 26f;
					Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.PawnJobShowForEnemies".Translate(), ref MyModTemplateSettings.pawnJobShowForEnemies, false, null, null, false, false);
					y += 26f;
				}
			}
			if (MyModTemplateSettings.enablePawns)
			{
				Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.PawnShowSkills".Translate(), ref MyModTemplateSettings.pawnShowSkills, false, null, null, false, false);
				y += 26f;
				if (MyModTemplateSettings.pawnShowSkills)
				{
					Rect rect10 = new Rect(x, y, width, 24f);
					Widgets.CheckboxLabeled(rect10, "BetterInspectPane.PawnSkillPlainText".Translate(), ref MyModTemplateSettings.pawnSkillPlainText, false, null, null, false, false);
					TooltipHandler.TipRegion(rect10, "BetterInspectPane.PawnSkillPlainTextTip".Translate());
					y += 26f;
					Rect rect11 = new Rect(x, y, width, 24f);
					Widgets.CheckboxLabeled(rect11, "BetterInspectPane.PawnSkillTotalProgress".Translate(), ref MyModTemplateSettings.pawnSkillTotalProgress, false, null, null, false, false);
					TooltipHandler.TipRegion(rect11, "BetterInspectPane.PawnSkillTotalProgressTip".Translate());
					y += 26f;
					Rect rect12 = new Rect(x, y, width, 24f);
					Widgets.CheckboxLabeled(rect12, "BetterInspectPane.PawnSkillShowProgressText".Translate(), ref MyModTemplateSettings.pawnSkillShowProgressText, false, null, null, false, false);
					TooltipHandler.TipRegion(rect12, "BetterInspectPane.PawnSkillShowProgressTextTip".Translate());
					y += 26f;
					Rect rect13 = new Rect(x, y, width, 24f);
					Widgets.CheckboxLabeled(rect13, "BetterInspectPane.PawnSkillWhiteFont".Translate(), ref MyModTemplateSettings.pawnSkillWhiteFont, false, null, null, false, false);
					TooltipHandler.TipRegion(rect13, "BetterInspectPane.PawnSkillWhiteFontTip".Translate());
					y += 26f;
					Rect rect14 = new Rect(x, y, width, 24f);
					Widgets.CheckboxLabeled(rect14, "BetterInspectPane.PawnSkillSplitColumns".Translate(), ref MyModTemplateSettings.pawnSkillSplitColumns, false, null, null, false, false);
					TooltipHandler.TipRegion(rect14, "BetterInspectPane.PawnSkillSplitColumnsTip".Translate());
					y += 26f;
					if (MyModTemplateSettings.pawnSkillSplitColumns)
					{
						Rect rect15 = new Rect(x, y, width, 40f);
						MyModTemplateSettings.pawnSkillSplitRatio = MyModTemplateSettings.HorizontalSlider(rect15, MyModTemplateSettings.pawnSkillSplitRatio, 0.2f, 0.8f, false, "BetterInspectPane.PawnSkillSplitRatio".Translate(Mathf.RoundToInt(MyModTemplateSettings.pawnSkillSplitRatio * 100f)), null, null, 0.05f);
						TooltipHandler.TipRegion(rect15, "BetterInspectPane.PawnSkillSplitRatioTip".Translate());
						y += 42f;
						Widgets.Label(new Rect(x, y, width, 24f), "BetterInspectPane.PawnSkillSplitWidthHint".Translate());
						y += 26f;
					}
					else
					{
						float skillColLabelW = Text.CalcSize("BetterInspectPane.PawnSkillColumns".Translate()).x;
						Widgets.Label(new Rect(x, y, skillColLabelW, 24f), "BetterInspectPane.PawnSkillColumns".Translate());
						MyModTemplateSettings.DoEnumDropdown<MyModTemplateSettings.PawnSkillColumns>(x + skillColLabelW + 4f, y - 3f, width - skillColLabelW - 4f, 24f, "BetterInspectPane.PawnSkillColumns".Translate(), true, MyModTemplateSettings.pawnSkillColumns, delegate(MyModTemplateSettings.PawnSkillColumns v)
						{
							MyModTemplateSettings.pawnSkillColumns = v;
						}, (MyModTemplateSettings.PawnSkillColumns v) => ("BetterInspectPane.PawnSkillColumns_" + v.ToString()).Translate());
						y += 26f;
					}
					float passionLabelW = Text.CalcSize("BetterInspectPane.PawnSkillPassionStyle".Translate()).x;
					Widgets.Label(new Rect(x, y, passionLabelW, 24f), "BetterInspectPane.PawnSkillPassionStyle".Translate());
					MyModTemplateSettings.DoEnumDropdown<MyModTemplateSettings.SkillPassionStyle>(x + passionLabelW + 4f, y - 3f, width - passionLabelW - 4f, 24f, "BetterInspectPane.PawnSkillPassionStyle_Tip".Translate(), true, MyModTemplateSettings.pawnSkillPassionStyle, delegate(MyModTemplateSettings.SkillPassionStyle v)
					{
						MyModTemplateSettings.pawnSkillPassionStyle = v;
					}, (MyModTemplateSettings.SkillPassionStyle v) => ("BetterInspectPane.PawnSkillPassionStyle_" + v.ToString()).Translate());
					y += 26f;
					if (MyModTemplateSettings.pawnSkillPassionStyle == MyModTemplateSettings.SkillPassionStyle.Icon)
					{
						Rect rect16 = new Rect(x, y, width, 24f);
						Widgets.CheckboxLabeled(rect16, "BetterInspectPane.PawnSkillPassionIconAfterName".Translate(), ref MyModTemplateSettings.pawnSkillPassionIconAfterName, false, null, null, false, false);
						TooltipHandler.TipRegion(rect16, "BetterInspectPane.PawnSkillPassionIconAfterNameTip".Translate());
						y += 26f;
					}
					Rect rect17 = new Rect(x, y, width, 24f);
					Widgets.CheckboxLabeled(rect17, "BetterInspectPane.PawnSkillUseTinyFont".Translate(), ref MyModTemplateSettings.pawnSkillUseTinyFont, false, null, null, false, false);
					TooltipHandler.TipRegion(rect17, "BetterInspectPane.PawnSkillUseTinyFontTip".Translate());
					y += 26f;
					float colW8 = (width - 4f) / 2f;
					MyModTemplateSettings.pawnSkillFontSize = Mathf.RoundToInt(MyModTemplateSettings.HorizontalSlider(new Rect(x, y, colW8, 40f), (float)MyModTemplateSettings.pawnSkillFontSize, 8f, 24f, false, "BetterInspectPane.PawnSkillFontSize".Translate(MyModTemplateSettings.pawnSkillFontSize), null, null, 1f));
					MyModTemplateSettings.pawnSkillBarHeight = MyModTemplateSettings.HorizontalSlider(new Rect(x + colW8 + 4f, y, colW8, 40f), MyModTemplateSettings.pawnSkillBarHeight, 4f, 32f, false, "BetterInspectPane.PawnSkillBarHeight".Translate(Mathf.RoundToInt(MyModTemplateSettings.pawnSkillBarHeight)), null, null, 1f);
					y += 42f;
					float colW9 = (width - 4f) / 2f;
					MyModTemplateSettings.pawnSkillColumnGap = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, colW9, 40f), MyModTemplateSettings.pawnSkillColumnGap, 0f, 12f, false, "BetterInspectPane.PawnSkillColumnGap".Translate(Mathf.RoundToInt(MyModTemplateSettings.pawnSkillColumnGap)), null, null, 1f);
					MyModTemplateSettings.pawnSkillRowGap = MyModTemplateSettings.HorizontalSlider(new Rect(x + colW9 + 4f, y, colW9, 40f), MyModTemplateSettings.pawnSkillRowGap, 0f, 12f, false, "BetterInspectPane.PawnSkillRowGap".Translate(Mathf.RoundToInt(MyModTemplateSettings.pawnSkillRowGap)), null, null, 1f);
					y += 42f;
				}
			}
			y += 8f;
			Widgets.DrawLineHorizontal(x, y, width, new Color(0.4f, 0.4f, 0.4f));
			y += 8f;
			y += 4f;
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.EnableWorldObjects".Translate(), ref MyModTemplateSettings.enableWorldObjects, false, null, null, false, false);
			y += 26f;
			if (MyModTemplateSettings.enableWorldObjects)
			{
				Widgets.Label(new Rect(x, y, width, 24f), "BetterInspectPane.WorldObjectSection".Translate());
				y += 26f;
				Dictionary<MyModTemplateSettings.BarType, MyModTemplateSettings.BarSetting> dictionary3 = new Dictionary<MyModTemplateSettings.BarType, MyModTemplateSettings.BarSetting>();
				dictionary3.Add(MyModTemplateSettings.BarType.TimeRemaining, new MyModTemplateSettings.BarSetting("BetterInspectPane.TimeRemainingLabel".Translate(), MyModTemplateSettings.enableTimeRemainingBar, delegate(bool v)
				{
					MyModTemplateSettings.enableTimeRemainingBar = v;
				}, "BetterInspectPane.EnableTimeRemainingBar", MyModTemplateSettings.timeRemainingBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.timeRemainingBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.timeRemainingFontScale, delegate(float v)
				{
					MyModTemplateSettings.timeRemainingFontScale = v;
				}, MyModTemplateSettings.timeRemainingValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.timeRemainingValueStyle = v;
				}, MyModTemplateSettings.timeRemainingBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.timeRemainingBarSpan = v;
				}, MyModTemplateSettings.BarType.TimeRemaining, new bool?(MyModTemplateSettings.autoHideTimeRemainingAtZero), delegate(bool v)
				{
					MyModTemplateSettings.autoHideTimeRemainingAtZero = v;
				}, "0%", "BetterInspectPane.AutoHideBarTip"));
				dictionary3.Add(MyModTemplateSettings.BarType.FactionRelation, new MyModTemplateSettings.BarSetting("BetterInspectPane.FactionRelationLabel".Translate(), MyModTemplateSettings.enableFactionRelationBar, delegate(bool v)
				{
					MyModTemplateSettings.enableFactionRelationBar = v;
				}, "BetterInspectPane.EnableFactionRelationBar", MyModTemplateSettings.factionRelationBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.factionRelationBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.factionRelationFontScale, delegate(float v)
				{
					MyModTemplateSettings.factionRelationFontScale = v;
				}, MyModTemplateSettings.factionRelationValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.factionRelationValueStyle = v;
				}, MyModTemplateSettings.factionRelationBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.factionRelationBarSpan = v;
				}, MyModTemplateSettings.BarType.FactionRelation, null, null, null, null));
				dictionary3.Add(MyModTemplateSettings.BarType.Strength, new MyModTemplateSettings.BarSetting("BetterInspectPane.StrengthLabel".Translate(), MyModTemplateSettings.enableStrengthBar, delegate(bool v)
				{
					MyModTemplateSettings.enableStrengthBar = v;
				}, "BetterInspectPane.EnableStrengthBar", MyModTemplateSettings.strengthBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.strengthBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.strengthFontScale, delegate(float v)
				{
					MyModTemplateSettings.strengthFontScale = v;
				}, MyModTemplateSettings.strengthValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.strengthValueStyle = v;
				}, MyModTemplateSettings.strengthBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.strengthBarSpan = v;
				}, MyModTemplateSettings.BarType.Strength, null, null, null, null));
				Dictionary<MyModTemplateSettings.BarType, MyModTemplateSettings.BarSetting> worldObjectBars = dictionary3;
				y = MyModTemplateSettings.DoBarSettingsRows(x, y, width, MyModTemplateSettings.worldObjectBarOrder, worldObjectBars, MyModTemplateSettings.layoutMode > MyModTemplateSettings.LayoutMode.Single);
				Rect rect18 = new Rect(x + 20f, y, width - 20f, 24f);
				Widgets.CheckboxLabeled(rect18, "BetterInspectPane.ShowRelationThresholdMarker".Translate(), ref MyModTemplateSettings.showRelationThresholdMarker, false, null, null, false, false);
				TooltipHandler.TipRegion(rect18, "BetterInspectPane.ShowRelationThresholdMarker_Tip".Translate());
				y += 26f;
			}
			y += 8f;
			Widgets.DrawLineHorizontal(x, y, width, new Color(0.4f, 0.4f, 0.4f));
			y += 8f;
			y += 4f;
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.EnableZones".Translate(), ref MyModTemplateSettings.enableZones, false, null, null, false, false);
			y += 26f;
			if (MyModTemplateSettings.enableZones)
			{
				Widgets.Label(new Rect(x, y, width, 24f), "BetterInspectPane.ZoneSection".Translate());
				y += 26f;
				Dictionary<MyModTemplateSettings.BarType, MyModTemplateSettings.BarSetting> dictionary4 = new Dictionary<MyModTemplateSettings.BarType, MyModTemplateSettings.BarSetting>();
				dictionary4.Add(MyModTemplateSettings.BarType.Growing, new MyModTemplateSettings.BarSetting("BetterInspectPane.GrowingLabel".Translate(), MyModTemplateSettings.enableGrowingBar, delegate(bool v)
				{
					MyModTemplateSettings.enableGrowingBar = v;
				}, "BetterInspectPane.EnableGrowingBar", MyModTemplateSettings.growingBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.growingBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.growingFontScale, delegate(float v)
				{
					MyModTemplateSettings.growingFontScale = v;
				}, MyModTemplateSettings.growingValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.growingValueStyle = v;
				}, MyModTemplateSettings.growingBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.growingBarSpan = v;
				}, MyModTemplateSettings.BarType.Growing, null, null, null, null));
				dictionary4.Add(MyModTemplateSettings.BarType.ZoneGrowth, new MyModTemplateSettings.BarSetting("BetterInspectPane.ZoneGrowthLabel".Translate(), MyModTemplateSettings.enableZoneGrowthBar, delegate(bool v)
				{
					MyModTemplateSettings.enableZoneGrowthBar = v;
				}, "BetterInspectPane.EnableZoneGrowthBar", MyModTemplateSettings.zoneGrowthBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.zoneGrowthBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.zoneGrowthFontScale, delegate(float v)
				{
					MyModTemplateSettings.zoneGrowthFontScale = v;
				}, MyModTemplateSettings.zoneGrowthValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.zoneGrowthValueStyle = v;
				}, MyModTemplateSettings.zoneGrowthBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.zoneGrowthBarSpan = v;
				}, MyModTemplateSettings.BarType.ZoneGrowth, null, null, null, null));
				dictionary4.Add(MyModTemplateSettings.BarType.Storage, new MyModTemplateSettings.BarSetting("BetterInspectPane.StorageLabel".Translate(), MyModTemplateSettings.enableStorageBar, delegate(bool v)
				{
					MyModTemplateSettings.enableStorageBar = v;
				}, "BetterInspectPane.EnableStorageBar", MyModTemplateSettings.storageBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.storageBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.storageFontScale, delegate(float v)
				{
					MyModTemplateSettings.storageFontScale = v;
				}, MyModTemplateSettings.storageValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.storageValueStyle = v;
				}, MyModTemplateSettings.storageBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.storageBarSpan = v;
				}, MyModTemplateSettings.BarType.Storage, null, null, null, null));
				dictionary4.Add(MyModTemplateSettings.BarType.Fishing, new MyModTemplateSettings.BarSetting("BetterInspectPane.FishingLabel".Translate(), MyModTemplateSettings.enableFishingBar, delegate(bool v)
				{
					MyModTemplateSettings.enableFishingBar = v;
				}, "BetterInspectPane.EnableFishingBar", MyModTemplateSettings.fishingBarHeightOffset, delegate(float v)
				{
					MyModTemplateSettings.fishingBarHeightOffset = v;
				}, -6f, 14f, MyModTemplateSettings.fishingFontScale, delegate(float v)
				{
					MyModTemplateSettings.fishingFontScale = v;
				}, MyModTemplateSettings.fishingValueStyle, delegate(MyModTemplateSettings.ValueDisplayStyle v)
				{
					MyModTemplateSettings.fishingValueStyle = v;
				}, MyModTemplateSettings.fishingBarSpan, delegate(MyModTemplateSettings.BarSpan v)
				{
					MyModTemplateSettings.fishingBarSpan = v;
				}, MyModTemplateSettings.BarType.Fishing, null, null, null, null));
				Dictionary<MyModTemplateSettings.BarType, MyModTemplateSettings.BarSetting> zoneBars = dictionary4;
				y = MyModTemplateSettings.DoBarSettingsRows(x, y, width, MyModTemplateSettings.zoneBarOrder, zoneBars, MyModTemplateSettings.layoutMode > MyModTemplateSettings.LayoutMode.Single);
				if (MyModTemplateSettings.enableFishingBar)
				{
					y += 4f;
					Rect rect19 = new Rect(x, y, width, 24f);
					Widgets.CheckboxLabeled(rect19, "BetterInspectPane.ShowFishingTargetPctMarker".Translate(), ref MyModTemplateSettings.showFishingTargetPctMarker, false, null, null, false, false);
					TooltipHandler.TipRegion(rect19, "BetterInspectPane.ShowFishingTargetPctMarker_Tip".Translate());
					y += 26f;
				}
			}
			MyModTemplateSettings.EndPageScroll(MyModTemplateSettings.SettingsPage.Bars, y);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000175C8 File Offset: 0x000157C8
		private void DoMultiSelectPage(Rect inRect)
		{
			float x;
			float y;
			float width;
			MyModTemplateSettings.BeginPageScroll(inRect, MyModTemplateSettings.SettingsPage.MultiSelect, out x, out y, out width);
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.EnableMultiSelectGrid".Translate(), ref MyModTemplateSettings.enableMultiSelectGrid, false, null, null, false, false);
			y += 26f;
			if (MyModTemplateSettings.enableMultiSelectGrid)
			{
				Rect rect = new Rect(x, y, width, 24f);
				Widgets.CheckboxLabeled(rect, "BetterInspectPane.EnableMultiSelectGridZones".Translate(), ref MyModTemplateSettings.enableMultiSelectGridZones, false, null, null, false, false);
				TooltipHandler.TipRegion(rect, "BetterInspectPane.EnableMultiSelectGridZones_Tip".Translate());
				y += 26f;
				Rect rect2 = new Rect(x, y, width, 24f);
				Widgets.CheckboxLabeled(rect2, "BetterInspectPane.EnableMultiSelectGridWorldObjects".Translate(), ref MyModTemplateSettings.enableMultiSelectGridWorldObjects, false, null, null, false, false);
				TooltipHandler.TipRegion(rect2, "BetterInspectPane.EnableMultiSelectGridWorldObjects_Tip".Translate());
				y += 26f;
				float prevCellSize = MyModTemplateSettings.multiSelectGridCellSize;
				MyModTemplateSettings.multiSelectGridCellSize = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), MyModTemplateSettings.multiSelectGridCellSize, 24f, 72f, false, "BetterInspectPane.MultiSelectCellSize".Translate(Mathf.RoundToInt(MyModTemplateSettings.multiSelectGridCellSize)), null, null, 1f);
				if (MyModTemplateSettings.multiSelectGridCellSize != prevCellSize)
				{
					InspectPanePatch.RebakeMultiSelectBorderTexture();
				}
				y += 42f;
				float colW = (width - 4f) / 2f;
				MyModTemplateSettings.multiSelectCellGap = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, colW, 40f), MyModTemplateSettings.multiSelectCellGap, 0f, 10f, false, "BetterInspectPane.MultiSelectCellGap".Translate(Mathf.RoundToInt(MyModTemplateSettings.multiSelectCellGap)), null, null, 1f);
				int prevBorderWidth = MyModTemplateSettings.multiSelectCellBorderWidth;
				MyModTemplateSettings.multiSelectCellBorderWidth = Mathf.RoundToInt(MyModTemplateSettings.HorizontalSlider(new Rect(x + colW + 4f, y, colW, 40f), (float)MyModTemplateSettings.multiSelectCellBorderWidth, 1f, 4f, false, "BetterInspectPane.MultiSelectBorderWidth".Translate(MyModTemplateSettings.multiSelectCellBorderWidth), null, null, 1f));
				if (MyModTemplateSettings.multiSelectCellBorderWidth != prevBorderWidth)
				{
					InspectPanePatch.RebakeMultiSelectBorderTexture();
				}
				y += 42f;
				MyModTemplateSettings.multiSelectBadgeFontSize = Mathf.RoundToInt(MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), (float)MyModTemplateSettings.multiSelectBadgeFontSize, 6f, 16f, false, "BetterInspectPane.MultiSelectBadgeFontSize".Translate(MyModTemplateSettings.multiSelectBadgeFontSize), null, null, 1f));
				y += 42f;
				MyModTemplateSettings.multiSelectBadgeScale = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), MyModTemplateSettings.multiSelectBadgeScale, 0.5f, 2f, false, "BetterInspectPane.MultiSelectBadgeScale".Translate(MyModTemplateSettings.multiSelectBadgeScale.ToStringPercent("F0")), null, null, 0.05f);
				y += 42f;
				MyModTemplateSettings.multiSelectGridRows = Mathf.RoundToInt(MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), (float)MyModTemplateSettings.multiSelectGridRows, 1f, 10f, false, "BetterInspectPane.MultiSelectRows".Translate(MyModTemplateSettings.multiSelectGridRows), null, null, 1f));
				y += 42f;
				Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.MultiSelectCountAbbreviation".Translate(), ref MyModTemplateSettings.multiSelectCountAbbreviation, false, null, null, false, false);
				y += 26f;
				Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.MultiSelectBadgeShowX".Translate(), ref MyModTemplateSettings.multiSelectBadgeShowX, false, null, null, false, false);
				y += 26f;
				Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.MultiSelectGridBackgroundExact".Translate(), ref MyModTemplateSettings.multiSelectGridBackgroundExact, false, null, null, false, false);
				y += 26f;
				Rect rect3 = new Rect(x, y, width, 24f);
				Widgets.CheckboxLabeled(rect3, "BetterInspectPane.MultiSelectShiftDrag".Translate(), ref MyModTemplateSettings.useShiftKeyForMultiSelect, false, null, null, false, false);
				TooltipHandler.TipRegion(rect3, "BetterInspectPane.MultiSelectShiftDrag_Tip".Translate());
				y += 26f;
				Rect rect4 = new Rect(x, y, width, 24f);
				Widgets.CheckboxLabeled(rect4, "BetterInspectPane.MultiSelectCtrlDrag".Translate(), ref MyModTemplateSettings.useCtrlKeyForMultiCancel, false, null, null, false, false);
				TooltipHandler.TipRegion(rect4, "BetterInspectPane.MultiSelectCtrlDrag_Tip".Translate());
				y += 26f;
				Rect rect5 = new Rect(x, y, width, 24f);
				Widgets.CheckboxLabeled(rect5, "BetterInspectPane.MultiSelectExpandSingleGroupPawn".Translate(), ref MyModTemplateSettings.expandSingleGroupPawn, false, null, null, false, false);
				TooltipHandler.TipRegion(rect5, "BetterInspectPane.MultiSelectExpandSingleGroupPawn_Tip".Translate());
				y += 26f;
				Rect rect6 = new Rect(x, y, width, 24f);
				Widgets.CheckboxLabeled(rect6, "BetterInspectPane.MultiSelectExpandSingleGroupNonPawn".Translate(), ref MyModTemplateSettings.expandSingleGroupNonPawn, false, null, null, false, false);
				TooltipHandler.TipRegion(rect6, "BetterInspectPane.MultiSelectExpandSingleGroupNonPawn_Tip".Translate());
				y += 26f;
				Rect rect7 = new Rect(x, y, width, 24f);
				Widgets.CheckboxLabeled(rect7, "BetterInspectPane.MultiSelectExpandSingleGroupNonThing".Translate(), ref MyModTemplateSettings.expandSingleGroupNonThing, false, null, null, false, false);
				TooltipHandler.TipRegion(rect7, "BetterInspectPane.MultiSelectExpandSingleGroupNonThing_Tip".Translate());
				y += 26f;
				Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.EnableMultiSelectHealthBar".Translate(), ref MyModTemplateSettings.enableMultiSelectHealthBar, false, null, null, false, false);
				y += 26f;
				if (MyModTemplateSettings.enableMultiSelectHealthBar)
				{
					MyModTemplateSettings.multiSelectHealthBarHeight = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), MyModTemplateSettings.multiSelectHealthBarHeight, 2f, 10f, false, "BetterInspectPane.MultiSelectHealthBarHeight".Translate(Mathf.RoundToInt(MyModTemplateSettings.multiSelectHealthBarHeight)), null, null, 1f);
					y += 42f;
					Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.MultiSelectHideFullPawnHealthBar".Translate(), ref MyModTemplateSettings.hideMultiSelectFullHealthBarPawn, false, null, null, false, false);
					y += 26f;
					Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.MultiSelectHideFullNonPawnHealthBar".Translate(), ref MyModTemplateSettings.hideMultiSelectFullHealthBarNonPawn, false, null, null, false, false);
					y += 26f;
					Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.UseHealthBackgroundInsteadOfBar".Translate(), ref MyModTemplateSettings.useHealthBackgroundInsteadOfBar, false, null, null, false, false);
					y += 26f;
					if (MyModTemplateSettings.useHealthBackgroundInsteadOfBar)
					{
						Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.InvertHealthBackground".Translate(), ref MyModTemplateSettings.invertHealthBackground, false, null, null, false, false);
						y += 26f;
					}
				}
				Rect rect8 = new Rect(x, y, width, 24f);
				Widgets.CheckboxLabeled(rect8, "BetterInspectPane.MultiSelectMapIndicator".Translate(), ref MyModTemplateSettings.enableMultiSelectMapIndicator, false, null, null, false, false);
				TooltipHandler.TipRegion(rect8, "BetterInspectPane.MultiSelectMapIndicator_Tip".Translate());
				y += 26f;
				Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.MultiSelectOverrideMinWidth".Translate(), ref MyModTemplateSettings.multiSelectOverrideMinWidth, false, null, null, false, false);
				y += 26f;
				if (MyModTemplateSettings.multiSelectOverrideMinWidth)
				{
					MyModTemplateSettings.multiSelectMinWidth = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), MyModTemplateSettings.multiSelectMinWidth, 432f, 800f, false, "BetterInspectPane.MultiSelectMinWidth".Translate(Mathf.RoundToInt(MyModTemplateSettings.multiSelectMinWidth)), null, null, 1f);
					y += 42f;
				}
				Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.MultiSelectOverrideMinHeight".Translate(), ref MyModTemplateSettings.multiSelectOverrideMinHeight, false, null, null, false, false);
				y += 26f;
				if (MyModTemplateSettings.multiSelectOverrideMinHeight)
				{
					MyModTemplateSettings.multiSelectMinHeight = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), MyModTemplateSettings.multiSelectMinHeight, 165f, 600f, false, "BetterInspectPane.MultiSelectMinHeight".Translate(Mathf.RoundToInt(MyModTemplateSettings.multiSelectMinHeight)), null, null, 1f);
					y += 42f;
				}
				Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.MultiSelectAdaptiveHeight".Translate(), ref MyModTemplateSettings.multiSelectAdaptiveHeight, false, null, null, false, false);
				y += 26f;
			}
			MyModTemplateSettings.EndPageScroll(MyModTemplateSettings.SettingsPage.MultiSelect, y);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00017DF0 File Offset: 0x00015FF0
		private void DoColorsPage(Rect inRect)
		{
			float x;
			float y;
			float width;
			MyModTemplateSettings.BeginPageScroll(inRect, MyModTemplateSettings.SettingsPage.Colors, out x, out y, out width);
			for (int i = 0; i < MyModTemplateSettings.AllColorSettings.Length; i++)
			{
				MyModTemplateSettings.ColorSetting cs = MyModTemplateSettings.AllColorSettings[i];
				if (cs.shown == null || cs.shown())
				{
					y = this.DoColorRow(x, y, width, cs.get, cs.set, cs.labelKey.Translate());
				}
			}
			y += 4f;
			if (Widgets.ButtonText(new Rect(x, y, width, 32f), "BetterInspectPane.ResetColors".Translate(), true, true, true, null))
			{
				MyModTemplateSettings.ResetColorsToDefault();
			}
			y += 36f;
			MyModTemplateSettings.EndPageScroll(MyModTemplateSettings.SettingsPage.Colors, y);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00017EB8 File Offset: 0x000160B8
		private void DoEffectsPage(Rect inRect)
		{
			float x;
			float y;
			float width;
			MyModTemplateSettings.BeginPageScroll(inRect, MyModTemplateSettings.SettingsPage.Effects, out x, out y, out width);
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.EnableEaseEffect".Translate(), ref MyModTemplateSettings.enableEaseEffect, false, null, null, false, false);
			y += 26f;
			if (MyModTemplateSettings.enableEaseEffect)
			{
				MyModTemplateSettings.easeSpeed = MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 24f), MyModTemplateSettings.easeSpeed, 0.01f, 1f, false, "BetterInspectPane.EaseSpeed".Translate(MyModTemplateSettings.easeSpeed.ToStringPercent()), null, null, 0.01f);
				y += 42f;
				Widgets.Label(new Rect(x, y, width, 24f), "BetterInspectPane.EasingStyle".Translate());
				y += 26f;
				foreach (object obj in Enum.GetValues(typeof(MyModTemplateSettings.EasingStyle)))
				{
					MyModTemplateSettings.EasingStyle style = (MyModTemplateSettings.EasingStyle)obj;
					if (Widgets.RadioButtonLabeled(new Rect(x + 12f, y, width - 12f, 24f), ("BetterInspectPane.EasingStyle_" + style.ToString()).Translate(), MyModTemplateSettings.easingStyle == style, false))
					{
						MyModTemplateSettings.easingStyle = style;
					}
					y += 26f;
				}
				y += 4f;
			}
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.EnableExplosiveThreshold".Translate(), ref MyModTemplateSettings.enableExplosiveThreshold, false, null, null, false, false);
			y += 26f;
			if (MyModTemplateSettings.enableExplosiveThreshold)
			{
				Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.ThinExplosiveMarker".Translate(), ref MyModTemplateSettings.thinExplosiveMarker, false, null, null, false, false);
				y += 26f;
			}
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.EnableExtraNormalObjectText".Translate(), ref MyModTemplateSettings.enableExtraNormalObjectText, false, null, null, false, false);
			y += 26f;
			if (MyModTemplateSettings.enableExtraNormalObjectText)
			{
				float indent = 20f;
				Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.EnableExtraFactionText".Translate(), ref MyModTemplateSettings.enableExtraFactionText, false, null, null, false, false);
				y += 26f;
				if (MyModTemplateSettings.enableExtraFactionText)
				{
					Widgets.CheckboxLabeled(new Rect(x + indent * 2f, y, width - indent * 2f, 24f), "BetterInspectPane.HideFactionPlayerText".Translate(), ref MyModTemplateSettings.hideFactionPlayerText, false, null, null, false, false);
					y += 26f;
					Widgets.CheckboxLabeled(new Rect(x + indent * 2f, y, width - indent * 2f, 24f), "BetterInspectPane.HideFactionNoneText".Translate(), ref MyModTemplateSettings.hideFactionNoneText, false, null, null, false, false);
					y += 26f;
				}
				Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.EnableExtraMarketValueText".Translate(), ref MyModTemplateSettings.enableExtraMarketValueText, false, null, null, false, false);
				y += 26f;
				Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.EnableExtraWeaponText".Translate(), ref MyModTemplateSettings.enableExtraWeaponText, false, null, null, false, false);
				y += 26f;
				if (MyModTemplateSettings.enableExtraWeaponText)
				{
					Widgets.CheckboxLabeled(new Rect(x + indent * 2f, y, width - indent * 2f, 24f), "BetterInspectPane.EnableExtraWeaponDamageText".Translate(), ref MyModTemplateSettings.enableExtraWeaponDamageText, false, null, null, false, false);
					y += 26f;
					Widgets.CheckboxLabeled(new Rect(x + indent * 2f, y, width - indent * 2f, 24f), "BetterInspectPane.EnableExtraWeaponRangeText".Translate(), ref MyModTemplateSettings.enableExtraWeaponRangeText, false, null, null, false, false);
					y += 26f;
					Widgets.CheckboxLabeled(new Rect(x + indent * 2f, y, width - indent * 2f, 24f), "BetterInspectPane.EnableExtraWeaponCooldownText".Translate(), ref MyModTemplateSettings.enableExtraWeaponCooldownText, false, null, null, false, false);
					y += 26f;
					Widgets.CheckboxLabeled(new Rect(x + indent * 2f, y, width - indent * 2f, 24f), "BetterInspectPane.EnableExtraWeaponDpsText".Translate(), ref MyModTemplateSettings.enableExtraWeaponDpsText, false, null, null, false, false);
					y += 26f;
					Widgets.CheckboxLabeled(new Rect(x + indent * 2f, y, width - indent * 2f, 24f), "BetterInspectPane.EnableExtraWeaponArmorPenText".Translate(), ref MyModTemplateSettings.enableExtraWeaponArmorPenText, false, null, null, false, false);
					y += 26f;
				}
				Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.EnableExtraApparelText".Translate(), ref MyModTemplateSettings.enableExtraApparelText, false, null, null, false, false);
				y += 26f;
				if (MyModTemplateSettings.enableExtraApparelText)
				{
					Widgets.CheckboxLabeled(new Rect(x + indent * 2f, y, width - indent * 2f, 24f), "BetterInspectPane.EnableExtraApparelLayerText".Translate(), ref MyModTemplateSettings.enableExtraApparelLayerText, false, null, null, false, false);
					y += 26f;
					Widgets.CheckboxLabeled(new Rect(x + indent * 2f, y, width - indent * 2f, 24f), "BetterInspectPane.EnableExtraApparelSharpArmorText".Translate(), ref MyModTemplateSettings.enableExtraApparelSharpArmorText, false, null, null, false, false);
					y += 26f;
					Widgets.CheckboxLabeled(new Rect(x + indent * 2f, y, width - indent * 2f, 24f), "BetterInspectPane.EnableExtraApparelBluntArmorText".Translate(), ref MyModTemplateSettings.enableExtraApparelBluntArmorText, false, null, null, false, false);
					y += 26f;
					Widgets.CheckboxLabeled(new Rect(x + indent * 2f, y, width - indent * 2f, 24f), "BetterInspectPane.EnableExtraApparelHeatArmorText".Translate(), ref MyModTemplateSettings.enableExtraApparelHeatArmorText, false, null, null, false, false);
					y += 26f;
				}
				Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.EnableExtraNutritionText".Translate(), ref MyModTemplateSettings.enableExtraNutritionText, false, null, null, false, false);
				y += 26f;
				Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.EnableExtraBeautyText".Translate(), ref MyModTemplateSettings.enableExtraBeautyText, false, null, null, false, false);
				y += 26f;
				Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.EnableExtraComfortText".Translate(), ref MyModTemplateSettings.enableExtraComfortText, false, null, null, false, false);
				y += 26f;
				Widgets.CheckboxLabeled(new Rect(x + indent, y, width - indent, 24f), "BetterInspectPane.EnableExtraCeHeightText".Translate(), ref MyModTemplateSettings.enableExtraCeHeightText, false, null, null, false, false);
				y += 26f;
			}
			bool icpActive = InfoCardPlusReflection.IsActive;
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.EnableExtraPawnText".Translate(), ref MyModTemplateSettings.enableExtraPawnText, false, null, null, false, false);
			y += 26f;
			if (MyModTemplateSettings.enableExtraPawnText)
			{
				float indent2 = 20f;
				Widgets.CheckboxLabeled(new Rect(x + indent2, y, width - indent2, 24f), "BetterInspectPane.EnableExtraPawnTraitText".Translate(), ref MyModTemplateSettings.enableExtraPawnTraitText, false, null, null, false, false);
				y += 26f;
				Widgets.CheckboxLabeled(new Rect(x + indent2, y, width - indent2, 24f), "BetterInspectPane.EnableExtraButcherText".Translate(), ref MyModTemplateSettings.enableExtraButcherText, false, null, null, false, false);
				y += 26f;
				Widgets.CheckboxLabeled(new Rect(x + indent2, y, width - indent2, 24f), "BetterInspectPane.EnableExtraCeHeightPawnText".Translate(), ref MyModTemplateSettings.enableExtraCeHeightPawnText, false, null, null, false, false);
				y += 26f;
				Rect rect = new Rect(x + indent2, y, width - indent2, 24f);
				if (!icpActive)
				{
					GUI.color = Color.gray;
				}
				Widgets.CheckboxLabeled(rect, "BetterInspectPane.EnableInfoCardPlusPinsPawn".Translate(), ref MyModTemplateSettings.enableInfoCardPlusPinsPawn, !icpActive, null, null, false, false);
				if (!icpActive)
				{
					GUI.color = Color.white;
				}
				TooltipHandler.TipRegion(rect, "BetterInspectPane.EnableInfoCardPlusPinsPawn_Tip".Translate());
				y += 26f;
			}
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.EnableExtraMapTileText".Translate(), ref MyModTemplateSettings.enableExtraMapTileText, false, null, null, false, false);
			y += 26f;
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.EnableExtraNaturalGoodwillText".Translate(), ref MyModTemplateSettings.enableExtraNaturalGoodwillText, false, null, null, false, false);
			y += 26f;
			Widgets.CheckboxLabeled(new Rect(x, y, width, 24f), "BetterInspectPane.EnableExtraFactionDefLabelText".Translate(), ref MyModTemplateSettings.enableExtraFactionDefLabelText, false, null, null, false, false);
			y += 26f;
			Rect rect2 = new Rect(x, y, width, 24f);
			if (!icpActive)
			{
				GUI.color = Color.gray;
			}
			Widgets.CheckboxLabeled(rect2, "BetterInspectPane.EnableInfoCardPlusPins".Translate(), ref MyModTemplateSettings.enableInfoCardPlusPins, !icpActive, null, null, false, false);
			if (!icpActive)
			{
				GUI.color = Color.white;
			}
			TooltipHandler.TipRegion(rect2, "BetterInspectPane.EnableInfoCardPlusPins_Tip".Translate());
			y += 26f;
			if (MyModTemplateSettings.enableInfoCardPlusPins)
			{
				float icpIndent = 20f;
				if (!icpActive)
				{
					GUI.color = Color.gray;
				}
				Widgets.CheckboxLabeled(new Rect(x + icpIndent, y, width - icpIndent, 24f), "BetterInspectPane.EnableInfoCardPlusPinsHighlight".Translate(), ref MyModTemplateSettings.enableInfoCardPlusPinsHighlight, !icpActive, null, null, false, false);
				if (!icpActive)
				{
					GUI.color = Color.white;
				}
				y += 26f;
				float icpPosLabelW = 120f;
				if (!icpActive)
				{
					GUI.color = Color.gray;
				}
				Widgets.Label(new Rect(x + icpIndent, y, icpPosLabelW, 24f), "BetterInspectPane.InfoCardPlusPinnedPosition".Translate());
				if (!icpActive)
				{
					GUI.color = Color.white;
				}
				MyModTemplateSettings.DoEnumDropdown<MyModTemplateSettings.InfoCardPlusPinnedPosition>(x + icpIndent + icpPosLabelW + 4f, y - 3f, width - icpIndent - icpPosLabelW - 4f, 24f, "BetterInspectPane.EnableInfoCardPlusPins_Tip".Translate(), icpActive, MyModTemplateSettings.infoCardPlusPinnedPosition, delegate(MyModTemplateSettings.InfoCardPlusPinnedPosition v)
				{
					MyModTemplateSettings.infoCardPlusPinnedPosition = v;
				}, (MyModTemplateSettings.InfoCardPlusPinnedPosition v) => ("BetterInspectPane.InfoCardPlusPinnedPosition_" + v.ToString()).Translate());
				y += 26f;
			}
			y += 4f;
			Rect rect3 = new Rect(x, y, width, 24f);
			Widgets.CheckboxLabeled(rect3, "BetterInspectPane.EnableSelectionLimitModify".Translate(), ref MyModTemplateSettings.enableSelectionLimitModify, false, null, null, false, false);
			TooltipHandler.TipRegion(rect3, "BetterInspectPane.EnableSelectionLimitModify_Tip".Translate());
			y += 26f;
			if (MyModTemplateSettings.enableSelectionLimitModify)
			{
				MyModTemplateSettings.selectionLimit = Mathf.RoundToInt(MyModTemplateSettings.HorizontalSlider(new Rect(x, y, width, 40f), (float)MyModTemplateSettings.selectionLimit, 1f, 1000f, false, "BetterInspectPane.SelectionLimit".Translate(MyModTemplateSettings.selectionLimit), null, null, 1f));
				y += 42f;
			}
			Rect rect4 = new Rect(x, y, width, 24f);
			Widgets.CheckboxLabeled(rect4, "BetterInspectPane.EnableImprovedShiftSelection".Translate(), ref MyModTemplateSettings.enableImprovedShiftSelection, false, null, null, false, false);
			TooltipHandler.TipRegion(rect4, "BetterInspectPane.EnableImprovedShiftSelection_Tip".Translate());
			y += 26f;
			Rect rect5 = new Rect(x, y, width, 24f);
			Widgets.CheckboxLabeled(rect5, "BetterInspectPane.EnableCtrlSelection".Translate(), ref MyModTemplateSettings.enableCtrlSelection, false, null, null, false, false);
			TooltipHandler.TipRegion(rect5, "BetterInspectPane.EnableCtrlSelection_Tip".Translate());
			y += 26f;
			Rect rect6 = new Rect(x, y, width, 24f);
			Widgets.CheckboxLabeled(rect6, "BetterInspectPane.EnableDragBoxPreview".Translate(), ref MyModTemplateSettings.enableDragBoxPreview, false, null, null, false, false);
			TooltipHandler.TipRegion(rect6, "BetterInspectPane.EnableDragBoxPreview_Tip".Translate());
			y += 26f;
			if (MyModTemplateSettings.enableDragBoxPreview)
			{
				Rect rect7 = new Rect(x + 20f, y, width - 20f, 24f);
				Widgets.CheckboxLabeled(rect7, "BetterInspectPane.DragBoxPreviewShowCount".Translate(), ref MyModTemplateSettings.dragBoxPreviewShowCount, false, null, null, false, false);
				TooltipHandler.TipRegion(rect7, "BetterInspectPane.DragBoxPreviewShowCount_Tip".Translate());
				y += 26f;
			}
			Rect rect8 = new Rect(x, y, width, 24f);
			Widgets.CheckboxLabeled(rect8, "BetterInspectPane.EnableRememberOpenTab".Translate(), ref MyModTemplateSettings.rememberOpenTab, false, null, null, false, false);
			TooltipHandler.TipRegion(rect8, "BetterInspectPane.EnableRememberOpenTab_Tip".Translate());
			y += 26f;
			Rect rect9 = new Rect(x, y, width, 24f);
			Widgets.CheckboxLabeled(rect9, "BetterInspectPane.EnableEscQuickClose".Translate(), ref MyModTemplateSettings.enableEscQuickClose, false, null, null, false, false);
			TooltipHandler.TipRegion(rect9, "BetterInspectPane.EnableEscQuickClose_Tip".Translate());
			y += 26f;
			MyModTemplateSettings.EndPageScroll(MyModTemplateSettings.SettingsPage.Effects, y);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00018BD0 File Offset: 0x00016DD0
		private static float DoLayoutRow(float x, float y, float width, MyModTemplateSettings.LayoutMode mode, Action<MyModTemplateSettings.LayoutMode> setMode, float gap, Action<float> setGap, bool evenSplit, Action<bool> setEvenSplit)
		{
			string layoutLabel = "BetterInspectPane.Layout".Translate();
			float layoutLabelW = Text.CalcSize(layoutLabel).x;
			float itemY = y + 8f;
			Widgets.Label(new Rect(x, itemY, layoutLabelW, 24f), layoutLabel);
			float cx = x + layoutLabelW + 4f;
			MyModTemplateSettings.DoEnumDropdown<MyModTemplateSettings.LayoutMode>(cx, itemY - 3f, 120f, 24f, "BetterInspectPane.Layout".Translate(), true, mode, setMode, (MyModTemplateSettings.LayoutMode v) => ("BetterInspectPane.Layout_" + v.ToString()).Translate());
			cx += 134f;
			if (mode != MyModTemplateSettings.LayoutMode.Single)
			{
				float gapW = 170f;
				setGap(MyModTemplateSettings.HorizontalSlider(new Rect(cx, y, gapW, 40f), gap, 0f, 12f, false, "BetterInspectPane.ColumnGap".Translate(Mathf.RoundToInt(gap)), null, null, 1f));
				cx += gapW + 14f;
			}
			if (mode == MyModTemplateSettings.LayoutMode.Three || mode == MyModTemplateSettings.LayoutMode.Four)
			{
				Rect rect = new Rect(cx, itemY, width - cx, 24f);
				Widgets.CheckboxLabeled(rect, "BetterInspectPane.EvenSplitTwoBarRows".Translate(), ref evenSplit, false, null, null, false, false);
				TooltipHandler.TipRegion(rect, "BetterInspectPane.EvenSplitTwoBarRowsTip".Translate());
				setEvenSplit(evenSplit);
			}
			return y + 42f;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00018D24 File Offset: 0x00016F24
		private static float DoBarSettingsRows(float x, float y, float width, List<MyModTemplateSettings.BarType> orderList, Dictionary<MyModTemplateSettings.BarType, MyModTemplateSettings.BarSetting> allBars, bool spanEnabled)
		{
			for (int i = 0; i < orderList.Count; i++)
			{
				y = MyModTemplateSettings.DoBarRow(x, y, width, allBars[orderList[i]], spanEnabled, orderList, i);
			}
			return y;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00018D60 File Offset: 0x00016F60
		private static float DoBarRow(float x, float y, float width, MyModTemplateSettings.BarSetting bar, bool spanEnabled, List<MyModTemplateSettings.BarType> orderList, int index)
		{
			float gap = 8f;
			float checkSize = 24f;
			Rect checkRect = new Rect(x, y + (24f - checkSize) * 0.5f, checkSize, checkSize);
			bool enabled = bar.enabled;
			Widgets.Checkbox(checkRect.x, checkRect.y, ref enabled, 24f, bar.setEnabled == null, false, null, null);
			if (enabled != bar.enabled && bar.setEnabled != null)
			{
				bar.setEnabled(enabled);
			}
			if (bar.enableKey != null)
			{
				TooltipHandler.TipRegion(checkRect, bar.enableKey.Translate());
			}
			float cx = x + (checkSize + gap);
			float nameW = 75f;
			Widgets.Label(new Rect(cx, y, nameW, 24f), bar.name);
			cx += nameW + gap;
			string valueStyleLabel = "BetterInspectPane.ValueStyleLabel".Translate();
			float valueStyleLabelW = Text.CalcSize(valueStyleLabel).x;
			Widgets.Label(new Rect(cx, y, valueStyleLabelW, 24f), valueStyleLabel);
			cx += valueStyleLabelW + 4f;
			float valueStyleBtnW = 95f;
			MyModTemplateSettings.DoEnumDropdown<MyModTemplateSettings.ValueDisplayStyle>(cx, y - 3f, valueStyleBtnW, 24f, "BetterInspectPane.ValueStyleLabel".Translate(), true, bar.valueStyle, bar.setValueStyle, (MyModTemplateSettings.ValueDisplayStyle v) => ("BetterInspectPane.ValueStyle_" + v.ToString()).Translate());
			cx += valueStyleBtnW + gap;
			string spanLabel = "BetterInspectPane.BarSpan".Translate();
			float spanLabelW = Text.CalcSize(spanLabel).x;
			Widgets.Label(new Rect(cx, y, spanLabelW, 24f), spanLabel);
			cx += spanLabelW + 4f;
			float spanBtnW = 105f;
			MyModTemplateSettings.DoEnumDropdown<MyModTemplateSettings.BarSpan>(cx, y - 3f, spanBtnW, 24f, "BetterInspectPane.BarSpan".Translate(), spanEnabled, bar.span, bar.setSpan, (MyModTemplateSettings.BarSpan v) => ("BetterInspectPane.BarSpan_" + v.ToString()).Translate());
			cx += spanBtnW + gap;
			string orderLabel = "BetterInspectPane.BarOrder".Translate();
			float orderLabelW = Text.CalcSize(orderLabel).x;
			Widgets.Label(new Rect(cx, y, orderLabelW, 24f), orderLabel);
			cx += orderLabelW + 4f;
			float arrowW = 26f;
			Rect upRect = new Rect(cx, y - 3f, arrowW, 24f);
			if (index > 0)
			{
				if (Widgets.ButtonText(upRect, "▲", true, true, true, null))
				{
					MyModTemplateSettings.BarType tmp = orderList[index];
					orderList[index] = orderList[index - 1];
					orderList[index - 1] = tmp;
				}
			}
			else
			{
				MyModTemplateSettings.DrawDisabledText(upRect, "▲");
			}
			TooltipHandler.TipRegion(upRect, "BetterInspectPane.MoveUp".Translate());
			cx += arrowW + 2f;
			Rect downRect = new Rect(cx, y - 3f, arrowW, 24f);
			if (index < orderList.Count - 1)
			{
				if (Widgets.ButtonText(downRect, "▼", true, true, true, null))
				{
					MyModTemplateSettings.BarType tmp2 = orderList[index];
					orderList[index] = orderList[index + 1];
					orderList[index + 1] = tmp2;
				}
			}
			else
			{
				MyModTemplateSettings.DrawDisabledText(downRect, "▼");
			}
			TooltipHandler.TipRegion(downRect, "BetterInspectPane.MoveDown".Translate());
			cx += arrowW;
			if (enabled)
			{
				cx += gap;
				string whiteFontLabel = "BetterInspectPane.WhiteFont".Translate();
				float whiteFontW = Text.CalcSize(whiteFontLabel).x + 26f;
				Rect rect = new Rect(cx, y - 3f, whiteFontW, 24f);
				bool whiteFont = MyModTemplateSettings.WhiteFontFor(bar.type);
				Widgets.CheckboxLabeled(rect, whiteFontLabel, ref whiteFont, false, null, null, false, false);
				if (whiteFont != MyModTemplateSettings.WhiteFontFor(bar.type))
				{
					if (whiteFont)
					{
						MyModTemplateSettings.barWhiteFont.Add(bar.type);
					}
					else
					{
						MyModTemplateSettings.barWhiteFont.Remove(bar.type);
					}
				}
				TooltipHandler.TipRegion(rect, "BetterInspectPane.WhiteFontTip".Translate());
				cx += whiteFontW;
			}
			if (enabled && bar.autoHide != null && bar.setAutoHide != null)
			{
				cx += gap;
				string autoHideLabel = "BetterInspectPane.AutoHideBar".Translate(bar.autoHideExtreme ?? "0%");
				float autoHideW = Text.CalcSize(autoHideLabel).x + 26f;
				Rect autoHideRect = new Rect(cx, y - 3f, autoHideW, 24f);
				bool autoHide = bar.autoHide.Value;
				Widgets.CheckboxLabeled(autoHideRect, autoHideLabel, ref autoHide, false, null, null, false, false);
				if (autoHide != bar.autoHide.Value)
				{
					bar.setAutoHide(autoHide);
				}
				if (bar.autoHideTip != null)
				{
					TooltipHandler.TipRegion(autoHideRect, bar.autoHideTip.Translate(bar.autoHideExtreme ?? "0%"));
				}
				cx += autoHideW;
			}
			if (enabled)
			{
				y += 26f;
				float sliderGap = 14f;
				float halfW = (width - sliderGap) * 0.5f;
				bar.setHeightOffset(MyModTemplateSettings.HorizontalSlider(new Rect(x, y, halfW, 24f), bar.heightOffset, bar.minHeightOffset, bar.maxHeightOffset, false, "BetterInspectPane.BarHeightOffset".Translate(MyModTemplateSettings.FormatHeightOffset(bar.heightOffset)), null, null, 1f));
				bar.setFontScale(MyModTemplateSettings.HorizontalSlider(new Rect(x + halfW + sliderGap, y, halfW, 24f), bar.fontScale, 0.5f, 2f, false, "BetterInspectPane.BarFontScale".Translate(bar.fontScale.ToStringPercent("F0")), null, null, 0.05f));
				y += 42f;
			}
			else
			{
				y += 26f;
			}
			return y;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0001935C File Offset: 0x0001755C
		private static string FormatHeightOffset(float offset)
		{
			int rounded = Mathf.RoundToInt(offset);
			if (rounded <= 0)
			{
				return rounded.ToString();
			}
			return "+" + rounded.ToString();
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0001938D File Offset: 0x0001758D
		private static void DrawDisabledText(Rect rect, string text)
		{
			GUI.color = Color.gray;
			Text.Anchor = TextAnchor.MiddleCenter;
			Widgets.Label(rect, text);
			Text.Anchor = TextAnchor.UpperLeft;
			GUI.color = Color.white;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000193B8 File Offset: 0x000175B8
		private static void DoEnumDropdown<[Nullable(0)] T>(float x, float y, float width, float height, string tooltip, bool enabled, T current, Action<T> setter, Func<T, string> labelOf) where T : Enum
		{
			Rect rect = new Rect(x, y, width, height);
			string text = labelOf(current);
			if (!enabled)
			{
				Rect tr = rect;
				tr.y += 1f;
				MyModTemplateSettings.DrawDisabledText(tr, text);
				TooltipHandler.TipRegion(rect, tooltip);
				return;
			}
			if (Widgets.ButtonText(rect, text, true, true, true, null))
			{
				List<FloatMenuOption> options = new List<FloatMenuOption>();
				foreach (object obj in Enum.GetValues(typeof(T)))
				{
					T v = (T)((object)obj);
					T captured = v;
					options.Add(new FloatMenuOption(labelOf(captured), delegate()
					{
						setter(captured);
					}, MenuOptionPriority.Default, null, null, 0f, null, null, true, 0));
				}
				Find.WindowStack.Add(new FloatMenu(options));
			}
			TooltipHandler.TipRegion(rect, tooltip);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000194F8 File Offset: 0x000176F8
		private float DoColorRow(float x, float y, float width, Func<Color> getColor, Action<Color> setColor, string label)
		{
			Color color = getColor();
			float row1H = 28f;
			float labelW = 200f;
			float swatchSize = row1H - 4f;
			float gap = 6f;
			Widgets.Label(new Rect(x, y, labelW, row1H), label);
			Rect swatch = new Rect(x + labelW + gap, y + (row1H - swatchSize) / 2f, swatchSize, swatchSize);
			Widgets.DrawBoxSolid(swatch, color);
			Widgets.DrawBox(swatch, 1, null);
			float buttonX = swatch.xMax + gap;
			if (Widgets.ButtonText(new Rect(buttonX, y, width - buttonX, row1H), "BetterInspectPane.ChangeColor".Translate(), true, true, true, null))
			{
				Find.WindowStack.Add(new Dialog_MyModColorPicker(color, setColor));
			}
			y += row1H + 4f;
			float row2H = 24f;
			float alphaLabelW = Text.CalcSize("BetterInspectPane.AlphaLabel".Translate()).x;
			float pctW = 46f;
			float sliderW = width - alphaLabelW - 4f - pctW;
			Widgets.Label(new Rect(x, y, alphaLabelW, row2H), "BetterInspectPane.AlphaLabel".Translate());
			float newAlpha = MyModTemplateSettings.HorizontalSlider(new Rect(x + alphaLabelW + 4f, y, sliderW, row2H), color.a, 0f, 1f, true, null, null, null, 0.01f);
			Widgets.Label(new Rect(x + alphaLabelW + 4f + sliderW, y, pctW, row2H), newAlpha.ToStringPercent("F0"));
			if (Mathf.Abs(newAlpha - color.a) > 0.001f)
			{
				setColor(new Color(color.r, color.g, color.b, newAlpha));
			}
			return y + row2H + 4f;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x000196AC File Offset: 0x000178AC
		[NullableContext(2)]
		private static float HorizontalSlider(Rect rect, float value, float min, float max, bool middleAlignment = false, string label = null, string leftAlignedLabel = null, string rightAlignedLabel = null, float roundTo = -1f)
		{
			Rect drawRect = rect;
			if (middleAlignment || !string.IsNullOrEmpty(label))
			{
				drawRect.y += Mathf.Round((drawRect.height - 10f) / 2f);
			}
			if (!string.IsNullOrEmpty(label))
			{
				drawRect.y += 5f;
			}
			if (!string.IsNullOrEmpty(label) || !string.IsNullOrEmpty(leftAlignedLabel) || !string.IsNullOrEmpty(rightAlignedLabel))
			{
				TextAnchor anchor = Text.Anchor;
				GameFont font = Text.Font;
				Text.Font = GameFont.Small;
				float num2 = string.IsNullOrEmpty(label) ? 18f : Text.CalcSize(label).y;
				Rect labelRect = new Rect(drawRect.x, drawRect.y - num2 + 3f, drawRect.width, drawRect.height);
				if (!string.IsNullOrEmpty(leftAlignedLabel))
				{
					Text.Anchor = TextAnchor.UpperLeft;
					Widgets.Label(labelRect, leftAlignedLabel);
				}
				if (!string.IsNullOrEmpty(rightAlignedLabel))
				{
					Text.Anchor = TextAnchor.UpperRight;
					Widgets.Label(labelRect, rightAlignedLabel);
				}
				if (!string.IsNullOrEmpty(label))
				{
					Text.Anchor = TextAnchor.UpperCenter;
					Widgets.Label(labelRect, label);
				}
				Text.Anchor = anchor;
				Text.Font = font;
			}
			return Widgets.HorizontalSlider(new Rect(rect.x, drawRect.y, rect.width, 18f), value, min, max, false, null, null, null, roundTo);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00019800 File Offset: 0x00017A00
		public static float LineHeightForSize(int size)
		{
			GUIStyle guistyle = Text.fontStyles[1];
			int prev = guistyle.fontSize;
			guistyle.fontSize = size;
			float height = guistyle.lineHeight;
			guistyle.fontSize = prev;
			return height;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00019830 File Offset: 0x00017A30
		public static float BarTextLineHeight(int size, bool useTinyFont)
		{
			return MyModTemplateSettings.LineHeightForStyle((useTinyFont && Text.TinyFontSupported) ? GameFont.Tiny : GameFont.Small, size);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00019848 File Offset: 0x00017A48
		private static float LineHeightForStyle(GameFont slot, int size)
		{
			GUIStyle guistyle = Text.fontStyles[(int)slot];
			int prev = guistyle.fontSize;
			guistyle.fontSize = Mathf.Max(1, size);
			float height = guistyle.lineHeight;
			guistyle.fontSize = prev;
			return height;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00019880 File Offset: 0x00017A80
		private static void EnsureOrderListValid(List<MyModTemplateSettings.BarType> orderList, MyModTemplateSettings.BarType[] defaults)
		{
			if (orderList == null)
			{
				return;
			}
			List<MyModTemplateSettings.BarType> result = new List<MyModTemplateSettings.BarType>(defaults.Length);
			for (int i = 0; i < orderList.Count; i++)
			{
				MyModTemplateSettings.BarType t = orderList[i];
				if (!result.Contains(t))
				{
					result.Add(t);
				}
			}
			for (int j = 0; j < defaults.Length; j++)
			{
				if (!result.Contains(defaults[j]))
				{
					result.Add(defaults[j]);
				}
			}
			orderList.Clear();
			orderList.AddRange(result);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x000198F2 File Offset: 0x00017AF2
		private static void EnsureWhiteFontReady()
		{
			if (MyModTemplateSettings.barWhiteFont == null)
			{
				MyModTemplateSettings.barWhiteFont = new HashSet<MyModTemplateSettings.BarType>
				{
					MyModTemplateSettings.BarType.Freshness,
					MyModTemplateSettings.BarType.Growth,
					MyModTemplateSettings.BarType.Research,
					MyModTemplateSettings.BarType.Pain
				};
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00019927 File Offset: 0x00017B27
		public static bool WhiteFontFor(MyModTemplateSettings.BarType type)
		{
			MyModTemplateSettings.EnsureWhiteFontReady();
			return MyModTemplateSettings.barWhiteFont.Contains(type);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00019939 File Offset: 0x00017B39
		public static float BarHeightFor(float heightOffset)
		{
			return MyModTemplateSettings.defaultBarHeight + heightOffset;
		}

		// Token: 0x0400016F RID: 367
		private const float ItemGap = 4f;

		// Token: 0x04000170 RID: 368
		private const float RowHeight = 24f;

		// Token: 0x04000171 RID: 369
		private const float RowGap = 26f;

		// Token: 0x04000172 RID: 370
		private const float SliderHeight = 40f;

		// Token: 0x04000173 RID: 371
		private const float SliderGap = 42f;

		// Token: 0x04000174 RID: 372
		private const float ScrollbarGutter = 16f;

		// Token: 0x04000175 RID: 373
		private const float PageTopPadding = 4f;

		// Token: 0x04000176 RID: 374
		private const float dropdownNudgeY = 3f;

		// Token: 0x04000177 RID: 375
		public const GameFont BaseFontSlot = GameFont.Small;

		// Token: 0x04000178 RID: 376
		private static readonly Color DefaultFullColor = new Color(0.3f, 0.69f, 0.2f);

		// Token: 0x04000179 RID: 377
		private static readonly Color DefaultMidColor = new Color(0.95f, 0.85f, 0.2f);

		// Token: 0x0400017A RID: 378
		private static readonly Color DefaultLowColor = new Color(0.85f, 0.2f, 0.2f);

		// Token: 0x0400017B RID: 379
		private static readonly Color DefaultEmptyColor = new Color(0.25f, 0.25f, 0.25f);

		// Token: 0x0400017C RID: 380
		private static readonly Color DefaultShieldColor = new Color(0.4f, 0.7f, 1f);

		// Token: 0x0400017D RID: 381
		private static readonly Color DefaultAmmoColor = new Color(0.45f, 0.45f, 0.45f);

		// Token: 0x0400017E RID: 382
		private static readonly Color DefaultFreshnessColor = new Color(0.2f, 0.35f, 0.65f);

		// Token: 0x0400017F RID: 383
		private static readonly Color DefaultWorkColor = new Color(0.85f, 0.85f, 0.85f);

		// Token: 0x04000180 RID: 384
		private static readonly Color DefaultGrowthColor = new Color(0.1f, 0.45f, 0.15f);

		// Token: 0x04000181 RID: 385
		private static readonly Color DefaultTimeRemainingColor = new Color(0.85f, 0.85f, 0.85f);

		// Token: 0x04000182 RID: 386
		private static readonly Color DefaultExplosiveColor = new Color(1f, 1f, 0f, 0.4f);

		// Token: 0x04000183 RID: 387
		private static readonly Color DefaultBatteryColor = new Color(1f, 0.85f, 0.1f);

		// Token: 0x04000184 RID: 388
		private static readonly Color DefaultPowerGridColor = new Color(0.7f, 0.65f, 0.1f);

		// Token: 0x04000185 RID: 389
		private static readonly Color DefaultResearchColor = new Color(0.1f, 0.25f, 0.75f);

		// Token: 0x04000186 RID: 390
		private static readonly Color DefaultMaintenanceColor = new Color(0.78f, 0.55f, 0.95f);

		// Token: 0x04000187 RID: 391
		private static readonly Color DefaultPipeNetColor = new Color(1f, 1f, 1f);

		// Token: 0x04000188 RID: 392
		private static readonly Color DefaultCooldownColor = new Color(0.6f, 0.85f, 1f);

		// Token: 0x04000189 RID: 393
		private static readonly Color DefaultGrowingColor = new Color(0.1f, 0.8f, 0.15f);

		// Token: 0x0400018A RID: 394
		private static readonly Color DefaultZoneGrowthColor = new Color(0.1f, 0.8f, 0.15f);

		// Token: 0x0400018B RID: 395
		private static readonly Color DefaultStorageColor = new Color(0.9f, 0.9f, 0.9f);

		// Token: 0x0400018C RID: 396
		private static readonly Color DefaultFishingColor = new Color(0.3f, 0.6f, 1f);

		// Token: 0x0400018D RID: 397
		private static readonly Color DefaultMultiSelectBorderColor = new Color(0.72f, 0.72f, 0.72f);

		// Token: 0x0400018E RID: 398
		private static readonly Color DefaultHealthBackgroundColor = new Color(1f, 0f, 0f, 0.25f);

		// Token: 0x0400018F RID: 399
		private static readonly Color DefaultChargeColor = new Color(0.7f, 0.4f, 1f);

		// Token: 0x04000190 RID: 400
		private static readonly Color DefaultBloodColor = new Color(1f, 0.4f, 0.4f);

		// Token: 0x04000191 RID: 401
		private static readonly Color DefaultMoodColor = new Color(0f, 0.8f, 0.8f);

		// Token: 0x04000192 RID: 402
		private static readonly Color DefaultFoodColor = new Color(0.9f, 0.55f, 0.15f);

		// Token: 0x04000193 RID: 403
		private static readonly Color DefaultRestColor = new Color(0.55f, 0.6f, 0.85f);

		// Token: 0x04000194 RID: 404
		private static readonly Color DefaultJoyColor = new Color(0.85f, 0.45f, 0.85f);

		// Token: 0x04000195 RID: 405
		private static readonly Color DefaultMechEnergyColor = new Color(0.8f, 0.8f, 0f);

		// Token: 0x04000196 RID: 406
		private static readonly Color DefaultMilkColor = new Color(0.95f, 0.95f, 0.95f);

		// Token: 0x04000197 RID: 407
		private static readonly Color DefaultWoolColor = new Color(0.8f, 0.72f, 0.55f);

		// Token: 0x04000198 RID: 408
		private static readonly Color DefaultBreedingColor = new Color(0.95f, 0.55f, 0.75f);

		// Token: 0x04000199 RID: 409
		private static readonly Color DefaultPainColor = new Color(0.85f, 0.18f, 0.18f);

		// Token: 0x0400019A RID: 410
		private static readonly Color DefaultBladderColor = new Color(0.95f, 0.8f, 0.25f);

		// Token: 0x0400019B RID: 411
		private static readonly Color DefaultHygieneColor = new Color(0.35f, 0.8f, 0.95f);

		// Token: 0x0400019C RID: 412
		private static readonly Color DefaultThirstColor = new Color(0.25f, 0.55f, 0.95f);

		// Token: 0x0400019D RID: 413
		private static readonly Color DefaultStrengthColor = new Color(0.95f, 0.72f, 0.2f);

		// Token: 0x0400019E RID: 414
		private static readonly Color DefaultSkillColor = new Color(0.5f, 0.5f, 0.25f);

		// Token: 0x0400019F RID: 415
		private static readonly MyModTemplateSettings.BarType[] DefaultMainBarOrder = new MyModTemplateSettings.BarType[]
		{
			MyModTemplateSettings.BarType.Health,
			MyModTemplateSettings.BarType.Shield,
			MyModTemplateSettings.BarType.Ammo,
			MyModTemplateSettings.BarType.Freshness,
			MyModTemplateSettings.BarType.Work,
			MyModTemplateSettings.BarType.Growth,
			MyModTemplateSettings.BarType.Storage,
			MyModTemplateSettings.BarType.Battery,
			MyModTemplateSettings.BarType.PowerGrid,
			MyModTemplateSettings.BarType.Research,
			MyModTemplateSettings.BarType.Maintenance,
			MyModTemplateSettings.BarType.PipeNet,
			MyModTemplateSettings.BarType.Cooldown,
			MyModTemplateSettings.BarType.Charge
		};

		// Token: 0x040001A0 RID: 416
		private static readonly MyModTemplateSettings.BarType[] DefaultWorldObjectBarOrder = new MyModTemplateSettings.BarType[]
		{
			MyModTemplateSettings.BarType.TimeRemaining,
			MyModTemplateSettings.BarType.FactionRelation,
			MyModTemplateSettings.BarType.Strength
		};

		// Token: 0x040001A1 RID: 417
		private static readonly MyModTemplateSettings.BarType[] DefaultZoneBarOrder = new MyModTemplateSettings.BarType[]
		{
			MyModTemplateSettings.BarType.Growing,
			MyModTemplateSettings.BarType.ZoneGrowth,
			MyModTemplateSettings.BarType.Storage,
			MyModTemplateSettings.BarType.Fishing
		};

		// Token: 0x040001A2 RID: 418
		private static readonly MyModTemplateSettings.BarType[] DefaultPawnBarOrder = new MyModTemplateSettings.BarType[]
		{
			MyModTemplateSettings.BarType.Health,
			MyModTemplateSettings.BarType.Bleed,
			MyModTemplateSettings.BarType.Pain,
			MyModTemplateSettings.BarType.Mood,
			MyModTemplateSettings.BarType.Food,
			MyModTemplateSettings.BarType.Rest,
			MyModTemplateSettings.BarType.Joy,
			MyModTemplateSettings.BarType.MechEnergy,
			MyModTemplateSettings.BarType.Milk,
			MyModTemplateSettings.BarType.Wool,
			MyModTemplateSettings.BarType.Breeding,
			MyModTemplateSettings.BarType.Bladder,
			MyModTemplateSettings.BarType.Hygiene,
			MyModTemplateSettings.BarType.Thirst
		};

		// Token: 0x040001A3 RID: 419
		public static List<MyModTemplateSettings.BarType> mainBarOrder = new List<MyModTemplateSettings.BarType>(MyModTemplateSettings.DefaultMainBarOrder);

		// Token: 0x040001A4 RID: 420
		public static List<MyModTemplateSettings.BarType> worldObjectBarOrder = new List<MyModTemplateSettings.BarType>(MyModTemplateSettings.DefaultWorldObjectBarOrder);

		// Token: 0x040001A5 RID: 421
		public static List<MyModTemplateSettings.BarType> zoneBarOrder = new List<MyModTemplateSettings.BarType>(MyModTemplateSettings.DefaultZoneBarOrder);

		// Token: 0x040001A6 RID: 422
		public static List<MyModTemplateSettings.BarType> pawnBarOrder = new List<MyModTemplateSettings.BarType>(MyModTemplateSettings.DefaultPawnBarOrder);

		// Token: 0x040001A7 RID: 423
		public static HashSet<MyModTemplateSettings.BarType> barWhiteFont = new HashSet<MyModTemplateSettings.BarType>
		{
			MyModTemplateSettings.BarType.Freshness,
			MyModTemplateSettings.BarType.Growth,
			MyModTemplateSettings.BarType.Research,
			MyModTemplateSettings.BarType.Pain
		};

		// Token: 0x040001A8 RID: 424
		public static bool enabled = true;

		// Token: 0x040001A9 RID: 425
		public static bool enablePawns = true;

		// Token: 0x040001AA RID: 426
		public static bool enablePawnPolicyRow = true;

		// Token: 0x040001AB RID: 427
		public static bool overrideInspectPane = true;

		// Token: 0x040001AC RID: 428
		public static float paneMargin = 8f;

		// Token: 0x040001AD RID: 429
		public static float paneBottomMargin = 0f;

		// Token: 0x040001AE RID: 430
		public static int titleFontSize = 23;

		// Token: 0x040001AF RID: 431
		public static bool pawnShowFullName = false;

		// Token: 0x040001B0 RID: 432
		public static bool pawnTitleRelationColor = true;

		// Token: 0x040001B1 RID: 433
		public static bool pawnShowExtraButtons = true;

		// Token: 0x040001B2 RID: 434
		public static int pawnTitleFontSize = 23;

		// Token: 0x040001B3 RID: 435
		public static bool pawnShowSkills = true;

		// Token: 0x040001B4 RID: 436
		public static bool pawnSkillSplitColumns = false;

		// Token: 0x040001B5 RID: 437
		public static float pawnSkillSplitRatio = 0.5f;

		// Token: 0x040001B6 RID: 438
		public static MyModTemplateSettings.PawnSkillColumns pawnSkillColumns = MyModTemplateSettings.PawnSkillColumns.Six;

		// Token: 0x040001B7 RID: 439
		public static int pawnSkillFontSize = 12;

		// Token: 0x040001B8 RID: 440
		public static bool pawnSkillUseTinyFont = false;

		// Token: 0x040001B9 RID: 441
		public static float pawnSkillBarHeight = 13f;

		// Token: 0x040001BA RID: 442
		public static float pawnSkillColumnGap = 1f;

		// Token: 0x040001BB RID: 443
		public static float pawnSkillRowGap = 1f;

		// Token: 0x040001BC RID: 444
		public static float pawnSkillSpacing = 2f;

		// Token: 0x040001BD RID: 445
		public static Color pawnSkillColor = MyModTemplateSettings.DefaultSkillColor;

		// Token: 0x040001BE RID: 446
		public static bool pawnSkillWhiteFont = true;

		// Token: 0x040001BF RID: 447
		public static bool pawnSkillTotalProgress = false;

		// Token: 0x040001C0 RID: 448
		public static MyModTemplateSettings.SkillPassionStyle pawnSkillPassionStyle = MyModTemplateSettings.SkillPassionStyle.Text;

		// Token: 0x040001C1 RID: 449
		public static bool pawnSkillPassionIconAfterName = false;

		// Token: 0x040001C2 RID: 450
		public static bool pawnSkillPlainText = false;

		// Token: 0x040001C3 RID: 451
		public static bool pawnSkillShowProgressText = false;

		// Token: 0x040001C4 RID: 452
		public static bool pawnBarTooltips = true;

		// Token: 0x040001C5 RID: 453
		public static bool enablePawnJobArea = true;

		// Token: 0x040001C6 RID: 454
		public static bool pawnJobShowNext = true;

		// Token: 0x040001C7 RID: 455
		public static bool pawnJobReserveNextHeight = true;

		// Token: 0x040001C8 RID: 456
		public static bool pawnJobAreaBelowInspectText = true;

		// Token: 0x040001C9 RID: 457
		public static int pawnJobFontSize = 14;

		// Token: 0x040001CA RID: 458
		public static float pawnJobLineGap = 0f;

		// Token: 0x040001CB RID: 459
		public static bool pawnJobShowForAllies = true;

		// Token: 0x040001CC RID: 460
		public static bool pawnJobShowForEnemies = true;

		// Token: 0x040001CD RID: 461
		public static float paneWidth = 432f;

		// Token: 0x040001CE RID: 462
		public static float paneHeight = 170f;

		// Token: 0x040001CF RID: 463
		public static bool overrideInspectString = true;

		// Token: 0x040001D0 RID: 464
		public static bool adaptivePaneHeight = true;

		// Token: 0x040001D1 RID: 465
		public static float requiredPaneHeight = 0f;

		// Token: 0x040001D2 RID: 466
		public static bool adaptivePaneWidth = true;

		// Token: 0x040001D3 RID: 467
		public static float requiredPaneWidth = 0f;

		// Token: 0x040001D4 RID: 468
		public static bool enableMultiSelectGrid = true;

		// Token: 0x040001D5 RID: 469
		public static bool enableMultiSelectGridZones = true;

		// Token: 0x040001D6 RID: 470
		public static bool enableMultiSelectGridWorldObjects = true;

		// Token: 0x040001D7 RID: 471
		public static float multiSelectGridCellSize = 48f;

		// Token: 0x040001D8 RID: 472
		public static int multiSelectGridRows = 2;

		// Token: 0x040001D9 RID: 473
		public static bool multiSelectGridBackgroundExact = false;

		// Token: 0x040001DA RID: 474
		public static float multiSelectCellGap = 4f;

		// Token: 0x040001DB RID: 475
		public static int multiSelectCellBorderWidth = 1;

		// Token: 0x040001DC RID: 476
		public static Color multiSelectCellBorderColor = MyModTemplateSettings.DefaultMultiSelectBorderColor;

		// Token: 0x040001DD RID: 477
		public static bool multiSelectCountAbbreviation = true;

		// Token: 0x040001DE RID: 478
		public static bool multiSelectBadgeShowX = true;

		// Token: 0x040001DF RID: 479
		public static int multiSelectBadgeFontSize = 11;

		// Token: 0x040001E0 RID: 480
		public static float multiSelectBadgeScale = 1f;

		// Token: 0x040001E1 RID: 481
		public static bool useShiftKeyForMultiSelect = false;

		// Token: 0x040001E2 RID: 482
		public static bool useCtrlKeyForMultiCancel = false;

		// Token: 0x040001E3 RID: 483
		public static bool expandSingleGroupPawn = true;

		// Token: 0x040001E4 RID: 484
		public static bool expandSingleGroupNonPawn = false;

		// Token: 0x040001E5 RID: 485
		public static bool expandSingleGroupNonThing = true;

		// Token: 0x040001E6 RID: 486
		public static bool enableMultiSelectHealthBar = true;

		// Token: 0x040001E7 RID: 487
		public static float multiSelectHealthBarHeight = 3f;

		// Token: 0x040001E8 RID: 488
		public static bool hideMultiSelectFullHealthBarPawn = false;

		// Token: 0x040001E9 RID: 489
		public static bool hideMultiSelectFullHealthBarNonPawn = true;

		// Token: 0x040001EA RID: 490
		public static bool useHealthBackgroundInsteadOfBar = false;

		// Token: 0x040001EB RID: 491
		public static bool invertHealthBackground = true;

		// Token: 0x040001EC RID: 492
		public static Color healthBackgroundColor = MyModTemplateSettings.DefaultHealthBackgroundColor;

		// Token: 0x040001ED RID: 493
		public static bool enableMultiSelectMapIndicator = true;

		// Token: 0x040001EE RID: 494
		public static bool multiSelectOverrideMinWidth = false;

		// Token: 0x040001EF RID: 495
		public static float multiSelectMinWidth = 432f;

		// Token: 0x040001F0 RID: 496
		public static bool multiSelectOverrideMinHeight = false;

		// Token: 0x040001F1 RID: 497
		public static float multiSelectMinHeight = 170f;

		// Token: 0x040001F2 RID: 498
		public static bool multiSelectAdaptiveHeight = true;

		// Token: 0x040001F3 RID: 499
		public static bool enableSelectionLimitModify = false;

		// Token: 0x040001F4 RID: 500
		public static int selectionLimit = 200;

		// Token: 0x040001F5 RID: 501
		public static bool enableImprovedShiftSelection = false;

		// Token: 0x040001F6 RID: 502
		public static bool enableCtrlSelection = false;

		// Token: 0x040001F7 RID: 503
		public static bool enableDragBoxPreview = false;

		// Token: 0x040001F8 RID: 504
		public static bool dragBoxPreviewShowCount = true;

		// Token: 0x040001F9 RID: 505
		public static bool rememberOpenTab = false;

		// Token: 0x040001FA RID: 506
		public const int RememberOpenTabCapacity = 2;

		// Token: 0x040001FB RID: 507
		public static bool enableEscQuickClose = false;

		// Token: 0x040001FC RID: 508
		public static float defaultBarHeight = 14f;

		// Token: 0x040001FD RID: 509
		public static bool showSeparators = true;

		// Token: 0x040001FE RID: 510
		public static float separatorHeight = 1f;

		// Token: 0x040001FF RID: 511
		public static float rowSpacing = 3f;

		// Token: 0x04000200 RID: 512
		public static float labelWidth = 64f;

		// Token: 0x04000201 RID: 513
		public static float valueWidth = 80f;

		// Token: 0x04000202 RID: 514
		public static MyModTemplateSettings.LabelStyle labelStyle = MyModTemplateSettings.LabelStyle.Embedded;

		// Token: 0x04000203 RID: 515
		public static MyModTemplateSettings.BarValueStyle barValueStyle = MyModTemplateSettings.BarValueStyle.Embedded;

		// Token: 0x04000204 RID: 516
		public static float embedInsetLabel = 4f;

		// Token: 0x04000205 RID: 517
		public static float embedInsetValue = 4f;

		// Token: 0x04000206 RID: 518
		public static int labelFontSize = 14;

		// Token: 0x04000207 RID: 519
		public static int valueFontSize = 14;

		// Token: 0x04000208 RID: 520
		public static int infoFontSize = 14;

		// Token: 0x04000209 RID: 521
		public static bool barUseTinyFont = false;

		// Token: 0x0400020A RID: 522
		public static int policyRowFontSize = 14;

		// Token: 0x0400020B RID: 523
		public static bool pawnPolicyRowUseTinyFont = false;

		// Token: 0x0400020C RID: 524
		public static float policyRowHeight = 16f;

		// Token: 0x0400020D RID: 525
		public static MyModTemplateSettings.LayoutMode layoutMode = MyModTemplateSettings.LayoutMode.Single;

		// Token: 0x0400020E RID: 526
		public static float columnGap = 4f;

		// Token: 0x0400020F RID: 527
		public static bool evenSplitTwoBarRows = false;

		// Token: 0x04000210 RID: 528
		public static MyModTemplateSettings.LayoutMode pawnLayoutMode = MyModTemplateSettings.LayoutMode.Two;

		// Token: 0x04000211 RID: 529
		public static float pawnColumnGap = 4f;

		// Token: 0x04000212 RID: 530
		public static bool pawnEvenSplitTwoBarRows = false;

		// Token: 0x04000213 RID: 531
		public static bool enableEaseEffect = true;

		// Token: 0x04000214 RID: 532
		public static float easeSpeed = 0.2f;

		// Token: 0x04000215 RID: 533
		public static MyModTemplateSettings.EasingStyle easingStyle = MyModTemplateSettings.EasingStyle.Linear;

		// Token: 0x04000216 RID: 534
		public static float healthBarHeightOffset = 2f;

		// Token: 0x04000217 RID: 535
		public static float healthFontScale = 1f;

		// Token: 0x04000218 RID: 536
		public static MyModTemplateSettings.BarSpan healthBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x04000219 RID: 537
		public static MyModTemplateSettings.ValueDisplayStyle healthValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x0400021A RID: 538
		public static bool showInfiniteDurabilityBar = false;

		// Token: 0x0400021B RID: 539
		public static bool enableShieldBar = true;

		// Token: 0x0400021C RID: 540
		public static bool autoHideShieldAtZero = true;

		// Token: 0x0400021D RID: 541
		public static float shieldBarHeightOffset = 0f;

		// Token: 0x0400021E RID: 542
		public static float shieldFontScale = 1f;

		// Token: 0x0400021F RID: 543
		public static Color shieldColor = MyModTemplateSettings.DefaultShieldColor;

		// Token: 0x04000220 RID: 544
		public static MyModTemplateSettings.BarSpan shieldBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x04000221 RID: 545
		public static MyModTemplateSettings.ValueDisplayStyle shieldValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x04000222 RID: 546
		public static bool enableAmmoBar = true;

		// Token: 0x04000223 RID: 547
		public static float ammoBarHeightOffset = 0f;

		// Token: 0x04000224 RID: 548
		public static float ammoFontScale = 1f;

		// Token: 0x04000225 RID: 549
		public static Color ammoColor = MyModTemplateSettings.DefaultAmmoColor;

		// Token: 0x04000226 RID: 550
		public static MyModTemplateSettings.BarSpan ammoBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x04000227 RID: 551
		public static MyModTemplateSettings.ValueDisplayStyle ammoValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x04000228 RID: 552
		public static bool enableFreshnessBar = true;

		// Token: 0x04000229 RID: 553
		public static float freshnessBarHeightOffset = 0f;

		// Token: 0x0400022A RID: 554
		public static float freshnessFontScale = 1f;

		// Token: 0x0400022B RID: 555
		public static Color freshnessColor = MyModTemplateSettings.DefaultFreshnessColor;

		// Token: 0x0400022C RID: 556
		public static MyModTemplateSettings.BarSpan freshnessBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x0400022D RID: 557
		public static MyModTemplateSettings.ValueDisplayStyle freshnessValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x0400022E RID: 558
		public static bool enableWorkBar = true;

		// Token: 0x0400022F RID: 559
		public static bool autoHideWorkAtHundred = true;

		// Token: 0x04000230 RID: 560
		public static float workBarHeightOffset = 0f;

		// Token: 0x04000231 RID: 561
		public static float workFontScale = 1f;

		// Token: 0x04000232 RID: 562
		public static Color workColor = MyModTemplateSettings.DefaultWorkColor;

		// Token: 0x04000233 RID: 563
		public static MyModTemplateSettings.BarSpan workBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x04000234 RID: 564
		public static MyModTemplateSettings.ValueDisplayStyle workValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x04000235 RID: 565
		public static bool enableGrowthBar = true;

		// Token: 0x04000236 RID: 566
		public static float growthBarHeightOffset = 0f;

		// Token: 0x04000237 RID: 567
		public static float growthFontScale = 1f;

		// Token: 0x04000238 RID: 568
		public static Color growthColor = MyModTemplateSettings.DefaultGrowthColor;

		// Token: 0x04000239 RID: 569
		public static MyModTemplateSettings.BarSpan growthBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x0400023A RID: 570
		public static MyModTemplateSettings.ValueDisplayStyle growthValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x0400023B RID: 571
		public static bool enableResearchBar = true;

		// Token: 0x0400023C RID: 572
		public static bool autoHideResearchAtHundred = true;

		// Token: 0x0400023D RID: 573
		public static float researchBarHeightOffset = 0f;

		// Token: 0x0400023E RID: 574
		public static float researchFontScale = 1f;

		// Token: 0x0400023F RID: 575
		public static Color researchColor = MyModTemplateSettings.DefaultResearchColor;

		// Token: 0x04000240 RID: 576
		public static MyModTemplateSettings.BarSpan researchBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x04000241 RID: 577
		public static MyModTemplateSettings.ValueDisplayStyle researchValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x04000242 RID: 578
		public static bool enableWorldObjects = true;

		// Token: 0x04000243 RID: 579
		public static bool enableTimeRemainingBar = true;

		// Token: 0x04000244 RID: 580
		public static bool autoHideTimeRemainingAtZero = true;

		// Token: 0x04000245 RID: 581
		public static float timeRemainingBarHeightOffset = 0f;

		// Token: 0x04000246 RID: 582
		public static float timeRemainingFontScale = 1f;

		// Token: 0x04000247 RID: 583
		public static Color timeRemainingColor = MyModTemplateSettings.DefaultTimeRemainingColor;

		// Token: 0x04000248 RID: 584
		public static MyModTemplateSettings.BarSpan timeRemainingBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x04000249 RID: 585
		public static MyModTemplateSettings.ValueDisplayStyle timeRemainingValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x0400024A RID: 586
		public static bool enableFactionRelationBar = true;

		// Token: 0x0400024B RID: 587
		public static float factionRelationBarHeightOffset = 0f;

		// Token: 0x0400024C RID: 588
		public static float factionRelationFontScale = 1f;

		// Token: 0x0400024D RID: 589
		public static MyModTemplateSettings.BarSpan factionRelationBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x0400024E RID: 590
		public static MyModTemplateSettings.ValueDisplayStyle factionRelationValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x0400024F RID: 591
		public static bool showRelationThresholdMarker = true;

		// Token: 0x04000250 RID: 592
		public static bool enableStrengthBar = true;

		// Token: 0x04000251 RID: 593
		public static float strengthBarHeightOffset = 0f;

		// Token: 0x04000252 RID: 594
		public static float strengthFontScale = 1f;

		// Token: 0x04000253 RID: 595
		public static Color strengthColor = MyModTemplateSettings.DefaultStrengthColor;

		// Token: 0x04000254 RID: 596
		public static MyModTemplateSettings.BarSpan strengthBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x04000255 RID: 597
		public static MyModTemplateSettings.ValueDisplayStyle strengthValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x04000256 RID: 598
		public static bool enableZones = true;

		// Token: 0x04000257 RID: 599
		public static bool enableGrowingBar = true;

		// Token: 0x04000258 RID: 600
		public static float growingBarHeightOffset = 0f;

		// Token: 0x04000259 RID: 601
		public static float growingFontScale = 1f;

		// Token: 0x0400025A RID: 602
		public static Color growingColor = MyModTemplateSettings.DefaultGrowingColor;

		// Token: 0x0400025B RID: 603
		public static MyModTemplateSettings.BarSpan growingBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x0400025C RID: 604
		public static MyModTemplateSettings.ValueDisplayStyle growingValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x0400025D RID: 605
		public static bool enableZoneGrowthBar = true;

		// Token: 0x0400025E RID: 606
		public static float zoneGrowthBarHeightOffset = 0f;

		// Token: 0x0400025F RID: 607
		public static float zoneGrowthFontScale = 1f;

		// Token: 0x04000260 RID: 608
		public static Color zoneGrowthColor = MyModTemplateSettings.DefaultZoneGrowthColor;

		// Token: 0x04000261 RID: 609
		public static MyModTemplateSettings.BarSpan zoneGrowthBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x04000262 RID: 610
		public static MyModTemplateSettings.ValueDisplayStyle zoneGrowthValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x04000263 RID: 611
		public static bool enableStorageBar = true;

		// Token: 0x04000264 RID: 612
		public static float storageBarHeightOffset = 0f;

		// Token: 0x04000265 RID: 613
		public static float storageFontScale = 1f;

		// Token: 0x04000266 RID: 614
		public static Color storageColor = MyModTemplateSettings.DefaultStorageColor;

		// Token: 0x04000267 RID: 615
		public static MyModTemplateSettings.BarSpan storageBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x04000268 RID: 616
		public static MyModTemplateSettings.ValueDisplayStyle storageValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x04000269 RID: 617
		public static bool enableFishingBar = true;

		// Token: 0x0400026A RID: 618
		public static float fishingBarHeightOffset = 0f;

		// Token: 0x0400026B RID: 619
		public static float fishingFontScale = 1f;

		// Token: 0x0400026C RID: 620
		public static Color fishingColor = MyModTemplateSettings.DefaultFishingColor;

		// Token: 0x0400026D RID: 621
		public static MyModTemplateSettings.BarSpan fishingBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x0400026E RID: 622
		public static MyModTemplateSettings.ValueDisplayStyle fishingValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x0400026F RID: 623
		public static bool showFishingTargetPctMarker = true;

		// Token: 0x04000270 RID: 624
		public static bool enableBatteryBar = true;

		// Token: 0x04000271 RID: 625
		public static float batteryBarHeightOffset = 0f;

		// Token: 0x04000272 RID: 626
		public static float batteryFontScale = 1f;

		// Token: 0x04000273 RID: 627
		public static Color batteryColor = MyModTemplateSettings.DefaultBatteryColor;

		// Token: 0x04000274 RID: 628
		public static MyModTemplateSettings.BarSpan batteryBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x04000275 RID: 629
		public static MyModTemplateSettings.ValueDisplayStyle batteryValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x04000276 RID: 630
		public static bool enablePowerGridBar = true;

		// Token: 0x04000277 RID: 631
		public static float powerGridBarHeightOffset = 0f;

		// Token: 0x04000278 RID: 632
		public static float powerGridFontScale = 1f;

		// Token: 0x04000279 RID: 633
		public static Color powerGridColor = MyModTemplateSettings.DefaultPowerGridColor;

		// Token: 0x0400027A RID: 634
		public static MyModTemplateSettings.BarSpan powerGridBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x0400027B RID: 635
		public static MyModTemplateSettings.ValueDisplayStyle powerGridValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x0400027C RID: 636
		public static bool enableMaintenanceBar = true;

		// Token: 0x0400027D RID: 637
		public static float maintenanceBarHeightOffset = 0f;

		// Token: 0x0400027E RID: 638
		public static float maintenanceFontScale = 1f;

		// Token: 0x0400027F RID: 639
		public static Color maintenanceColor = MyModTemplateSettings.DefaultMaintenanceColor;

		// Token: 0x04000280 RID: 640
		public static MyModTemplateSettings.BarSpan maintenanceBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x04000281 RID: 641
		public static MyModTemplateSettings.ValueDisplayStyle maintenanceValueStyle = MyModTemplateSettings.ValueDisplayStyle.PercentTwoDecimals;

		// Token: 0x04000282 RID: 642
		public static bool useResourceColor = true;

		// Token: 0x04000283 RID: 643
		public static bool enablePipeNetBar = true;

		// Token: 0x04000284 RID: 644
		public static float pipeNetBarHeightOffset = 0f;

		// Token: 0x04000285 RID: 645
		public static float pipeNetFontScale = 1f;

		// Token: 0x04000286 RID: 646
		public static Color pipeNetColor = MyModTemplateSettings.DefaultPipeNetColor;

		// Token: 0x04000287 RID: 647
		public static MyModTemplateSettings.BarSpan pipeNetBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x04000288 RID: 648
		public static MyModTemplateSettings.ValueDisplayStyle pipeNetValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x04000289 RID: 649
		public static bool enableCooldownBar = true;

		// Token: 0x0400028A RID: 650
		public static bool autoHideCooldownAtHundred = true;

		// Token: 0x0400028B RID: 651
		public static float cooldownBarHeightOffset = 0f;

		// Token: 0x0400028C RID: 652
		public static float cooldownFontScale = 1f;

		// Token: 0x0400028D RID: 653
		public static Color cooldownColor = MyModTemplateSettings.DefaultCooldownColor;

		// Token: 0x0400028E RID: 654
		public static MyModTemplateSettings.BarSpan cooldownBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x0400028F RID: 655
		public static MyModTemplateSettings.ValueDisplayStyle cooldownValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x04000290 RID: 656
		public static bool invertCooldownFill = false;

		// Token: 0x04000291 RID: 657
		public static float minCooldownSeconds = 3f;

		// Token: 0x04000292 RID: 658
		public static bool enableChargeBar = true;

		// Token: 0x04000293 RID: 659
		public static bool autoHideChargeAtHundred = true;

		// Token: 0x04000294 RID: 660
		public static float chargeBarHeightOffset = 0f;

		// Token: 0x04000295 RID: 661
		public static float chargeFontScale = 1f;

		// Token: 0x04000296 RID: 662
		public static Color chargeColor = MyModTemplateSettings.DefaultChargeColor;

		// Token: 0x04000297 RID: 663
		public static MyModTemplateSettings.BarSpan chargeBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x04000298 RID: 664
		public static MyModTemplateSettings.ValueDisplayStyle chargeValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x04000299 RID: 665
		public static float pawnHealthBarHeightOffset = 0f;

		// Token: 0x0400029A RID: 666
		public static float pawnHealthFontScale = 1f;

		// Token: 0x0400029B RID: 667
		public static MyModTemplateSettings.BarSpan pawnHealthBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x0400029C RID: 668
		public static MyModTemplateSettings.ValueDisplayStyle pawnHealthValueStyle = MyModTemplateSettings.ValueDisplayStyle.Percent;

		// Token: 0x0400029D RID: 669
		public static bool enableBloodBar = true;

		// Token: 0x0400029E RID: 670
		public static bool autoHideBloodAtFull = true;

		// Token: 0x0400029F RID: 671
		public static float bloodBarHeightOffset = 0f;

		// Token: 0x040002A0 RID: 672
		public static float bloodFontScale = 1f;

		// Token: 0x040002A1 RID: 673
		public static Color bloodColor = MyModTemplateSettings.DefaultBloodColor;

		// Token: 0x040002A2 RID: 674
		public static MyModTemplateSettings.BarSpan bloodBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x040002A3 RID: 675
		public static MyModTemplateSettings.ValueDisplayStyle bloodValueStyle = MyModTemplateSettings.ValueDisplayStyle.Numeric;

		// Token: 0x040002A4 RID: 676
		public static bool enableMoodBar = true;

		// Token: 0x040002A5 RID: 677
		public static float moodBarHeightOffset = 0f;

		// Token: 0x040002A6 RID: 678
		public static float moodFontScale = 1f;

		// Token: 0x040002A7 RID: 679
		public static Color moodColor = MyModTemplateSettings.DefaultMoodColor;

		// Token: 0x040002A8 RID: 680
		public static MyModTemplateSettings.BarSpan moodBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x040002A9 RID: 681
		public static MyModTemplateSettings.ValueDisplayStyle moodValueStyle = MyModTemplateSettings.ValueDisplayStyle.Percent;

		// Token: 0x040002AA RID: 682
		public static bool enableFoodBar = true;

		// Token: 0x040002AB RID: 683
		public static float foodBarHeightOffset = 0f;

		// Token: 0x040002AC RID: 684
		public static float foodFontScale = 1f;

		// Token: 0x040002AD RID: 685
		public static Color foodColor = MyModTemplateSettings.DefaultFoodColor;

		// Token: 0x040002AE RID: 686
		public static MyModTemplateSettings.BarSpan foodBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x040002AF RID: 687
		public static MyModTemplateSettings.ValueDisplayStyle foodValueStyle = MyModTemplateSettings.ValueDisplayStyle.Percent;

		// Token: 0x040002B0 RID: 688
		public static bool enableRestBar = true;

		// Token: 0x040002B1 RID: 689
		public static float restBarHeightOffset = 0f;

		// Token: 0x040002B2 RID: 690
		public static float restFontScale = 1f;

		// Token: 0x040002B3 RID: 691
		public static Color restColor = MyModTemplateSettings.DefaultRestColor;

		// Token: 0x040002B4 RID: 692
		public static MyModTemplateSettings.BarSpan restBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x040002B5 RID: 693
		public static MyModTemplateSettings.ValueDisplayStyle restValueStyle = MyModTemplateSettings.ValueDisplayStyle.Percent;

		// Token: 0x040002B6 RID: 694
		public static bool enableJoyBar = true;

		// Token: 0x040002B7 RID: 695
		public static float joyBarHeightOffset = 0f;

		// Token: 0x040002B8 RID: 696
		public static float joyFontScale = 1f;

		// Token: 0x040002B9 RID: 697
		public static Color joyColor = MyModTemplateSettings.DefaultJoyColor;

		// Token: 0x040002BA RID: 698
		public static MyModTemplateSettings.BarSpan joyBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x040002BB RID: 699
		public static MyModTemplateSettings.ValueDisplayStyle joyValueStyle = MyModTemplateSettings.ValueDisplayStyle.Percent;

		// Token: 0x040002BC RID: 700
		public static bool enableMechEnergyBar = true;

		// Token: 0x040002BD RID: 701
		public static float mechEnergyBarHeightOffset = 0f;

		// Token: 0x040002BE RID: 702
		public static float mechEnergyFontScale = 1f;

		// Token: 0x040002BF RID: 703
		public static Color mechEnergyColor = MyModTemplateSettings.DefaultMechEnergyColor;

		// Token: 0x040002C0 RID: 704
		public static MyModTemplateSettings.BarSpan mechEnergyBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x040002C1 RID: 705
		public static MyModTemplateSettings.ValueDisplayStyle mechEnergyValueStyle = MyModTemplateSettings.ValueDisplayStyle.Percent;

		// Token: 0x040002C2 RID: 706
		public static bool enableMilkBar = true;

		// Token: 0x040002C3 RID: 707
		public static float milkBarHeightOffset = 0f;

		// Token: 0x040002C4 RID: 708
		public static float milkFontScale = 1f;

		// Token: 0x040002C5 RID: 709
		public static Color milkColor = MyModTemplateSettings.DefaultMilkColor;

		// Token: 0x040002C6 RID: 710
		public static MyModTemplateSettings.BarSpan milkBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x040002C7 RID: 711
		public static MyModTemplateSettings.ValueDisplayStyle milkValueStyle = MyModTemplateSettings.ValueDisplayStyle.Percent;

		// Token: 0x040002C8 RID: 712
		public static bool enableWoolBar = true;

		// Token: 0x040002C9 RID: 713
		public static float woolBarHeightOffset = 0f;

		// Token: 0x040002CA RID: 714
		public static float woolFontScale = 1f;

		// Token: 0x040002CB RID: 715
		public static Color woolColor = MyModTemplateSettings.DefaultWoolColor;

		// Token: 0x040002CC RID: 716
		public static MyModTemplateSettings.BarSpan woolBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x040002CD RID: 717
		public static MyModTemplateSettings.ValueDisplayStyle woolValueStyle = MyModTemplateSettings.ValueDisplayStyle.Percent;

		// Token: 0x040002CE RID: 718
		public static bool enableBreedingBar = true;

		// Token: 0x040002CF RID: 719
		public static float breedingBarHeightOffset = 0f;

		// Token: 0x040002D0 RID: 720
		public static float breedingFontScale = 1f;

		// Token: 0x040002D1 RID: 721
		public static Color breedingColor = MyModTemplateSettings.DefaultBreedingColor;

		// Token: 0x040002D2 RID: 722
		public static MyModTemplateSettings.BarSpan breedingBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x040002D3 RID: 723
		public static MyModTemplateSettings.ValueDisplayStyle breedingValueStyle = MyModTemplateSettings.ValueDisplayStyle.Percent;

		// Token: 0x040002D4 RID: 724
		public static bool enablePainBar = true;

		// Token: 0x040002D5 RID: 725
		public static bool autoHidePainAtZero = true;

		// Token: 0x040002D6 RID: 726
		public static bool invertPainFill = false;

		// Token: 0x040002D7 RID: 727
		public static float painBarHeightOffset = 0f;

		// Token: 0x040002D8 RID: 728
		public static float painFontScale = 1f;

		// Token: 0x040002D9 RID: 729
		public static Color painColor = MyModTemplateSettings.DefaultPainColor;

		// Token: 0x040002DA RID: 730
		public static MyModTemplateSettings.BarSpan painBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x040002DB RID: 731
		public static MyModTemplateSettings.ValueDisplayStyle painValueStyle = MyModTemplateSettings.ValueDisplayStyle.Percent;

		// Token: 0x040002DC RID: 732
		public static bool enableBladderBar = true;

		// Token: 0x040002DD RID: 733
		public static bool invertBladderFill = false;

		// Token: 0x040002DE RID: 734
		public static float bladderBarHeightOffset = 0f;

		// Token: 0x040002DF RID: 735
		public static float bladderFontScale = 1f;

		// Token: 0x040002E0 RID: 736
		public static Color bladderColor = MyModTemplateSettings.DefaultBladderColor;

		// Token: 0x040002E1 RID: 737
		public static MyModTemplateSettings.BarSpan bladderBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x040002E2 RID: 738
		public static MyModTemplateSettings.ValueDisplayStyle bladderValueStyle = MyModTemplateSettings.ValueDisplayStyle.Percent;

		// Token: 0x040002E3 RID: 739
		public static bool enableHygieneBar = true;

		// Token: 0x040002E4 RID: 740
		public static float hygieneBarHeightOffset = 0f;

		// Token: 0x040002E5 RID: 741
		public static float hygieneFontScale = 1f;

		// Token: 0x040002E6 RID: 742
		public static Color hygieneColor = MyModTemplateSettings.DefaultHygieneColor;

		// Token: 0x040002E7 RID: 743
		public static MyModTemplateSettings.BarSpan hygieneBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x040002E8 RID: 744
		public static MyModTemplateSettings.ValueDisplayStyle hygieneValueStyle = MyModTemplateSettings.ValueDisplayStyle.Percent;

		// Token: 0x040002E9 RID: 745
		public static bool enableThirstBar = true;

		// Token: 0x040002EA RID: 746
		public static bool invertThirstFill = false;

		// Token: 0x040002EB RID: 747
		public static float thirstBarHeightOffset = 0f;

		// Token: 0x040002EC RID: 748
		public static float thirstFontScale = 1f;

		// Token: 0x040002ED RID: 749
		public static Color thirstColor = MyModTemplateSettings.DefaultThirstColor;

		// Token: 0x040002EE RID: 750
		public static MyModTemplateSettings.BarSpan thirstBarSpan = MyModTemplateSettings.BarSpan.Column;

		// Token: 0x040002EF RID: 751
		public static MyModTemplateSettings.ValueDisplayStyle thirstValueStyle = MyModTemplateSettings.ValueDisplayStyle.Percent;

		// Token: 0x040002F0 RID: 752
		public static bool enableThresholdMarkers = true;

		// Token: 0x040002F1 RID: 753
		public static float thresholdMarkerHeight = 3f;

		// Token: 0x040002F2 RID: 754
		public static bool enableExplosiveThreshold = true;

		// Token: 0x040002F3 RID: 755
		public static bool thinExplosiveMarker = false;

		// Token: 0x040002F4 RID: 756
		public static Color explosiveColor = MyModTemplateSettings.DefaultExplosiveColor;

		// Token: 0x040002F5 RID: 757
		public static bool enableExtraNormalObjectText = true;

		// Token: 0x040002F6 RID: 758
		public static bool enableExtraFactionText = true;

		// Token: 0x040002F7 RID: 759
		public static bool hideFactionPlayerText = true;

		// Token: 0x040002F8 RID: 760
		public static bool hideFactionNoneText = true;

		// Token: 0x040002F9 RID: 761
		public static bool enableExtraNaturalGoodwillText = true;

		// Token: 0x040002FA RID: 762
		public static bool enableExtraFactionDefLabelText = false;

		// Token: 0x040002FB RID: 763
		public static bool enableExtraMarketValueText = true;

		// Token: 0x040002FC RID: 764
		public static bool enableExtraWeaponText = true;

		// Token: 0x040002FD RID: 765
		public static bool enableExtraWeaponDamageText = true;

		// Token: 0x040002FE RID: 766
		public static bool enableExtraWeaponRangeText = true;

		// Token: 0x040002FF RID: 767
		public static bool enableExtraWeaponCooldownText = true;

		// Token: 0x04000300 RID: 768
		public static bool enableExtraWeaponDpsText = true;

		// Token: 0x04000301 RID: 769
		public static bool enableExtraWeaponArmorPenText = true;

		// Token: 0x04000302 RID: 770
		public static bool enableExtraApparelText = true;

		// Token: 0x04000303 RID: 771
		public static bool enableExtraApparelLayerText = true;

		// Token: 0x04000304 RID: 772
		public static bool enableExtraApparelSharpArmorText = true;

		// Token: 0x04000305 RID: 773
		public static bool enableExtraApparelBluntArmorText = true;

		// Token: 0x04000306 RID: 774
		public static bool enableExtraApparelHeatArmorText = true;

		// Token: 0x04000307 RID: 775
		public static bool enableExtraNutritionText = true;

		// Token: 0x04000308 RID: 776
		public static bool enableExtraBeautyText = true;

		// Token: 0x04000309 RID: 777
		public static bool enableExtraComfortText = true;

		// Token: 0x0400030A RID: 778
		public static bool enableExtraCeHeightText = true;

		// Token: 0x0400030B RID: 779
		public static bool enableExtraPawnText = true;

		// Token: 0x0400030C RID: 780
		public static bool enableExtraPawnTraitText = true;

		// Token: 0x0400030D RID: 781
		public static bool enableExtraButcherText = true;

		// Token: 0x0400030E RID: 782
		public static bool enableExtraCeHeightPawnText = true;

		// Token: 0x0400030F RID: 783
		public static bool enableExtraMapTileText = true;

		// Token: 0x04000310 RID: 784
		public static bool enableInfoCardPlusPins = true;

		// Token: 0x04000311 RID: 785
		public static bool enableInfoCardPlusPinsPawn = true;

		// Token: 0x04000312 RID: 786
		public static bool enableInfoCardPlusPinsHighlight = true;

		// Token: 0x04000313 RID: 787
		public static MyModTemplateSettings.InfoCardPlusPinnedPosition infoCardPlusPinnedPosition = MyModTemplateSettings.InfoCardPlusPinnedPosition.Before;

		// Token: 0x04000314 RID: 788
		public static Color fullColor = MyModTemplateSettings.DefaultFullColor;

		// Token: 0x04000315 RID: 789
		public static Color midColor = MyModTemplateSettings.DefaultMidColor;

		// Token: 0x04000316 RID: 790
		public static Color lowColor = MyModTemplateSettings.DefaultLowColor;

		// Token: 0x04000317 RID: 791
		public static Color emptyColor = MyModTemplateSettings.DefaultEmptyColor;

		// Token: 0x04000318 RID: 792
		private static MyModTemplateSettings.SettingsPage currentPage;

		// Token: 0x04000319 RID: 793
		private static readonly Vector2[] pageScrollPositions = new Vector2[Enum.GetValues(typeof(MyModTemplateSettings.SettingsPage)).Length];

		// Token: 0x0400031A RID: 794
		private static readonly float[] pageContentHeights = new float[]
		{
			1400f,
			2900f,
			900f,
			1600f,
			800f
		};

		// Token: 0x0400031B RID: 795
		private static readonly MyModTemplateSettings.ColorSetting[] AllColorSettings = new MyModTemplateSettings.ColorSetting[]
		{
			new MyModTemplateSettings.ColorSetting(null, () => MyModTemplateSettings.fullColor, delegate(Color c)
			{
				MyModTemplateSettings.fullColor = c;
			}, MyModTemplateSettings.DefaultFullColor, "BetterInspectPane.ColorFull"),
			new MyModTemplateSettings.ColorSetting(null, () => MyModTemplateSettings.midColor, delegate(Color c)
			{
				MyModTemplateSettings.midColor = c;
			}, MyModTemplateSettings.DefaultMidColor, "BetterInspectPane.ColorMid"),
			new MyModTemplateSettings.ColorSetting(null, () => MyModTemplateSettings.lowColor, delegate(Color c)
			{
				MyModTemplateSettings.lowColor = c;
			}, MyModTemplateSettings.DefaultLowColor, "BetterInspectPane.ColorLow"),
			new MyModTemplateSettings.ColorSetting(null, () => MyModTemplateSettings.emptyColor, delegate(Color c)
			{
				MyModTemplateSettings.emptyColor = c;
			}, MyModTemplateSettings.DefaultEmptyColor, "BetterInspectPane.ColorEmpty"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableShieldBar, () => MyModTemplateSettings.shieldColor, delegate(Color c)
			{
				MyModTemplateSettings.shieldColor = c;
			}, MyModTemplateSettings.DefaultShieldColor, "BetterInspectPane.ColorShield"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableAmmoBar, () => MyModTemplateSettings.ammoColor, delegate(Color c)
			{
				MyModTemplateSettings.ammoColor = c;
			}, MyModTemplateSettings.DefaultAmmoColor, "BetterInspectPane.ColorAmmo"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableFreshnessBar, () => MyModTemplateSettings.freshnessColor, delegate(Color c)
			{
				MyModTemplateSettings.freshnessColor = c;
			}, MyModTemplateSettings.DefaultFreshnessColor, "BetterInspectPane.ColorFreshness"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableWorkBar, () => MyModTemplateSettings.workColor, delegate(Color c)
			{
				MyModTemplateSettings.workColor = c;
			}, MyModTemplateSettings.DefaultWorkColor, "BetterInspectPane.ColorWork"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableGrowthBar, () => MyModTemplateSettings.growthColor, delegate(Color c)
			{
				MyModTemplateSettings.growthColor = c;
			}, MyModTemplateSettings.DefaultGrowthColor, "BetterInspectPane.ColorGrowth"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableResearchBar, () => MyModTemplateSettings.researchColor, delegate(Color c)
			{
				MyModTemplateSettings.researchColor = c;
			}, MyModTemplateSettings.DefaultResearchColor, "BetterInspectPane.ColorResearch"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableBatteryBar, () => MyModTemplateSettings.batteryColor, delegate(Color c)
			{
				MyModTemplateSettings.batteryColor = c;
			}, MyModTemplateSettings.DefaultBatteryColor, "BetterInspectPane.ColorBattery"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enablePowerGridBar, () => MyModTemplateSettings.powerGridColor, delegate(Color c)
			{
				MyModTemplateSettings.powerGridColor = c;
			}, MyModTemplateSettings.DefaultPowerGridColor, "BetterInspectPane.ColorPowerGrid"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableMaintenanceBar, () => MyModTemplateSettings.maintenanceColor, delegate(Color c)
			{
				MyModTemplateSettings.maintenanceColor = c;
			}, MyModTemplateSettings.DefaultMaintenanceColor, "BetterInspectPane.ColorMaintenance"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enablePipeNetBar, () => MyModTemplateSettings.pipeNetColor, delegate(Color c)
			{
				MyModTemplateSettings.pipeNetColor = c;
			}, MyModTemplateSettings.DefaultPipeNetColor, "BetterInspectPane.ColorPipeNet"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableCooldownBar, () => MyModTemplateSettings.cooldownColor, delegate(Color c)
			{
				MyModTemplateSettings.cooldownColor = c;
			}, MyModTemplateSettings.DefaultCooldownColor, "BetterInspectPane.ColorCooldown"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableChargeBar, () => MyModTemplateSettings.chargeColor, delegate(Color c)
			{
				MyModTemplateSettings.chargeColor = c;
			}, MyModTemplateSettings.DefaultChargeColor, "BetterInspectPane.ColorCharge"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableBloodBar, () => MyModTemplateSettings.bloodColor, delegate(Color c)
			{
				MyModTemplateSettings.bloodColor = c;
			}, MyModTemplateSettings.DefaultBloodColor, "BetterInspectPane.ColorBlood"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableMoodBar, () => MyModTemplateSettings.moodColor, delegate(Color c)
			{
				MyModTemplateSettings.moodColor = c;
			}, MyModTemplateSettings.DefaultMoodColor, "BetterInspectPane.ColorMood"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableFoodBar, () => MyModTemplateSettings.foodColor, delegate(Color c)
			{
				MyModTemplateSettings.foodColor = c;
			}, MyModTemplateSettings.DefaultFoodColor, "BetterInspectPane.ColorFood"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableRestBar, () => MyModTemplateSettings.restColor, delegate(Color c)
			{
				MyModTemplateSettings.restColor = c;
			}, MyModTemplateSettings.DefaultRestColor, "BetterInspectPane.ColorRest"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableJoyBar, () => MyModTemplateSettings.joyColor, delegate(Color c)
			{
				MyModTemplateSettings.joyColor = c;
			}, MyModTemplateSettings.DefaultJoyColor, "BetterInspectPane.ColorJoy"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableMechEnergyBar, () => MyModTemplateSettings.mechEnergyColor, delegate(Color c)
			{
				MyModTemplateSettings.mechEnergyColor = c;
			}, MyModTemplateSettings.DefaultMechEnergyColor, "BetterInspectPane.ColorMechEnergy"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableMilkBar, () => MyModTemplateSettings.milkColor, delegate(Color c)
			{
				MyModTemplateSettings.milkColor = c;
			}, MyModTemplateSettings.DefaultMilkColor, "BetterInspectPane.ColorMilk"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableWoolBar, () => MyModTemplateSettings.woolColor, delegate(Color c)
			{
				MyModTemplateSettings.woolColor = c;
			}, MyModTemplateSettings.DefaultWoolColor, "BetterInspectPane.ColorWool"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableBreedingBar, () => MyModTemplateSettings.breedingColor, delegate(Color c)
			{
				MyModTemplateSettings.breedingColor = c;
			}, MyModTemplateSettings.DefaultBreedingColor, "BetterInspectPane.ColorBreeding"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enablePainBar, () => MyModTemplateSettings.painColor, delegate(Color c)
			{
				MyModTemplateSettings.painColor = c;
			}, MyModTemplateSettings.DefaultPainColor, "BetterInspectPane.ColorPain"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableBladderBar, () => MyModTemplateSettings.bladderColor, delegate(Color c)
			{
				MyModTemplateSettings.bladderColor = c;
			}, MyModTemplateSettings.DefaultBladderColor, "BetterInspectPane.ColorBladder"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableHygieneBar, () => MyModTemplateSettings.hygieneColor, delegate(Color c)
			{
				MyModTemplateSettings.hygieneColor = c;
			}, MyModTemplateSettings.DefaultHygieneColor, "BetterInspectPane.ColorHygiene"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableThirstBar, () => MyModTemplateSettings.thirstColor, delegate(Color c)
			{
				MyModTemplateSettings.thirstColor = c;
			}, MyModTemplateSettings.DefaultThirstColor, "BetterInspectPane.ColorThirst"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.pawnShowSkills, () => MyModTemplateSettings.pawnSkillColor, delegate(Color c)
			{
				MyModTemplateSettings.pawnSkillColor = c;
			}, MyModTemplateSettings.DefaultSkillColor, "BetterInspectPane.ColorSkill"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableTimeRemainingBar, () => MyModTemplateSettings.timeRemainingColor, delegate(Color c)
			{
				MyModTemplateSettings.timeRemainingColor = c;
			}, MyModTemplateSettings.DefaultTimeRemainingColor, "BetterInspectPane.ColorTimeRemaining"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableGrowingBar, () => MyModTemplateSettings.growingColor, delegate(Color c)
			{
				MyModTemplateSettings.growingColor = c;
			}, MyModTemplateSettings.DefaultGrowingColor, "BetterInspectPane.ColorGrowing"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableZoneGrowthBar, () => MyModTemplateSettings.zoneGrowthColor, delegate(Color c)
			{
				MyModTemplateSettings.zoneGrowthColor = c;
			}, MyModTemplateSettings.DefaultZoneGrowthColor, "BetterInspectPane.ColorZoneGrowth"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableStorageBar, () => MyModTemplateSettings.storageColor, delegate(Color c)
			{
				MyModTemplateSettings.storageColor = c;
			}, MyModTemplateSettings.DefaultStorageColor, "BetterInspectPane.ColorStorage"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableFishingBar, () => MyModTemplateSettings.fishingColor, delegate(Color c)
			{
				MyModTemplateSettings.fishingColor = c;
			}, MyModTemplateSettings.DefaultFishingColor, "BetterInspectPane.ColorFishing"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableExplosiveThreshold, () => MyModTemplateSettings.explosiveColor, delegate(Color c)
			{
				MyModTemplateSettings.explosiveColor = c;
			}, MyModTemplateSettings.DefaultExplosiveColor, "BetterInspectPane.ColorExplosiveThreshold"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.enableMultiSelectGrid, () => MyModTemplateSettings.multiSelectCellBorderColor, delegate(Color c)
			{
				MyModTemplateSettings.multiSelectCellBorderColor = c;
			}, MyModTemplateSettings.DefaultMultiSelectBorderColor, "BetterInspectPane.ColorMultiSelectBorder"),
			new MyModTemplateSettings.ColorSetting(() => MyModTemplateSettings.useHealthBackgroundInsteadOfBar, () => MyModTemplateSettings.healthBackgroundColor, delegate(Color c)
			{
				MyModTemplateSettings.healthBackgroundColor = c;
			}, MyModTemplateSettings.DefaultHealthBackgroundColor, "BetterInspectPane.ColorHealthBackground")
		};

		// Token: 0x02000058 RID: 88
		[NullableContext(0)]
		public enum BarSpan
		{
			// Token: 0x040003D2 RID: 978
			FullRow,
			// Token: 0x040003D3 RID: 979
			Column,
			// Token: 0x040003D4 RID: 980
			TwoColumns,
			// Token: 0x040003D5 RID: 981
			Adaptive
		}

		// Token: 0x02000059 RID: 89
		[NullableContext(0)]
		public enum LayoutMode
		{
			// Token: 0x040003D7 RID: 983
			Single,
			// Token: 0x040003D8 RID: 984
			Two,
			// Token: 0x040003D9 RID: 985
			Three,
			// Token: 0x040003DA RID: 986
			Four
		}

		// Token: 0x0200005A RID: 90
		[NullableContext(0)]
		public enum ValueDisplayStyle
		{
			// Token: 0x040003DC RID: 988
			Numeric,
			// Token: 0x040003DD RID: 989
			Percent,
			// Token: 0x040003DE RID: 990
			PercentOneDecimal,
			// Token: 0x040003DF RID: 991
			PercentTwoDecimals,
			// Token: 0x040003E0 RID: 992
			None
		}

		// Token: 0x0200005B RID: 91
		[NullableContext(0)]
		public enum LabelStyle
		{
			// Token: 0x040003E2 RID: 994
			Normal,
			// Token: 0x040003E3 RID: 995
			Embedded
		}

		// Token: 0x0200005C RID: 92
		[NullableContext(0)]
		public enum BarValueStyle
		{
			// Token: 0x040003E5 RID: 997
			Normal,
			// Token: 0x040003E6 RID: 998
			Embedded,
			// Token: 0x040003E7 RID: 999
			Hidden
		}

		// Token: 0x0200005D RID: 93
		[NullableContext(0)]
		public enum PawnSkillColumns
		{
			// Token: 0x040003E9 RID: 1001
			Three = 3,
			// Token: 0x040003EA RID: 1002
			Four,
			// Token: 0x040003EB RID: 1003
			Six = 6
		}

		// Token: 0x0200005E RID: 94
		[NullableContext(0)]
		public enum SkillPassionStyle
		{
			// Token: 0x040003ED RID: 1005
			Text,
			// Token: 0x040003EE RID: 1006
			Icon
		}

		// Token: 0x0200005F RID: 95
		[NullableContext(0)]
		public enum EasingStyle
		{
			// Token: 0x040003F0 RID: 1008
			Linear,
			// Token: 0x040003F1 RID: 1009
			EaseIn,
			// Token: 0x040003F2 RID: 1010
			EaseOut
		}

		// Token: 0x02000060 RID: 96
		[NullableContext(0)]
		public enum InfoCardPlusPinnedPosition
		{
			// Token: 0x040003F4 RID: 1012
			Before,
			// Token: 0x040003F5 RID: 1013
			After
		}

		// Token: 0x02000061 RID: 97
		[NullableContext(0)]
		public enum BarType
		{
			// Token: 0x040003F7 RID: 1015
			Health,
			// Token: 0x040003F8 RID: 1016
			Shield,
			// Token: 0x040003F9 RID: 1017
			Ammo,
			// Token: 0x040003FA RID: 1018
			Freshness,
			// Token: 0x040003FB RID: 1019
			Work,
			// Token: 0x040003FC RID: 1020
			Growth,
			// Token: 0x040003FD RID: 1021
			TimeRemaining,
			// Token: 0x040003FE RID: 1022
			FactionRelation,
			// Token: 0x040003FF RID: 1023
			Growing,
			// Token: 0x04000400 RID: 1024
			ZoneGrowth,
			// Token: 0x04000401 RID: 1025
			Storage,
			// Token: 0x04000402 RID: 1026
			Fishing,
			// Token: 0x04000403 RID: 1027
			Battery,
			// Token: 0x04000404 RID: 1028
			PowerGrid,
			// Token: 0x04000405 RID: 1029
			Research,
			// Token: 0x04000406 RID: 1030
			Maintenance,
			// Token: 0x04000407 RID: 1031
			PipeNet,
			// Token: 0x04000408 RID: 1032
			Cooldown,
			// Token: 0x04000409 RID: 1033
			Charge,
			// Token: 0x0400040A RID: 1034
			Bleed,
			// Token: 0x0400040B RID: 1035
			Mood,
			// Token: 0x0400040C RID: 1036
			Food,
			// Token: 0x0400040D RID: 1037
			Rest,
			// Token: 0x0400040E RID: 1038
			Joy,
			// Token: 0x0400040F RID: 1039
			MechEnergy,
			// Token: 0x04000410 RID: 1040
			Milk,
			// Token: 0x04000411 RID: 1041
			Wool,
			// Token: 0x04000412 RID: 1042
			Breeding,
			// Token: 0x04000413 RID: 1043
			Pain,
			// Token: 0x04000414 RID: 1044
			Bladder,
			// Token: 0x04000415 RID: 1045
			Hygiene,
			// Token: 0x04000416 RID: 1046
			Thirst,
			// Token: 0x04000417 RID: 1047
			Strength
		}

		// Token: 0x02000062 RID: 98
		[NullableContext(0)]
		private enum SettingsPage
		{
			// Token: 0x04000419 RID: 1049
			General,
			// Token: 0x0400041A RID: 1050
			Bars,
			// Token: 0x0400041B RID: 1051
			MultiSelect,
			// Token: 0x0400041C RID: 1052
			Colors,
			// Token: 0x0400041D RID: 1053
			Effects
		}

		// Token: 0x02000063 RID: 99
		[Nullable(0)]
		private readonly struct ColorSetting
		{
			// Token: 0x06000255 RID: 597 RVA: 0x0001CFBE File Offset: 0x0001B1BE
			public ColorSetting([Nullable(2)] Func<bool> shown, Func<Color> get, Action<Color> set, Color defaultValue, string labelKey)
			{
				this.shown = shown;
				this.get = get;
				this.set = set;
				this.defaultValue = defaultValue;
				this.labelKey = labelKey;
			}

			// Token: 0x0400041E RID: 1054
			[Nullable(2)]
			public readonly Func<bool> shown;

			// Token: 0x0400041F RID: 1055
			public readonly Func<Color> get;

			// Token: 0x04000420 RID: 1056
			public readonly Action<Color> set;

			// Token: 0x04000421 RID: 1057
			public readonly Color defaultValue;

			// Token: 0x04000422 RID: 1058
			public readonly string labelKey;
		}

		// Token: 0x02000064 RID: 100
		[Nullable(0)]
		private readonly struct BarSetting
		{
			// Token: 0x06000256 RID: 598 RVA: 0x0001CFE8 File Offset: 0x0001B1E8
			public BarSetting(string name, bool enabled, [Nullable(2)] Action<bool> setEnabled, [Nullable(2)] string enableKey, float heightOffset, Action<float> setHeightOffset, float minHeightOffset, float maxHeightOffset, float fontScale, Action<float> setFontScale, MyModTemplateSettings.ValueDisplayStyle valueStyle, Action<MyModTemplateSettings.ValueDisplayStyle> setValueStyle, MyModTemplateSettings.BarSpan span, Action<MyModTemplateSettings.BarSpan> setSpan, MyModTemplateSettings.BarType type, bool? autoHide = null, [Nullable(2)] Action<bool> setAutoHide = null, [Nullable(2)] string autoHideExtreme = null, [Nullable(2)] string autoHideTip = null)
			{
				this.name = name;
				this.enabled = enabled;
				this.setEnabled = setEnabled;
				this.enableKey = enableKey;
				this.heightOffset = heightOffset;
				this.setHeightOffset = setHeightOffset;
				this.minHeightOffset = minHeightOffset;
				this.maxHeightOffset = maxHeightOffset;
				this.fontScale = fontScale;
				this.setFontScale = setFontScale;
				this.valueStyle = valueStyle;
				this.setValueStyle = setValueStyle;
				this.span = span;
				this.setSpan = setSpan;
				this.type = type;
				this.autoHide = autoHide;
				this.setAutoHide = setAutoHide;
				this.autoHideExtreme = autoHideExtreme;
				this.autoHideTip = autoHideTip;
			}

			// Token: 0x04000423 RID: 1059
			public readonly string name;

			// Token: 0x04000424 RID: 1060
			public readonly bool enabled;

			// Token: 0x04000425 RID: 1061
			[Nullable(2)]
			public readonly Action<bool> setEnabled;

			// Token: 0x04000426 RID: 1062
			[Nullable(2)]
			public readonly string enableKey;

			// Token: 0x04000427 RID: 1063
			public readonly float heightOffset;

			// Token: 0x04000428 RID: 1064
			public readonly Action<float> setHeightOffset;

			// Token: 0x04000429 RID: 1065
			public readonly float minHeightOffset;

			// Token: 0x0400042A RID: 1066
			public readonly float maxHeightOffset;

			// Token: 0x0400042B RID: 1067
			public readonly float fontScale;

			// Token: 0x0400042C RID: 1068
			public readonly Action<float> setFontScale;

			// Token: 0x0400042D RID: 1069
			public readonly MyModTemplateSettings.ValueDisplayStyle valueStyle;

			// Token: 0x0400042E RID: 1070
			public readonly Action<MyModTemplateSettings.ValueDisplayStyle> setValueStyle;

			// Token: 0x0400042F RID: 1071
			public readonly MyModTemplateSettings.BarSpan span;

			// Token: 0x04000430 RID: 1072
			public readonly Action<MyModTemplateSettings.BarSpan> setSpan;

			// Token: 0x04000431 RID: 1073
			public readonly MyModTemplateSettings.BarType type;

			// Token: 0x04000432 RID: 1074
			public readonly bool? autoHide;

			// Token: 0x04000433 RID: 1075
			[Nullable(2)]
			public readonly Action<bool> setAutoHide;

			// Token: 0x04000434 RID: 1076
			[Nullable(2)]
			public readonly string autoHideExtreme;

			// Token: 0x04000435 RID: 1077
			[Nullable(2)]
			public readonly string autoHideTip;
		}
	}
}
