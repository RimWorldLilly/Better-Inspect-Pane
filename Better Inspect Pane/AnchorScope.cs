using System;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x0200001B RID: 27
	public readonly struct AnchorScope : IDisposable
	{
		// Token: 0x060001D8 RID: 472 RVA: 0x0001B3F8 File Offset: 0x000195F8
		public AnchorScope(TextAnchor anchor)
		{
			this.previousAnchor = Text.Anchor;
			Text.Anchor = anchor;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0001B40B File Offset: 0x0001960B
		public void Dispose()
		{
			Text.Anchor = this.previousAnchor;
		}

		// Token: 0x04000321 RID: 801
		private readonly TextAnchor previousAnchor;
	}
}
