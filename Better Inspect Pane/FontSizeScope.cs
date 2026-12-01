using System;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000019 RID: 25
	public readonly struct FontSizeScope : IDisposable
	{
		// Token: 0x060001D4 RID: 468 RVA: 0x0001B348 File Offset: 0x00019548
		public FontSizeScope(int size, bool useGameFontTiny = false)
		{
			this.previousFont = Text.Font;
			this.styledFont = ((useGameFontTiny && Text.TinyFontSupported) ? GameFont.Tiny : GameFont.Small);
			GUIStyle style = Text.fontStyles[(int)this.styledFont];
			this.previousFontSize = style.fontSize;
			style.fontSize = Mathf.Max(1, size);
			Text.Font = this.styledFont;
			this.restoreFont = useGameFontTiny;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0001B3AC File Offset: 0x000195AC
		public void Dispose()
		{
			Text.fontStyles[(int)this.styledFont].fontSize = this.previousFontSize;
			if (this.restoreFont)
			{
				Text.Font = this.previousFont;
			}
		}

		// Token: 0x0400031C RID: 796
		private readonly int previousFontSize;

		// Token: 0x0400031D RID: 797
		private readonly GameFont previousFont;

		// Token: 0x0400031E RID: 798
		private readonly GameFont styledFont;

		// Token: 0x0400031F RID: 799
		private readonly bool restoreFont;
	}
}
