using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using RimWorld;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x0200001C RID: 28
	[NullableContext(1)]
	[Nullable(0)]
	public class Dialog_MyModColorPicker : Dialog_ColorPickerBase
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060001DA RID: 474 RVA: 0x0001B418 File Offset: 0x00019618
		protected override Color DefaultColor
		{
			get
			{
				return this.oldColor;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0001B420 File Offset: 0x00019620
		protected override bool ShowDarklight
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0001B423 File Offset: 0x00019623
		protected override List<Color> PickableColors
		{
			get
			{
				return Dialog_MyModColorPicker.pickableColors;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0001B42A File Offset: 0x0001962A
		protected override float ForcedColorValue
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060001DE RID: 478 RVA: 0x0001B431 File Offset: 0x00019631
		protected override bool ShowColorTemperatureBar
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0001B434 File Offset: 0x00019634
		public override Vector2 InitialSize
		{
			get
			{
				return new Vector2(600f, 520f);
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0001B445 File Offset: 0x00019645
		public Dialog_MyModColorPicker(Color initialColor, Action<Color> onSave) : base(Widgets.ColorComponents.All, Widgets.ColorComponents.Red | Widgets.ColorComponents.Green | Widgets.ColorComponents.Blue)
		{
			this.color = initialColor;
			this.oldColor = initialColor;
			this.onSave = onSave;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0001B465 File Offset: 0x00019665
		protected override void SaveColor(Color color)
		{
			this.onSave(new Color(color.r, color.g, color.b, this.oldColor.a));
		}

		// Token: 0x04000322 RID: 802
		private readonly Action<Color> onSave;

		// Token: 0x04000323 RID: 803
		private static readonly List<Color> pickableColors = new List<Color>
		{
			new Color(0.3f, 0.69f, 0.2f),
			new Color(0.95f, 0.85f, 0.2f),
			new Color(0.85f, 0.2f, 0.2f),
			new Color(1f, 0.5f, 0f),
			new Color(0.2f, 0.5f, 1f),
			new Color(0.5f, 0.2f, 0.8f),
			Color.white,
			new Color(0.55f, 0.55f, 0.55f),
			Color.black,
			Color.red,
			Color.green,
			Color.blue,
			Color.yellow,
			Color.cyan,
			Color.magenta
		};
	}
}
