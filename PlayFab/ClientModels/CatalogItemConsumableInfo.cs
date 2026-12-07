using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001E4 RID: 484
	[Serializable]
	public class CatalogItemConsumableInfo : PlayFabBaseModel
	{
		// Token: 0x04000A50 RID: 2640
		public uint? UsageCount;

		// Token: 0x04000A51 RID: 2641
		public uint? UsagePeriod;

		// Token: 0x04000A52 RID: 2642
		public string UsagePeriodGroup;
	}
}
