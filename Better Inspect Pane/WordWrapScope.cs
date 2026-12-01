using System;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x0200001A RID: 26
	public readonly struct WordWrapScope : IDisposable
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x0001B3D8 File Offset: 0x000195D8
		public WordWrapScope(bool wordWrap)
		{
			this.previousWordWrap = Text.WordWrap;
			Text.WordWrap = wordWrap;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0001B3EB File Offset: 0x000195EB
		public void Dispose()
		{
			Text.WordWrap = this.previousWordWrap;
		}

		// Token: 0x04000320 RID: 800
		private readonly bool previousWordWrap;
	}
}
