using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000012 RID: 18
	[NullableContext(1)]
	[Nullable(0)]
	public class MyModTemplate : Mod
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0001060D File Offset: 0x0000E80D
		public static MyModTemplateSettings Instance
		{
			get
			{
				return MyModTemplate.settings;
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00010614 File Offset: 0x0000E814
		public MyModTemplate(ModContentPack pack) : base(pack)
		{
			MyModTemplate.settings = base.GetSettings<MyModTemplateSettings>();
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00010628 File Offset: 0x0000E828
		public override void DoSettingsWindowContents(Rect inRect)
		{
			base.DoSettingsWindowContents(inRect);
			MyModTemplate.settings.DoSettingsWindowContents(inRect);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0001063C File Offset: 0x0000E83C
		public override string SettingsCategory()
		{
			return "BetterInspectPane.SettingsCategory".Translate();
		}

		// Token: 0x0400014F RID: 335
		private static MyModTemplateSettings settings;
	}
}
