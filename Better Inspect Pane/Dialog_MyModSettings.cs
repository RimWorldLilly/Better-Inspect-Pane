using System;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x0200001D RID: 29
	public class Dialog_MyModSettings : Window
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0001B5B9 File Offset: 0x000197B9
		public override Vector2 InitialSize { get; } = new Vector2(800f, 600f);

		// Token: 0x060001E4 RID: 484 RVA: 0x0001B5C4 File Offset: 0x000197C4
		public Dialog_MyModSettings() : base(null)
		{
			this.draggable = true;
			this.doCloseX = true;
			this.doCloseButton = true;
			this.onlyOneOfTypeAllowed = true;
			this.absorbInputAroundWindow = false;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0001B610 File Offset: 0x00019810
		public override void DoWindowContents(Rect inRect)
		{
			using (new FontSizeScope(22, false))
			{
				Text.Anchor = TextAnchor.MiddleLeft;
				Widgets.Label(new Rect(0f, 0f, inRect.width - 60f, 36f), "BetterInspectPane.SettingsWindowTitle".Translate());
				Text.Anchor = TextAnchor.UpperLeft;
			}
			Rect content = new Rect(0f, 36f, inRect.width, inRect.height - 36f - 55f);
			MyModTemplate.Instance.DoSettingsWindowContents(content);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0001B6BC File Offset: 0x000198BC
		public override void PostClose()
		{
			base.PostClose();
			MyModTemplate.Instance.Write();
		}

		// Token: 0x04000324 RID: 804
		private const int TitleFontSize = 22;

		// Token: 0x04000325 RID: 805
		private const float TitleHeight = 36f;
	}
}
