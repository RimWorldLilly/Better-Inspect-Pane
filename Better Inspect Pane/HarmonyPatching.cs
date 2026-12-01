using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000013 RID: 19
	[StaticConstructorOnStartup]
	public static class HarmonyPatching
	{
		// Token: 0x0600018C RID: 396 RVA: 0x0001064D File Offset: 0x0000E84D
		static HarmonyPatching()
		{
			new Harmony("assssssqwww.MyModTemplate").PatchAll(Assembly.GetExecutingAssembly());
		}
	}
}
