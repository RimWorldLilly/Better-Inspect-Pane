using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.Sound;
using Verse.Steam;

namespace ASQBetterInspectPane
{
	// Token: 0x0200000E RID: 14
	[NullableContext(1)]
	[Nullable(0)]
	[HarmonyPatch(typeof(InspectPaneUtility), "InspectPaneOnGUI")]
	[HarmonyPriority(300)]
	public static class InspectPaneOnGUIPatch
	{
		// Token: 0x0600004C RID: 76 RVA: 0x000043B4 File Offset: 0x000025B4
		private static bool Prefix(Rect inRect, IInspectPane pane)
		{
			if (!MyModTemplateSettings.overrideInspectPane)
			{
				return true;
			}
			pane.RecentHeight = Mathf.Max(165f, MyModTemplateSettings.EffectivePaneHeight);
			if (!pane.AnythingSelected)
			{
				MyModTemplateSettings.requiredPaneWidth = 0f;
				return false;
			}
			Selector selector;
			if (!(pane is MainTabWindow_Inspect))
			{
				selector = null;
			}
			else
			{
				UIRoot_Play uiroot_Play = Find.UIRoot as UIRoot_Play;
				selector = ((uiroot_Play != null) ? uiroot_Play.mapUI.selector : null);
			}
			Selector mapSelector = selector;
			Pawn singlePawn = (mapSelector == null) ? null : ((mapSelector.NumSelected == 1) ? (mapSelector.SingleSelectedThing as Pawn) : null);
			int effectiveTitleFontSize = (singlePawn != null) ? MyModTemplateSettings.pawnTitleFontSize : MyModTemplateSettings.titleFontSize;
			try
			{
				Rect rect = Rect.MinMaxRect(inRect.xMin + MyModTemplateSettings.paneMargin, inRect.yMin + MyModTemplateSettings.paneMargin, inRect.xMax - MyModTemplateSettings.paneMargin, inRect.yMax - MyModTemplateSettings.paneBottomMargin);
				Widgets.BeginGroup(rect);
				try
				{
					float titleLineHeight = MyModTemplateSettings.LineHeightForSize(effectiveTitleFontSize);
					float titleHeight = Mathf.Max(50f, titleLineHeight + 24f);
					float buttonY = Mathf.Max(0f, (titleLineHeight - 24f) * 0.5f);
					Widgets.BeginGroup(new Rect(0f, buttonY, rect.width, Mathf.Max(1f, rect.height - buttonY)));
					float lineEndWidth = 0f;
					try
					{
						if (pane.ShouldShowSelectNextInCellButton)
						{
							Rect nextBtn = new Rect(rect.width - 24f, 0f, 24f, 24f);
							MouseoverSounds.DoRegion(nextBtn);
							if (Widgets.ButtonImage(nextBtn, TexButton.SelectOverlappingNext, true, null))
							{
								pane.SelectNextInCell();
							}
							lineEndWidth += 24f;
							if (SteamDeck.IsSteamDeckInNonKeyboardMode)
							{
								TooltipHandler.TipRegionByKey(nextBtn, "SelectNextInSquareTipController");
							}
							else
							{
								TooltipHandler.TipRegionByKey(nextBtn, "SelectNextInSquareTip", KeyBindingDefOf.SelectNextInCell.MainKeyLabel);
							}
						}
						pane.DoInspectPaneButtons(rect, ref lineEndWidth);
						if (pane is MainTabWindow_Inspect)
						{
							lineEndWidth += SurveillanceShiftReflection.ExtraStripGapWidth(singlePawn);
						}
						if (singlePawn != null && MyModTemplateSettings.pawnShowExtraButtons && BoundedRationalityReflection.IsInfoCardInfoKnown(singlePawn))
						{
							InspectPaneOnGUIPatch.DrawPawnExtraButtons(rect, singlePawn, ref lineEndWidth);
						}
					}
					finally
					{
						Widgets.EndGroup();
					}
					Rect titleRect = new Rect(0f, 0f, rect.width - lineEndWidth, titleHeight);
					string label;
					if (singlePawn != null && MyModTemplateSettings.pawnShowFullName && singlePawn.Name != null)
					{
						label = singlePawn.Name.ToStringFull;
					}
					else if (MyModTemplateSettings.adaptivePaneWidth)
					{
						label = (InspectPaneOnGUIPatch.GetFullTitle(pane, titleHeight) ?? pane.GetLabel(titleRect));
					}
					else
					{
						label = pane.GetLabel(titleRect);
					}
					bool mapGrid = pane is MainTabWindow_Inspect && InspectPanePatch.IsMultiSelectGridActive();
					bool worldGrid = pane is WorldInspectPane && InspectPanePatch.IsWorldMultiSelectGridActive();
					if (MyModTemplateSettings.adaptivePaneWidth && !mapGrid && !worldGrid)
					{
						InspectPaneOnGUIPatch.UpdateRequiredPaneWidth(label, effectiveTitleFontSize, lineEndWidth);
					}
					else if (MyModTemplateSettings.requiredPaneWidth > 0f)
					{
						MyModTemplateSettings.requiredPaneWidth = 0f;
					}
					float titleAvailableWidth = titleRect.width;
					titleRect.width += 300f;
					GameFont prevFont = Text.Font;
					TextAnchor prevAnchor = Text.Anchor;
					Color prevColor = GUI.color;
					Text.Anchor = TextAnchor.UpperLeft;
					if (singlePawn != null && MyModTemplateSettings.pawnTitleRelationColor)
					{
						GUI.color = PawnNameColorUtility.PawnNameColorOf(singlePawn);
					}
					using (new FontSizeScope(effectiveTitleFontSize, false))
					{
						Widgets.Label(titleRect, InspectPaneOnGUIPatch.TruncateToWidth(label, effectiveTitleFontSize, titleAvailableWidth));
					}
					GUI.color = prevColor;
					Text.Font = prevFont;
					Text.Anchor = prevAnchor;
					if (pane.ShouldShowPaneContents)
					{
						Rect contentRect = rect.AtZero();
						contentRect.yMin += titleHeight - 24f;
						pane.DoPaneContents(contentRect);
					}
				}
				finally
				{
					Widgets.EndGroup();
				}
			}
			catch (Exception ex)
			{
				Log.Error("Exception doing inspect pane: " + ex.ToString());
			}
			return false;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000047B0 File Offset: 0x000029B0
		[return: Nullable(2)]
		private static string GetFullTitle(IInspectPane pane, float titleHeight)
		{
			if (InspectPaneOnGUIPatch.truncatedLabelsCacheField == null)
			{
				return null;
			}
			Dictionary<string, string> realCache = InspectPaneOnGUIPatch.truncatedLabelsCacheField.GetValue(null) as Dictionary<string, string>;
			if (realCache == null)
			{
				return null;
			}
			InspectPaneOnGUIPatch.fullTitleMeasureCache.Clear();
			InspectPaneOnGUIPatch.truncatedLabelsCacheField.SetValue(null, InspectPaneOnGUIPatch.fullTitleMeasureCache);
			string label;
			try
			{
				label = pane.GetLabel(new Rect(0f, 0f, 100000f, titleHeight));
			}
			finally
			{
				InspectPaneOnGUIPatch.truncatedLabelsCacheField.SetValue(null, realCache);
			}
			return label;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00004838 File Offset: 0x00002A38
		private static string TruncateToWidth(string text, int fontSize, float width)
		{
			if (string.Equals(InspectPaneOnGUIPatch.cachedTruncateSource, text) && InspectPaneOnGUIPatch.cachedTruncateFontSize == fontSize && Mathf.Approximately(InspectPaneOnGUIPatch.cachedTruncateWidth, width))
			{
				return InspectPaneOnGUIPatch.cachedTruncateResult;
			}
			string result = InspectPaneOnGUIPatch.TruncateToWidthUncached(text, fontSize, width);
			InspectPaneOnGUIPatch.cachedTruncateSource = text;
			InspectPaneOnGUIPatch.cachedTruncateFontSize = fontSize;
			InspectPaneOnGUIPatch.cachedTruncateWidth = width;
			InspectPaneOnGUIPatch.cachedTruncateResult = result;
			return result;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00004890 File Offset: 0x00002A90
		private static string TruncateToWidthUncached(string text, int fontSize, float width)
		{
			float textWidth;
			if (string.Equals(InspectPaneOnGUIPatch.cachedMeasureTitle, text) && InspectPaneOnGUIPatch.cachedMeasureFontSize == fontSize)
			{
				textWidth = InspectPaneOnGUIPatch.cachedMeasureTitleWidth;
			}
			else
			{
				textWidth = Text.CalcSize(text).x;
			}
			if (textWidth <= width)
			{
				return text;
			}
			string value = text;
			while (value.Length > 0 && Text.CalcSize(value + "...").x > width)
			{
				value = value.Substring(0, value.Length - 1);
			}
			return value + "...";
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000490C File Offset: 0x00002B0C
		private static void UpdateRequiredPaneWidth(string title, int fontSize, float lineEndWidth)
		{
			if (string.IsNullOrEmpty(title))
			{
				return;
			}
			if (!string.Equals(InspectPaneOnGUIPatch.cachedMeasureTitle, title) || InspectPaneOnGUIPatch.cachedMeasureFontSize != fontSize)
			{
				float width;
				using (new FontSizeScope(fontSize, false))
				{
					using (new WordWrapScope(false))
					{
						width = Text.CalcSize(title).x;
					}
				}
				InspectPaneOnGUIPatch.cachedMeasureTitle = title;
				InspectPaneOnGUIPatch.cachedMeasureFontSize = fontSize;
				InspectPaneOnGUIPatch.cachedMeasureTitleWidth = width;
			}
			float required = InspectPaneOnGUIPatch.cachedMeasureTitleWidth + lineEndWidth + 2f * MyModTemplateSettings.paneMargin + 12f;
			MyModTemplateSettings.requiredPaneWidth = Mathf.Ceil(Mathf.Min(800f, required));
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000049D0 File Offset: 0x00002BD0
		private static void DrawPawnExtraButtons(Rect rect, Pawn pawn, ref float lineEndWidth)
		{
			float x = rect.width - lineEndWidth - 24f;
			if (pawn.genes != null)
			{
				Texture2D xenotypeIcon = pawn.genes.XenotypeIcon;
				if (xenotypeIcon != null)
				{
					XenotypeDef xenotype = pawn.genes.Xenotype;
					Rect r = new Rect(x, 0f, 24f, 24f);
					if (Widgets.ButtonImage(r, xenotypeIcon, true, null))
					{
						Find.WindowStack.Add(new Dialog_InfoCard(xenotype, null));
					}
					if (Mouse.IsOver(r))
					{
						TooltipHandler.TipRegion(r, xenotype.LabelCap);
					}
					x -= 24f;
					lineEndWidth += 24f;
				}
			}
			Faction faction = pawn.Faction;
			if (faction != null && faction.def.FactionIcon != BaseContent.BadTex)
			{
				FactionUIUtility.DrawFactionIconWithTooltip(new Rect(x, 0f, 24f, 24f), faction);
				x -= 24f;
				lineEndWidth += 24f;
			}
			Ideo ideo = pawn.Ideo;
			if (ideo != null)
			{
				IdeoUIUtility.DoIdeoIcon(new Rect(x, 0f, 24f, 24f), ideo, true, delegate
				{
					IdeoUIUtility.OpenIdeoInfo(ideo);
				});
				x -= 24f;
				lineEndWidth += 24f;
			}
		}

		// Token: 0x04000080 RID: 128
		private const float AdaptiveMeasureWidth = 100000f;

		// Token: 0x04000081 RID: 129
		private const float AdaptiveWidthPadding = 12f;

		// Token: 0x04000082 RID: 130
		private const float MaxAdaptivePaneWidth = 800f;

		// Token: 0x04000083 RID: 131
		[Nullable(2)]
		private static readonly FieldInfo truncatedLabelsCacheField = AccessTools.Field(typeof(InspectPaneUtility), "truncatedLabelsCached");

		// Token: 0x04000084 RID: 132
		private static readonly Dictionary<string, string> fullTitleMeasureCache = new Dictionary<string, string>();

		// Token: 0x04000085 RID: 133
		[Nullable(2)]
		private static string cachedMeasureTitle;

		// Token: 0x04000086 RID: 134
		private static int cachedMeasureFontSize = -1;

		// Token: 0x04000087 RID: 135
		private static float cachedMeasureTitleWidth;

		// Token: 0x04000088 RID: 136
		[Nullable(2)]
		private static string cachedTruncateSource;

		// Token: 0x04000089 RID: 137
		private static int cachedTruncateFontSize = -1;

		// Token: 0x0400008A RID: 138
		private static float cachedTruncateWidth = -1f;

		// Token: 0x0400008B RID: 139
		private static string cachedTruncateResult = "";
	}
}
