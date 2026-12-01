using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using Verse;

namespace ASQBetterInspectPane
{
	// Token: 0x02000008 RID: 8
	[NullableContext(2)]
	[Nullable(0)]
	public static class PipeNetReflection
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00003414 File Offset: 0x00001614
		static PipeNetReflection()
		{
			if (!PipeNetReflection.ModActive)
			{
				return;
			}
			PipeNetReflection.CompResourceType = GenTypes.GetTypeInAnyAssembly("PipeSystem.CompResource", null);
			if (PipeNetReflection.CompResourceType == null)
			{
				return;
			}
			PipeNetReflection.PipeNetProp = PipeNetReflection.CompResourceType.GetProperty("PipeNet");
			if (PipeNetReflection.PipeNetProp == null)
			{
				return;
			}
			PipeNetReflection.PipeNetType = PipeNetReflection.PipeNetProp.PropertyType;
			if (PipeNetReflection.PipeNetType == null)
			{
				return;
			}
			PipeNetReflection.StoredProp = PipeNetReflection.PipeNetType.GetProperty("Stored");
			PipeNetReflection.AvailableCapacityProp = PipeNetReflection.PipeNetType.GetProperty("AvailableCapacity");
			if (PipeNetReflection.StoredProp == null || PipeNetReflection.AvailableCapacityProp == null)
			{
				return;
			}
			PipeNetReflection.ResourceProp = PipeNetReflection.CompResourceType.GetProperty("Resource");
			PipeNetReflection.CompResourceStorageType = GenTypes.GetTypeInAnyAssembly("PipeSystem.CompResourceStorage", null);
			if (PipeNetReflection.CompResourceStorageType != null)
			{
				PipeNetReflection.AmountStoredProp = PipeNetReflection.CompResourceStorageType.GetProperty("AmountStored");
				PipeNetReflection.PropsProp = PipeNetReflection.CompResourceStorageType.GetProperty("Props", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
			}
			PipeNetReflection.CompPropsResourceStorageType = GenTypes.GetTypeInAnyAssembly("PipeSystem.CompProperties_ResourceStorage", null);
			if (PipeNetReflection.CompPropsResourceStorageType != null)
			{
				PipeNetReflection.StorageCapacityField = PipeNetReflection.CompPropsResourceStorageType.GetField("storageCapacity");
			}
			PipeNetReflection.ResourceType = GenTypes.GetTypeInAnyAssembly("PipeSystem.Resource", null);
			if (PipeNetReflection.ResourceType != null)
			{
				PipeNetReflection.ColorField = PipeNetReflection.ResourceType.GetField("color");
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00003595 File Offset: 0x00001795
		private static bool Ready
		{
			get
			{
				return PipeNetReflection.ModActive && PipeNetReflection.CompResourceType != null && PipeNetReflection.PipeNetProp != null && PipeNetReflection.StoredProp != null && PipeNetReflection.AvailableCapacityProp != null;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000035D4 File Offset: 0x000017D4
		private static bool ContainerReady
		{
			get
			{
				return PipeNetReflection.Ready && PipeNetReflection.CompResourceStorageType != null && PipeNetReflection.AmountStoredProp != null && PipeNetReflection.PropsProp != null && PipeNetReflection.CompPropsResourceStorageType != null && PipeNetReflection.StorageCapacityField != null;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00003629 File Offset: 0x00001829
		private static bool ColorReady
		{
			get
			{
				return PipeNetReflection.Ready && PipeNetReflection.ResourceProp != null && PipeNetReflection.ResourceType != null && PipeNetReflection.ColorField != null;
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000365C File Offset: 0x0000185C
		public static ThingComp FindComp(ThingWithComps twc)
		{
			if (!PipeNetReflection.Ready || twc == null)
			{
				return null;
			}
			List<ThingComp> comps = twc.AllComps;
			for (int i = 0; i < comps.Count; i++)
			{
				if (PipeNetReflection.CompResourceType.IsAssignableFrom(comps[i].GetType()))
				{
					return comps[i];
				}
			}
			return null;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000036B0 File Offset: 0x000018B0
		[NullableContext(1)]
		public static bool TryGetNetworkData(ThingComp comp, out float stored, out float totalCapacity)
		{
			stored = 0f;
			totalCapacity = 0f;
			if (!PipeNetReflection.Ready || comp == null)
			{
				return false;
			}
			object pipeNet = PipeNetReflection.PipeNetProp.GetValue(comp);
			if (pipeNet == null)
			{
				return false;
			}
			object s = PipeNetReflection.StoredProp.GetValue(pipeNet);
			object a = PipeNetReflection.AvailableCapacityProp.GetValue(pipeNet);
			if (s is float)
			{
				float storedF = (float)s;
				if (a is float)
				{
					float availableF = (float)a;
					stored = storedF;
					totalCapacity = storedF + availableF;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000372C File Offset: 0x0000192C
		[NullableContext(1)]
		public static bool TryGetContainerData(ThingComp comp, out float stored, out float capacity)
		{
			stored = 0f;
			capacity = 0f;
			if (!PipeNetReflection.ContainerReady || comp == null)
			{
				return false;
			}
			if (!PipeNetReflection.CompResourceStorageType.IsAssignableFrom(comp.GetType()))
			{
				return false;
			}
			object amount = PipeNetReflection.AmountStoredProp.GetValue(comp);
			object props = PipeNetReflection.PropsProp.GetValue(comp);
			if (amount is float)
			{
				float amountF = (float)amount;
				if (props != null)
				{
					object value = PipeNetReflection.StorageCapacityField.GetValue(props);
					if (value is float)
					{
						float capF = (float)value;
						stored = amountF;
						capacity = capF;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000037B8 File Offset: 0x000019B8
		[NullableContext(1)]
		public static bool TryGetResourceColor(ThingComp comp, out Color color)
		{
			color = default(Color);
			if (!PipeNetReflection.ColorReady || comp == null)
			{
				return false;
			}
			object resource = PipeNetReflection.ResourceProp.GetValue(comp);
			if (resource != null)
			{
				object value = PipeNetReflection.ColorField.GetValue(resource);
				if (value is Color)
				{
					Color c = (Color)value;
					color = c;
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000044 RID: 68
		[Nullable(1)]
		private const string ModPackageId = "OskarPotocki.VanillaFactionsExpanded.Core";

		// Token: 0x04000045 RID: 69
		[Nullable(1)]
		private const string CompResourceTypeFullName = "PipeSystem.CompResource";

		// Token: 0x04000046 RID: 70
		[Nullable(1)]
		private const string PipeNetTypeFullName = "PipeSystem.PipeNet";

		// Token: 0x04000047 RID: 71
		[Nullable(1)]
		private const string CompResourceStorageTypeFullName = "PipeSystem.CompResourceStorage";

		// Token: 0x04000048 RID: 72
		[Nullable(1)]
		private const string CompPropsResourceStorageTypeFullName = "PipeSystem.CompProperties_ResourceStorage";

		// Token: 0x04000049 RID: 73
		[Nullable(1)]
		private const string ResourceTypeFullName = "PipeSystem.Resource";

		// Token: 0x0400004A RID: 74
		private static readonly bool ModActive = ModsConfig.IsActive("OskarPotocki.VanillaFactionsExpanded.Core");

		// Token: 0x0400004B RID: 75
		private static readonly Type CompResourceType;

		// Token: 0x0400004C RID: 76
		private static readonly PropertyInfo PipeNetProp;

		// Token: 0x0400004D RID: 77
		private static readonly Type PipeNetType;

		// Token: 0x0400004E RID: 78
		private static readonly PropertyInfo StoredProp;

		// Token: 0x0400004F RID: 79
		private static readonly PropertyInfo AvailableCapacityProp;

		// Token: 0x04000050 RID: 80
		private static readonly Type CompResourceStorageType;

		// Token: 0x04000051 RID: 81
		private static readonly PropertyInfo AmountStoredProp;

		// Token: 0x04000052 RID: 82
		private static readonly PropertyInfo PropsProp;

		// Token: 0x04000053 RID: 83
		private static readonly Type CompPropsResourceStorageType;

		// Token: 0x04000054 RID: 84
		private static readonly FieldInfo StorageCapacityField;

		// Token: 0x04000055 RID: 85
		private static readonly Type ResourceType;

		// Token: 0x04000056 RID: 86
		private static readonly PropertyInfo ResourceProp;

		// Token: 0x04000057 RID: 87
		private static readonly FieldInfo ColorField;
	}
}
