using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001E3 RID: 483
	[Serializable]
	public class CatalogItemBundleInfo : PlayFabBaseModel
	{
		// Token: 0x04000A4D RID: 2637
		public List<string> BundledItems;

		// Token: 0x04000A4E RID: 2638
		public List<string> BundledResultTables;

		// Token: 0x04000A4F RID: 2639
		public Dictionary<string, uint> BundledVirtualCurrencies;
	}
}
